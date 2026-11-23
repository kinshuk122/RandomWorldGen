using System;
using UnityEngine;

public class LevelBuilder : MonoBehaviour
{
    public event Action<Block> OnBlockPlaced;
    public event Action<Block> OnBlockRemoved;
    public event Action OnLevelCleared;
    public event Action OnLayoutGenerationComplete;

    [Header("Dependencies")]
    public Transform levelRoot;

    public Block PlaceAndAlignBlock(Block blockPrefab, Socket targetSocket, int socketToConnectIndex = 0)
    {
        if (blockPrefab == null)
        {
            Debug.LogError("[LevelBuilder] Missing prefab.");
            return null;
        }

        Block newBlock = Instantiate(blockPrefab, Vector3.zero, Quaternion.identity, levelRoot);

        if (targetSocket != null)
        {
            Socket newSocket = newBlock.availableSockets[socketToConnectIndex];
            AlignBlockToSocket(newBlock, newSocket, targetSocket);

            targetSocket.isConnected = true;
            newSocket.isConnected = true;
        }

        OnBlockPlaced?.Invoke(newBlock);
        return newBlock;
    }

    public void RemoveBlock(Block blockToRemove, Socket connectedTargetSocket)
    {
        if (connectedTargetSocket != null)
        {
            connectedTargetSocket.isConnected = false;
        }

        if (blockToRemove != null)
        {
            blockToRemove.gameObject.SetActive(false);
            blockToRemove.transform.SetParent(null);
            OnBlockRemoved?.Invoke(blockToRemove);
            Destroy(blockToRemove.gameObject);
        }
    }

    private void AlignBlockToSocket(Block block, Socket blockSocket, Socket targetSocket)
    {
        Quaternion targetRotation = targetSocket.transform.rotation * Quaternion.Euler(0, 180f, 0);
        Quaternion rotationDelta = targetRotation * Quaternion.Inverse(blockSocket.transform.rotation);

        block.transform.rotation = rotationDelta * block.transform.rotation;

        Vector3 positionOffset = targetSocket.transform.position - blockSocket.transform.position;
        block.transform.position += positionOffset;
    }

    public void CompleteGeneration()
    {
        Block[] generatedBlocks = levelRoot.GetComponentsInChildren<Block>();
        int roomLayer = LayerMask.NameToLayer("Room");

        foreach (Block block in generatedBlocks)
        {
            foreach (Socket socket in block.availableSockets)
            {
                socket.SealDoorway();
            }

            Transform[] allChildren = block.GetComponentsInChildren<Transform>();
            foreach (Transform child in allChildren)
            {
                if (child == block.transform) continue;

                if (child.gameObject.layer == roomLayer)
                {
                    Destroy(child.gameObject);
                }
            }
        }

        Debug.Log("[LevelBuilder] Layout complete. Doors sealed and physics cleaned up.");
        OnLayoutGenerationComplete?.Invoke();
    }
    
    public void ClearLevel()
    {
        for (int i = levelRoot.childCount - 1; i >= 0; i--)
        {
            Transform child = levelRoot.GetChild(i);
            child.gameObject.SetActive(false);
            child.SetParent(null);
            Destroy(child.gameObject);
        }

        OnLevelCleared?.Invoke();
    }
}
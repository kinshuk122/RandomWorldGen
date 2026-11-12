using System;
using UnityEngine;


public class LevelBuilder : MonoBehaviour
{
    public static event Action<Block> OnBlockPlaced;
    public static event Action OnLayoutGenerationComplete;

    [Header("Dependencies")]
    public Transform levelRoot;
    
    public Block PlaceAndAlignBlock(Block blockPrefab, Socket targetSocket, int socketToConnectIndex = 0)
    {
        if (blockPrefab == null)
        {
            Debug.LogError("[LevelBuilder] Missing prefab or target socket.");
            return null;
        }
        
        if (targetSocket == null)
        {
            return Instantiate(blockPrefab, Vector3.zero, Quaternion.identity, levelRoot);
        }

        Block newBlock = Instantiate(blockPrefab, Vector3.zero, Quaternion.identity, levelRoot);
        Socket newSocket = newBlock.availableSockets[socketToConnectIndex];

        AlignBlockToSocket(newBlock, newSocket, targetSocket);

        targetSocket.isConnected = true;
        newSocket.isConnected = true;

        OnBlockPlaced?.Invoke(newBlock);

        return newBlock;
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

        foreach (Block block in generatedBlocks)
        {
            foreach (Socket socket in block.availableSockets)
            {
                socket.SealDoorway();
            }

            int roomLayer = LayerMask.NameToLayer("Room");

            Transform[] allChildren = block.GetComponentsInChildren<Transform>();

            foreach (Transform child in allChildren)
            {

                if (child.gameObject.layer == roomLayer)
                {
                    Destroy(child.gameObject);
                }
            }
        }

        Debug.Log("[LevelBuilder] Layout complete. Doors sealed and physics cleaned up.");
        OnLayoutGenerationComplete?.Invoke();
    }
}
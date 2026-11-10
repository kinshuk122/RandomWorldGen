using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelGenerator : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private LevelBuilder builder;
    
    [SerializeField] private BlockDatabase blockDatabase; 

    private IOverlapChecker overlapChecker;

    private Stack<Block> activePath = new Stack<Block>();

    [SerializeField]private char[] targetLayout = { 'S', 'C', 'O', 'C', 'E' };

    private void Awake()
    {
        overlapChecker = GetComponent<IOverlapChecker>();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            foreach (Transform child in builder.levelRoot)
            {
                Destroy(child.gameObject);
            }

            activePath.Clear();

            StartGeneration();
        }
    }

    public void StartGeneration()
    {
        Block startPrefab = blockDatabase.GetRandomBlock(Block.BlockCategory.Start);
        Block startBlock = builder.PlaceAndAlignBlock(startPrefab, null);
        
        activePath.Push(startBlock);

        bool success = GenerateNextBlock(1);

        if (success) 
        {
            Debug.Log("Generation Complete!");
            builder.CompleteGeneration();
        }
        else 
        {
            Debug.LogError("Failed to generate layout. Block pool might be too small or restrictive.");
        }
    }
    
    private bool GenerateNextBlock(int layoutIndex)
    {
        if (layoutIndex >= targetLayout.Length) return true;

        Block currentBlock = activePath.Peek();
        char nextBlockType = targetLayout[layoutIndex];

        List<Socket> openSockets = currentBlock.GetOpenSockets();
        ShuffleList(openSockets); 

        foreach (Socket currentSocket in openSockets)
        {
            List<Block> potentialBlocks = blockDatabase.GetCompatibleBlocks(nextBlockType, currentSocket.socketType);
            ShuffleList(potentialBlocks);

            foreach (Block potentialPrefab in potentialBlocks)
            {
                Block spawnedBlock = builder.PlaceAndAlignBlock(potentialPrefab, currentSocket);

                if (!overlapChecker.CheckOverlap(spawnedBlock))
                {
                    activePath.Push(spawnedBlock);

                    if (GenerateNextBlock(layoutIndex + 1))
                    {
                        return true; 
                    }

                    activePath.Pop();
                }

                currentSocket.isConnected = false;
                Destroy(spawnedBlock.gameObject);
            }
        }

        // If we exhaust all sockets and all potential blocks, this entire branch fails. Backtrack.
        return false; 
    }

    // Standard Fisher-Yates shuffle for list randomization
    private void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int rnd = UnityEngine.Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[rnd];
            list[rnd] = temp;
        }
    }
}
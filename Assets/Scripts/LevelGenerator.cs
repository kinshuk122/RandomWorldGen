using System.Collections.Generic;
using System.Threading.Tasks;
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
    private bool isGenerating = false;
    
    private void Awake()
    {
        overlapChecker = GetComponent<IOverlapChecker>();
    }

    private async void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            foreach (Transform child in builder.levelRoot)
            {
                Destroy(child.gameObject);
            }

            activePath.Clear();

            await StartGenerationAsync();
        }
    }

    public async Task StartGenerationAsync()
    {
        isGenerating = true;

        Block startPrefab = blockDatabase.GetRandomBlock(Block.BlockCategory.Start);
        Block startBlock = builder.PlaceAndAlignBlock(startPrefab, null);
        activePath.Push(startBlock);

        // Kick off the asynchronous DFS
        bool success = await GenerateNextBlockAsync(1);

        if (success) 
        {
            Debug.Log("Generation Complete!");
            builder.CompleteGeneration(); 
        }
        else 
        {
            Debug.LogError("Failed to generate layout.");
        }

        isGenerating = false;
    }
    
    private async Task<bool> GenerateNextBlockAsync(int layoutIndex)
    {
        if (layoutIndex >= targetLayout.Length) return true;

        // Yield execution to the next frame. This is the magic line that prevents freezing 
        // and allows you to watch the algorithm build and rollback in real-time.
        await Task.Yield(); 

        Block currentBlock = activePath.Peek();
        char nextBlockType = targetLayout[layoutIndex];

        List<Socket> openSockets = currentBlock.GetOpenSockets();
        ShuffleList(openSockets); 

        foreach (Socket currentSocket in openSockets)
        {
            List<Block> potentialBlocks = blockDatabase.GetCompatibleBlocks(nextBlockType, currentSocket.socketType, activePath);
            ShuffleList(potentialBlocks);

            foreach (Block potentialPrefab in potentialBlocks)
            {
                Block spawnedBlock = builder.PlaceAndAlignBlock(potentialPrefab, currentSocket);

                if (!overlapChecker.CheckOverlap(spawnedBlock))
                {
                    activePath.Push(spawnedBlock);

                    // Await the recursive call
                    if (await GenerateNextBlockAsync(layoutIndex + 1))
                    {
                        return true; 
                    }

                    activePath.Pop();
                }

                currentSocket.isConnected = false;
                Destroy(spawnedBlock.gameObject);
                
                // Optional: Add a small delay here if you want to visually see the rollbacks happen slower
                // await Task.Delay(100); 
            }
        }

        return false; 
    }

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
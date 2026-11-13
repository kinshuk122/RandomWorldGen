using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelGenerator : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private LevelBuilder builder;
    [SerializeField] private GrammarEngine grammarEngine;
    [SerializeField] private BlockDatabase blockDatabase; 
    
    [Header("Branch Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float branchSpawnChance = 0.65f;
    
    [Header("Debug")]
    [SerializeField] private TextMeshProUGUI statsText;
    
    private string targetLayout = "";

    private IOverlapChecker overlapChecker;

    private Stack<Block> activePath = new Stack<Block>();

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
        targetLayout = grammarEngine.GenerateLayoutString();
        Block startPrefab = blockDatabase.GetRandomBlock(Block.BlockCategory.Start);
        Block startBlock = builder.PlaceAndAlignBlock(startPrefab, null);
        activePath.Push(startBlock);

        bool success = await GenerateNextBlockAsync(1);

        if (success) 
        {
            await GenerateSecondaryBranchesAsync();
            DebugUI();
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
                
                //Delay to see visual rollback in action.
                await Task.Delay(500); 
            }
        }

        return false; 
    }

    private async Task GenerateSecondaryBranchesAsync()
    {
        Block[] criticalPathRooms = builder.levelRoot.GetComponentsInChildren<Block>();

        foreach (Block room in criticalPathRooms)
        {
            List<Socket> openSockets = room.GetOpenSockets();
            ShuffleList(openSockets);

            foreach (Socket socket in openSockets)
            {
                if (Random.value > branchSpawnChance) continue;
                
                Block deadEndPrefab = blockDatabase.GetRandomBlock(Block.BlockCategory.SecondaryBranch);
                if (deadEndPrefab == null) continue;

                Block spawnedBlock = builder.PlaceAndAlignBlock(deadEndPrefab, socket);
                await Task.Yield();

                if (overlapChecker.CheckOverlap(spawnedBlock))
                {
                    socket.isConnected = false;
                    Destroy(spawnedBlock.gameObject);
                }
            }
        }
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
    
    private void DebugUI()
    {
        if (statsText == null) return;

        Block[] spawnedBlocks = builder.levelRoot.GetComponentsInChildren<Block>();

        var categoryCounts = spawnedBlocks
            .GroupBy(b => b.blockCategory)
            .Select(g => $"- {g.Key}: {g.Count()}");

        var prefabCounts = spawnedBlocks.
            GroupBy(b => b.name.Replace("(Clone)", "").Trim())
            .Select(g => $"- {g.Key}: {g.Count()}");

        statsText.text = $"Total Blocks: {spawnedBlocks.Length}\n\n" +
                         $"By Category:\n{string.Join("\n", categoryCounts)}\n\n" +
                         $"By Prefab:\n{string.Join("\n", prefabCounts)}";
    }
}
using System.Collections.Generic;
using System.Threading.Tasks;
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

    private List<Block.BlockCategory> targetLayout = new List<Block.BlockCategory>();
    private IOverlapChecker overlapChecker;
    private readonly Stack<Block> activePath = new Stack<Block>();
    private bool isGenerating = false;

    private void Awake()
    {
        overlapChecker = GetComponent<IOverlapChecker>();
    }

    private async void Update()
    {
        if (!isGenerating && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            builder.ClearLevel();
            activePath.Clear();
            await StartGenerationAsync();
        }
    }

    public async Task StartGenerationAsync()
    {
        isGenerating = true;
        targetLayout = grammarEngine.GenerateLayout();

        Block startPrefab = blockDatabase.GetRandomBlock(targetLayout[0]);
        Block startBlock = builder.PlaceAndAlignBlock(startPrefab, null);
        activePath.Push(startBlock);

        bool success = await GenerateNextBlockAsync(1);

        if (success)
        {
            await GenerateSecondaryBranchesAsync();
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
        if (layoutIndex >= targetLayout.Count) return true;

        await Task.Yield();

        Block currentBlock = activePath.Peek();
        Block.BlockCategory nextCategory = targetLayout[layoutIndex];

        List<Socket> openSockets = currentBlock.GetOpenSockets();
        ShuffleList(openSockets);

        foreach (Socket currentSocket in openSockets)
        {
            List<Block> potentialBlocks = blockDatabase.GetCompatibleBlocks(nextCategory, currentSocket.socketType, activePath);
            ShuffleList(potentialBlocks);

            foreach (Block potentialPrefab in potentialBlocks)
            {
                Block spawnedBlock = builder.PlaceAndAlignBlock(potentialPrefab, currentSocket);

                if (!overlapChecker.CheckOverlap(spawnedBlock))
                {
                    activePath.Push(spawnedBlock);
                    await Task.Delay(250);

                    if (await GenerateNextBlockAsync(layoutIndex + 1))
                    {
                        return true;
                    }

                    activePath.Pop();
                }

                builder.RemoveBlock(spawnedBlock, currentSocket);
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
                    builder.RemoveBlock(spawnedBlock, socket);
                }
                else
                {
                    await Task.Delay(250);
                }
            }
        }
    }

    private void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            (list[i], list[rnd]) = (list[rnd], list[i]);
        }
    }
}
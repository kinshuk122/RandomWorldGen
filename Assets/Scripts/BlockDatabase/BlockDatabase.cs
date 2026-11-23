using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "New Block Database", menuName = "Procedural/Block Database")]
public class BlockDatabase : ScriptableObject
{
    [Tooltip("Drag all your room prefabs (Entry, Corridor, Objective, Exit) here")]
    public List<Block> allBlocks = new List<Block>();
    

    public Block GetRandomBlock(Block.BlockCategory category)
    {
        List<Block> validBlocks = allBlocks.Where(b => b.blockCategory == category).ToList();
        
        if (validBlocks.Count == 0)
        {
            Debug.LogError($"[BlockDatabase] No blocks found for category {category}!");
            return null;
        }
        
        return validBlocks[Random.Range(0, validBlocks.Count)];
    }

    public List<Block> GetCompatibleBlocks(Block.BlockCategory blockCategory, SocketType requiredSocketType, IEnumerable<Block> activePath)
    {
        HashSet<string> usedPrefabNames = new HashSet<string>(
            activePath.Select(b => b.name.Replace("(Clone)", "").Trim())
        );

        bool isUniqueCategory = blockCategory == Block.BlockCategory.Objective || 
                                blockCategory == Block.BlockCategory.KeyRoom;

        List<Block> unusedBlocks = new List<Block>();
        List<Block> usedBlocks = new List<Block>();

        foreach (Block block in allBlocks)
        {
            bool isCompatible = block.blockCategory == blockCategory &&
                                block.availableSockets.Any(socket => socket.socketType == requiredSocketType);

            if (!isCompatible) continue;

            bool isUsed = usedPrefabNames.Contains(block.name);

            if (isUsed)
            {
                if (!isUniqueCategory) usedBlocks.Add(block);
            }
            else
            {
                unusedBlocks.Add(block);
            }
        }

        Shuffle(unusedBlocks);
        Shuffle(usedBlocks);

        unusedBlocks.AddRange(usedBlocks);
        return unusedBlocks;
    }
    
    private void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            (list[i], list[rnd]) = (list[rnd], list[i]);
        }
    }
}
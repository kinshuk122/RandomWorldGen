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
        
        HashSet<string> usedPrefabNames = new HashSet<string>(activePath.Select(b => b.name.Replace("(Clone)", "").Trim()));

        return allBlocks.Where(block => 
        {
            bool isCompatible = block.blockCategory == blockCategory && 
                                block.availableSockets.Any(socket => socket.socketType == requiredSocketType);
        
            bool isUniqueCategory = blockCategory == Block.BlockCategory.Objective || 
                                    blockCategory == Block.BlockCategory.KeyRoom;

            if (isUniqueCategory && usedPrefabNames.Contains(block.name))
            {
                return false;
            }

            return isCompatible;
        
        }).ToList();
    }
}
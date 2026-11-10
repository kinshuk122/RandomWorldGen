using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "New Block Database", menuName = "Procedural/Block Database")]
public class BlockDatabase : ScriptableObject
{
    [Tooltip("Drag all your room prefabs (Entry, Corridor, Objective, Exit) here")]
    public List<Block> allBlocks = new List<Block>();

    // Maps your string representations to the actual enum
    private readonly Dictionary<char, Block.BlockCategory> charToCategory = new Dictionary<char, Block.BlockCategory>
    {
        { 'S', Block.BlockCategory.Start },
        { 'C', Block.BlockCategory.Connector },
        { 'I', Block.BlockCategory.Intermediate },
        { 'O', Block.BlockCategory.Objective },
        { 'E', Block.BlockCategory.Exit },
        { 'K', Block.BlockCategory.KeyRoom }
    };

    /// <summary>
    /// Gets a random block based solely on its category. (Used for spawning the very first room)
    /// </summary>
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

    public List<Block> GetCompatibleBlocks(char charType, SocketType requiredSocketType, IEnumerable<Block> activePath)
    {
        if (!charToCategory.TryGetValue(charType, out Block.BlockCategory targetCategory))
        {
            Debug.LogError($"[BlockDatabase] Unrecognized layout character: {charType}");
            return new List<Block>();
        }

        HashSet<string> usedPrefabNames = new HashSet<string>(activePath.Select(b => b.name.Replace("(Clone)", "").Trim()));

        return allBlocks.Where(block => 
        {
            bool isCompatible = block.blockCategory == targetCategory && 
                                block.availableSockets.Any(socket => socket.socketType == requiredSocketType);
        
            bool isUniqueCategory = targetCategory == Block.BlockCategory.Intermediate || 
                                    targetCategory == Block.BlockCategory.Objective || 
                                    targetCategory == Block.BlockCategory.KeyRoom;

            if (isUniqueCategory && usedPrefabNames.Contains(block.name))
            {
                return false;
            }

            return isCompatible;
        
        }).ToList();
    }
}
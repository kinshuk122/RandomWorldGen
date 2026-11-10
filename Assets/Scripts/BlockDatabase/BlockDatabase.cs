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

    /// <summary>
    /// Finds all blocks that match the target category AND possess at least one compatible socket.
    /// </summary>
    public List<Block> GetCompatibleBlocks(char charType, SocketType requiredSocketType)
    {
        if (!charToCategory.TryGetValue(charType, out Block.BlockCategory targetCategory))
        {
            Debug.LogError($"[BlockDatabase] Unrecognized layout character: {charType}");
            return new List<Block>();
        }

        // Filters the pool: Must match the category (e.g., Connector) AND have a matching door size
        return allBlocks.Where(block => 
            block.blockCategory == targetCategory && 
            block.availableSockets.Any(socket => socket.socketType == requiredSocketType)
        ).ToList();
    }
}
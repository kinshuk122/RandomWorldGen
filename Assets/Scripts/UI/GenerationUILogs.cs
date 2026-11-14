using System.Linq;
using TMPro;
using UnityEngine;

public class GenerationUILogs : MonoBehaviour
{
    [Header("Observed Systems")]
    [SerializeField] private GrammarEngine grammarEngine;
    [SerializeField] private LevelBuilder levelBuilder;

    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI grammarDebugText;
    [SerializeField] private TextMeshProUGUI blockStatsText;

    private void OnEnable()
    {
        if (grammarEngine != null)
            grammarEngine.OnGrammarGenerated += HandleGrammarGenerated;

        if (levelBuilder != null)
        {
            levelBuilder.OnBlockPlaced += HandleBlockChanged;
            levelBuilder.OnBlockRemoved += HandleBlockChanged;
            levelBuilder.OnLevelCleared += RefreshBlockStats;
        }
    }

    private void OnDisable()
    {
        if (grammarEngine != null)
            grammarEngine.OnGrammarGenerated -= HandleGrammarGenerated;

        if (levelBuilder != null)
        {
            levelBuilder.OnBlockPlaced -= HandleBlockChanged;
            levelBuilder.OnBlockRemoved -= HandleBlockChanged;
            levelBuilder.OnLevelCleared -= RefreshBlockStats;
        }
    }

    private void HandleGrammarGenerated(GrammarEngine.PacingArchetype archetype, int connectors, string layout)
    {
        if (grammarDebugText == null) return;
        grammarDebugText.text = $"Archetype: {archetype}\nConnectors: {connectors}\nString: {layout}";
    }

    private void HandleBlockChanged(Block _) => RefreshBlockStats();

    private void RefreshBlockStats()
    {
        if (blockStatsText == null || levelBuilder == null) return;

        Block[] spawnedBlocks = levelBuilder.levelRoot.GetComponentsInChildren<Block>();

        var categoryCounts = spawnedBlocks
            .GroupBy(b => b.blockCategory)
            .Select(g => $"- {g.Key}: {g.Count()}");

        blockStatsText.text = $"Total Blocks: {spawnedBlocks.Length}\n" +
                              $"\n{string.Join("\n", categoryCounts)}";
    }
}

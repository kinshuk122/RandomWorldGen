using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class GrammarEngine : MonoBehaviour
{
    public event Action<string, int, string> OnGrammarGenerated;

    [Header("Configuration Asset")]
    [SerializeField] private MissionProfileSO missionProfile;

    [Header("Testing Override")]
    [Tooltip("Set to -1 for Random, or 0, 1, 2... to force a specific Mission Type from the Profile list.")]
    [SerializeField] private int overrideMissionIndex = -1;

    public List<Block.BlockCategory> GenerateLayout()
    {
        if (missionProfile == null || missionProfile.missionTypes.Count == 0)
        {
            Debug.LogError("[GrammarEngine] Missing MissionProfileSO or no Mission Types defined!");
            return new List<Block.BlockCategory>
            {
                Block.BlockCategory.Start,
                Block.BlockCategory.Connector,
                Block.BlockCategory.Objective,
                Block.BlockCategory.Connector,
                Block.BlockCategory.Exit
            };
        }

        int index = (overrideMissionIndex >= 0 && overrideMissionIndex < missionProfile.missionTypes.Count)
            ? overrideMissionIndex
            : Random.Range(0, missionProfile.missionTypes.Count);

        MissionProfileSO.MissionType selectedMission = missionProfile.missionTypes[index];

        List<Block.BlockCategory> layout = selectedMission.BuildLayout();

        int connectorCount = layout.Count(c => c == Block.BlockCategory.Connector);
        string readableLayout = string.Join(" -> ", layout.Select(c => c.ToString()[0])); 

        OnGrammarGenerated?.Invoke(selectedMission.missionName, connectorCount, readableLayout);

        return layout;
    }
}
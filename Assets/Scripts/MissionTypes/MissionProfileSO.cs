using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(fileName = "MissionProfile", menuName = "Procedural/Mission Profile")]
public class MissionProfileSO : ScriptableObject
{
    public enum ObjectivePlacement
    {
        AfterFirstConnector,  // S -> C -> [O] -> C -> C -> E
        Middle,               // S -> C -> [O] -> C -> E
        BeforeLastConnector,  // S -> C -> C -> [O] -> C -> E
        Random                // Anywhere between first and last connector
    }

    [Serializable]
    public class MissionType
    {
        public string missionName = "Balanced";
        public Vector2Int connectorRange = new Vector2Int(2, 4);
        public ObjectivePlacement objectivePlacement = ObjectivePlacement.Middle;

        public List<Block.BlockCategory> BuildLayout()
        {
            int totalConnectors = Mathf.Max(2, Random.Range(connectorRange.x, connectorRange.y + 1));

            List<Block.BlockCategory> layout = new List<Block.BlockCategory>(totalConnectors + 3);
            for (int i = 0; i < totalConnectors; i++)
            {
                layout.Add(Block.BlockCategory.Connector);
            }

            int minIndex = 1;
            int maxIndex = Mathf.Max(1, layout.Count - 1);

            int objectiveIndex = objectivePlacement switch
            {
                ObjectivePlacement.AfterFirstConnector => minIndex,
                ObjectivePlacement.Middle => layout.Count / 2,
                ObjectivePlacement.BeforeLastConnector => maxIndex,
                ObjectivePlacement.Random => Random.Range(minIndex, maxIndex + 1),
                _ => layout.Count / 2
            };
            Debug.Log($"[MissionProfileSO] Objective will be placed at index {objectiveIndex} for mission '{missionName}'.");
            layout.Insert(objectiveIndex, Block.BlockCategory.Objective);

            layout.Insert(0, Block.BlockCategory.Start);
            layout.Add(Block.BlockCategory.Exit);

            return layout;
        }
    }

    public List<MissionType> missionTypes = new List<MissionType>();
    
    public MissionType GetMissionOrRandom(int index)
    {
        if (missionTypes == null || missionTypes.Count == 0)
            return null;

        if (index >= 0 && index < missionTypes.Count)
            return missionTypes[index];

        return missionTypes[Random.Range(0, missionTypes.Count)];
    }
}
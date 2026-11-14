using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class GrammarEngine : MonoBehaviour
{
    public enum PacingArchetype
    {
        Random,
        Balanced,   // C O C (Objective in the middle)
        Gauntlet,   // C C O C (Objective at the end, long gauntlet)
        EscapeRun   // C O C C (Objective at the Start, long escape)
    }

    public event Action<PacingArchetype, int, string> OnGrammarGenerated;
    
    [Header("Length Settings")]
    [SerializeField] private Vector2Int connectorRange = new Vector2Int(2, 4);

    [Header("Pacing Setting")]
    [SerializeField] private PacingArchetype selectedArchetype = PacingArchetype.Random;
    
    private static readonly Dictionary<PacingArchetype, Func<int, int>> ArchetypeRules = new()
    {
        { PacingArchetype.Balanced, total => total / 2 },
        { PacingArchetype.Gauntlet, total => total - 1 },
        { PacingArchetype.EscapeRun, total => 1 }
    };

    public string GenerateLayoutString()
    {
        int totalConnectors = Random.Range(connectorRange.x, connectorRange.y + 1);
        totalConnectors = Mathf.Max(2, totalConnectors);

        PacingArchetype activeArchetype = selectedArchetype;
        if (activeArchetype == PacingArchetype.Random)
        {
            activeArchetype = (PacingArchetype)Random.Range(1, 4);
        }

        List<char> body = new List<char>();
        for (int i = 0; i < totalConnectors; i++)
        {
            body.Add('C');
        }

        int objectiveIndex = totalConnectors / 2;

        switch (activeArchetype)
        {
            case PacingArchetype.Balanced:
                objectiveIndex = totalConnectors / 2;
                break;
            case PacingArchetype.Gauntlet:
                objectiveIndex = totalConnectors - 1;
                break;
            case PacingArchetype.EscapeRun:
                objectiveIndex = 1;
                break;
        }

        body.Insert(objectiveIndex, 'O');

        string layout = "S" + new string(body.ToArray()) + "E";
        
        OnGrammarGenerated?.Invoke(activeArchetype, totalConnectors, layout);
        return layout;
    }
}
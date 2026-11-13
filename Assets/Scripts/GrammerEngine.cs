using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GrammarEngine : MonoBehaviour
{
    public enum PacingArchetype
    {
        Random,
        Balanced,   // C O C (Objective in the middle)
        Gauntlet,   // C C O C (Objective at the end, long gauntlet)
        EscapeRun   // C O C C (Objective at the Start, long escape)
    }

    [Header("Length Settings")]
    [SerializeField] private Vector2Int connectorRange = new Vector2Int(2, 4);

    [Header("Pacing Setting")]
    [SerializeField] private PacingArchetype selectedArchetype = PacingArchetype.Random;
    
    [Header("Debug")]
    [SerializeField] private TextMeshProUGUI debugText;

    public string GenerateLayoutString()
    {
        // 1. Roll total connectors within the min/max range (inclusive)
        int totalConnectors = Random.Range(connectorRange.x, connectorRange.y + 1);
        totalConnectors = Mathf.Max(2, totalConnectors); // Ensure at least 2 so 'O' stays buffered

        // 2. Pick the archetype
        PacingArchetype activeArchetype = selectedArchetype;
        if (activeArchetype == PacingArchetype.Random)
        {
            // Roll between Balanced (1), Gauntlet (2), and EscapeRun (3)
            activeArchetype = (PacingArchetype)Random.Range(1, 4);
        }

        // 3. Fill connectors
        List<char> body = new List<char>();
        for (int i = 0; i < totalConnectors; i++)
        {
            body.Add('C');
        }

        // 4. Insert Objective ('O') based on the archetype rule
        int objectiveIndex = totalConnectors / 2; // Default Balanced

        switch (activeArchetype)
        {
            case PacingArchetype.Balanced:
                objectiveIndex = totalConnectors / 2;
                break;
            case PacingArchetype.Gauntlet:
                // Keep 1 connector after O, put all others before O
                objectiveIndex = totalConnectors - 1;
                break;
            case PacingArchetype.EscapeRun:
                // Keep 1 connector before O, put all others after O
                objectiveIndex = 1;
                break;
        }

        body.Insert(objectiveIndex, 'O');

        string layout = "S" + new string(body.ToArray()) + "E";
        debugText.text = $"Archetype: {activeArchetype}\nConnectors: {totalConnectors}\nString: {layout}";
        return layout;
    }
}
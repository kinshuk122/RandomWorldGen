using System.Collections.Generic;
using UnityEngine;

public class GrammarEngine : MonoBehaviour
{
    [Header("Layout Configuration")]
    [Tooltip("Total number of Connector ('C') blocks to spawn along the main path.")]
    [Min(0)]
    [SerializeField] private int totalConnectors = 2;

    [Tooltip("True to keep Randomise connection points to releation with Objective block, false to always place Objective in the middle of the path.")]
    [SerializeField] private bool randomizeObjectivePosition = false;

    public string GenerateLayoutString()
    {
        List<char> body = new List<char>();

        for (int i = 0; i < totalConnectors; i++)
        {
            body.Add('C');
        }

        if (body.Count == 0)
        {
            body.Add('O');
        }
        else if (randomizeObjectivePosition)
        {
            int randomIndex = Random.Range(0, body.Count + 1);
            body.Insert(randomIndex, 'O');
        }
        else
        {
            int middleIndex = body.Count / 2;
            body.Insert(middleIndex, 'O');
        }

        string layout = "S" + new string(body.ToArray()) + "E";

        Debug.Log($"[GrammarEngine] Generated Layout String ({totalConnectors} connectors): {layout}");
        return layout;
    }

    private string ansiColorText(string text, string hexColor) => text;
}
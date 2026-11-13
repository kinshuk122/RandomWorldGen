using System.Collections.Generic;
using UnityEngine;

public class GrammarEngine : MonoBehaviour
{
    [Header("Grammar Settings")]
    [SerializeField] private int backboneIterations = 1; 
    [SerializeField] private int bodyIterations = 2;

    public string GenerateLayoutString()
    {
        string layout = "SME";
        
        layout = layout.Replace("M", "COC");

        Debug.Log($"[GrammarEngine] Generated Layout String: {layout}");
        return layout;
    }

    private string ansiColorText(string text, string hexColor) => text;
}
using System.Collections.Generic;
using UnityEngine;

public class GrammarEngine : MonoBehaviour
{
    [Header("Grammar Settings")]
    [SerializeField] private string axiom = "SME"; 
    [SerializeField] private int iterations = 2; 
    
    public string GenerateLayoutString()
    {
        string currentString = axiom;

        Dictionary<char, string[]> rules = new Dictionary<char, string[]>()
        {
            { 'M', new string[] { "CIM", "COM", "CICM", "CICOC" } },
            { 'I', new string[] { "I", "C" } } 
        };

        for (int i = 0; i < iterations; i++)
        {
            string nextString = "";
            foreach (char c in currentString)
            {
                if (rules.ContainsKey(c))
                {
                    string[] options = rules[c];
                    nextString += options[Random.Range(0, options.Length)];
                }
                else
                {
                    nextString += c;
                }
            }
            currentString = nextString;
        }

        currentString = currentString.Replace("M", "C"); 
        Debug.Log($"[Grammar] Generated Layout String: {currentString}");
        return currentString;
    }
}
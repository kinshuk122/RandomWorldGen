using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MissionDropdownUI : MonoBehaviour
{
    [SerializeField] private GrammarEngine grammarEngine;
    [SerializeField] private TMP_Dropdown missionDropdown;

    private void Awake()
    {
        if (missionDropdown == null)
            missionDropdown = GetComponent<TMP_Dropdown>();
    }

    private void Start()
    {
        PopulateDropdown();
    }

    private void OnEnable()
    {
        if (missionDropdown != null)
            missionDropdown.onValueChanged.AddListener(HandleDropdownChanged);
    }

    private void OnDisable()
    {
        if (missionDropdown != null)
            missionDropdown.onValueChanged.RemoveListener(HandleDropdownChanged);
    }

    public void PopulateDropdown()
    {
        if (grammarEngine == null || missionDropdown == null) return;

        List<string> options = grammarEngine.GetMissionOptions();
        missionDropdown.ClearOptions();
        missionDropdown.AddOptions(options);
        missionDropdown.value = 0;
        missionDropdown.RefreshShownValue();

        grammarEngine.SetMissionIndex(-1);
    }

    private void HandleDropdownChanged(int dropdownIndex)
    {
        if (grammarEngine == null) return;

        grammarEngine.SetMissionIndex(dropdownIndex - 1);
    }
}
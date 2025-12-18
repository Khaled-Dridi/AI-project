using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatBar : MonoBehaviour, IEntity
{
    public Image statUiImage;
    public TextMeshProUGUI statUiText;
    public Image statFillImage;
    public string statName = "";
    public CellStat cellStat;

    private void Start()
    {
        // Register with GameManager so OnUpdate keeps the UI in sync with stats
        IEntity.InitEntity(this);
    }

    private void OnDestroy()
    {
        // Unregister when destroyed to prevent memory leaks or null callbacks
        IEntity.CleanUp(this);
    }
    public void Initialize(CellStat stat)
    {
        cellStat=stat;
    }
    public void OnUpdate()
    {
        if(cellStat==null) return;
        float fillAmount = cellStat.Value / cellStat.Cap;
        statFillImage.fillAmount = fillAmount;
        statUiText.text = $"{statName}: {cellStat.Value:F0} / {cellStat.Cap}";
        
    }
}

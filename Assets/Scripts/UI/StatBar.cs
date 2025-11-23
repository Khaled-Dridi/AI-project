using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatBar : MonoBehaviour
{
    public Image statUiImage;
    public TextMeshProUGUI statUiText;
    public Image statFillImage;
    public string statName = "";
    public CellStat cellStat;
    public void Initialize(CellStat stat)
    {
        cellStat=stat;
    }
    void Update()
    {
        if(cellStat==null) return;
        float fillAmount = cellStat.Value / cellStat.Cap;
        statFillImage.fillAmount = fillAmount;
        statUiText.text = $"{statName}: {cellStat.Value:F0} / {cellStat.Cap}";
        
    }
}

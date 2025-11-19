using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatBar : MonoBehaviour
{
    public Image statUiImage;
    public TextMeshProUGUI statUiText;
    public Image statFillImage;

    public float maxStat = 100f;
    public float currentStat = 100f;
    public String statName = "";
    public void Initialize(int max,float current)
    {
        maxStat=max;
        currentStat=current;
    }
    void Update()
    {
        float fillAmount = currentStat / maxStat;
        statFillImage.fillAmount = fillAmount;
        statUiText.text = $"{statName}: {currentStat} / {maxStat}";
    }
}

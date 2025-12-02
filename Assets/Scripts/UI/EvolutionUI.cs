using UnityEngine;
using UnityEngine.UI;

public class EvolutionUI : MonoBehaviour
{
    [Header("UI References")]
    public Text populationText;
    public Text generationText;
    public Text fitnessText;
    public Text reproductionsText;
    
    [Header("Settings")]
    public float updateInterval = 1f;
    private float lastUpdateTime;

    void Update()
    {
        if (Time.time - lastUpdateTime >= updateInterval)
        {
            UpdateUI();
            lastUpdateTime = Time.time;
        }
    }

    void UpdateUI()
    {
        if (CellsManager.Instance == null) return;

        // Update population count
        if (populationText != null)
        {
            int totalPop = CellsManager.Instance.hunterCells.Count + CellsManager.Instance.preyCells.Count;
            populationText.text = $"Population: {totalPop}";
        }

        // Update generation (placeholder - will show max population reached)
        if (generationText != null)
        {
            int maxPop = CellsManager.Instance.maxPopulation;
            generationText.text = $"Max Population: {maxPop}";
        }

        // Update fitness (placeholder - show alive time)
        if (fitnessText != null)
        {
            fitnessText.text = $"Alive Time: {Time.time:F1}s";
        }

        // Update reproductions (placeholder - show current vs max population)
        if (reproductionsText != null)
        {
            int current = CellsManager.Instance.hunterCells.Count + CellsManager.Instance.preyCells.Count;
            int max = CellsManager.Instance.maxPopulation;
            reproductionsText.text = $"Growth: {current}/{max}";
        }
    }
}
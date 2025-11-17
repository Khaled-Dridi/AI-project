using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class EvolutionUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI populationText;
    public TextMeshProUGUI generationText;
    public TextMeshProUGUI fitnessText;
    public TextMeshProUGUI performanceText;
    
    [Header("Performance Monitoring")]
    public bool showPerformanceMetrics = true;
    public float updateInterval = 1f; // Update UI every second
    
    private float nextUpdateTime = 0f;
    private int frameCount = 0;
    private float deltaTime = 0f;
    
    void Update()
    {
        // Performance tracking
        frameCount++;
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        
        // Update UI periodically for performance
        if (Time.time >= nextUpdateTime)
        {
            UpdateEvolutionStats();
            nextUpdateTime = Time.time + updateInterval;
        }
    }
    
    private void UpdateEvolutionStats()
    {
        if (CellsManager.Instance == null) return;
        
        // Get population statistics
        int totalPop, hunterCount, preyCount;
        float avgGeneration, avgFitness;
        
        hunterCount = CellsManager.Instance.hunterCells.Count;
        preyCount = CellsManager.Instance.preyCells.Count;
        totalPop = hunterCount + preyCount;
        
        CellsManager.Instance.GetPopulationStats(out totalPop, out avgGeneration, out avgFitness);
        
        // Update population display
        if (populationText != null)
        {
            populationText.text = $"Population: {totalPop}\n" +
                                 $"Hunters: {hunterCount}\n" +
                                 $"Prey: {preyCount}";
        }
        
        // Update generation display
        if (generationText != null)
        {
            int maxGen = CellsManager.Instance.GetMaxGeneration();
            generationText.text = $"Max Generation: {maxGen}\n" +
                                 $"Avg Generation: {avgGeneration:F1}";
        }
        
        // Update fitness display
        if (fitnessText != null)
        {
            float maxFitness = GetMaxFitness();
            fitnessText.text = $"Avg Fitness: {avgFitness:F1}\n" +
                              $"Best Fitness: {maxFitness:F1}";
        }
        
        // Update performance metrics
        if (performanceText != null && showPerformanceMetrics)
        {
            float fps = 1f / deltaTime;
            performanceText.text = $"FPS: {fps:F1}\n" +
                                  $"AI Agents: {GetActiveAICount()}";
        }
    }
    
    private float GetMaxFitness()
    {
        float maxFitness = 0f;
        
        // Check hunters
        foreach (var hunter in CellsManager.Instance.hunterCells)
        {
            if (hunter != null)
            {
                var brain = hunter.GetComponent<CellBrain>();
                if (brain?.GetGenome() != null)
                {
                    maxFitness = Mathf.Max(maxFitness, brain.GetGenome().fitness);
                }
            }
        }
        
        // Check prey
        foreach (var prey in CellsManager.Instance.preyCells)
        {
            if (prey != null)
            {
                var brain = prey.GetComponent<CellBrain>();
                if (brain?.GetGenome() != null)
                {
                    maxFitness = Mathf.Max(maxFitness, brain.GetGenome().fitness);
                }
            }
        }
        
        return maxFitness;
    }
    
    private int GetActiveAICount()
    {
        int count = 0;
        
        foreach (var hunter in CellsManager.Instance.hunterCells)
        {
            if (hunter != null && hunter.GetComponent<CellBrain>() != null)
                count++;
        }
        
        foreach (var prey in CellsManager.Instance.preyCells)
        {
            if (prey != null && prey.GetComponent<CellBrain>() != null)
                count++;
        }
        
        return count;
    }
}
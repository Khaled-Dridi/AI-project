using UnityEngine;
using System.Collections.Generic;

public class GPUEvolutionManager : MonoBehaviour
{
    [Header("Performance Settings")]
    public bool useBatchProcessing = true;
    public int maxBatchSize = 100;
    
    [Header("Evolution Parameters")]
    public float mutationRate = 0.1f;
    public float mutationStrength = 0.3f;
    
    [Header("Population Management")]
    public int maxPopulationSize = 200;
    public float massEvolutionInterval = 60f; // Every 60 seconds
    
    private List<CellBrain> activeBrains = new List<CellBrain>();
    private float lastEvolutionTime = 0f;
    
    void Start()
    {
        Debug.Log("GPU Evolution Manager initialized - Basic mode");
        InvokeRepeating(nameof(UpdateActiveBrainsList), 1f, 5f); // Update brain list every 5 seconds
    }
    
    void Update()
    {
        // Perform mass evolution periodically
        if (Time.time - lastEvolutionTime >= massEvolutionInterval)
        {
            PerformMassEvolution();
            lastEvolutionTime = Time.time;
        }
    }
    
    private void UpdateActiveBrainsList()
    {
        activeBrains.Clear();
        
        // Collect all active brains
        if (CellsManager.Instance != null)
        {
            foreach (var hunter in CellsManager.Instance.hunterCells)
            {
                if (hunter != null)
                {
                    var brain = hunter.GetComponent<CellBrain>();
                    if (brain != null) activeBrains.Add(brain);
                }
            }
            
            foreach (var prey in CellsManager.Instance.preyCells)
            {
                if (prey != null)
                {
                    var brain = prey.GetComponent<CellBrain>();
                    if (brain != null) activeBrains.Add(brain);
                }
            }
        }
    }
    
    public void ProcessBatchInference()
    {
        if (activeBrains.Count == 0) return;
        
        if (useBatchProcessing)
        {
            ProcessBatched();
        }
        else
        {
            ProcessSequential();
        }
    }
    
    private void ProcessBatched()
    {
        // Process brains in batches for better performance
        int batchSize = Mathf.Min(maxBatchSize, activeBrains.Count);
        
        for (int i = 0; i < activeBrains.Count; i += batchSize)
        {
            int endIndex = Mathf.Min(i + batchSize, activeBrains.Count);
            
            for (int j = i; j < endIndex; j++)
            {
                if (activeBrains[j] != null && activeBrains[j].gameObject.activeInHierarchy)
                {
                    activeBrains[j].ProcessAIDecision();
                }
            }
        }
    }
    
    private void ProcessSequential()
    {
        // Process each brain individually
        foreach (var brain in activeBrains)
        {
            if (brain != null && brain.gameObject.activeInHierarchy)
            {
                brain.ProcessAIDecision();
            }
        }
    }
    
    public void PerformMassEvolution()
    {
        if (CellsManager.Instance == null) return;
        
        // Get current population statistics
        int totalPop, hunterCount, preyCount;
        float avgGeneration, avgFitness;
        
        hunterCount = CellsManager.Instance.hunterCells.Count;
        preyCount = CellsManager.Instance.preyCells.Count;
        totalPop = hunterCount + preyCount;
        
        CellsManager.Instance.GetPopulationStats(out totalPop, out avgGeneration, out avgFitness);
        
        Debug.Log($"Mass Evolution Cycle - Pop: {totalPop}, Avg Gen: {avgGeneration:F1}, Avg Fitness: {avgFitness:F1}");
        
        // Perform population pressure if needed
        if (totalPop > maxPopulationSize)
        {
            int excess = totalPop - maxPopulationSize;
            Debug.Log($"Population pressure: Removing {excess} weakest individuals");
            // This will be handled by CellsManager's population management
        }
        
        // Encourage reproduction among high-fitness individuals
        EncourageReproduction();
    }
    
    private void EncourageReproduction()
    {
        // Find high-fitness individuals and boost their reproduction chances
        var topPerformers = new List<GameObject>();
        
        // Collect top hunters
        foreach (var hunter in CellsManager.Instance.hunterCells)
        {
            if (hunter != null)
            {
                var brain = hunter.GetComponent<CellBrain>();
                if (brain?.GetGenome() != null && brain.GetGenome().fitness > 50f) // Threshold for "high fitness"
                {
                    topPerformers.Add(hunter);
                }
            }
        }
        
        // Collect top prey
        foreach (var prey in CellsManager.Instance.preyCells)
        {
            if (prey != null)
            {
                var brain = prey.GetComponent<CellBrain>();
                if (brain?.GetGenome() != null && brain.GetGenome().fitness > 30f) // Lower threshold for prey
                {
                    topPerformers.Add(prey);
                }
            }
        }
        
        // Boost reproduction energy for top performers
        foreach (var performer in topPerformers)
        {
            var cellComponent = performer.GetComponent<CellBase<StaminaBase, SplitBase>>();
            if (cellComponent != null)
            {
                cellComponent.Split.currentSplit += cellComponent.Split.maxSplit * 0.2f; // 20% boost
            }
        }
        
        Debug.Log($"Encouraged reproduction for {topPerformers.Count} high-fitness individuals");
    }
    
    public void GetEvolutionStats(out int activeBrainCount, out float avgFitness, out int maxGeneration)
    {
        activeBrainCount = activeBrains.Count;
        avgFitness = 0f;
        maxGeneration = 0;
        
        if (activeBrains.Count > 0)
        {
            float totalFitness = 0f;
            foreach (var brain in activeBrains)
            {
                if (brain?.GetGenome() != null)
                {
                    totalFitness += brain.GetGenome().fitness;
                    maxGeneration = Mathf.Max(maxGeneration, brain.GetGenome().generation);
                }
            }
            avgFitness = totalFitness / activeBrains.Count;
        }
    }
}
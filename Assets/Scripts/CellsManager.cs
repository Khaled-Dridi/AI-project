using System.Collections.Generic;
using UnityEngine;
public class CellsManager : MonoBehaviour
{
    public static CellsManager Instance;
    public CellHunter cellHunterPrefab;
    public CellPrey cellPreyPrefab;
    public List<GameObject> hunterCells = new List<GameObject>();
    public List<GameObject> preyCells = new List<GameObject>();

    [Header("Population Settings")]
    public int initialHunterCells = 5;
    public int initialPreyCells = 10;
    public int maxTotalPopulation = 200;
    public float reproductionCooldown = 5f;
    
    [Header("Evolution Settings")]
    public bool useAI = true;
    public float mutationRate = 0.1f;
    public float mutationStrength = 0.3f;
    
    [Header("Performance Settings")]
    public bool useBatchProcessing = true;
    public int batchSize = 32;
    
    // Multi-generational tracking
    private Dictionary<GameObject, int> cellGenerations = new Dictionary<GameObject, int>();
    private Dictionary<GameObject, float> lastReproductionTime = new Dictionary<GameObject, float>();
    private int currentMaxGeneration = 0;
    
    // Performance optimization
    private List<CellBrain> activeBrains = new List<CellBrain>();
    private float nextBatchUpdate = 0f;
    private float batchUpdateInterval = 0.02f; // 50fps for AI decisions
    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        // Always spawn initial population - EvolutionSaver will replace some with saved genomes if available
        SpawnInitialPopulation();
    }
    
    // void Start()
    // {
    //     SpawnInitialPopulation();
    // }
    
    void Update()
    {
        // Batch process AI decisions for performance
        if (useBatchProcessing && Time.time >= nextBatchUpdate)
        {
            ProcessBatchAIDecisions();
            nextBatchUpdate = Time.time + batchUpdateInterval;
        }
        
        // Handle population pressure
        EnforcePopulationLimits();
    }
    
    public void SpawnInitialPopulation()
    {
        for (int i = 0; i < initialHunterCells; i++)
        {
            SpawnHunter(GetRandomSpawnPosition(), 0); // Generation 0
        }
        for (int i = 0; i < initialPreyCells; i++)
        {
            SpawnPrey(GetRandomSpawnPosition(), 0); // Generation 0
        }
    }
    
    private Vector2 GetRandomSpawnPosition()
    {
        return new Vector2(Random.Range(-25f, 25f), Random.Range(-25f, 25f));
    }
    
    private void ProcessBatchAIDecisions()
    {
        // Update all active brains efficiently
        foreach (var brain in activeBrains)
        {
            if (brain != null && brain.gameObject.activeInHierarchy)
            {
                brain.ProcessAIDecision();
            }
        }
    }
    
    private void EnforcePopulationLimits()
    {
        int totalPopulation = hunterCells.Count + preyCells.Count;
        
        if (totalPopulation > maxTotalPopulation)
        {
            // Remove oldest, weakest performers
            CullWeakestIndividuals(totalPopulation - maxTotalPopulation);
        }
    }
    
    private void CullWeakestIndividuals(int numberToCull)
    {
        var allCells = new List<(GameObject cell, float fitness, int generation)>();
        
        // Collect all cells with their fitness
        foreach (var hunter in hunterCells)
        {
            if (hunter != null)
            {
                var brain = hunter.GetComponent<CellBrain>();
                float fitness = brain?.GetGenome()?.fitness ?? 0f;
                int generation = cellGenerations.GetValueOrDefault(hunter, 0);
                allCells.Add((hunter, fitness, generation));
            }
        }
        
        foreach (var prey in preyCells)
        {
            if (prey != null)
            {
                var brain = prey.GetComponent<CellBrain>();
                float fitness = brain?.GetGenome()?.fitness ?? 0f;
                int generation = cellGenerations.GetValueOrDefault(prey, 0);
                allCells.Add((prey, fitness, generation));
            }
        }
        
        // Sort by fitness (ascending) and generation (older first)
        allCells.Sort((a, b) => {
            int fitnessComparison = a.fitness.CompareTo(b.fitness);
            if (fitnessComparison == 0)
                return b.generation.CompareTo(a.generation); // Older generations first
            return fitnessComparison;
        });
        
        // Remove the weakest
        for (int i = 0; i < numberToCull && i < allCells.Count; i++)
        {
            var cellToRemove = allCells[i].cell;
            var cellInterface = cellToRemove.GetComponent<ICell>();
            cellInterface?.Health.Die();
        }
    }
    public void RemoveCell( ICell cell)
    {
        if (cell is CellHunter)
        {
            hunterCells.Remove(cell.gameObject);
        }
        else if (cell is CellPrey)
        {
            preyCells.Remove(cell.gameObject);
        }
    }
    public void AddCell(ICell cell)
    {
        if (cell is CellHunter)
        {
            hunterCells.Add(cell.gameObject);
        }
        else if (cell is CellPrey)
        {
            preyCells.Add(cell.gameObject);
        }
        
        // Register brain for batch processing
        var brain = cell.gameObject.GetComponent<CellBrain>();
        if (brain != null && !activeBrains.Contains(brain))
        {
            activeBrains.Add(brain);
        }
    }
    
    // Continuous reproduction system
    public GameObject AttemptReproduction(GameObject parent, bool isHunter)
    {
        // Check reproduction cooldown
        if (lastReproductionTime.ContainsKey(parent) && 
            Time.time - lastReproductionTime[parent] < reproductionCooldown)
        {
            return null;
        }
        
        // Check population limits
        if (hunterCells.Count + preyCells.Count >= maxTotalPopulation)
        {
            return null;
        }
        
        // Create offspring
        Vector2 offspringPos = parent.transform.position + (Vector3)Random.insideUnitCircle * 3f;
        int parentGeneration = cellGenerations.GetValueOrDefault(parent, 0);
        
        GameObject offspring;
        if (isHunter)
        {
            offspring = SpawnHunter(offspringPos, parentGeneration + 1, parent);
        }
        else
        {
            offspring = SpawnPrey(offspringPos, parentGeneration + 1, parent);
        }
        
        // Update reproduction tracking
        lastReproductionTime[parent] = Time.time;
        
        // Energy cost for parent
        var parentCell = parent.GetComponent<CellBase<StaminaBase, SplitBase>>();
        if (parentCell != null)
        {
            parentCell.Health.currentHealth *= 0.7f; // Reproduction cost
        }
        
        return offspring;
    }
    
    public GameObject SpawnHunter(Vector2 position, int generation, GameObject parent = null)
    {
        GameObject newHunter = Instantiate(cellHunterPrefab.gameObject, position, Quaternion.identity);
        cellGenerations[newHunter] = generation;
        currentMaxGeneration = Mathf.Max(currentMaxGeneration, generation);
        
        // Handle genetic inheritance
        if (useAI && parent != null)
        {
            var parentBrain = parent.GetComponent<CellBrain>();
            var childBrain = newHunter.GetComponent<CellBrain>();
            
            if (parentBrain?.GetGenome() != null && childBrain != null)
            {
                var inheritedGenome = parentBrain.GetGenome().CreateOffspring(mutationRate, mutationStrength);
                childBrain.InitializeWithGenome(inheritedGenome);
            }
        }
        
        hunterCells.Add(newHunter);
        AddCell(newHunter.GetComponent<CellHunter>());
        
        return newHunter;
    }
    
    public GameObject SpawnPrey(Vector2 position, int generation, GameObject parent = null)
    {
        GameObject newPrey = Instantiate(cellPreyPrefab.gameObject, position, Quaternion.identity);
        cellGenerations[newPrey] = generation;
        currentMaxGeneration = Mathf.Max(currentMaxGeneration, generation);
        
        // Handle genetic inheritance
        if (useAI && parent != null)
        {
            var parentBrain = parent.GetComponent<CellBrain>();
            var childBrain = newPrey.GetComponent<CellBrain>();
            
            if (parentBrain?.GetGenome() != null && childBrain != null)
            {
                var inheritedGenome = parentBrain.GetGenome().CreateOffspring(mutationRate, mutationStrength);
                childBrain.InitializeWithGenome(inheritedGenome);
            }
        }
        
        preyCells.Add(newPrey);
        AddCell(newPrey.GetComponent<CellPrey>());
        
        return newPrey;
    }
    
    public int GetCellGeneration(GameObject cell)
    {
        return cellGenerations.GetValueOrDefault(cell, 0);
    }
    
    public int GetMaxGeneration()
    {
        return currentMaxGeneration;
    }
    
    public void GetPopulationStats(out int totalPop, out float avgGeneration, out float avgFitness)
    {
        totalPop = hunterCells.Count + preyCells.Count;
        
        float totalGenerations = 0f;
        float totalFitness = 0f;
        int validCells = 0;
        
        foreach (var hunter in hunterCells)
        {
            if (hunter != null)
            {
                totalGenerations += cellGenerations.GetValueOrDefault(hunter, 0);
                var brain = hunter.GetComponent<CellBrain>();
                totalFitness += brain?.GetGenome()?.fitness ?? 0f;
                validCells++;
            }
        }
        
        foreach (var prey in preyCells)
        {
            if (prey != null)
            {
                totalGenerations += cellGenerations.GetValueOrDefault(prey, 0);
                var brain = prey.GetComponent<CellBrain>();
                totalFitness += brain?.GetGenome()?.fitness ?? 0f;
                validCells++;
            }
        }
        
        avgGeneration = validCells > 0 ? totalGenerations / validCells : 0f;
        avgFitness = validCells > 0 ? totalFitness / validCells : 0f;
    }
}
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

    public string PreyTag = "Prey";
    public string HunterTag = "Hunter";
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
            Vector2 spawnPos = GetRandomSpawnPosition();
            GameObject newHunterCell = Instantiate(cellHunterPrefab.gameObject, spawnPos, Quaternion.identity);
            hunterCells.Add(newHunterCell);
        }
        for (int i = 0; i < initialPreyCells; i++)
        {
            Vector2 spawnPos = GetRandomSpawnPosition();
            GameObject newPreyCell = Instantiate(cellPreyPrefab.gameObject, spawnPos, Quaternion.identity);
            preyCells.Add(newPreyCell);
        }
    }

    public GameObject mapBounds;
    public Vector2 GetRandomSpawnPosition()
    {
        if (mapBounds != null)
        {
            Bounds bounds = mapBounds.GetComponent<Collider2D>().bounds;
            float x = Random.Range(bounds.min.x, bounds.max.x);
            float y = Random.Range(bounds.min.y, bounds.max.y);
            return new Vector2(x, y);
        }
        
        // Fallback if mapBounds is not set
        return new Vector2(Random.Range(-20f, 20f), Random.Range(-20f, 20f));
    }
    public void RemoveCell(CellBase cell)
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
    public void AddCell(CellBase cell)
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
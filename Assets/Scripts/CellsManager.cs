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
    public int initialHunterCells = 1; // Start with 1 agent for testing
    public int initialPreyCells = 0;   // No prey for simple testing
    public int maxPopulation = 10;     // Allow evolution up to 10 agents
    private void Awake()
    {
        Instance = this;
    }
    void Start()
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
    }
    
    // Simple reproduction method for testing
    public void SpawnOffspring(CellBase parentCell)
    {
        int totalPopulation = hunterCells.Count + preyCells.Count;
        if (totalPopulation >= maxPopulation) return;
        
        // Get parent's genome for inheritance
        NEATGenome parentGenome = null;
        if (parentCell.brain != null)
        {
            parentGenome = parentCell.brain.GetGenome();
        }
        
        // Spawn near parent
        Vector2 spawnOffset = Random.insideUnitCircle * 3f;
        Vector3 offspringPosition = parentCell.transform.position + (Vector3)spawnOffset;
        
        if (parentCell is CellHunter)
        {
            GameObject offspring = Instantiate(cellHunterPrefab.gameObject, offspringPosition, Quaternion.identity);
            hunterCells.Add(offspring);
            
            // Pass parent genome to offspring brain
            MiniNEATBrain offspringBrain = offspring.GetComponent<MiniNEATBrain>();
            if (offspringBrain != null && parentGenome != null)
            {
                offspringBrain.InitializeBrain(parentGenome);
            }
            
            // Track reproduction
            if (parentCell.brain != null)
            {
                parentCell.brain.AddReproduction();
            }
            
            Debug.Log($"Hunter reproduced! Population: {hunterCells.Count}, Offspring generation: {offspringBrain?.genome?.generation ?? 0}");
        }
        else if (parentCell is CellPrey)
        {
            GameObject offspring = Instantiate(cellPreyPrefab.gameObject, offspringPosition, Quaternion.identity);
            preyCells.Add(offspring);
            
            // Pass parent genome to offspring brain
            MiniNEATBrain offspringBrain = offspring.GetComponent<MiniNEATBrain>();
            if (offspringBrain != null && parentGenome != null)
            {
                offspringBrain.InitializeBrain(parentGenome);
            }
            
            // Track reproduction
            if (parentCell.brain != null)
            {
                parentCell.brain.AddReproduction();
            }
            
            Debug.Log($"Prey reproduced! Population: {preyCells.Count}, Offspring generation: {offspringBrain?.genome?.generation ?? 0}");
        }
    }
}
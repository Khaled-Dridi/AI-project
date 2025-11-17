using System.Collections.Generic;
using UnityEngine;
public class CellsManager : MonoBehaviour
{
    public static CellsManager Instance;
    public CellHunter cellHunterPrefab;
    public CellPrey cellPreyPrefab;
    public List<GameObject> hunterCells = new List<GameObject>();
    public List<GameObject> preyCells = new List<GameObject>();

    public int initialHunterCells = 5;
    public int initialPreyCells = 10;
    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        // Always spawn initial population - EvolutionSaver will replace some with saved genomes if available
        SpawnInitialPopulation();
    }
    
    public void SpawnInitialPopulation()
    {
        for (int i = 0; i < initialHunterCells; i++)
        {
            Vector2 spawnPos = new Vector2(Random.Range(-20f, 20f), Random.Range(-20f, 20f));
            GameObject newHunterCell = Instantiate(cellHunterPrefab.gameObject, spawnPos, Quaternion.identity);
            hunterCells.Add(newHunterCell);
        }
        for (int i = 0; i < initialPreyCells; i++)
        {
            Vector2 spawnPos = new Vector2(Random.Range(-20f, 20f), Random.Range(-20f, 20f));
            GameObject newPreyCell = Instantiate(cellPreyPrefab.gameObject, spawnPos, Quaternion.identity);
            preyCells.Add(newPreyCell);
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
    }
}
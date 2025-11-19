using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class CellsManager : MonoBehaviour
{
    public static CellsManager Instance;
    public CellHunter cellHunterPrefab;
    public CellPrey cellPreyPrefab;
    public List<CellHunter> hunterCells = new List<CellHunter>(50);  // Pre-allocate capacity
    public List<CellPrey> preyCells = new List<CellPrey>(100);       // Pre-allocate capacity

    public UnityAction OnAIUpdate;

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

    void FixedUpdate()
    {
        // Invoke AI update event for fitness tracking (50 Hz)
        OnAIUpdate?.Invoke();
    }

    // void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.Space))
    //     {
    //         RunSimulationStep();
    //     }
    // }

    void RunSimulationStep()
    {
        OnAIUpdate?.Invoke();
        foreach(CellHunter hunterCell in hunterCells)
        {
            if (hunterCell != null)
            {
                hunterCell.FixedUpdate();
            }
        }
        foreach(CellPrey preyCell in preyCells)
        {
            if (preyCell != null)
            {
                preyCell.FixedUpdate();
            }
        }
        Physics.Simulate(0.02f);
    }

    public void SpawnInitialPopulation()
    {
        for (int i = 0; i < initialHunterCells; i++)
        {
            Vector2 spawnPos = new Vector2(Random.Range(-20f, 20f), Random.Range(-20f, 20f));
            CellHunter newHunterCell = Instantiate(cellHunterPrefab, spawnPos, Quaternion.identity);
            hunterCells.Add(newHunterCell);
        }
        for (int i = 0; i < initialPreyCells; i++)
        {
            Vector2 spawnPos = new Vector2(Random.Range(-20f, 20f), Random.Range(-20f, 20f));
            CellPrey newPreyCell = Instantiate(cellPreyPrefab, spawnPos, Quaternion.identity);
            preyCells.Add(newPreyCell);
        }
    }
    public void RemoveCell(ICell cell)
    {
        if (cell is CellHunter hunter)
        {
            hunterCells.Remove(hunter);
        }
        else if (cell is CellPrey prey)
        {
            preyCells.Remove(prey);
        }
    }
    public void AddCell(ICell cell)
    {
        if (cell is CellHunter hunter)
        {
            hunterCells.Add(hunter);
        }
        else if (cell is CellPrey prey)
        {
            preyCells.Add(prey);
        }
    }
}
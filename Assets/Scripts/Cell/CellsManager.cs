using System.Collections.Generic;
using UnityEngine;
public class CellsManager : MonoBehaviour
{
    public static CellsManager Instance;
    public CellHunter cellHunterPrefab;
    public CellPrey cellPreyPrefab;
     public GameObject mapBounds;
    public List<GameObject> hunterCells = new List<GameObject>();
    public List<GameObject> preyCells = new List<GameObject>();

    public int initialHunterCells = 5;
    public int initialPreyCells = 10;

    public string PreyTag = "Prey";
    public string HunterTag = "Hunter";

    [Header("Brain Presets")] 
    [Tooltip("If true, newly spawned cells will try to use loaded brains instead of random initialization.")]
    public bool useLoadedBrains = false;

    private List<NeuralNetwork> hunterBrainPresets = new List<NeuralNetwork>();
    private List<NeuralNetwork> preyBrainPresets = new List<NeuralNetwork>();
    private int hunterPresetIndex = 0;
    private int preyPresetIndex = 0;
    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        // Do not spawn cells automatically; simulation starts when UI button is pressed.
    }

    /// <summary>
    /// Spawn the initial population of hunter and prey cells.
    /// Can be called at startup or when restarting the simulation.
    /// </summary>
    public void SpawnInitialCells()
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

    /// <summary>
    /// Configure brain presets used for newly spawned hunter and prey cells.
    /// Pass null or empty lists to disable presets (random brains will be used).
    /// </summary>
    public void SetLoadedBrains(List<NeuralNetwork> hunterBrains, List<NeuralNetwork> preyBrains)
    {
        hunterBrainPresets = hunterBrains ?? new List<NeuralNetwork>();
        preyBrainPresets = preyBrains ?? new List<NeuralNetwork>();
        hunterPresetIndex = 0;
        preyPresetIndex = 0;
        useLoadedBrains = hunterBrainPresets.Count > 0 || preyBrainPresets.Count > 0;
    }

    /// <summary>
    /// Get the next preset brain for a given cell type, cycling through the loaded presets.
    /// Returns null if no presets are configured or presets are disabled.
    /// </summary>
    public NeuralNetwork GetPresetBrainFor(CellBase cell)
    {
        if (!useLoadedBrains || cell == null)
        {
            return null;
        }

        if (cell is CellHunter && hunterBrainPresets.Count > 0)
        {
            var brain = hunterBrainPresets[hunterPresetIndex % hunterBrainPresets.Count];
            hunterPresetIndex++;
            return brain;
        }

        if (cell is CellPrey && preyBrainPresets.Count > 0)
        {
            var brain = preyBrainPresets[preyPresetIndex % preyBrainPresets.Count];
            preyPresetIndex++;
            return brain;
        }

        return null;
    }

    /// <summary>
    /// Destroy all existing hunter and prey cells and clear the tracking lists.
    /// Useful for stopping/resetting the simulation from UI.
    /// </summary>
    public void DestroyAllCells()
    {
        foreach (var hunter in hunterCells)
        {
            if (hunter != null)
            {
                Destroy(hunter);
            }
        }

        foreach (var prey in preyCells)
        {
            if (prey != null)
            {
                Destroy(prey);
            }
        }

        hunterCells.Clear();
        preyCells.Clear();
    }
}
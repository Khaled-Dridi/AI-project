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

    [Header("Population Limits")]
    [Tooltip("Maximum number of prey allowed. Set to 0 for no limit.")]
    public int maxPreyCount = 100;
    [Tooltip("Maximum number of hunters allowed. Set to 0 for no limit.")]
    public int maxHunterCount = 50;

    [Header("Genome Loading")]
    [Tooltip("Settings for loading best performers from previous simulations")]
    public GenomeLoaderSettings genomeLoaderSettings;

    public string PreyTag = "Prey";
    public string HunterTag = "Hunter";
    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        // Priority 1: Check GameSession (set by MainMenu)
        if (GameSession.LoadFromSave && !string.IsNullOrEmpty(GameSession.GenomeFilePath))
        {
            Debug.Log("[CellsManager] Loading from GameSession (menu selection)");
            SpawnFromGameSession();
        }
        // Priority 2: Check GenomeLoaderSettings (Inspector/advanced use)
        else if (genomeLoaderSettings != null &&
                 genomeLoaderSettings.spawnFromGenomes &&
                 !string.IsNullOrEmpty(genomeLoaderSettings.genomesFilePath))
        {
            Debug.Log("[CellsManager] Loading from GenomeLoaderSettings (Inspector)");
            SpawnFromGenomes();
        }
        // Priority 3: Spawn random (new game)
        else
        {
            Debug.Log("[CellsManager] Starting new game with random genomes");
            SpawnRandom();
        }

        // Reset GameSession after use so next scene load starts fresh
        GameSession.ResetToNewGame();
    }

    /// <summary>
    /// Spawn cells from GameSession settings (set by MainMenu).
    /// </summary>
    private void SpawnFromGameSession()
    {
        Debug.Log("═══════════════════════════════════════════════════════════");
        Debug.Log("[CellsManager] LOADING SAVED GAME");
        Debug.Log($"[CellsManager] File: {GameSession.GenomeFilePath}");
        Debug.Log("═══════════════════════════════════════════════════════════");

        var allGenomes = GenomeLoader.LoadGenomes(GameSession.GenomeFilePath);

        if (allGenomes == null || allGenomes.Count == 0)
        {
            Debug.LogWarning("[CellsManager] No genomes loaded from GameSession, falling back to random");
            SpawnRandom();
            return;
        }

        Debug.Log($"[CellsManager] Total genomes in file: {allGenomes.Count}");

        var topHunters = GenomeLoader.GetTopHunters(allGenomes, GameSession.TopHunterCount);
        var topPrey = GenomeLoader.GetTopPrey(allGenomes, GameSession.TopPreyCount);

        // Log hunter selection details
        Debug.Log("───────────────────────────────────────────────────────────");
        Debug.Log($"[CellsManager] HUNTERS: Selecting top {GameSession.TopHunterCount} (found {topHunters.Count})");
        if (topHunters.Count > 0)
        {
            Debug.Log($"[CellsManager]   Best fitness:  {topHunters[0].fitnessScore:F2}");
            Debug.Log($"[CellsManager]   Worst fitness: {topHunters[topHunters.Count - 1].fitnessScore:F2}");
        }

        // Log prey selection details
        Debug.Log("───────────────────────────────────────────────────────────");
        Debug.Log($"[CellsManager] PREY: Selecting top {GameSession.TopPreyCount} (found {topPrey.Count})");
        if (topPrey.Count > 0)
        {
            Debug.Log($"[CellsManager]   Best fitness:  {topPrey[0].fitnessScore:F2}");
            Debug.Log($"[CellsManager]   Worst fitness: {topPrey[topPrey.Count - 1].fitnessScore:F2}");
        }

        Debug.Log("───────────────────────────────────────────────────────────");
        Debug.Log($"[CellsManager] Mutations on load: {(GameSession.MutateLoadedGenomes ? "ENABLED" : "DISABLED")}");
        Debug.Log("───────────────────────────────────────────────────────────");

        // Spawn hunters
        foreach (var genome in topHunters)
        {
            Vector2 spawnPos = GetRandomSpawnPosition();
            GameObject newHunterCell = Instantiate(cellHunterPrefab.gameObject, spawnPos, Quaternion.identity);
            var cell = newHunterCell.GetComponent<CellHunter>();
            cell.InitializeFromGenome(genome, GameSession.MutateLoadedGenomes);
            hunterCells.Add(newHunterCell);
        }

        // Spawn prey
        foreach (var genome in topPrey)
        {
            Vector2 spawnPos = GetRandomSpawnPosition();
            GameObject newPreyCell = Instantiate(cellPreyPrefab.gameObject, spawnPos, Quaternion.identity);
            var cell = newPreyCell.GetComponent<CellPrey>();
            cell.InitializeFromGenome(genome, GameSession.MutateLoadedGenomes);
            preyCells.Add(newPreyCell);
        }

        Debug.Log("═══════════════════════════════════════════════════════════");
        Debug.Log($"[CellsManager] SPAWN COMPLETE: {topHunters.Count} hunters, {topPrey.Count} prey");
        Debug.Log("═══════════════════════════════════════════════════════════");
    }

    /// <summary>
    /// Spawn cells with random neural networks (default behavior).
    /// </summary>
    private void SpawnRandom()
    {
        Debug.Log("═══════════════════════════════════════════════════════════");
        Debug.Log("[CellsManager] NEW GAME - RANDOM GENOMES");
        Debug.Log("═══════════════════════════════════════════════════════════");
        Debug.Log($"[CellsManager] Spawning {initialHunterCells} hunters with random neural networks");
        Debug.Log($"[CellsManager] Spawning {initialPreyCells} prey with random neural networks");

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

        Debug.Log("═══════════════════════════════════════════════════════════");
        Debug.Log($"[CellsManager] SPAWN COMPLETE: {initialHunterCells} hunters, {initialPreyCells} prey");
        Debug.Log("═══════════════════════════════════════════════════════════");
    }

    /// <summary>
    /// Spawn cells from saved genomes (top performers from previous simulations).
    /// </summary>
    private void SpawnFromGenomes()
    {
        // Load genomes from file
        var allGenomes = GenomeLoader.LoadGenomes(genomeLoaderSettings.genomesFilePath);

        if (allGenomes == null || allGenomes.Count == 0)
        {
            Debug.LogWarning("[CellsManager] No genomes loaded, falling back to random spawn");
            SpawnRandom();
            return;
        }

        // Get top performers sorted by fitness
        var topHunters = GenomeLoader.GetTopHunters(allGenomes, genomeLoaderSettings.topHunterCount);
        var topPrey = GenomeLoader.GetTopPrey(allGenomes, genomeLoaderSettings.topPreyCount);

        Debug.Log($"[CellsManager] Spawning {topHunters.Count} hunters and {topPrey.Count} prey from genomes");

        // Spawn hunters from genomes
        foreach (var genome in topHunters)
        {
            Vector2 spawnPos = GetRandomSpawnPosition();
            GameObject newHunterCell = Instantiate(cellHunterPrefab.gameObject, spawnPos, Quaternion.identity);
            var cell = newHunterCell.GetComponent<CellHunter>();
            cell.InitializeFromGenome(genome, genomeLoaderSettings.mutateLoadedGenomes);
            hunterCells.Add(newHunterCell);
        }

        // Spawn prey from genomes
        foreach (var genome in topPrey)
        {
            Vector2 spawnPos = GetRandomSpawnPosition();
            GameObject newPreyCell = Instantiate(cellPreyPrefab.gameObject, spawnPos, Quaternion.identity);
            var cell = newPreyCell.GetComponent<CellPrey>();
            cell.InitializeFromGenome(genome, genomeLoaderSettings.mutateLoadedGenomes);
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
    /// Check if a prey can reproduce (population limit not reached).
    /// </summary>
    public bool CanPreyReproduce()
    {
        if (maxPreyCount <= 0) return true; // No limit
        return preyCells.Count < maxPreyCount;
    }

    /// <summary>
    /// Check if a hunter can reproduce (population limit not reached).
    /// </summary>
    public bool CanHunterReproduce()
    {
        if (maxHunterCount <= 0) return true; // No limit
        return hunterCells.Count < maxHunterCount;
    }

    /// <summary>
    /// Get current prey count.
    /// </summary>
    public int GetPreyCount()
    {
        return preyCells.Count;
    }

    /// <summary>
    /// Get current hunter count.
    /// </summary>
    public int GetHunterCount()
    {
        return hunterCells.Count;
    }
}
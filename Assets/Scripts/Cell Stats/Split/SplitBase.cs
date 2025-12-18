using UnityEngine;

/// <summary>
/// Base class for cell splitting/reproduction.
/// Handles spawning offspring and passing neural network with mutations.
/// </summary>
public abstract class SplitBase : CellStat
{
    [Header("Spawn Settings")]
    [Tooltip("The prefab to spawn when splitting. Should be the same type as this cell.")]
    public GameObject cellPrefab;
    
    [Tooltip("How far from parent the offspring spawns.")]
    public float spawnOffset = 1.5f;

    // Reference to parent cell (for brain access)
    protected CellBase parentCellBase;

    protected virtual void Awake()
    {
        parentCellBase = GetComponent<CellBase>();
    }

    public void InitializeSplit()
    {
        Value = 0;
        
        // Auto-find parent cell if not set
        if (parentCellBase == null)
        {
            parentCellBase = GetComponent<CellBase>();
        }
    }

    public bool CanSplit()
    {
        return Value >= Cap;
    }

    public void ResetSplit()
    {
        Value = 0;
    }

    /// <summary>
    /// Spawns an offspring cell with inherited (and mutated) neural network.
    /// </summary>
    protected GameObject SpawnOffspring()
    {
        Debug.Log($"[SplitBase] {gameObject.name} is reproducing! Split value: {Value}/{Cap}");

        if (cellPrefab == null)
        {
            Debug.LogError($"[SplitBase] No cell prefab assigned on {gameObject.name}! Cannot reproduce.");
            return null;
        }

        // Calculate spawn position (random offset from parent)
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        if (randomDirection == Vector2.zero) randomDirection = Vector2.up;
        Vector3 spawnPosition = transform.position + (Vector3)(randomDirection * spawnOffset);

        // Spawn the offspring
        GameObject offspring = Instantiate(cellPrefab, spawnPosition, Quaternion.identity);

        // Get the offspring's CellBase component
        CellBase offspringCell = offspring.GetComponent<CellBase>();

        if (offspringCell != null && parentCellBase != null)
        {
            // Initialize offspring with parent's brain (clone + mutate)
            offspringCell.InitializeAsOffspring(parentCellBase);
        }
        else
        {
            Debug.LogWarning($"[SplitBase] Could not initialize offspring brain. Parent: {parentCellBase}, Offspring: {offspringCell}");
        }

        // Register with CellsManager
        if (CellsManager.Instance != null)
        {
            CellsManager.Instance.AddCell(offspringCell);
        }

        // Record split event for fitness tracking
        SimulationStatsRecorder.Instance?.RecordSplit(parentCellBase);

        return offspring;
    }

    /// <summary>
    /// Method to perform the split action. Override in subclasses.
    /// </summary>
    public abstract void PerformSplit();

    /// <summary>
    /// Method to increase the split progress. Override in subclasses.
    /// </summary>
    public abstract void IncreaseSplit();
}

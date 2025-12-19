using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class CellBase : MonoBehaviour, IEntity
{
    [Header("Cell Info")]
    // public string name;
    public int cellDamage = 1;

    [Header("Cell Components")]
    public CellMovement cellMovement;
    public CellRotation cellRotation;
    public CellRayCast cellRayCast;
    public StaminaBase stamina;
    public SplitBase split;
    public HealthBase health;

    [Header("AI Components")]
    public CellBrain cellBrain;

    [Header("Visual Components")]
    public CellVisuals cellVisuals;

    [Header("Cell Events")]
    private UnityEvent<GameObject> OnCellAttack = new UnityEvent<GameObject>();
    private UnityEvent OnCellDeath = new UnityEvent();

    // Flag to prevent Start() from re-initializing if InitializeAsOffspring() was called
    private bool initializedAsOffspring = false;

    // Flag to prevent processing after death
    protected bool isDead = false;

    void Awake()
    {
        OnCellAttack.AddListener(OnAttack);
        OnCellDeath.AddListener(OnDeath);

        // Auto-find CellBrain if not assigned in Inspector
        if (cellBrain == null)
        {
            cellBrain = GetComponent<CellBrain>();
        }
    }
    public virtual void Start()
    {
        // Skip if already initialized as offspring (InitializeAsOffspring was called)
        if (initializedAsOffspring)
        {
            Debug.Log($"[CellBase] {gameObject.name}: Skipping Start() - already initialized as offspring");
            // Still need to register with entity system and recorders
            IEntity.InitEntity(this);
            ReplayRecorder.Instance?.RegisterCell(this);
            SimulationStatsRecorder.Instance?.RegisterCell(this);
            return;
        }

        IEntity.InitEntity(this);
        cellMovement.SetRigidbody(GetComponent<Rigidbody2D>());
        health.InitializeHealth(OnCellDeath);
        cellRayCast.InitializeRayCast(OnCellAttack);
        stamina.InitializeStamina();
        split.InitializeSplit();

        // Register this cell with the replay recorder (if present)
        ReplayRecorder.Instance?.RegisterCell(this);

        // Register this cell with the simulation stats recorder (if present)
        SimulationStatsRecorder.Instance?.RegisterCell(this);

        // Initialize AI brain if present (only for first generation)
        // Pass stamina reference for A2 scenario support
        if (cellBrain != null)
        {
            cellBrain.InitializeBrain(cellRayCast, cellMovement, cellRotation, stamina);
        }

        // Apply genome-based color visualization
        ApplyGenomeColor();
    }

    /// <summary>
    /// Apply genome color to visuals based on neural network's blue value.
    /// </summary>
    protected void ApplyGenomeColor()
    {
        string genType = initializedAsOffspring ? "OFFSPRING" : "FIRST-GEN";

        if (cellVisuals == null)
        {
            Debug.LogWarning($"[CellBase] {gameObject.name} ({genType}): cellVisuals is NULL - assign it in the Inspector!");
            return;
        }
        if (cellBrain == null)
        {
            Debug.LogWarning($"[CellBase] {gameObject.name} ({genType}): cellBrain is NULL");
            return;
        }
        if (cellBrain.GetNetwork() == null)
        {
            Debug.LogWarning($"[CellBase] {gameObject.name} ({genType}): neural network is NULL");
            return;
        }

        float blueValue = cellBrain.GetNetwork().blueValue;
        Debug.Log($"[CellBase] {gameObject.name} ({genType}): Applying genome color with blue={blueValue:F3}");
        cellVisuals.SetGenomeColor(blueValue);
    }

    void OnDestroy()
    {
        // Unregister from recorders before cleaning up
        ReplayRecorder.Instance?.UnregisterCell(this);
        SimulationStatsRecorder.Instance?.UnregisterCell(this);
        IEntity.CleanUp(this);
        Debug.Log("CellBase destroyed, unsubscribing from GameManager events.");
    }

    /// <summary>
    /// Initialize this cell as offspring of a parent cell.
    /// Clones the parent's neural network and applies mutations.
    /// </summary>
    /// <param name="parentCell">The parent cell to inherit from</param>
    public virtual void InitializeAsOffspring(CellBase parentCell)
    {
        // Mark as offspring so Start() doesn't re-initialize
        initializedAsOffspring = true;
        Debug.Log($"[CellBase] {gameObject.name}: Initializing as offspring of {parentCell.gameObject.name}");

        // First do normal initialization
        cellMovement.SetRigidbody(GetComponent<Rigidbody2D>());
        health.InitializeHealth(OnCellDeath);
        cellRayCast.InitializeRayCast(OnCellAttack);
        stamina.InitializeStamina();
        split.InitializeSplit();

        // Initialize brain from parent (clone + mutate)
        // Pass stamina reference for A2 scenario support
        if (cellBrain != null && parentCell.cellBrain != null)
        {
            cellBrain.InitializeBrainFromParent(
                parentCell.cellBrain,
                cellRayCast,
                cellMovement,
                cellRotation,
                stamina
            );
        }
        else
        {
            Debug.LogError($"[CellBase] Cannot inherit brain! This cell: {cellBrain}, Parent brain: {parentCell?.cellBrain}");
        }

        // Apply genome-based color visualization
        ApplyGenomeColor();
    }

    /// <summary>
    /// Initialize this cell from a saved genome (previous simulation).
    /// Used to spawn best performers from previous runs.
    /// </summary>
    public virtual void InitializeFromGenome(SimulationStatsRecorder.CellGenome genome, bool applyMutation = false)
    {
        // Mark as initialized (skip normal Start() initialization)
        initializedAsOffspring = true;
        Debug.Log($"[CellBase] {gameObject.name}: Initializing from genome (fitness: {genome.fitnessScore:F2})");

        // Initialize components
        cellMovement.SetRigidbody(GetComponent<Rigidbody2D>());
        health.InitializeHealth(OnCellDeath);
        cellRayCast.InitializeRayCast(OnCellAttack);
        stamina.InitializeStamina();
        split.InitializeSplit();

        // Initialize brain from genome
        // Pass stamina reference for A2 scenario support
        if (cellBrain != null)
        {
            cellBrain.InitializeBrainFromGenome(
                genome,
                cellRayCast,
                cellMovement,
                cellRotation,
                applyMutation,
                stamina
            );
        }
        else
        {
            Debug.LogError($"[CellBase] {gameObject.name}: No cellBrain component found!");
        }

        // Apply genome color visualization
        ApplyGenomeColor();
    }

    public virtual void OnAttack(GameObject attackedCell)
    {

    }
    public virtual void Eat()
    {

    }

    public virtual void OnDeath()
    {
        // Prevent multiple death calls
        if (isDead) return;
        isDead = true;

        Debug.Log($"{name} has died! cell base");
        CellsManager.Instance.RemoveCell(this);
        Destroy(gameObject);
    }

    public void FixedUpdate()
    {
        // Skip all processing if dead
        if (isDead) return;

        // Let the brain think (sense → process → decide)
        if (cellBrain != null && cellBrain.IsInitialized())
        {
            cellBrain.Think();
        }

        if (stamina.IsStaminaDepleted())
        {
            cellMovement.Stop();
            return;
        }

        // Movement is now controlled by the brain through SetAISpeed/SetAIRotation
        // Use MoveForward for AI - it correctly applies the neural network speed output
        cellMovement.MoveForward(transform);
        cellRotation.Rotate(transform);
    }
}
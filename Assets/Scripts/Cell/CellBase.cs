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

    [Header("Cell Events")]
    private UnityEvent<GameObject> OnCellAttack = new UnityEvent<GameObject>();
    private UnityEvent OnCellDeath = new UnityEvent();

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

        // Initialize AI brain if present
        if (cellBrain != null)
        {
            // If CellsManager has loaded brain presets, use them; otherwise create a random brain
            NeuralNetwork presetBrain = CellsManager.Instance != null
                ? CellsManager.Instance.GetPresetBrainFor(this)
                : null;

            if (presetBrain != null)
            {
                cellBrain.InitializeBrainFromExistingNetwork(presetBrain, cellRayCast, cellMovement, cellRotation);
            }
            else
            {
                cellBrain.InitializeBrain(cellRayCast, cellMovement, cellRotation);
            }
        }
    }

    void OnDestroy()
    {
        // Unregister from recorders before cleaning up
        ReplayRecorder.Instance?.UnregisterCell(this);
        SimulationStatsRecorder.Instance?.UnregisterCell(this);
        IEntity.CleanUp(this);
    }

    /// <summary>
    /// Initialize this cell as offspring of a parent cell.
    /// Clones the parent's neural network and applies mutations.
    /// </summary>
    /// <param name="parentCell">The parent cell to inherit from</param>
    public virtual void InitializeAsOffspring(CellBase parentCell)
    {
        // First do normal initialization
        cellMovement.SetRigidbody(GetComponent<Rigidbody2D>());
        health.InitializeHealth(OnCellDeath);
        cellRayCast.InitializeRayCast(OnCellAttack);
        stamina.InitializeStamina();
        split.InitializeSplit();

        // Initialize brain from parent (clone + mutate)
        if (cellBrain != null && parentCell.cellBrain != null)
        {
            cellBrain.InitializeBrainFromParent(
                parentCell.cellBrain,
                cellRayCast,
                cellMovement,
                cellRotation
            );
        }
        else if (cellBrain != null)
        {
            // Fallback: if parent has no brain, create random
            cellBrain.InitializeBrain(cellRayCast, cellMovement, cellRotation);
        }
    }

    public virtual void OnAttack(GameObject attackedCell)
    {

    }
    public virtual void Eat()
    {

    }

    public virtual void OnDeath()
    {
        CellsManager.Instance.RemoveCell(this);
        Destroy(gameObject);
    }

    public void FixedUpdate()
    {
        // Update raycasts so the brain has fresh sensory input
        if (cellRayCast != null)
        {
            cellRayCast.OnUpdate();
        }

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
        // The movement and rotation components read from those values
        cellMovement.Move(cellMovement.GetMovementInput(), transform);
        cellRotation.Rotate(transform);
    }
}
using UnityEngine;
using UnityEngine.Events;
[RequireComponent(typeof(Rigidbody2D))]
public abstract class CellBase : MonoBehaviour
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
    public MiniNEATBrain brain;
    [Header("Cell Events")]
    private UnityEvent<GameObject> OnCellAttack = new UnityEvent<GameObject>();
    private UnityEvent OnCellDeath = new UnityEvent();

    void Awake()
    {
        OnCellAttack.AddListener(OnAttack);
        OnCellDeath.AddListener(OnDeath);
    }
    public virtual void Start()
    {
        cellMovement.SetRigidbody(GetComponent<Rigidbody2D>());
        health.InitializeHealth(OnCellDeath);
        cellRayCast.InitializeRayCast(OnCellAttack);
        stamina.InitializeStamina();
        split.InitializeSplit();
        
        // Initialize neural network brain (only if not already initialized with inherited genome)
        if (brain == null)
            brain = GetComponent<MiniNEATBrain>();
        // Note: InitializeBrain() will check if genome already exists and skip if so
        if (brain != null && brain.genome == null)
            brain.InitializeBrain();
    }

    public virtual void OnAttack(GameObject attackedCell)
    {

    }

    public virtual void OnDeath()
    {
        Debug.Log($"{name} has died! cell base");
        CellsManager.Instance.RemoveCell(this);
        Destroy(gameObject);
    }

    protected virtual void FixedUpdate()
    {
        if (stamina.IsStaminaDepleted())
        {
            cellMovement.Stop();
            return;
        }
        
        // Get AI control outputs (rotation, speed)
        if (brain != null)
        {
            float[] aiOutputs = brain.GetControlOutputs();
            float rotation = aiOutputs[0]; // [-1, +1] rotation
            float speed = aiOutputs[1];    // [0, 1] speed
            
            // Apply AI rotation and movement
            cellRotation.SetAIRotation(rotation);
            cellRotation.RotateAI(transform);
            cellMovement.MoveForward(speed, transform);
            
            brain.UpdateFitness(Time.fixedDeltaTime);
        }
        else
        {
            // Fallback to manual input if no AI brain
            Vector2 manualInput = cellMovement.GetMovementInput();
            cellMovement.Move(manualInput, transform);
            
            if (manualInput.magnitude > 0.1f)
            {
                cellRotation.SetTargetDirection(manualInput);
            }
            cellRotation.Rotate(transform);
        }
    }
}
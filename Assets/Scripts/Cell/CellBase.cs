using UnityEngine;
using UnityEngine.Events;
[RequireComponent(typeof(Rigidbody2D))]
public abstract class CellBase<StaminaT, SplitT> : MonoBehaviour, ICell where StaminaT : StaminaBase where SplitT : SplitBase
{
    [Header("Cell Info")]
    // public string name;
    public int cellDamage = 1;
    public int CellDamage => cellDamage;

    [Header("Cell Components")]
    public CellMovement cellMovement;
    public CellRotation cellRotation;
    public CellRayCast cellRayCast;
    public CellBrain cellBrain; // Add AI brain component
    public StaminaT Stamina;
    public SplitT Split;
    [SerializeField] private HealthBase health;
    public HealthBase Health => health;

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
        Health.InitializeHealth(OnCellDeath);
        cellRayCast.InitializeRayCast(OnCellAttack);
        Stamina.InitializeStamina();
        Split.InitializeSplit();
        
        // Initialize AI brain
        if (cellBrain != null)
        {
            cellBrain.Initialize(cellRayCast, cellMovement, cellRotation);
        }
        
        // Link Split to this cell for AI inheritance
        if (Split != null)
        {
            Split.SetParentCell(this);
        }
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
        if (Stamina.IsStaminaDepleted())
        {
            cellMovement.Stop();
            return;
        }
        
        // AI controls movement now
        if (cellBrain != null)
        {
            cellBrain.ProcessAIDecision();
            cellBrain.AIMove();
            cellBrain.AIRotate();
        }
        else
        {
            // Fallback to manual movement if no AI
            cellMovement.Move(cellMovement.GetMovementInput(1), transform);
            cellRotation.Rotate(transform);
        }
    }
}
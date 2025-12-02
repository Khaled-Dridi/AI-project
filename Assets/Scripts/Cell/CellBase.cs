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
        health.InitializeHealth(OnCellDeath);
        cellRayCast.InitializeRayCast(OnCellAttack);
        Stamina.InitializeStamina();
        Split.InitializeSplit();
    }

    public virtual void OnAttack(GameObject attackedCell)
    {

    }
    public virtual void Eat()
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
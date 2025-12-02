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
        
        // Initialize neural network brain
        if (brain == null)
            brain = GetComponent<MiniNEATBrain>();
        if (brain != null)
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
        
        // Get AI movement decision
        Vector2 aiMovement = Vector2.zero;
        if (brain != null)
        {
            aiMovement = brain.GetMovementDecision();
            brain.UpdateFitness(Time.fixedDeltaTime);
        }
        else
        {
            // Fallback to manual input if no AI brain
            aiMovement = cellMovement.GetMovementInput();
        }
        
        cellMovement.Move(aiMovement, transform);
        
        // Set AI rotation target and apply rotation
        if (aiMovement.magnitude > 0.1f)
        {
            cellRotation.SetTargetDirection(aiMovement);
        }
        cellRotation.Rotate(transform);
    }
}
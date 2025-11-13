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
        cellMovement.Move(cellMovement.GetMovementInput(), transform);
        cellRotation.Rotate(transform);
    }
}
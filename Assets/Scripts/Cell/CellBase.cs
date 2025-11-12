using UnityEngine;
using UnityEngine.Events;
[RequireComponent(typeof(Rigidbody2D))]
public abstract class CellBase<StaminaT, SplitT> : MonoBehaviour where StaminaT : StaminaBase where SplitT : SplitBase
{
    [Header("Cell Info")]
    // public string name;

    [Header("Cell Components")]
    public CellMovement cellMovement;
    public CellRotation cellRotation;
    public StaminaT Stamina;
    public SplitT Split;
    public HealthBase Health;

    [Header("Cell Events")]
    [SerializeField] private UnityEvent OnCellAttack = new UnityEvent();
    [SerializeField] private UnityEvent OnCellDeath = new UnityEvent();

    void Awake()
    {
        OnCellAttack.AddListener(OnAttack);
        OnCellDeath.AddListener(OnDeath);
    }
    public virtual void Start()
    {
        cellMovement.SetRigidbody(GetComponent<Rigidbody2D>());
        Health.InitializeHealth(OnCellDeath);
        Stamina.InitializeStamina();
        Split.InitializeSplit();
    }

    public virtual void OnAttack()
    {

    }

    public virtual void OnDeath()
    {
        Debug.Log($"{name} has died! cell base");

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
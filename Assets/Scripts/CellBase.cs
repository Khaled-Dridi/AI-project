using UnityEngine;
using UnityEngine.Events;
[RequireComponent(typeof(Rigidbody2D))]
public abstract class CellBase<StaminaT, SplitT, HealthT> : MonoBehaviour where StaminaT : StaminaBase where SplitT : SplitBase where HealthT : HealthBase
{
    [Header("Cell Info")]
    public string name;
    
    [Header("Cell Components")]
    public CellMovement cellMovement;
    public StaminaT Stamina;
    public SplitT Split;
    public HealthT Health;

    [Header("Cell Events")]
    public UnityEvent OnCellAttack;
    public UnityEvent OnCellDeath;
    void Start()
    {
        cellMovement.SetRigidbody(GetComponent<Rigidbody2D>());
        OnCellAttack.AddListener(OnAttack);
        OnCellDeath.AddListener(OnDeath);
    }

    protected virtual void Update()
    {

    }
    public void OnAttack()
    {
        Debug.Log($"{name} has attacked!");
    }
    public void OnDeath()
    {
        Debug.Log($"{name} has died!");
    }
    protected virtual void FixedUpdate()
    {
        cellMovement.Move(cellMovement.GetMovementInput());
    }
}
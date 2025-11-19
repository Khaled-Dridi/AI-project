using UnityEngine;

public class CellHunter : CellBase<StaminaHunter, SplitHunter>
{
    public Digest digestion;
    public override void Start()
    {
        base.Start();
        digestion.InitializeDigestion();
    }
    public void Eat()
    {
        /// <summary>
        /// Regenerate stamina and increase split if not digesting else just increase digestion
        /// </summary>
        if (!digestion.IsDigesting())
        {
            digestion.StartDigestion();
            Stamina.RegenerateStamina();
            Split.IncreaseSplit(); // This was commented out - now hunters can split!
        }
       
    }
    public override void OnAttack(GameObject attackedCell)
    {
        base.OnAttack(attackedCell);
        
        // Cache GetComponent result (avoid 3 calls)
        ICell targetCell = attackedCell.GetComponent<ICell>();
        if (targetCell == null) return;
        
        targetCell.Health.TakeDamage(targetCell.CellDamage);
        
        // If the cell that i attacked died, eat it
        if (targetCell.Health.currentHealth <= 0)
        {
            Eat();
        }
    }
    void Update()
    {
        if(Stamina.IsStaminaDepleted())
        {
           Health.Die();
        }
        if (digestion.IsDigesting())
        {
            digestion.DepleteDigestion();
        }
        Stamina.DepleteStamina();
    }
}
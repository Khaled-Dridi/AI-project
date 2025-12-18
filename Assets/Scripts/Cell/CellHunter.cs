using UnityEngine;

public class CellHunter : CellBase, IEntity
{
    public Digest digestion;
    public override void Start()
    {
        base.Start();
        digestion.InitializeDigestion();
    }
    public override void Eat()
    {
        /// <summary>
        /// Regenerate stamina and increase split if not digesting
        /// </summary>
        if (!digestion.IsDigesting())
        {
            digestion.StartDigestion();
            stamina.RegenerateStamina();
            split.IncreaseSplit(); // This triggers reproduction when full!
        }
    }
    public override void OnAttack(GameObject attackedCell)
    {
        base.OnAttack(attackedCell);
        attackedCell.GetComponent<CellBase>().health.TakeDamage(cellDamage);
        //if the cell that i attacked died eat it
        if (attackedCell.GetComponent<CellBase>().health.Value <= 0)
        {
            // Record kill for fitness tracking
            SimulationStatsRecorder.Instance?.RecordKill(this);

            Eat();
        }
    }
    public void OnUpdate()
    {
        // Skip all processing if dead
        if (isDead) return;

        if (stamina.IsStaminaDepleted())
        {
            health.Die();
            return; // Stop processing after death call
        }
        if (digestion.IsDigesting())
        {
            digestion.DepleteDigestion();
        }
        stamina.DepleteStamina();

        // Check if the cell can split (reproduce)
        if (split.CanSplit())
        {
            split.PerformSplit();
        }
    }
}
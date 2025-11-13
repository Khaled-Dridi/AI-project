using UnityEngine;

public class CellPrey : CellBase<StaminaPrey, SplitPrey>
{
    public override void OnAttack(GameObject attackedCell)
    {
        base.OnAttack(attackedCell);
        // Implement prey-specific attack behavior
        Debug.Log("cant attack because prey");
    }

    public override void OnDeath()
    {
        base.OnDeath();
        // Implement prey-specific death behavior
    }
    void Update()
    {
        /// <summary>
        /// Regenerate stamina when not moving
        /// </summary>
        if (!cellMovement.IsMoving())
        {
            Stamina.RegenerateStamina();
        }else
        {
            Stamina.DepleteStamina();
        }
        /// <summary>
        /// Check if the cell can split
        /// </summary>
        if (Split.CanSplit())
        {
            Split.PerformSplit();
        }
        else
        {
            Split.IncreaseSplit();
        }
    }
}
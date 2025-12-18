using UnityEngine;

public class CellPrey : CellBase, IEntity
{
    public override void OnAttack(GameObject attackedCell)
    {
        base.OnAttack(attackedCell);
        // Implement prey-specific attack behavior (currently does nothing).
    }

    public override void OnDeath()
    {
        base.OnDeath();
        // Implement prey-specific death behavior
    }
    public void OnUpdate()
    {
        /// <summary>
        /// Regenerate stamina when not moving
        /// </summary>
        if (!cellMovement.IsMoving())
        {
            stamina.RegenerateStamina();
        }
        else
        {
            stamina.DepleteStamina();
        }
        /// <summary>
        /// Check if the cell can split
        /// </summary>
        if (split.CanSplit())
        {
            split.PerformSplit();
        }
        else
        {
            split.IncreaseSplit();
        }
    }
}
using UnityEngine;

public class CellPrey : CellBase, IEntity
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
    public void OnUpdate()
    {
        // Skip all processing if dead
        if (isDead) return;

        // Regenerate stamina when not moving, deplete when moving
        if (!cellMovement.IsMoving())
        {
            stamina.RegenerateStamina();
        }
        else
        {
            stamina.DepleteStamina();

            // IMPORTANT: Only increase split when MOVING
            // This creates selection pressure for active evasion behavior
            // Prey that sit still won't reproduce - they must move to survive AND reproduce
            split.IncreaseSplit();
        }

        // Check if the cell can split (reproduce)
        if (split.CanSplit())
        {
            split.PerformSplit();
        }
    }
}
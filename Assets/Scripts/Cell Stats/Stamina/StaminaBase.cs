using UnityEngine;

public abstract class StaminaBase : CellStat
{
    public float staminaDepletionRate = 10f;

    [Header("Cooldown Settings")]
    [Tooltip("Percentage of stamina cap required to exit cooldown (0-1)")]
    [Range(0.1f, 1f)]
    public float cooldownExitThreshold = 0.3f;

    // Cooldown state - when true, entity cannot move until stamina recovers
    protected bool isInCooldown = false;

    public void InitializeStamina()
    {
        Value = Cap;
        isInCooldown = false;
    }

    public virtual void DepleteStamina()
    {
        Value -= staminaDepletionRate * GameManager.DeltaTime;
        Value = Mathf.Clamp(Value, 0, Cap);

        // Enter cooldown when stamina hits 0
        if (Value <= 0 && !isInCooldown)
        {
            isInCooldown = true;
        }
    }

    public abstract void RegenerateStamina();

    /// <summary>
    /// Check if entity should be prevented from moving.
    /// Returns true if stamina is depleted OR in cooldown recovery.
    /// </summary>
    public bool IsStaminaDepleted()
    {
        // Exit cooldown when stamina reaches threshold
        if (isInCooldown && Value >= Cap * cooldownExitThreshold)
        {
            isInCooldown = false;
        }

        return Value <= 0 || isInCooldown;
    }

    /// <summary>
    /// Check if currently in cooldown recovery state.
    /// </summary>
    public bool IsInCooldown()
    {
        return isInCooldown;
    }
}

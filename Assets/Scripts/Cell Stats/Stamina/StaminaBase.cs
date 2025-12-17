using UnityEngine;

public abstract class StaminaBase : CellStat
{
    public float staminaDepletionRate = 10f;
    public void InitializeStamina()
    {
        Value = Cap;
    }
    public virtual void DepleteStamina()
    {
        Value -= staminaDepletionRate * GameManager.DeltaTime;
        Value = Mathf.Clamp(Value, 0, Cap);
    }
    public abstract void RegenerateStamina();
    public bool IsStaminaDepleted()
    {
        return Value <= 0;
    }

}

using UnityEngine;

public abstract class StaminaBase : CellStat
{
    public int maxStamina = 100;
    public float currentStamina = 100f;
    public float staminaDepletionRate = 10f;
    public void InitializeStamina()
    {
        currentStamina = maxStamina;
        Cap = maxStamina;
        Value = currentStamina;
    }
    public virtual void DepleteStamina()
    {
        currentStamina -= staminaDepletionRate * Time.deltaTime;
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
    }
    public abstract void RegenerateStamina();
    public bool IsStaminaDepleted()
    {
        return currentStamina <= 0;
    }

}

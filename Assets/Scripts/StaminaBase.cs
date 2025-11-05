using UnityEngine;

public abstract class StaminaBase : MonoBehaviour
{
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaRegenRate = 5f;
    public float staminaDepletionRate = 10f;

    public void Start()
    {
        currentStamina = maxStamina;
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

using UnityEngine;
[System.Serializable]
public class StaminaPrey : StaminaBase
{
    public float staminaRegenRate = 5f;
    public override void RegenerateStamina()
    {
        if (currentStamina < maxStamina)
        {
            currentStamina += staminaRegenRate * Time.fixedDeltaTime;
            currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        }
    }
}
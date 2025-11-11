using UnityEngine;

[System.Serializable]
public class StaminaHunter : StaminaBase
{
    [Range(0f, 1f)]
    public float regenPercentage = 0.3f;
    public override void RegenerateStamina()
    {
        if (currentStamina < maxStamina)
        {
            currentStamina += regenPercentage * maxStamina;
            currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        }
    }
    void Update()
    {
        DepleteStamina();
    }
}
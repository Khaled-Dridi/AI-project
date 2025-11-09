using UnityEngine;
public class StaminaPrey : StaminaBase
{
    public override void RegenerateStamina()
    {
        if (currentStamina < maxStamina)
        {
            currentStamina += staminaRegenRate * Time.deltaTime;
            currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        }
    }
    void Update()
    {
        //      //if its moving
        //     DepleteStamina();
        //    else
        //     {
        //         RegenerateStamina();
        //     }
    }
}
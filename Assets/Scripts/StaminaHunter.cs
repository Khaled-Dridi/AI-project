using UnityEngine;
public class StaminaHunter : StaminaBase
{
    public float regenDelay = 2f;

    public override void RegenerateStamina()
    {
        if (currentStamina < maxStamina)
        {

        }
        else
        {

        }
    }
    void Update()
    {
        DepleteStamina();
    }
}
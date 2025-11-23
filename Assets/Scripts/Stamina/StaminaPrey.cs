using UnityEngine;
[System.Serializable]
public class StaminaPrey : StaminaBase
{
    public float staminaRegenRate = 5f;
    public override void RegenerateStamina()
    {
        if (Value < Cap)
        {
            Value += staminaRegenRate * Time.deltaTime;
            Value = Mathf.Clamp(Value, 0, Cap);
        }
    }
}
using UnityEngine;
[System.Serializable]
public class StaminaPrey : StaminaBase
{
    public float staminaRegenRate = 5f;
    public override void RegenerateStamina()
    {
        if (Value < Cap)
        {
            Value += staminaRegenRate * GameManager.DeltaTime;
            Value = Mathf.Clamp(Value, 0, Cap);
        }
    }
}
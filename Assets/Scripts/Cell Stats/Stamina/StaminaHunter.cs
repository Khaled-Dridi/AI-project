using UnityEngine;

[System.Serializable]
public class StaminaHunter : StaminaBase
{
    [Range(0f, 1f)]
    public float regenPercentage = 0.3f;
    public override void RegenerateStamina()
    {
        if (Value < Cap)
        {
            Value += regenPercentage * Cap;
            Value = Mathf.Clamp(Value, 0, Cap);
        }
    }
}
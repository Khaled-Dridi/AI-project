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

    // TODO: Implement speed-based stamina depletion after recording
    // See SimulationTweaks.md for details on the planned enhancement:
    // - Stationary = 30% depletion rate
    // - Full speed = 100% depletion rate
    // - Gradual scaling in between
}
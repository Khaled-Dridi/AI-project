using UnityEngine;

/// <summary>
/// Configures which scenario variant to use for experiments.
/// Different scenarios add different inputs to the neural network.
/// </summary>
[CreateAssetMenu(fileName = "ScenarioSettings", menuName = "AI/Scenario Settings")]
public class ScenarioSettings : ScriptableObject
{
    [Header("Scenario A: Input Configuration")]
    [Tooltip("A1 = Raycasts only (baseline)\nA2 = Raycasts + own stamina")]
    public bool includeStaminaInput = false;
    
    /// <summary>
    /// Number of extra inputs beyond raycasts.
    /// Used to calculate total neural network input size.
    /// </summary>
    public int ExtraInputCount
    {
        get
        {
            int count = 0;
            if (includeStaminaInput) count++;
            // Add more here for future scenarios (A3: digestion, etc.)
            return count;
        }
    }
    
    /// <summary>
    /// Returns a string describing the current scenario for logging.
    /// </summary>
    public string GetScenarioName()
    {
        if (includeStaminaInput)
            return "A2-StaminaInput";
        return "A1-Baseline";
    }
}

using UnityEngine;

/// <summary>
/// ScriptableObject that defines experimental scenarios for the simulation.
/// Controls what additional inputs are provided to the neural network beyond raycasts.
/// 
/// Scenarios:
/// - A1 (Baseline): Raycast inputs only - standard predator-prey detection
/// - A2 (Stamina): Raycast inputs + stamina level - cells can "feel" their energy
/// 
/// Create via: Right-click in Project → Create → AI → Scenario Settings
/// </summary>
[CreateAssetMenu(fileName = "ScenarioSettings", menuName = "AI/Scenario Settings")]
public class ScenarioSettings : ScriptableObject
{
    /// <summary>
    /// Available experimental scenarios.
    /// </summary>
    public enum Scenario
    {
        /// <summary>
        /// A1 - Baseline: Only raycast inputs (enemy detection)
        /// Neural network receives: [ray0, ray1, ..., rayN, bias]
        /// Ray encoding: 0 = nothing, 1 = enemy
        /// </summary>
        A1_Baseline,

        /// <summary>
        /// A2 - Stamina Input: Raycast inputs plus normalized stamina level
        /// Neural network receives: [ray0, ray1, ..., rayN, stamina, bias]
        /// Ray encoding: 0 = nothing, 1 = enemy
        /// This allows cells to adapt behavior based on their energy reserves.
        /// </summary>
        A2_Stamina,

        /// <summary>
        /// A3 - Social Awareness: Raycast inputs distinguish allies from enemies
        /// Neural network receives: [ray0, ray1, ..., rayN, bias]
        /// Ray encoding: -1 = ally, 0 = nothing, 1 = enemy
        /// This allows cells to learn flocking/pack behavior.
        /// </summary>
        A3_SocialAwareness
    }

    [Header("Scenario Selection")]
    [Tooltip("Select the experimental scenario to run.")]
    public Scenario currentScenario = Scenario.A1_Baseline;

    [Header("Scenario Descriptions (Read Only)")]
    [TextArea(2, 4)]
    [Tooltip("Description of the currently selected scenario.")]
    public string scenarioDescription = "A1 - Baseline: Standard raycast-only inputs for neural network.";

    /// <summary>
    /// Returns the number of extra inputs for the current scenario.
    /// Extra inputs are added between raycast inputs and the bias neuron.
    /// </summary>
    public int ExtraInputCount
    {
        get
        {
            switch (currentScenario)
            {
                case Scenario.A1_Baseline:
                    return 0;  // No extra inputs
                case Scenario.A2_Stamina:
                    return 1;  // Stamina input
                case Scenario.A3_SocialAwareness:
                    return 0;  // No extra inputs (info encoded in rays)
                default:
                    return 0;
            }
        }
    }

    /// <summary>
    /// Returns whether stamina should be included as a neural input.
    /// </summary>
    public bool IncludeStaminaInput => currentScenario == Scenario.A2_Stamina;

    /// <summary>
    /// Returns whether rays should use social encoding (-1 ally, 0 nothing, 1 enemy).
    /// </summary>
    public bool UseSocialRayEncoding => currentScenario == Scenario.A3_SocialAwareness;

    /// <summary>
    /// Update the description text when scenario changes (for Inspector display).
    /// </summary>
    private void OnValidate()
    {
        switch (currentScenario)
        {
            case Scenario.A1_Baseline:
                scenarioDescription = "A1 - Baseline: Standard raycast-only inputs for neural network. " +
                                      "Cells detect enemies but have no awareness of their energy state.";
                break;
            case Scenario.A2_Stamina:
                scenarioDescription = "A2 - Stamina Input: Raycast inputs plus normalized stamina level. " +
                                      "Cells can learn to manage energy - rest when low, hunt when high.";
                break;
            case Scenario.A3_SocialAwareness:
                scenarioDescription = "A3 - Social Awareness: Rays distinguish allies from enemies. " +
                                      "Encoding: -1=ally, 0=nothing, 1=enemy. Enables flocking/pack behavior.";
                break;
        }
    }
}

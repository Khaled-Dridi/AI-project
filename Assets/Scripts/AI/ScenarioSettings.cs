using UnityEngine;

/// <summary>
/// ScriptableObject that configures which inputs are available to the neural network.
/// Create different instances for different experimental scenarios.
/// </summary>
[CreateAssetMenu(fileName = "ScenarioSettings", menuName = "Darwin's Lab/Scenario Settings")]
public class ScenarioSettings : ScriptableObject
{
    [Header("Scenario Identification")]
    [Tooltip("Unique identifier for this scenario (e.g., A1, A2, B2)")]
    public string scenarioId = "A1";
    
    [Tooltip("Human-readable name for this scenario")]
    public string scenarioName = "Baseline";
    
    [TextArea(2, 4)]
    [Tooltip("Description of what this scenario tests")]
    public string description = "Raycast binary detections only";

    [Header("Raycast Configuration")]
    [Tooltip("If true, overwrites the CellRayCast component settings with values below. If false, uses the Prefab's settings.")]
    public bool overridePrefabRaySettings = false;

    [Tooltip("Include raycast detection inputs")]
    public bool includeRaycastInput = true;
    
    [Tooltip("Use binary (0/1) detection instead of normalized distance")]
    public bool useBinaryDetection = true;

    [Header("Internal State Inputs")]
    [Tooltip("Include normalized stamina level (0-1) as input")]
    public bool includeStaminaInput = false;
    
    [Tooltip("Include normalized health level (0-1) as input")]
    public bool includeHealthInput = false;
    
    [Tooltip("Include normalized digestion progress (0-1) as input (future feature)")]
    public bool includeDigestionInput = false;

    [Tooltip("Include a sine wave oscillator input (-1 to 1) to provide temporal context")]
    public bool includeOscillatorInput = true;

    [Tooltip("Include a random noise input (-1 to 1) to encourage exploration")]
    public bool includeRandomInput = true;

    [Header("Hunter-Specific Settings")]
    [Tooltip("Number of rays for hunters")]
    public int hunterRayCount = 7;
    
    [Tooltip("Field of view angle for hunters (degrees)")]
    public float hunterFovAngle = 52f;

    [Header("Prey-Specific Settings")]
    [Tooltip("Number of rays for prey")]
    public int preyRayCount = 16;
    
    [Tooltip("Field of view angle for prey (degrees)")]
    public float preyFovAngle = 275f;

    [Header("Common Settings")]
    [Tooltip("Ray detection length")]
    public float rayLength = 5f;

    /// <summary>
    /// Calculate the total input count for hunters based on enabled inputs.
    /// Does NOT include bias - that's added by the neural network internally.
    /// </summary>
    public int GetHunterInputCount()
    {
        int count = 0;
        
        if (includeRaycastInput)
            count += hunterRayCount;
        
        if (includeStaminaInput)
            count += 1;
        
        if (includeHealthInput)
            count += 1;
        
        if (includeDigestionInput)
            count += 1;

        if (includeOscillatorInput)
            count += 1;

        if (includeRandomInput)
            count += 1;
        
        return count;
    }

    /// <summary>
    /// Calculate the total input count for prey based on enabled inputs.
    /// Does NOT include bias - that's added by the neural network internally.
    /// </summary>
    public int GetPreyInputCount()
    {
        int count = 0;
        
        if (includeRaycastInput)
            count += preyRayCount;
        
        if (includeStaminaInput)
            count += 1;
        
        if (includeHealthInput)
            count += 1;
        
        if (includeDigestionInput)
            count += 1;

        if (includeOscillatorInput)
            count += 1;

        if (includeRandomInput)
            count += 1;
        
        return count;
    }

    /// <summary>
    /// Get a summary of this scenario's configuration.
    /// </summary>
    public string GetSummary()
    {
        string inputs = "";
        if (includeRaycastInput)
            inputs += useBinaryDetection ? "Binary Rays, " : "Distance Rays, ";
        if (includeStaminaInput)
            inputs += "Stamina, ";
        if (includeHealthInput)
            inputs += "Health, ";
        if (includeDigestionInput)
            inputs += "Digestion, ";
        if (includeOscillatorInput)
            inputs += "Oscillator, ";
        if (includeRandomInput)
            inputs += "Random, ";
        
        if (inputs.EndsWith(", "))
            inputs = inputs.Substring(0, inputs.Length - 2);
        
        return $"[{scenarioId}] {scenarioName}: {inputs}";
    }
}

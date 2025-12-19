using UnityEngine;

/// <summary>
/// Manages scenario configuration at runtime.
/// Applies scenario settings from GameSession to all cell brains.
/// Attach this to a GameObject in the simulation scene (e.g., alongside GameManager).
/// 
/// This component:
/// 1. Creates/updates a runtime ScenarioSettings asset based on GameSession
/// 2. Assigns it to all CellBrain components via a shared reference
/// 
/// Alternative: Assign ScenarioSettings directly via prefabs for simpler setup.
/// </summary>
public class ScenarioManager : MonoBehaviour
{
    [Header("Scenario Configuration")]
    [Tooltip("Reference to the ScenarioSettings asset. Will be created at runtime if null.")]
    public ScenarioSettings scenarioSettings;

    [Tooltip("If true, override scenario from GameSession at Start()")]
    public bool useGameSessionScenario = true;

    /// <summary>
    /// Singleton instance for easy access.
    /// </summary>
    public static ScenarioManager Instance { get; private set; }

    /// <summary>
    /// Get the current scenario settings.
    /// </summary>
    public ScenarioSettings Settings => scenarioSettings;

    void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Create runtime settings if not assigned
        if (scenarioSettings == null)
        {
            scenarioSettings = ScriptableObject.CreateInstance<ScenarioSettings>();
            Debug.Log("[ScenarioManager] Created runtime ScenarioSettings instance");
        }
    }

    void Start()
    {
        // Apply scenario from GameSession (set by main menu)
        if (useGameSessionScenario)
        {
            ApplyGameSessionScenario();
        }

        LogCurrentScenario();
    }

    /// <summary>
    /// Apply the scenario selection from GameSession.
    /// </summary>
    public void ApplyGameSessionScenario()
    {
        if (scenarioSettings != null)
        {
            scenarioSettings.currentScenario = GameSession.CurrentScenario;
            Debug.Log($"[ScenarioManager] Applied scenario from GameSession: {scenarioSettings.currentScenario}");
        }
    }

    /// <summary>
    /// Change scenario at runtime.
    /// Note: This affects new cells but existing cells keep their network architecture.
    /// </summary>
    public void SetScenario(ScenarioSettings.Scenario scenario)
    {
        if (scenarioSettings != null)
        {
            scenarioSettings.currentScenario = scenario;
            Debug.Log($"[ScenarioManager] Scenario changed to: {scenario}");
        }
    }

    /// <summary>
    /// Get the current scenario.
    /// </summary>
    public ScenarioSettings.Scenario GetCurrentScenario()
    {
        return scenarioSettings != null 
            ? scenarioSettings.currentScenario 
            : ScenarioSettings.Scenario.A1_Baseline;
    }

    /// <summary>
    /// Log current scenario configuration.
    /// </summary>
    private void LogCurrentScenario()
    {
        if (scenarioSettings == null) return;

        Debug.Log("═══════════════════════════════════════════════════════════");
        Debug.Log("[ScenarioManager] CURRENT SCENARIO CONFIGURATION");
        Debug.Log("═══════════════════════════════════════════════════════════");
        Debug.Log($"  Scenario: {scenarioSettings.currentScenario}");
        Debug.Log($"  Extra Inputs: {scenarioSettings.ExtraInputCount}");
        Debug.Log($"  Include Stamina: {scenarioSettings.IncludeStaminaInput}");
        Debug.Log("═══════════════════════════════════════════════════════════");
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}

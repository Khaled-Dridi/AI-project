using UnityEngine;

/// <summary>
/// Manages the active scenario settings for the simulation.
/// Attach to a GameManager or persistent object.
/// </summary>
public class ScenarioManager : MonoBehaviour
{
    public static ScenarioManager Instance { get; private set; }
    
    [Header("Scenario Configuration")]
    [Tooltip("The currently active scenario settings")]
    public ScenarioSettings activeScenario;
    
    [Header("Available Scenarios")]
    [Tooltip("List of all available scenarios for quick switching")]
    public ScenarioSettings[] availableScenarios;
    
    [Header("Debug")]
    public bool logScenarioChanges = true;

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        if (activeScenario == null && availableScenarios != null && availableScenarios.Length > 0)
        {
            activeScenario = availableScenarios[0];
        }
        
        if (activeScenario != null && logScenarioChanges)
        {
            Debug.Log($"[ScenarioManager] Active scenario: {activeScenario.GetSummary()}");
        }
    }
    
    /// <summary>
    /// Get the current active scenario settings.
    /// </summary>
    public ScenarioSettings GetActiveScenario()
    {
        return activeScenario;
    }
    
    /// <summary>
    /// Switch to a different scenario by ID.
    /// </summary>
    public bool SwitchScenario(string scenarioId)
    {
        if (availableScenarios == null) return false;
        
        foreach (var scenario in availableScenarios)
        {
            if (scenario != null && scenario.scenarioId == scenarioId)
            {
                activeScenario = scenario;
                
                if (logScenarioChanges)
                    Debug.Log($"[ScenarioManager] Switched to scenario: {scenario.GetSummary()}");
                
                return true;
            }
        }
        
        Debug.LogWarning($"[ScenarioManager] Scenario '{scenarioId}' not found!");
        return false;
    }
    
    /// <summary>
    /// Switch to a scenario by index.
    /// </summary>
    public bool SwitchScenario(int index)
    {
        if (availableScenarios == null || index < 0 || index >= availableScenarios.Length)
            return false;
        
        activeScenario = availableScenarios[index];
        
        if (logScenarioChanges)
            Debug.Log($"[ScenarioManager] Switched to scenario: {activeScenario.GetSummary()}");
        
        return true;
    }
    
    /// <summary>
    /// Log information about all available scenarios.
    /// </summary>
    public void LogAvailableScenarios()
    {
        if (availableScenarios == null || availableScenarios.Length == 0)
        {
            Debug.Log("[ScenarioManager] No scenarios available.");
            return;
        }
        
        Debug.Log($"[ScenarioManager] Available Scenarios ({availableScenarios.Length}):");
        for (int i = 0; i < availableScenarios.Length; i++)
        {
            var s = availableScenarios[i];
            if (s != null)
            {
                string active = s == activeScenario ? " [ACTIVE]" : "";
                Debug.Log($"  [{i}] {s.GetSummary()}{active}");
                Debug.Log($"      Hunter inputs: {s.GetHunterInputCount()}, Prey inputs: {s.GetPreyInputCount()}");
            }
        }
    }
}

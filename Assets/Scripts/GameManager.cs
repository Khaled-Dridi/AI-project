using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public UnityAction OnUpdate;
    public UnityAction OnFixedUpdate;
    [SerializeField, Min(1)] private int fixedUpdateRate = 1;
    [SerializeField] private float deltaTime = 1f / 60f;
    public static float DeltaTime => Instance.deltaTime;
    private int _fixedUpdateCounter = 0;

    [Header("Speed Control")]
    [Tooltip("Number of simulation steps per frame. Higher = faster but heavier CPU load.")]
    [SerializeField, Min(1)] private int stepsPerFrame = 1;

    [Header("Scene Navigation")]
    [Tooltip("Name of the main menu scene")]
    public string mainMenuSceneName = "MainMenu";

    private bool _isRunning = true;

    void Awake()
    {
        Instance = this;
        Physics2D.simulationMode = SimulationMode2D.Script;
        Time.timeScale = 0;
        Physics2D.Simulate(Time.fixedDeltaTime);
        StartCoroutine(LifecycleAsync());
    }

    /// <summary>
    /// Stop the simulation and return to main menu.
    /// Call this from a UI button.
    /// </summary>
    public void StopAndReturnToMenu()
    {
        Debug.Log("[GameManager] Stopping simulation and returning to menu...");
        _isRunning = false;
        StopAllCoroutines();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    /// <summary>
    /// Stop simulation, save genomes with a name, then return to menu.
    /// </summary>
    public void SaveAndReturnToMenu(string saveName, string folderPath)
    {
        Debug.Log($"[GameManager] Saving as '{saveName}' and returning to menu...");
        _isRunning = false;
        StopAllCoroutines();

        // Save genomes
        if (SimulationStatsRecorder.Instance != null)
        {
            string savedPath = SimulationStatsRecorder.Instance.ExportGenomesWithName(folderPath, saveName);
            if (!string.IsNullOrEmpty(savedPath))
            {
                Debug.Log($"[GameManager] Save complete: {savedPath}");
            }
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private IEnumerator LifecycleAsync()
    {
        while (_isRunning)
        {
            // Run multiple simulation steps per frame for speed control
            for (int step = 0; step < stepsPerFrame; step++)
            {
                OnUpdate?.Invoke();
                
                _fixedUpdateCounter = (_fixedUpdateCounter + 1) % fixedUpdateRate;
                if (_fixedUpdateCounter == 0)
                {
                    OnFixedUpdate?.Invoke();
                    Physics2D.Simulate(Time.fixedDeltaTime);
                }
            }
            
            // Record once per frame (after all steps), not per step
            ReplayRecorder.Instance?.RecordFrame();
            SimulationStatsRecorder.Instance?.RecordFrame();
            
            yield return null;
        }
    }

    /// <summary>
    /// Set the number of simulation steps per frame.
    /// Called by TrainingMode for speed control.
    /// </summary>
    public void SetStepsPerFrame(int steps)
    {
        stepsPerFrame = Mathf.Max(1, steps);
        Debug.Log($"[GameManager] Steps per frame set to: {stepsPerFrame}");
    }

    /// <summary>
    /// Get the current steps per frame setting.
    /// </summary>
    public int GetStepsPerFrame()
    {
        return stepsPerFrame;
    }
}
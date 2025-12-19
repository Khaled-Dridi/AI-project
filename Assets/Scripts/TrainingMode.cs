using UnityEngine;

/// <summary>
/// Manages training mode features: speed control and headless (visual-off) mode.
/// Attach this to a persistent GameObject in the simulation scene (e.g., same as GameManager).
/// 
/// Controls:
/// - Keys 1-6: Set simulation speed (1=normal, 6=fastest)
/// - H key: Toggle headless mode (disables rendering for faster training)
/// 
/// Integration:
/// - Updates GameManager.stepsPerFrame for speed control
/// - Disables cameras and renderers for headless mode
/// </summary>
public class TrainingMode : MonoBehaviour
{
    [Header("Speed Settings")]
    [Tooltip("Current speed level (1-6). 1 = normal, 6 = fastest")]
    [Range(1, 6)]
    [SerializeField] private int speedLevel = 1;

    [Tooltip("Steps per frame for each speed level. Index 0 = level 1, etc.")]
    [SerializeField] private int[] stepsPerLevel = { 1, 2, 4, 8, 16, 32 };

    [Header("Headless Mode")]
    [Tooltip("If true, rendering is disabled for faster computation")]
    [SerializeField] private bool isHeadless = false;

    [Tooltip("Main camera to disable in headless mode")]
    [SerializeField] private Camera mainCamera;

    [Header("UI Feedback (Optional)")]
    [Tooltip("UI text to display current speed (optional)")]
    [SerializeField] private TMPro.TextMeshProUGUI speedText;

    [Tooltip("UI text to display headless status (optional)")]
    [SerializeField] private TMPro.TextMeshProUGUI headlessText;

    // Cached reference to GameManager
    private GameManager gameManager;

    // Static instance for easy access
    public static TrainingMode Instance { get; private set; }

    /// <summary>
    /// Current steps per frame based on speed level.
    /// </summary>
    public int StepsPerFrame => stepsPerLevel[Mathf.Clamp(speedLevel - 1, 0, stepsPerLevel.Length - 1)];

    /// <summary>
    /// Whether headless mode is active.
    /// </summary>
    public bool IsHeadless => isHeadless;

    /// <summary>
    /// Current speed level (1-6).
    /// </summary>
    public int SpeedLevel => speedLevel;

    void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Find GameManager
        gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager == null)
        {
            Debug.LogWarning("[TrainingMode] GameManager not found! Speed control will not work.");
        }

        // Find main camera if not assigned
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    void Start()
    {
        // Apply initial settings
        ApplySpeedLevel();
        ApplyHeadlessMode();
        UpdateUI();
    }

    void Update()
    {
        HandleInput();
    }

    /// <summary>
    /// Handle keyboard input for speed and headless controls.
    /// </summary>
    private void HandleInput()
    {
        // Speed controls (1-6 keys)
        for (int i = 1; i <= 6; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + (i - 1)) || Input.GetKeyDown(KeyCode.Keypad1 + (i - 1)))
            {
                SetSpeedLevel(i);
                break;
            }
        }

        // Headless toggle (H key)
        if (Input.GetKeyDown(KeyCode.H))
        {
            ToggleHeadlessMode();
        }
    }

    /// <summary>
    /// Set the simulation speed level (1-6).
    /// </summary>
    public void SetSpeedLevel(int level)
    {
        speedLevel = Mathf.Clamp(level, 1, 6);
        ApplySpeedLevel();
        UpdateUI();
        Debug.Log($"[TrainingMode] Speed set to level {speedLevel} ({StepsPerFrame} steps/frame)");
    }

    /// <summary>
    /// Toggle headless mode on/off.
    /// </summary>
    public void ToggleHeadlessMode()
    {
        isHeadless = !isHeadless;
        ApplyHeadlessMode();
        UpdateUI();
        Debug.Log($"[TrainingMode] Headless mode: {(isHeadless ? "ON" : "OFF")}");
    }

    /// <summary>
    /// Set headless mode explicitly.
    /// </summary>
    public void SetHeadlessMode(bool headless)
    {
        isHeadless = headless;
        ApplyHeadlessMode();
        UpdateUI();
    }

    /// <summary>
    /// Apply the current speed level to GameManager.
    /// </summary>
    private void ApplySpeedLevel()
    {
        if (gameManager != null)
        {
            gameManager.SetStepsPerFrame(StepsPerFrame);
        }
    }

    /// <summary>
    /// Apply headless mode settings (enable/disable rendering).
    /// </summary>
    private void ApplyHeadlessMode()
    {
        // Disable/enable main camera
        if (mainCamera != null)
        {
            mainCamera.enabled = !isHeadless;
        }

        // Optionally disable all SpriteRenderers for extra performance
        // Note: This is more aggressive - uncomment if needed
        // SpriteRenderer[] renderers = FindObjectsOfType<SpriteRenderer>();
        // foreach (var renderer in renderers)
        // {
        //     renderer.enabled = !isHeadless;
        // }
    }

    /// <summary>
    /// Update UI elements to reflect current state.
    /// </summary>
    private void UpdateUI()
    {
        if (speedText != null)
        {
            speedText.text = $"Speed: {speedLevel}x ({StepsPerFrame} steps)";
        }

        if (headlessText != null)
        {
            headlessText.text = $"Headless: {(isHeadless ? "ON" : "OFF")}";
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>
    /// Get a formatted status string for debugging/UI.
    /// </summary>
    public string GetStatusString()
    {
        return $"Speed: {speedLevel}x | Headless: {(isHeadless ? "ON" : "OFF")}";
    }
}

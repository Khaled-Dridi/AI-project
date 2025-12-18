using UnityEngine;

/// <summary>
/// Provides headless mode for faster evolution experiments.
/// Speed control is handled in GameManager (keys 1-6).
/// 
/// Controls:
/// - Keys 1-6: Set speed (in GameManager)
/// - H: Toggle headless mode (disables rendering)
/// </summary>
public class TrainingMode : MonoBehaviour
{
    [Header("Headless Mode")]
    [Tooltip("When enabled, disables rendering for performance boost.")]
    public bool headlessMode = false;
    
    [Header("Info (Read Only)")]
    [SerializeField] private int hunterCount;
    [SerializeField] private int preyCount;
    [SerializeField] private int currentSpeed;
    
    private Camera mainCamera;
    private bool renderersDisabled = false;
    
    void Start()
    {
        mainCamera = Camera.main;
        
        // Remove frame rate cap for maximum speed
        Application.targetFrameRate = -1;
        QualitySettings.vSyncCount = 0;
    }
    
    void Update()
    {
        // Toggle headless: H key
        if (Input.GetKeyDown(KeyCode.H))
        {
            headlessMode = !headlessMode;
            ApplyHeadlessMode();
        }
        
        // Update info for display
        if (CellsManager.Instance != null)
        {
            hunterCount = CellsManager.Instance.hunterCells.Count;
            preyCount = CellsManager.Instance.preyCells.Count;
        }
        
        if (GameManager.Instance != null)
        {
            currentSpeed = GameManager.Instance.stepsPerFrame;
        }
    }
    
    void ApplyHeadlessMode()
    {
        // Toggle camera rendering
        if (mainCamera != null)
        {
            mainCamera.enabled = !headlessMode;
        }
        
        // Toggle all sprite renderers in scene
        if (headlessMode && !renderersDisabled)
        {
            SpriteRenderer[] renderers = FindObjectsOfType<SpriteRenderer>(true);
            foreach (var r in renderers)
            {
                r.enabled = false;
            }
            renderersDisabled = true;
            Debug.Log("[TrainingMode] Headless mode ON");
        }
        else if (!headlessMode && renderersDisabled)
        {
            SpriteRenderer[] renderers = FindObjectsOfType<SpriteRenderer>(true);
            foreach (var r in renderers)
            {
                r.enabled = true;
            }
            renderersDisabled = false;
            Debug.Log("[TrainingMode] Headless mode OFF");
        }
    }
    
    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 200, 90));
        GUILayout.Box($"Speed: {currentSpeed}x | Headless: {headlessMode}");
        GUILayout.Label($"Hunters: {hunterCount} | Prey: {preyCount}");
        GUILayout.Label("1-6 = speed, H = headless");
        GUILayout.EndArea();
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Provides public methods for UI Buttons to:
/// - Save game with a custom name (for Load Game menu)
/// - Export stats (old timestamp-based method)
/// - Stop and return to main menu
/// </summary>
public class SimulationControl : MonoBehaviour
{
    [Header("References")]
    public ReplayRecorder replayRecorder;

    [Header("Export Settings")]
    [Tooltip("Optional: override folder path where JSON/CSV stats files will be written.")]
    public string exportFolderPath = string.Empty;

    [Tooltip("Shared ScriptableObject that provides the default export folder path.")]
    public ReplayPathSettings pathSettings;

    [Header("Save Game UI (Optional)")]
    [Tooltip("Input field for save name. If empty, uses timestamp.")]
    public TMP_InputField saveNameInput;

    [Tooltip("Panel to show/hide for save dialog")]
    public GameObject savePanel;

    [Header("Scene Navigation")]
    [Tooltip("Name of the main menu scene")]
    public string mainMenuSceneName = "MainMenu";

    private string GetFolderPath()
    {
        return !string.IsNullOrEmpty(exportFolderPath)
            ? exportFolderPath
            : (pathSettings != null ? pathSettings.baseFolderPath : string.Empty);
    }

    /// <summary>
    /// Call from Save button - shows save panel if available, otherwise saves with timestamp.
    /// </summary>
    public void OnSaveClicked()
    {
        if (savePanel != null && saveNameInput != null)
        {
            // Show save dialog
            savePanel.SetActive(true);
            saveNameInput.text = "";
            saveNameInput.Select();
        }
        else
        {
            // No dialog - save with timestamp (old behavior)
            StopRecordingAndExportStats();
        }
    }

    /// <summary>
    /// Call from Confirm button in save dialog - saves with entered name.
    /// </summary>
    public void OnSaveConfirmed()
    {
        string saveName = saveNameInput != null ? saveNameInput.text.Trim() : "";

        if (string.IsNullOrEmpty(saveName))
        {
            Debug.LogWarning("[SimulationControl] No save name entered, using timestamp");
            StopRecordingAndExportStats();
            return;
        }

        SaveGameWithName(saveName);

        // Hide panel
        if (savePanel != null)
            savePanel.SetActive(false);
    }

    /// <summary>
    /// Call from Cancel button in save dialog.
    /// </summary>
    public void OnSaveCancelled()
    {
        if (savePanel != null)
            savePanel.SetActive(false);
    }

    /// <summary>
    /// Save game with a custom name (creates genomes_NAME.json for Load Game menu).
    /// </summary>
    public void SaveGameWithName(string saveName)
    {
        if (replayRecorder != null)
        {
            replayRecorder.StopRecording();
        }

        if (SimulationStatsRecorder.Instance == null)
        {
            Debug.LogError("[SimulationControl] No SimulationStatsRecorder found in scene.");
            return;
        }

        string folder = GetFolderPath();
        if (string.IsNullOrEmpty(folder))
        {
            Debug.LogError("[SimulationControl] Export folder path is empty. Set it in inspector.");
            return;
        }

        // Export with custom name (new method - creates named save for menu)
        SimulationStatsRecorder.Instance.ExportGenomesWithName(folder, saveName);

        // Also export stats with timestamp (keeps the CSV/JSON stats)
        SimulationStatsRecorder.Instance.ExportStatsToJsonAndCsv(folder);
    }

    /// <summary>
    /// Original method - exports with timestamp (backward compatible).
    /// </summary>
    public void StopRecordingAndExportStats()
    {
        if (replayRecorder != null)
        {
            replayRecorder.StopRecording();
        }

        if (SimulationStatsRecorder.Instance == null)
        {
            Debug.LogError("[SimulationControl] No SimulationStatsRecorder found in scene.");
            return;
        }

        string folder = GetFolderPath();
        if (string.IsNullOrEmpty(folder))
        {
            Debug.LogError("[SimulationControl] exportFolderPath is empty. Please set it in the inspector.");
            return;
        }

        // Export stats (creates timestamp-based files)
        SimulationStatsRecorder.Instance.ExportStatsToJsonAndCsv(folder);
    }

    /// <summary>
    /// Stop simulation and return to main menu (no save).
    /// </summary>
    public void StopAndReturnToMenu()
    {
        Debug.Log("[SimulationControl] Returning to main menu...");
        SceneManager.LoadScene(mainMenuSceneName);
    }

    /// <summary>
    /// Save with entered name and return to menu.
    /// </summary>
    public void SaveAndReturnToMenu()
    {
        string saveName = saveNameInput != null ? saveNameInput.text.Trim() : "";

        if (!string.IsNullOrEmpty(saveName))
        {
            SaveGameWithName(saveName);
        }
        else
        {
            StopRecordingAndExportStats();
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }
}

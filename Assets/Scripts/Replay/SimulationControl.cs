using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Provides a public method you can hook to a UI Button
/// to stop replay recording and export analysis stats in JSON/CSV.
/// </summary>
public class SimulationControl : MonoBehaviour
{
    [Header("References")]
    public ReplayRecorder replayRecorder;

    [Header("Recording UI")]
    [Tooltip("Image component of the recording button whose color reflects recording state.")]
    public Image recordingButtonImage;

    [Header("Export Settings")]
    [Tooltip("Optional: override folder path where JSON/CSV stats files will be written.")]
    public string exportFolderPath = string.Empty;

    [Tooltip("Shared ScriptableObject that provides the default export folder path.")]
    public ReplayPathSettings pathSettings;

    /// <summary>
    /// Helper to resolve the folder path used for exports/recordings.
    /// </summary>
    private string GetExportFolder()
    {
        return !string.IsNullOrEmpty(exportFolderPath)
            ? exportFolderPath
            : (pathSettings != null ? pathSettings.baseFolderPath : string.Empty);
    }

    /// <summary>
    /// Update the recording button color based on whether recording is active.
    /// Red when recording, white when not.
    /// </summary>
    /// <param name="isRecording">True if recording is active.</param>
    private void SetRecordingVisual(bool isRecording)
    {
        if (recordingButtonImage == null)
        {
            return;
        }

        recordingButtonImage.color = isRecording ? Color.red : Color.white;
    }

    /// <summary>
    /// Call this from a UI Button OnClick.
    /// Stops the replay recorder (if assigned) and exports only the
    /// lightweight summary stats (lifespans etc.).
    ///
    /// The heavy per-frame CSV/JSON export is now done separately
    /// in an analysis scene via ReplayOfflineExporter.
    /// </summary>
    public void StopRecordingAndExportStats()
    {
        if (replayRecorder != null)
        {
            replayRecorder.StopRecording();
            SetRecordingVisual(false);
        }

        if (SimulationStatsRecorder.Instance == null)
        {
            Debug.LogError("[SimulationControl] No SimulationStatsRecorder found in scene.");
            return;
        }

        string folder = GetExportFolder();

        if (string.IsNullOrEmpty(folder))
        {
            Debug.LogError("[SimulationControl] exportFolderPath is empty. Please set it in the inspector.");
            return;
        }

        // Export only aggregated stats (small files).
        SimulationStatsRecorder.Instance.ExportStatsToJsonAndCsv(folder);

        // After saving stats, stop the simulation by destroying all cells.
        if (CellsManager.Instance != null)
        {
            CellsManager.Instance.DestroyAllCells();
        }
    }

    /// <summary>
    /// Call this from a UI Button OnClick to start a new simulation run.
    /// It respawns the initial population and (optionally) starts recording again.
    /// </summary>
    public void StartNewSimulation()
    {
        if (CellsManager.Instance != null)
        {
            CellsManager.Instance.SpawnInitialCells();
        }

        // Optionally start a new recording using the same folder settings
        if (replayRecorder != null)
        {
            string folder = GetExportFolder();
            if (!string.IsNullOrEmpty(folder))
            {
                replayRecorder.StartRecordingInFolder(folder);
                SetRecordingVisual(true);
            }
        }
    }
}

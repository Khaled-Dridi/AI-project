using UnityEngine;

/// <summary>
/// Provides a public method you can hook to a UI Button
/// to stop replay recording and export analysis stats in JSON/CSV.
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
        }

        if (SimulationStatsRecorder.Instance == null)
        {
            Debug.LogError("[SimulationControl] No SimulationStatsRecorder found in scene.");
            return;
        }

        string folder = !string.IsNullOrEmpty(exportFolderPath)
            ? exportFolderPath
            : (pathSettings != null ? pathSettings.baseFolderPath : string.Empty);

        if (string.IsNullOrEmpty(folder))
        {
            Debug.LogError("[SimulationControl] exportFolderPath is empty. Please set it in the inspector.");
            return;
        }

        // Export only aggregated stats (small files).
        SimulationStatsRecorder.Instance.ExportStatsToJsonAndCsv(folder);
    }
}

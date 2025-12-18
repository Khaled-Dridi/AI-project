using UnityEngine;

/// <summary>
/// Use this in a separate "analysis" scene.
/// You provide a .cellreplay file path and an output folder,
/// then call ExportReplayToJsonAndCsv (e.g. from a UI button)
/// to generate the full per-frame JSON and CSV.
/// </summary>
public class ReplayOfflineExporter : MonoBehaviour
{
    [Header("Replay Source")]
    [Tooltip("Full path to the .cellreplay file you want to convert.")]
    public string replayFilePath = string.Empty;

    [Header("Export Settings")]
    [Tooltip("Optional: override folder where JSON/CSV will be written.")]
    public string exportFolderPath = string.Empty;

    [Tooltip("Shared ScriptableObject that provides the default export folder path.")]
    public ReplayPathSettings pathSettings;

    /// <summary>
    /// Call this from a UI Button in your analysis scene.
    /// </summary>
    public void ExportReplayToJsonAndCsv()
    {
        if (string.IsNullOrEmpty(replayFilePath))
        {
            Debug.LogError("[ReplayOfflineExporter] replayFilePath is empty. Set it in the inspector.");
            return;
        }

        string folder = !string.IsNullOrEmpty(exportFolderPath)
            ? exportFolderPath
            : (pathSettings != null ? pathSettings.baseFolderPath : string.Empty);

        if (string.IsNullOrEmpty(folder))
        {
            Debug.LogError("[ReplayOfflineExporter] exportFolderPath is empty. Set it in the inspector.");
            return;
        }

        ReplayExporter.ExportFullReplayToJsonAndCsv(replayFilePath, folder);
    }
}

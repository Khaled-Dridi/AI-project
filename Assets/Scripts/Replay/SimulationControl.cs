using System;
using System.Collections.Generic;
using System.IO;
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

    [Header("Best Brains Loading")]
    [Tooltip("File name of the best_brains JSON to load (e.g. best_brains_20251218_120000.json). Must exist inside the export folder path.")]
    public string bestBrainsFileName = string.Empty;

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
            // Ensure we start with random brains (no presets) for this simulation
            CellsManager.Instance.SetLoadedBrains(null, null);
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

    /// <summary>
    /// Call this from a UI Button OnClick to start a new simulation
    /// that uses the best brains exported to the latest best_brains_*.json file.
    /// Falls back to random initialization if no file is found or loading fails.
    /// </summary>
    public void StartSimulationFromBestBrains()
    {
        if (CellsManager.Instance == null)
        {
            Debug.LogError("[SimulationControl] No CellsManager.Instance found; cannot start simulation.");
            return;
        }

        if (!TryLoadBestBrains(out var hunterBrains, out var preyBrains))
        {
            Debug.LogWarning("[SimulationControl] Could not load best brains JSON. Starting with random brains instead.");
            StartNewSimulation();
            return;
        }

        CellsManager.Instance.SetLoadedBrains(hunterBrains, preyBrains);
        CellsManager.Instance.SpawnInitialCells();

        // Start recording as usual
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

    /// <summary>
    /// Try to load the specified best_brains JSON file (by name) and reconstruct
    /// neural networks for hunters and preys.
    /// </summary>
    private bool TryLoadBestBrains(out List<NeuralNetwork> hunterBrains, out List<NeuralNetwork> preyBrains)
    {
        hunterBrains = new List<NeuralNetwork>();
        preyBrains = new List<NeuralNetwork>();

        string folder = GetExportFolder();
        if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
        {
            Debug.LogError("[SimulationControl] Export/recording folder does not exist; cannot load best brains.");
            return false;
        }

        if (string.IsNullOrEmpty(bestBrainsFileName))
        {
            Debug.LogError("[SimulationControl] bestBrainsFileName is empty. Please set it in the inspector.");
            return false;
        }

        string latestPath = Path.Combine(folder, bestBrainsFileName);
        if (!File.Exists(latestPath))
        {
            Debug.LogError($"[SimulationControl] Best brains file '{latestPath}' does not exist.");
            return false;
        }

        string json;
        try
        {
            json = File.ReadAllText(latestPath);
        }
        catch (Exception ex)
        {
            Debug.LogError($"[SimulationControl] Failed to read best brains file '{latestPath}': {ex.Message}");
            return false;
        }

        LoadedBestBrainsSummary data;
        try
        {
            data = JsonUtility.FromJson<LoadedBestBrainsSummary>(json);
        }
        catch (Exception ex)
        {
            Debug.LogError($"[SimulationControl] Failed to parse best brains JSON: {ex.Message}");
            return false;
        }

        if (data == null)
        {
            Debug.LogError("[SimulationControl] Parsed best brains JSON is null.");
            return false;
        }

        AddNetworksFromBrains(data.bestHunters, hunterBrains, "Hunter");
        AddNetworksFromBrains(data.bestPreys, preyBrains, "Prey");

        if (hunterBrains.Count == 0 && preyBrains.Count == 0)
        {
            Debug.LogWarning("[SimulationControl] No valid brains loaded from best_brains JSON.");
            return false;
        }

        Debug.Log($"[SimulationControl] Loaded {hunterBrains.Count} hunter brains and {preyBrains.Count} prey brains from '{latestPath}'.");
        return true;
    }

    private void AddNetworksFromBrains(LoadedBestBrain[] brains, List<NeuralNetwork> list, string typeLabel)
    {
        if (brains == null || brains.Length == 0)
        {
            return;
        }

        foreach (var brain in brains)
        {
            var network = BuildNetworkFromBrain(brain, typeLabel);
            if (network != null)
            {
                list.Add(network);
            }
        }
    }

    private NeuralNetwork BuildNetworkFromBrain(LoadedBestBrain brain, string typeLabel)
    {
        if (brain == null || brain.weightsInputHidden == null || brain.weightsHiddenOutput == null)
        {
            return null;
        }

        int inputSize = brain.inputSize;
        int hiddenSize = brain.hiddenSize;
        int outputSize = brain.outputSize;

        if (inputSize <= 0 || hiddenSize <= 0 || outputSize <= 0)
        {
            Debug.LogWarning($"[SimulationControl] Invalid dimensions for {typeLabel} brain '{brain.name}'.");
            return null;
        }

        int ihLength = brain.weightsInputHidden.Length;
        int hoLength = brain.weightsHiddenOutput.Length;

        if (ihLength != inputSize * hiddenSize || hoLength != (hiddenSize + 1) * outputSize)
        {
            Debug.LogWarning($"[SimulationControl] Weight array sizes do not match matrix dimensions for {typeLabel} brain '{brain.name}'.");
            return null;
        }

        // Create a temporary settings asset solely to configure the network dimensions.
        var tempSettings = ScriptableObject.CreateInstance<NeuralNetworkSettings>();
        tempSettings.hiddenLayerSize = hiddenSize;

        if (outputSize != tempSettings.OutputSize)
        {
            Debug.LogWarning($"[SimulationControl] Output size mismatch for {typeLabel} brain '{brain.name}'. Expected {tempSettings.OutputSize} but got {outputSize}.");
            return null;
        }

        var network = new NeuralNetwork(tempSettings, inputSize - 1);

        // Fill input->hidden weights
        int index = 0;
        for (int i = 0; i < inputSize; i++)
        {
            for (int h = 0; h < hiddenSize; h++)
            {
                network.weightsInputHidden[i, h] = brain.weightsInputHidden[index++];
            }
        }

        // Fill hidden->output weights
        index = 0;
        for (int h = 0; h < hiddenSize + 1; h++)
        {
            for (int o = 0; o < outputSize; o++)
            {
                network.weightsHiddenOutput[h, o] = brain.weightsHiddenOutput[index++];
            }
        }

        return network;
    }

    [Serializable]
    private class LoadedBestBrainsSummary
    {
        public float deltaTime;
        public int totalFrames;
        public LoadedBestBrain[] bestHunters;
        public LoadedBestBrain[] bestPreys;
    }

    [Serializable]
    private class LoadedBestBrain
    {
        public int id;
        public string name;
        public float lifespanSeconds;

        public int inputSize;
        public int hiddenSize;
        public int outputSize;

        public float[] weightsInputHidden;
        public float[] weightsHiddenOutput;
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Records per-frame state of all cells (hunter + prey) to a binary file on disk.
/// Optimized to minimize allocations and runtime overhead for large cell counts.
/// </summary>
public class ReplayRecorder : MonoBehaviour
{
    public static ReplayRecorder Instance { get; private set; }

    [Header("Recording Settings")]
    [Tooltip("If true, recording starts automatically on Awake using the folder path.")]
    [SerializeField] private bool autoStartRecording = false;

    [Tooltip("Optional: override folder path where replay files will be created. If empty, uses ReplayPathSettings.")]
    [SerializeField] private string recordingFolderPath = string.Empty;

    [Tooltip("Shared ScriptableObject that provides the default folder path.")]
    [SerializeField] private ReplayPathSettings pathSettings;

    private FileStream _fileStream;
    private BinaryWriter _writer;

    // Expose the current replay file path for analysis/export after recording
    public string CurrentFilePath { get; private set; }

    // Map live cells to a stable integer ID used in the replay file
    private readonly Dictionary<CellBase, int> _cellIds = new Dictionary<CellBase, int>(1024);
    private int _nextCellId = 1;
    private int _currentFrameIndex = 0;
    private bool _isRecording = false;

    private const string FileMagic = "CELL_REPLAY_V3"; // v3 adds stepsPerFrame

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // Delay auto-start until Start so GameManager.Instance is initialized
        string folder = !string.IsNullOrEmpty(recordingFolderPath)
            ? recordingFolderPath
            : (pathSettings != null ? pathSettings.baseFolderPath : string.Empty);

        if (autoStartRecording && !string.IsNullOrEmpty(folder))
        {
            // Auto-create a unique file name in the given folder
            StartRecordingInFolder(folder);
        }
    }

    private void OnDestroy()
    {
        StopRecording();
        if (Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>
    /// Start recording to the given absolute file path.
    /// Directory will be created if it does not exist.
    /// </summary>
    public void StartRecording(string filePath)
    {
        if (_isRecording)
        {
            Debug.LogWarning("[ReplayRecorder] Recording already in progress.");
            return;
        }

        try
        {
            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            _fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.Read);
            _writer = new BinaryWriter(_fileStream);

            // Write header: magic + simulation delta time + steps per frame
            _writer.Write(FileMagic);
            _writer.Write(GameManager.DeltaTime);
            
            // Write current speed multiplier (stepsPerFrame) so replay can adjust timing
            int stepsPerFrame = GameManager.Instance != null ? GameManager.Instance.GetStepsPerFrame() : 1;
            _writer.Write(stepsPerFrame);

            _isRecording = true;
            CurrentFilePath = filePath;
            _currentFrameIndex = 0;
            _cellIds.Clear();
            _nextCellId = 1;

            Debug.Log($"[ReplayRecorder] Started recording to: {filePath}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[ReplayRecorder] Failed to start recording: {ex.Message}");
            _isRecording = false;
        }
    }

    /// <summary>
    /// Start recording by providing only a folder path.
    /// A unique file name will be generated inside that folder.
    /// The full file path that is used is returned.
    /// </summary>
    public string StartRecordingInFolder(string folderPath)
    {
        if (string.IsNullOrEmpty(folderPath))
        {
            Debug.LogError("[ReplayRecorder] Folder path is null or empty.");
            return null;
        }

        // Ensure the folder exists
        try
        {
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[ReplayRecorder] Failed to create folder '{folderPath}': {ex.Message}");
            return null;
        }

        string fileName = $"replay_{DateTime.Now:yyyyMMdd_HHmmss}.cellreplay";
        string fullPath = Path.Combine(folderPath, fileName);

        StartRecording(fullPath);
        return fullPath;
    }

    /// <summary>
    /// Stop recording and close the underlying file stream.
    /// </summary>
    public void StopRecording()
    {
        if (!_isRecording)
        {
            return;
        }

        _isRecording = false;

        try
        {
            _writer?.Flush();
            _writer?.Close();
            _fileStream?.Close();
        }
        catch (Exception ex)
        {
            Debug.LogError($"[ReplayRecorder] Error while stopping recording: {ex.Message}");
        }
        finally
        {
            _writer = null;
            _fileStream = null;
        }

        Debug.Log("[ReplayRecorder] Recording stopped.");
    }

    /// <summary>
    /// Register a cell so it appears in the replay. Called from CellBase.Start.
    /// </summary>
    public void RegisterCell(CellBase cell)
    {
        if (cell == null)
        {
            return;
        }

        if (_cellIds.ContainsKey(cell))
        {
            return;
        }

        int id = _nextCellId++;
        _cellIds[cell] = id;
    }

    /// <summary>
    /// Unregister a cell when it is destroyed.
    /// </summary>
    public void UnregisterCell(CellBase cell)
    {
        if (cell == null)
        {
            return;
        }

        _cellIds.Remove(cell);
    }

    /// <summary>
    /// Called once per visual frame by GameManager after all entity OnUpdate calls.
    /// Writes all live cell states for the current frame.
    /// </summary>
    public void RecordFrame()
    {
        if (!_isRecording || _writer == null)
        {
            return;
        }

        _currentFrameIndex++;

        // Write frame header
        _writer.Write(_currentFrameIndex);

        // Reserve and write cell count
        int cellCount = _cellIds.Count;
        _writer.Write(cellCount);

        // For performance, avoid allocations inside this loop
        foreach (var kvp in _cellIds)
        {
            CellBase cell = kvp.Key;
            int id = kvp.Value;

            if (cell == null)
            {
                // In case something was destroyed without UnregisterCell
                continue;
            }

            Transform t = cell.transform;
            Vector3 pos = t.position;
            float rotZ = t.eulerAngles.z;

            // Basic identity info
            _writer.Write(id);
            byte type = (byte)(cell is CellHunter ? 1 : 0); // 1 = Hunter, 0 = Prey/other
            _writer.Write(type);

            // Position (2D) and rotation
            _writer.Write(pos.x);
            _writer.Write(pos.y);
            _writer.Write(rotZ);

            // Core stats from CellBase
            float staminaValue = cell.stamina != null ? cell.stamina.Value : 0f;
            float healthValue = cell.health != null ? cell.health.Value : 0f;
            float splitValue = cell.split != null ? cell.split.Value : 0f;

            _writer.Write(staminaValue);
            _writer.Write(healthValue);
            _writer.Write(splitValue);

            // Digest stats (only hunters have digestion currently)
            float digestionValue = 0f;
            bool isDigesting = false;

            if (cell is CellHunter hunter && hunter.digestion != null)
            {
                digestionValue = hunter.digestion.Value;
                isDigesting = hunter.digestion.IsDigesting();
            }

            _writer.Write(digestionValue);
            _writer.Write(isDigesting);

            // AI outputs and sensing summary (for analysis)
            float aiRotation = 0f;
            float aiSpeed = 0f;
            int activeRays = 0;

            if (cell.cellBrain != null && cell.cellBrain.IsInitialized())
            {
                aiRotation = cell.cellBrain.GetCurrentRotation();
                aiSpeed = cell.cellBrain.GetCurrentSpeed();
                if (cell.cellRayCast != null)
                {
                    activeRays = cell.cellRayCast.GetActiveRayCount();
                }
            }

            _writer.Write(aiRotation);
            _writer.Write(aiSpeed);
            _writer.Write(activeRays);
        }
    }
}

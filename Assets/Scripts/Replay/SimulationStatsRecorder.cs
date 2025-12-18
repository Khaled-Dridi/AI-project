using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>
/// Aggregates per-cell lifetime statistics during a simulation and can export
/// summaries to JSON and CSV for analysis.
/// Designed to be lightweight: per-frame it only updates min/max/last values.
/// </summary>
public class SimulationStatsRecorder : MonoBehaviour
{
    public static SimulationStatsRecorder Instance { get; private set; }

    private readonly Dictionary<CellBase, CellStatsTracker> _liveTrackers = new Dictionary<CellBase, CellStatsTracker>(1024);
    private readonly List<CellStatsTracker> _allTrackers = new List<CellStatsTracker>(1024);

    private int _nextId = 1;
    private int _frameIndex = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>
    /// Called from CellBase.Start when a cell becomes active.
    /// </summary>
    public void RegisterCell(CellBase cell)
    {
        if (cell == null || _liveTrackers.ContainsKey(cell))
        {
            return;
        }

        var tracker = new CellStatsTracker
        {
            Id = _nextId++,
            Type = cell is CellHunter ? "Hunter" : (cell is CellPrey ? "Prey" : "Other"),
            Name = cell.name,
            BirthFrame = _frameIndex,
            BirthTime = _frameIndex * GameManager.DeltaTime,
            MaxHealth = float.MinValue,
            MinHealth = float.MaxValue,
            MaxStamina = float.MinValue,
            MinStamina = float.MaxValue,
            MaxSplit = float.MinValue,
            MaxDigest = float.MinValue,
            Brain = null
        };

        // Capture a snapshot of the cell's neural network at birth (if it has a brain).
        if (cell.cellBrain != null && cell.cellBrain.IsInitialized())
        {
            var network = cell.cellBrain.GetNetwork();
            if (network != null)
            {
                tracker.Brain = network.Clone();
            }
        }

        _liveTrackers[cell] = tracker;
        _allTrackers.Add(tracker);
    }

    /// <summary>
    /// Called from CellBase.OnDestroy when a cell is removed.
    /// Records death frame/time but keeps the tracker for export.
    /// </summary>
    public void UnregisterCell(CellBase cell)
    {
        if (cell == null)
        {
            return;
        }

        if (_liveTrackers.TryGetValue(cell, out var tracker))
        {
            tracker.DeathFrame = _frameIndex;
            tracker.DeathTime = _frameIndex * GameManager.DeltaTime;
            _liveTrackers.Remove(cell);
        }
    }

    /// <summary>
    /// Called once per frame from GameManager after all entities updated.
    /// Updates last/min/max stats for all live cells.
    /// </summary>
    public void RecordFrame()
    {
        _frameIndex++;

        if (_liveTrackers.Count == 0)
        {
            return;
        }

        foreach (var kvp in _liveTrackers)
        {
            CellBase cell = kvp.Key;
            CellStatsTracker tracker = kvp.Value;

            if (cell == null)
            {
                continue;
            }

            float health = cell.health != null ? cell.health.Value : 0f;
            float stamina = cell.stamina != null ? cell.stamina.Value : 0f;
            float split = cell.split != null ? cell.split.Value : 0f;

            float digest = 0f;
            if (cell is CellHunter hunter && hunter.digestion != null)
            {
                digest = hunter.digestion.Value;
            }

            tracker.LastHealth = health;
            tracker.LastStamina = stamina;
            tracker.LastSplit = split;
            tracker.LastDigest = digest;

            // Initialize min/max on first sample
            if (!tracker.HasSample)
            {
                tracker.MinHealth = tracker.MaxHealth = health;
                tracker.MinStamina = tracker.MaxStamina = stamina;
                tracker.MaxSplit = split;
                tracker.MaxDigest = digest;
                tracker.HasSample = true;
            }
            else
            {
                if (health < tracker.MinHealth) tracker.MinHealth = health;
                if (health > tracker.MaxHealth) tracker.MaxHealth = health;

                if (stamina < tracker.MinStamina) tracker.MinStamina = stamina;
                if (stamina > tracker.MaxStamina) tracker.MaxStamina = stamina;

                if (split > tracker.MaxSplit) tracker.MaxSplit = split;
                if (digest > tracker.MaxDigest) tracker.MaxDigest = digest;
            }
        }
    }

    /// <summary>
    /// Export all collected statistics to JSON and CSV into the given folder.
    /// Returns the base file name (without extension) used for the export.
    /// </summary>
    public string ExportStatsToJsonAndCsv(string folderPath)
    {
        if (string.IsNullOrEmpty(folderPath))
        {
            Debug.LogError("[SimulationStatsRecorder] Folder path is null or empty.");
            return null;
        }

        try
        {
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[SimulationStatsRecorder] Failed to create folder '{folderPath}': {ex.Message}");
            return null;
        }

        if (_allTrackers.Count == 0)
        {
            Debug.LogWarning("[SimulationStatsRecorder] No stats to export.");
            return null;
        }

        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string baseName = $"stats_{timestamp}";

        var summary = BuildSummary();

        // JSON
        string jsonPath = Path.Combine(folderPath, baseName + ".json");
        string json = JsonUtility.ToJson(summary, true);
        File.WriteAllText(jsonPath, json, Encoding.UTF8);

        // CSV
        string csvPath = Path.Combine(folderPath, baseName + ".csv");
        string csv = BuildCsv(summary);
        File.WriteAllText(csvPath, csv, Encoding.UTF8);

        // Also export best brains (top hunters and preys) using the same timestamp
        var bestBrains = BuildBestBrainsSummary(5, 5);

        // Name the best-brains JSON after the replay file, if available,
        // by taking the replay base name and appending "_brain".
        string brainsFileName;
        if (ReplayRecorder.Instance != null && !string.IsNullOrEmpty(ReplayRecorder.Instance.CurrentFilePath))
        {
            string replayBase = Path.GetFileNameWithoutExtension(ReplayRecorder.Instance.CurrentFilePath);
            brainsFileName = replayBase + "_brain.json";
        }
        else
        {
            // Fallback to timestamp-based name if no replay file is known
            brainsFileName = $"best_brains_{timestamp}.json";
        }

        string bestBrainsPath = Path.Combine(folderPath, brainsFileName);
        string bestBrainsJson = JsonUtility.ToJson(bestBrains, true);
        File.WriteAllText(bestBrainsPath, bestBrainsJson, Encoding.UTF8);

        // Stats and best-brains files exported; paths kept for reference if needed.
        return baseName;
    }

    /// <summary>
    /// Build a summary of the best hunter and prey brains based on lifespan.
    /// </summary>
    /// <param name="topHunters">How many top hunter brains to export.</param>
    /// <param name="topPreys">How many top prey brains to export.</param>
    private BestBrainsSummary BuildBestBrainsSummary(int topHunters, int topPreys)
    {
        var hunterCandidates = new List<(CellStatsTracker tracker, float lifespanSeconds)>();
        var preyCandidates = new List<(CellStatsTracker tracker, float lifespanSeconds)>();

        foreach (var tracker in _allTrackers)
        {
            if (tracker.Brain == null)
            {
                continue;
            }

            int deathFrame = tracker.DeathFrame >= 0 ? tracker.DeathFrame : _frameIndex;
            int lifespanFrames = deathFrame - tracker.BirthFrame;
            float lifespanSeconds = lifespanFrames * GameManager.DeltaTime;

            if (tracker.Type == "Hunter")
            {
                hunterCandidates.Add((tracker, lifespanSeconds));
            }
            else if (tracker.Type == "Prey")
            {
                preyCandidates.Add((tracker, lifespanSeconds));
            }
        }

        // Sort candidates by lifespan descending
        hunterCandidates.Sort((a, b) => b.lifespanSeconds.CompareTo(a.lifespanSeconds));
        preyCandidates.Sort((a, b) => b.lifespanSeconds.CompareTo(a.lifespanSeconds));

        BestBrain[] bestHunters = BuildBestBrainsArray(hunterCandidates, topHunters);
        BestBrain[] bestPreys = BuildBestBrainsArray(preyCandidates, topPreys);

        return new BestBrainsSummary
        {
            deltaTime = GameManager.DeltaTime,
            totalFrames = _frameIndex,
            bestHunters = bestHunters,
            bestPreys = bestPreys
        };
    }

    private BestBrain[] BuildBestBrainsArray(List<(CellStatsTracker tracker, float lifespanSeconds)> candidates, int topCount)
    {
        int count = Mathf.Min(topCount, candidates.Count);
        var result = new BestBrain[count];

        for (int i = 0; i < count; i++)
        {
            var (tracker, lifespanSeconds) = candidates[i];
            var brain = tracker.Brain;
            if (brain == null)
            {
                continue;
            }

            int inputSize = brain.weightsInputHidden.GetLength(0);
            int hiddenSize = brain.weightsInputHidden.GetLength(1);
            int outputSize = brain.weightsHiddenOutput.GetLength(1);

            var best = new BestBrain
            {
                id = tracker.Id,
                name = tracker.Name,
                lifespanSeconds = lifespanSeconds,
                inputSize = inputSize,
                hiddenSize = hiddenSize,
                outputSize = outputSize,
                weightsInputHidden = FlattenMatrix(brain.weightsInputHidden),
                weightsHiddenOutput = FlattenMatrix(brain.weightsHiddenOutput)
            };

            result[i] = best;
        }

        return result;
    }

    private float[] FlattenMatrix(float[,] matrix)
    {
        int dim0 = matrix.GetLength(0);
        int dim1 = matrix.GetLength(1);
        float[] flat = new float[dim0 * dim1];
        int index = 0;

        for (int i = 0; i < dim0; i++)
        {
            for (int j = 0; j < dim1; j++)
            {
                flat[index++] = matrix[i, j];
            }
        }

        return flat;
    }

    private SimulationStatsSummary BuildSummary()
    {
        var summary = new SimulationStatsSummary
        {
            deltaTime = GameManager.DeltaTime,
            totalFrames = _frameIndex,
            cells = new List<CellLifetimeSummary>(_allTrackers.Count)
        };

        int hunterCount = 0;
        int preyCount = 0;

        foreach (var tracker in _allTrackers)
        {
            if (tracker.Type == "Hunter") hunterCount++;
            else if (tracker.Type == "Prey") preyCount++;

            int deathFrame = tracker.DeathFrame >= 0 ? tracker.DeathFrame : _frameIndex;
            float deathTime = tracker.DeathTime >= 0f ? tracker.DeathTime : _frameIndex * GameManager.DeltaTime;

            int lifespanFrames = deathFrame - tracker.BirthFrame;
            float lifespanSeconds = lifespanFrames * GameManager.DeltaTime;

            var cellSummary = new CellLifetimeSummary
            {
                id = tracker.Id,
                type = tracker.Type,
                name = tracker.Name,
                birthFrame = tracker.BirthFrame,
                birthTime = tracker.BirthTime,
                deathFrame = deathFrame,
                deathTime = deathTime,
                lifespanFrames = lifespanFrames,
                lifespanSeconds = lifespanSeconds,
                lastHealth = tracker.LastHealth,
                lastStamina = tracker.LastStamina,
                lastSplit = tracker.LastSplit,
                lastDigest = tracker.LastDigest,
                maxHealth = tracker.MaxHealth,
                minHealth = tracker.MinHealth,
                maxStamina = tracker.MaxStamina,
                minStamina = tracker.MinStamina,
                maxSplit = tracker.MaxSplit,
                maxDigest = tracker.MaxDigest
            };

            summary.cells.Add(cellSummary);
        }

        summary.totalCells = summary.cells.Count;
        summary.totalHunters = hunterCount;
        summary.totalPreys = preyCount;

        return summary;
    }

    private string BuildCsv(SimulationStatsSummary summary)
    {
        var sb = new StringBuilder();

        // Header
        sb.AppendLine("Id,Type,Name,BirthFrame,DeathFrame,LifespanFrames,LifespanSeconds,LastHealth,LastStamina,LastSplit,LastDigest,MaxHealth,MinHealth,MaxStamina,MinStamina,MaxSplit,MaxDigest");

        foreach (var c in summary.cells)
        {
            sb.Append(c.id).Append(',');
            sb.Append(EscapeCsv(c.type)).Append(',');
            sb.Append(EscapeCsv(c.name)).Append(',');
            sb.Append(c.birthFrame).Append(',');
            sb.Append(c.deathFrame).Append(',');
            sb.Append(c.lifespanFrames).Append(',');
            sb.Append(c.lifespanSeconds.ToString("F4")).Append(',');
            sb.Append(c.lastHealth.ToString("F4")).Append(',');
            sb.Append(c.lastStamina.ToString("F4")).Append(',');
            sb.Append(c.lastSplit.ToString("F4")).Append(',');
            sb.Append(c.lastDigest.ToString("F4")).Append(',');
            sb.Append(c.maxHealth.ToString("F4")).Append(',');
            sb.Append(c.minHealth.ToString("F4")).Append(',');
            sb.Append(c.maxStamina.ToString("F4")).Append(',');
            sb.Append(c.minStamina.ToString("F4")).Append(',');
            sb.Append(c.maxSplit.ToString("F4")).Append(',');
            sb.Append(c.maxDigest.ToString("F4"));
            sb.AppendLine();
        }

        return sb.ToString();
    }

    private string EscapeCsv(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        if (s.IndexOfAny(new[] { ',', '"', '\n', '\r' }) == -1) return s;
        return "\"" + s.Replace("\"", "\"\"") + "\"";
    }

    [Serializable]
    private class CellStatsTracker
    {
        public int Id;
        public string Type;
        public string Name;
        public int BirthFrame;
        public float BirthTime;
        public int DeathFrame = -1;
        public float DeathTime = -1f;

        public float LastHealth;
        public float LastStamina;
        public float LastSplit;
        public float LastDigest;

        public float MaxHealth;
        public float MinHealth;
        public float MaxStamina;
        public float MinStamina;
        public float MaxSplit;
        public float MaxDigest;

        public bool HasSample;

        // Snapshot of the cell's neural network at birth (if it has a brain).
        // Used to export "best" brains after the simulation.
        public NeuralNetwork Brain;
    }

    [Serializable]
    private class SimulationStatsSummary
    {
        public float deltaTime;
        public int totalFrames;
        public int totalCells;
        public int totalHunters;
        public int totalPreys;
        public List<CellLifetimeSummary> cells;
    }

    [Serializable]
    public class CellLifetimeSummary
    {
        public int id;
        public string type;
        public string name;
        public int birthFrame;
        public float birthTime;
        public int deathFrame;
        public float deathTime;
        public int lifespanFrames;
        public float lifespanSeconds;
        public float lastHealth;
        public float lastStamina;
        public float lastSplit;
        public float lastDigest;
        public float maxHealth;
        public float minHealth;
        public float maxStamina;
        public float minStamina;
        public float maxSplit;
        public float maxDigest;
    }

    // ==================== BEST BRAINS EXPORT ====================

    [Serializable]
    private class BestBrainsSummary
    {
        public float deltaTime;
        public int totalFrames;
        public BestBrain[] bestHunters;
        public BestBrain[] bestPreys;
    }

    [Serializable]
    private class BestBrain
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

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

        // Capture birth position
        Vector3 birthPos = cell.transform.position;

        var tracker = new CellStatsTracker
        {
            Id = _nextId++,
            Type = cell is CellHunter ? "Hunter" : (cell is CellPrey ? "Prey" : "Other"),
            Name = cell.name,
            BirthFrame = _frameIndex,
            BirthTime = _frameIndex * GameManager.DeltaTime,
            BirthPosX = birthPos.x,
            BirthPosY = birthPos.y,
            MaxHealth = float.MinValue,
            MinHealth = float.MaxValue,
            MaxStamina = float.MinValue,
            MinStamina = float.MaxValue,
            MaxSplit = float.MinValue,
            MaxDigest = float.MinValue
        };

        _liveTrackers[cell] = tracker;
        _allTrackers.Add(tracker);
    }

    /// <summary>
    /// Called from CellBase.OnDestroy when a cell is removed.
    /// Records death frame/time, captures neural network weights, but keeps the tracker for export.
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

            // Capture death position
            Vector3 deathPos = cell.transform.position;
            tracker.DeathPosX = deathPos.x;
            tracker.DeathPosY = deathPos.y;

            // Capture neural network weights before cell is destroyed
            CaptureNeuralNetwork(cell, tracker);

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

            // Update last known position
            Vector3 pos = cell.transform.position;
            tracker.LastPosX = pos.x;
            tracker.LastPosY = pos.y;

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
    /// Record a split event for a cell.
    /// Call from SplitBase.SpawnOffspring() after successful spawn.
    /// </summary>
    public void RecordSplit(CellBase cell)
    {
        if (cell == null || !_liveTrackers.TryGetValue(cell, out var tracker))
            return;

        tracker.TotalSplits++;
        if (tracker.FirstSplitFrame < 0)
            tracker.FirstSplitFrame = _frameIndex;
    }

    /// <summary>
    /// Record a kill event for a hunter.
    /// Call from CellHunter.OnAttack() when prey dies.
    /// </summary>
    public void RecordKill(CellBase hunter)
    {
        if (hunter == null || !_liveTrackers.TryGetValue(hunter, out var tracker))
            return;

        tracker.TotalKills++;
        if (tracker.FirstKillFrame < 0)
            tracker.FirstKillFrame = _frameIndex;
    }

    /// <summary>
    /// Capture neural network weights when cell dies.
    /// Called from UnregisterCell() before cell is destroyed.
    /// </summary>
    private void CaptureNeuralNetwork(CellBase cell, CellStatsTracker tracker)
    {
        if (cell.cellBrain == null) return;

        var network = cell.cellBrain.GetNetwork();
        if (network == null) return;

        // Flatten 2D arrays for JSON serialization
        tracker.WeightsInputHidden = Flatten2DArray(network.weightsInputHidden);
        tracker.WeightsHiddenOutput = Flatten2DArray(network.weightsHiddenOutput);
        tracker.InputSize = network.weightsInputHidden.GetLength(0);
        tracker.HiddenSize = network.weightsInputHidden.GetLength(1);
        tracker.BlueValue = network.blueValue;
    }

    /// <summary>
    /// Capture neural network weights from all LIVE cells.
    /// Call this before exporting to include cells that haven't died yet.
    /// </summary>
    public void CaptureLiveCellGenomes()
    {
        int captured = 0;
        foreach (var kvp in _liveTrackers)
        {
            CellBase cell = kvp.Key;
            CellStatsTracker tracker = kvp.Value;

            if (cell == null || cell.cellBrain == null) continue;

            var network = cell.cellBrain.GetNetwork();
            if (network == null) continue;

            // Only capture if not already captured
            if (tracker.WeightsInputHidden == null)
            {
                tracker.WeightsInputHidden = Flatten2DArray(network.weightsInputHidden);
                tracker.WeightsHiddenOutput = Flatten2DArray(network.weightsHiddenOutput);
                tracker.InputSize = network.weightsInputHidden.GetLength(0);
                tracker.HiddenSize = network.weightsInputHidden.GetLength(1);
                tracker.BlueValue = network.blueValue;
                captured++;
            }
        }
        Debug.Log($"[SimulationStatsRecorder] Captured genomes from {captured} live cells");
    }

    /// <summary>
    /// Flatten a 2D array to 1D for JSON serialization.
    /// </summary>
    private float[] Flatten2DArray(float[,] array)
    {
        int rows = array.GetLength(0);
        int cols = array.GetLength(1);
        float[] flat = new float[rows * cols];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                flat[i * cols + j] = array[i, j];
        return flat;
    }

    /// <summary>
    /// Calculate fitness score based on cell type.
    /// Hunters: kills*2 + splits*1.5 + lifespan*0.1
    /// Prey: splits*2 + lifespan*0.5
    /// </summary>
    private float CalculateFitness(CellStatsTracker tracker, float lifespanSeconds)
    {
        if (tracker.Type == "Hunter")
        {
            return (tracker.TotalKills * 2.0f) +
                   (tracker.TotalSplits * 1.5f) +
                   (lifespanSeconds * 0.1f);
        }
        else // Prey
        {
            return (tracker.TotalSplits * 2.0f) +
                   (lifespanSeconds * 0.5f);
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

        // Capture genomes from cells that are still alive
        CaptureLiveCellGenomes();

        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string baseName = $"stats_{timestamp}";

        var summary = BuildSummary();

        // JSON (stats without weights)
        string jsonPath = Path.Combine(folderPath, baseName + ".json");
        string json = JsonUtility.ToJson(summary, true);
        File.WriteAllText(jsonPath, json, Encoding.UTF8);

        // CSV
        string csvPath = Path.Combine(folderPath, baseName + ".csv");
        string csv = BuildCsv(summary);
        File.WriteAllText(csvPath, csv, Encoding.UTF8);

        // Genomes (separate file with neural network weights)
        ExportGenomesToJson(folderPath, baseName, summary);

        Debug.Log($"[SimulationStatsRecorder] Exported stats to: {jsonPath} and {csvPath}");
        return baseName;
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

            // Calculate fitness score
            float fitnessScore = CalculateFitness(tracker, lifespanSeconds);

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
                maxDigest = tracker.MaxDigest,

                // Fitness tracking fields
                totalSplits = tracker.TotalSplits,
                totalKills = tracker.TotalKills,
                firstSplitFrame = tracker.FirstSplitFrame,
                firstKillFrame = tracker.FirstKillFrame,
                fitnessScore = fitnessScore,

                // Position data for pattern analysis
                birthPosX = tracker.BirthPosX,
                birthPosY = tracker.BirthPosY,
                deathPosX = tracker.DeathPosX,
                deathPosY = tracker.DeathPosY,
                lastPosX = tracker.LastPosX,
                lastPosY = tracker.LastPosY,

                // Neural network data
                weightsInputHidden = tracker.WeightsInputHidden,
                weightsHiddenOutput = tracker.WeightsHiddenOutput,
                inputSize = tracker.InputSize,
                hiddenSize = tracker.HiddenSize,
                blueValue = tracker.BlueValue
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

        // Header - includes fitness tracking fields and position data
        sb.AppendLine("Id,Type,Name,BirthFrame,DeathFrame,LifespanFrames,LifespanSeconds,BirthPosX,BirthPosY,DeathPosX,DeathPosY,LastPosX,LastPosY,LastHealth,LastStamina,LastSplit,LastDigest,MaxHealth,MinHealth,MaxStamina,MinStamina,MaxSplit,MaxDigest,TotalSplits,TotalKills,FitnessScore,BlueValue");

        foreach (var c in summary.cells)
        {
            sb.Append(c.id).Append(',');
            sb.Append(EscapeCsv(c.type)).Append(',');
            sb.Append(EscapeCsv(c.name)).Append(',');
            sb.Append(c.birthFrame).Append(',');
            sb.Append(c.deathFrame).Append(',');
            sb.Append(c.lifespanFrames).Append(',');
            sb.Append(c.lifespanSeconds.ToString("F4")).Append(',');
            // Position data
            sb.Append(c.birthPosX.ToString("F4")).Append(',');
            sb.Append(c.birthPosY.ToString("F4")).Append(',');
            sb.Append(c.deathPosX.ToString("F4")).Append(',');
            sb.Append(c.deathPosY.ToString("F4")).Append(',');
            sb.Append(c.lastPosX.ToString("F4")).Append(',');
            sb.Append(c.lastPosY.ToString("F4")).Append(',');
            // Stats
            sb.Append(c.lastHealth.ToString("F4")).Append(',');
            sb.Append(c.lastStamina.ToString("F4")).Append(',');
            sb.Append(c.lastSplit.ToString("F4")).Append(',');
            sb.Append(c.lastDigest.ToString("F4")).Append(',');
            sb.Append(c.maxHealth.ToString("F4")).Append(',');
            sb.Append(c.minHealth.ToString("F4")).Append(',');
            sb.Append(c.maxStamina.ToString("F4")).Append(',');
            sb.Append(c.minStamina.ToString("F4")).Append(',');
            sb.Append(c.maxSplit.ToString("F4")).Append(',');
            sb.Append(c.maxDigest.ToString("F4")).Append(',');
            // New fitness tracking columns
            sb.Append(c.totalSplits).Append(',');
            sb.Append(c.totalKills).Append(',');
            sb.Append(c.fitnessScore.ToString("F2")).Append(',');
            sb.Append(c.blueValue.ToString("F4"));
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

    /// <summary>
    /// Export neural network genomes to a separate JSON file.
    /// Keeps main stats file small while preserving full weight data for respawning.
    /// </summary>
    private void ExportGenomesToJson(string folderPath, string baseName, SimulationStatsSummary summary)
    {
        var genomeData = new GenomeSummary
        {
            totalGenomes = 0,
            genomes = new List<CellGenome>()
        };

        foreach (var cell in summary.cells)
        {
            // Only export cells that have captured weights
            if (cell.weightsInputHidden == null || cell.weightsHiddenOutput == null)
                continue;

            genomeData.genomes.Add(new CellGenome
            {
                cellId = cell.id,
                type = cell.type,
                fitnessScore = cell.fitnessScore,
                inputSize = cell.inputSize,
                hiddenSize = cell.hiddenSize,
                blueValue = cell.blueValue,
                weightsInputHidden = cell.weightsInputHidden,
                weightsHiddenOutput = cell.weightsHiddenOutput
            });
        }

        genomeData.totalGenomes = genomeData.genomes.Count;

        if (genomeData.totalGenomes == 0)
        {
            Debug.LogWarning("[SimulationStatsRecorder] No genomes to export (no cells had captured weights).");
            return;
        }

        string genomePath = Path.Combine(folderPath, baseName.Replace("stats_", "genomes_") + ".json");
        string json = JsonUtility.ToJson(genomeData, true);
        File.WriteAllText(genomePath, json, Encoding.UTF8);
        Debug.Log($"[SimulationStatsRecorder] Exported {genomeData.totalGenomes} genomes to: {genomePath}");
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

        // Position tracking
        public float BirthPosX;
        public float BirthPosY;
        public float DeathPosX;
        public float DeathPosY;
        public float LastPosX;
        public float LastPosY;

        // Fitness tracking fields
        public int TotalSplits = 0;           // Offspring produced
        public int TotalKills = 0;            // Prey killed (hunters only)
        public int FirstSplitFrame = -1;      // Frame of first reproduction
        public int FirstKillFrame = -1;       // Frame of first kill

        // Neural network weights (serialized as flat arrays)
        public float[] WeightsInputHidden;    // Flattened 2D array
        public float[] WeightsHiddenOutput;   // Flattened 2D array
        public int InputSize;                 // For reconstruction
        public int HiddenSize;                // For reconstruction
        public float BlueValue;               // Genome color signature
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

        // Fitness tracking fields
        public int totalSplits;
        public int totalKills;
        public int firstSplitFrame;
        public int firstKillFrame;
        public float fitnessScore;

        // Position data for pattern analysis
        public float birthPosX;
        public float birthPosY;
        public float deathPosX;
        public float deathPosY;
        public float lastPosX;
        public float lastPosY;

        // Neural network data (for genome export)
        public float[] weightsInputHidden;
        public float[] weightsHiddenOutput;
        public int inputSize;
        public int hiddenSize;
        public float blueValue;
    }

    /// <summary>
    /// Genome data for respawning best performers.
    /// Exported to separate genomes_*.json file.
    /// </summary>
    [Serializable]
    public class CellGenome
    {
        public int cellId;
        public string type;
        public float fitnessScore;
        public int inputSize;
        public int hiddenSize;
        public float blueValue;
        public float[] weightsInputHidden;
        public float[] weightsHiddenOutput;
    }

    [Serializable]
    private class GenomeSummary
    {
        public int totalGenomes;
        public List<CellGenome> genomes;
    }

    /// <summary>
    /// Metadata stored in save files for display in menus.
    /// </summary>
    [Serializable]
    public class SaveMetadata
    {
        public string saveName;
        public string dateCreated;
        public int hunterCount;
        public int preyCount;
        public int totalGenomes;
        public float topHunterFitness;
        public float topPreyFitness;
    }

    /// <summary>
    /// Wrapper for genome file with metadata.
    /// </summary>
    [Serializable]
    public class GenomeSaveFile
    {
        public SaveMetadata metadata;
        public List<CellGenome> genomes;
    }

    /// <summary>
    /// Export genomes with a custom save name.
    /// Creates a file like "genomes_MySaveName.json" with metadata for menu display.
    /// </summary>
    /// <param name="folderPath">Folder to save to</param>
    /// <param name="saveName">User-defined name for this save</param>
    /// <returns>Full path to the saved file, or null on failure</returns>
    public string ExportGenomesWithName(string folderPath, string saveName)
    {
        if (string.IsNullOrEmpty(folderPath) || string.IsNullOrEmpty(saveName))
        {
            Debug.LogError("[SimulationStatsRecorder] Folder path or save name is null/empty.");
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
            Debug.LogError($"[SimulationStatsRecorder] Failed to create folder: {ex.Message}");
            return null;
        }

        // Capture genomes from cells that are still alive
        CaptureLiveCellGenomes();

        // Build summary to get all cell data
        var summary = BuildSummary();

        // Build genome list
        var genomes = new List<CellGenome>();
        int hunterCount = 0;
        int preyCount = 0;
        float topHunterFitness = 0f;
        float topPreyFitness = 0f;

        foreach (var cell in summary.cells)
        {
            if (cell.weightsInputHidden == null || cell.weightsHiddenOutput == null)
                continue;

            var genome = new CellGenome
            {
                cellId = cell.id,
                type = cell.type,
                fitnessScore = cell.fitnessScore,
                inputSize = cell.inputSize,
                hiddenSize = cell.hiddenSize,
                blueValue = cell.blueValue,
                weightsInputHidden = cell.weightsInputHidden,
                weightsHiddenOutput = cell.weightsHiddenOutput
            };

            genomes.Add(genome);

            if (cell.type == "Hunter")
            {
                hunterCount++;
                if (cell.fitnessScore > topHunterFitness)
                    topHunterFitness = cell.fitnessScore;
            }
            else if (cell.type == "Prey")
            {
                preyCount++;
                if (cell.fitnessScore > topPreyFitness)
                    topPreyFitness = cell.fitnessScore;
            }
        }

        if (genomes.Count == 0)
        {
            Debug.LogWarning("[SimulationStatsRecorder] No genomes to export.");
            return null;
        }

        // Create save file with metadata
        var saveFile = new GenomeSaveFile
        {
            metadata = new SaveMetadata
            {
                saveName = saveName,
                dateCreated = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                hunterCount = hunterCount,
                preyCount = preyCount,
                totalGenomes = genomes.Count,
                topHunterFitness = topHunterFitness,
                topPreyFitness = topPreyFitness
            },
            genomes = genomes
        };

        // Sanitize save name for filename
        string safeFileName = SanitizeFileName(saveName);
        string filePath = Path.Combine(folderPath, $"genomes_{safeFileName}.json");

        string json = JsonUtility.ToJson(saveFile, true);
        File.WriteAllText(filePath, json, Encoding.UTF8);

        // Detailed save log
        Debug.Log("═══════════════════════════════════════════════════════════");
        Debug.Log("[SimulationStatsRecorder] GAME SAVED");
        Debug.Log("═══════════════════════════════════════════════════════════");
        Debug.Log($"[Save] Name: {saveName}");
        Debug.Log($"[Save] File: {filePath}");
        Debug.Log("───────────────────────────────────────────────────────────");
        Debug.Log($"[Save] Total genomes: {genomes.Count}");
        Debug.Log($"[Save] Hunters: {hunterCount} (best fitness: {topHunterFitness:F2})");
        Debug.Log($"[Save] Prey: {preyCount} (best fitness: {topPreyFitness:F2})");
        Debug.Log("═══════════════════════════════════════════════════════════");

        return filePath;
    }

    /// <summary>
    /// Remove invalid characters from filename.
    /// </summary>
    private string SanitizeFileName(string name)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        foreach (char c in invalid)
        {
            name = name.Replace(c, '_');
        }
        return name;
    }
}

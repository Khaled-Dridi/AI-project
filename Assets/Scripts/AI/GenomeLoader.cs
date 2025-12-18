using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

/// <summary>
/// Utility class for loading and sorting genomes from JSON files.
/// Used to spawn best performers from previous simulations.
/// </summary>
public static class GenomeLoader
{
    /// <summary>
    /// Old format (backward compatibility).
    /// </summary>
    [System.Serializable]
    private class GenomeFileDataOld
    {
        public int totalGenomes;
        public List<SimulationStatsRecorder.CellGenome> genomes;
    }

    /// <summary>
    /// Info about a save file for menu display.
    /// </summary>
    public class SaveFileInfo
    {
        public string FilePath;
        public string SaveName;
        public string DateCreated;
        public int HunterCount;
        public int PreyCount;
        public int TotalGenomes;
        public float TopHunterFitness;
        public float TopPreyFitness;
    }

    /// <summary>
    /// Scan a folder for all genome save files and return their metadata.
    /// </summary>
    /// <param name="folderPath">Folder to scan</param>
    /// <returns>List of save file info, sorted by date (newest first)</returns>
    public static List<SaveFileInfo> GetAllSaves(string folderPath)
    {
        var saves = new List<SaveFileInfo>();

        if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath))
        {
            Debug.LogWarning($"[GenomeLoader] Folder not found: {folderPath}");
            return saves;
        }

        // Find all genome files
        string[] files = Directory.GetFiles(folderPath, "genomes_*.json");

        foreach (string file in files)
        {
            var info = LoadSaveInfo(file);
            if (info != null)
            {
                saves.Add(info);
            }
        }

        // Sort by date (newest first) - files without proper date go to end
        saves.Sort((a, b) => string.Compare(b.DateCreated, a.DateCreated));

        Debug.Log($"[GenomeLoader] Found {saves.Count} save files in {folderPath}");
        return saves;
    }

    /// <summary>
    /// Load just the metadata from a save file (quick, doesn't load all genomes).
    /// </summary>
    public static SaveFileInfo LoadSaveInfo(string filePath)
    {
        if (!File.Exists(filePath))
            return null;

        try
        {
            string json = File.ReadAllText(filePath);

            // Check if it's the new format by looking for "metadata" in JSON
            bool isNewFormat = json.Contains("\"metadata\"");

            if (isNewFormat)
            {
                // New format (with metadata)
                var newFormat = JsonUtility.FromJson<SimulationStatsRecorder.GenomeSaveFile>(json);
                if (newFormat != null && newFormat.metadata != null && !string.IsNullOrEmpty(newFormat.metadata.saveName))
                {
                    Debug.Log($"[GenomeLoader] Read NEW format: {newFormat.metadata.saveName} (H:{newFormat.metadata.hunterCount} P:{newFormat.metadata.preyCount})");
                    return new SaveFileInfo
                    {
                        FilePath = filePath,
                        SaveName = newFormat.metadata.saveName,
                        DateCreated = newFormat.metadata.dateCreated,
                        HunterCount = newFormat.metadata.hunterCount,
                        PreyCount = newFormat.metadata.preyCount,
                        TotalGenomes = newFormat.metadata.totalGenomes,
                        TopHunterFitness = newFormat.metadata.topHunterFitness,
                        TopPreyFitness = newFormat.metadata.topPreyFitness
                    };
                }
            }

            // Old format (no metadata)
            var oldFormat = JsonUtility.FromJson<GenomeFileDataOld>(json);
            if (oldFormat != null && oldFormat.genomes != null && oldFormat.genomes.Count > 0)
            {
                // Extract info from filename and genomes
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                string saveName = fileName.Replace("genomes_", "");

                int hunters = oldFormat.genomes.Count(g => g.type == "Hunter");
                int prey = oldFormat.genomes.Count(g => g.type == "Prey");

                Debug.Log($"[GenomeLoader] Read OLD format: {saveName} (H:{hunters} P:{prey}, Total:{oldFormat.genomes.Count})");

                return new SaveFileInfo
                {
                    FilePath = filePath,
                    SaveName = saveName,
                    DateCreated = File.GetCreationTime(filePath).ToString("yyyy-MM-dd HH:mm:ss"),
                    HunterCount = hunters,
                    PreyCount = prey,
                    TotalGenomes = oldFormat.genomes.Count,
                    TopHunterFitness = oldFormat.genomes.Where(g => g.type == "Hunter").Select(g => g.fitnessScore).DefaultIfEmpty(0).Max(),
                    TopPreyFitness = oldFormat.genomes.Where(g => g.type == "Prey").Select(g => g.fitnessScore).DefaultIfEmpty(0).Max()
                };
            }

            Debug.LogWarning($"[GenomeLoader] Could not parse file: {filePath}");
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"[GenomeLoader] Failed to read save info from {filePath}: {ex.Message}");
        }

        return null;
    }

    /// <summary>
    /// Load genomes from a JSON file (supports both old and new format).
    /// </summary>
    /// <param name="filePath">Full path to genomes_*.json file</param>
    /// <returns>List of genomes, or null if loading failed</returns>
    public static List<SimulationStatsRecorder.CellGenome> LoadGenomes(string filePath)
    {
        if (string.IsNullOrEmpty(filePath))
        {
            Debug.LogError("[GenomeLoader] File path is null or empty");
            return null;
        }

        if (!File.Exists(filePath))
        {
            Debug.LogError($"[GenomeLoader] File not found: {filePath}");
            return null;
        }

        try
        {
            string json = File.ReadAllText(filePath);

            // Try new format first (with metadata wrapper)
            var newFormat = JsonUtility.FromJson<SimulationStatsRecorder.GenomeSaveFile>(json);
            if (newFormat != null && newFormat.genomes != null && newFormat.genomes.Count > 0)
            {
                Debug.Log($"[GenomeLoader] Loaded {newFormat.genomes.Count} genomes from {Path.GetFileName(filePath)} (new format)");
                return newFormat.genomes;
            }

            // Try old format (no metadata)
            var oldFormat = JsonUtility.FromJson<GenomeFileDataOld>(json);
            if (oldFormat != null && oldFormat.genomes != null)
            {
                Debug.Log($"[GenomeLoader] Loaded {oldFormat.genomes.Count} genomes from {Path.GetFileName(filePath)} (old format)");
                return oldFormat.genomes;
            }

            Debug.LogError("[GenomeLoader] Failed to parse genome file - invalid format");
            return null;
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[GenomeLoader] Error reading genome file: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Get top N hunters sorted by fitness score (highest first).
    /// </summary>
    public static List<SimulationStatsRecorder.CellGenome> GetTopHunters(
        List<SimulationStatsRecorder.CellGenome> genomes, int count)
    {
        if (genomes == null) return new List<SimulationStatsRecorder.CellGenome>();

        var topHunters = genomes
            .Where(g => g.type == "Hunter")
            .OrderByDescending(g => g.fitnessScore)
            .Take(count)
            .ToList();

        if (topHunters.Count > 0)
        {
            Debug.Log($"[GenomeLoader] Top hunter fitness: {topHunters[0].fitnessScore:F2}, " +
                      $"Lowest selected: {topHunters[topHunters.Count - 1].fitnessScore:F2}");
        }

        return topHunters;
    }

    /// <summary>
    /// Get top N prey sorted by fitness score (highest first).
    /// </summary>
    public static List<SimulationStatsRecorder.CellGenome> GetTopPrey(
        List<SimulationStatsRecorder.CellGenome> genomes, int count)
    {
        if (genomes == null) return new List<SimulationStatsRecorder.CellGenome>();

        var topPrey = genomes
            .Where(g => g.type == "Prey")
            .OrderByDescending(g => g.fitnessScore)
            .Take(count)
            .ToList();

        if (topPrey.Count > 0)
        {
            Debug.Log($"[GenomeLoader] Top prey fitness: {topPrey[0].fitnessScore:F2}, " +
                      $"Lowest selected: {topPrey[topPrey.Count - 1].fitnessScore:F2}");
        }

        return topPrey;
    }
}

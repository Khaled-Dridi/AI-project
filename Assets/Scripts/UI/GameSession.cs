using UnityEngine;

/// <summary>
/// Static class that holds session data between scenes.
/// Set before loading the simulation scene.
/// </summary>
public static class GameSession
{
    /// <summary>
    /// If true, load from saved genomes. If false, start with random genomes.
    /// </summary>
    public static bool LoadFromSave = false;

    /// <summary>
    /// Path to the genome file to load (only used if LoadFromSave is true).
    /// </summary>
    public static string GenomeFilePath = "";

    /// <summary>
    /// Number of top hunters to spawn from save.
    /// </summary>
    public static int TopHunterCount = 50;

    /// <summary>
    /// Number of top prey to spawn from save.
    /// </summary>
    public static int TopPreyCount = 150;

    /// <summary>
    /// Whether to apply mutations to loaded genomes.
    /// </summary>
    public static bool MutateLoadedGenomes = true;

    /// <summary>
    /// Current scenario selection (A1_Baseline or A2_Stamina).
    /// </summary>
    public static ScenarioSettings.Scenario CurrentScenario = ScenarioSettings.Scenario.A1_Baseline;

    /// <summary>
    /// Reset to default values (new game).
    /// </summary>
    public static void ResetToNewGame()
    {
        LoadFromSave = false;
        GenomeFilePath = "";
        // Scenario is preserved - user can set it in menu
    }

    /// <summary>
    /// Set up for loading from a save file.
    /// </summary>
    public static void SetupLoadGame(string genomePath, int hunterCount = 50, int preyCount = 150, bool mutate = true)
    {
        LoadFromSave = true;
        GenomeFilePath = genomePath;
        TopHunterCount = hunterCount;
        TopPreyCount = preyCount;
        MutateLoadedGenomes = mutate;
    }

    /// <summary>
    /// Set the current scenario for the simulation.
    /// </summary>
    public static void SetScenario(ScenarioSettings.Scenario scenario)
    {
        CurrentScenario = scenario;
        Debug.Log($"[GameSession] Scenario set to: {scenario}");
    }

    /// <summary>
    /// Set the current scenario from dropdown index.
    /// 0 = A1_Baseline, 1 = A2_Stamina
    /// </summary>
    public static void SetScenarioFromIndex(int index)
    {
        CurrentScenario = (ScenarioSettings.Scenario)index;
        Debug.Log($"[GameSession] Scenario set to: {CurrentScenario} (index {index})");
    }
}

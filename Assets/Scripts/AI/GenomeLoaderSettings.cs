using UnityEngine;

/// <summary>
/// Settings for loading genomes from previous simulations.
/// Create via Assets > Create > AI > Genome Loader Settings
/// </summary>
[CreateAssetMenu(fileName = "GenomeLoaderSettings", menuName = "AI/Genome Loader Settings")]
public class GenomeLoaderSettings : ScriptableObject
{
    [Header("Genome Source")]
    [Tooltip("Path to genomes_*.json file from previous simulation")]
    public string genomesFilePath = "";

    [Header("Spawn Settings")]
    [Tooltip("If true, spawn from loaded genomes. If false, spawn random.")]
    public bool spawnFromGenomes = false;

    [Tooltip("Number of top hunters to spawn (sorted by fitness)")]
    public int topHunterCount = 50;

    [Tooltip("Number of top prey to spawn (sorted by fitness)")]
    public int topPreyCount = 150;

    [Tooltip("Apply mutations to loaded genomes (for continued evolution)")]
    public bool mutateLoadedGenomes = false;
}

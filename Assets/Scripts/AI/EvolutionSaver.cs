using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Linq;

public class EvolutionSaver : MonoBehaviour
{
    [Header("Save Settings")]
    public int topSurvivorsToSave = 10;
    public string saveFileName = "best_genomes.json";
    
    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus) // When pausing/stopping the game
        {
            SaveBestGenomes();
        }
    }
    
    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) // When losing focus (stopping game)
        {
            SaveBestGenomes();
        }
    }
    
    void SaveBestGenomes()
    {
        List<Genome> bestGenomes = GetTopSurvivors();
        
        if (bestGenomes.Count > 0)
        {
            GenomeCollection collection = new GenomeCollection { genomes = bestGenomes };
            string json = JsonUtility.ToJson(collection, true);
            string filePath = Application.persistentDataPath + "/" + saveFileName;
            File.WriteAllText(filePath, json);
            
            Debug.Log($"Saved {bestGenomes.Count} best genomes to {filePath}");
        }
    }
    
    List<Genome> GetTopSurvivors()
    {
        List<Genome> allGenomes = new List<Genome>();
        
        // Get all hunter genomes
        foreach (GameObject hunter in CellsManager.Instance.hunterCells)
        {
            if (hunter != null)
            {
                CellHunter hunterCell = hunter.GetComponent<CellHunter>();
                if (hunterCell?.cellBrain?.GetGenome() != null)
                {
                    allGenomes.Add(hunterCell.cellBrain.GetGenome());
                }
            }
        }
        
        // Get all prey genomes
        foreach (GameObject prey in CellsManager.Instance.preyCells)
        {
            if (prey != null)
            {
                CellPrey preyCell = prey.GetComponent<CellPrey>();
                if (preyCell?.cellBrain?.GetGenome() != null)
                {
                    allGenomes.Add(preyCell.cellBrain.GetGenome());
                }
            }
        }
        
        // Sort by fitness (survival time) and take top performers
        return allGenomes
            .OrderByDescending(g => g.fitness)
            .Take(topSurvivorsToSave)
            .ToList();
    }
    
    void Start()
    {
        // Temporarily disabled to test basic spawning
        // LoadBestGenomes();
    }
    
    void LoadBestGenomes()
    {
        string filePath = Application.persistentDataPath + "/" + saveFileName;
        
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            GenomeCollection collection = JsonUtility.FromJson<GenomeCollection>(json);
            
            if (collection?.genomes != null && collection.genomes.Count > 0)
            {
                ApplyLoadedGenomes(collection.genomes);
                Debug.Log($"Loaded {collection.genomes.Count} saved genomes");
            }
            else
            {
                Debug.Log("No valid genomes in save file - spawning random population");
                CellsManager.Instance.SpawnInitialPopulation();
            }
        }
        else
        {
            Debug.Log("No saved genomes found - starting with random population");
            CellsManager.Instance.SpawnInitialPopulation();
        }
    }
    
    void ApplyLoadedGenomes(List<Genome> loadedGenomes)
    {
        // Separate hunter and prey genomes (assuming mixed saved genomes)
        // For now, spawn saved genomes as the type they were saved as
        
        int huntersToSpawn = Mathf.Min(loadedGenomes.Count / 2, CellsManager.Instance.initialHunterCells);
        int preysToSpawn = Mathf.Min(loadedGenomes.Count - huntersToSpawn, CellsManager.Instance.initialPreyCells);
        
        // Spawn hunters with saved genomes
        for (int i = 0; i < huntersToSpawn; i++)
        {
            Vector2 spawnPos = new Vector2(Random.Range(-20f, 20f), Random.Range(-20f, 20f));
            GameObject hunter = Object.Instantiate(CellsManager.Instance.cellHunterPrefab.gameObject, spawnPos, Quaternion.identity);
            
            CellHunter hunterCell = hunter.GetComponent<CellHunter>();
            if (hunterCell?.cellBrain != null)
            {
                hunterCell.cellBrain.InitializeWithGenome(loadedGenomes[i]);
            }
            
            CellsManager.Instance.AddCell(hunterCell);
        }
        
        // Spawn prey with saved genomes
        for (int i = 0; i < preysToSpawn; i++)
        {
            Vector2 spawnPos = new Vector2(Random.Range(-20f, 20f), Random.Range(-20f, 20f));
            GameObject prey = Object.Instantiate(CellsManager.Instance.cellPreyPrefab.gameObject, spawnPos, Quaternion.identity);
            
            CellPrey preyCell = prey.GetComponent<CellPrey>();
            if (preyCell?.cellBrain != null)
            {
                preyCell.cellBrain.InitializeWithGenome(loadedGenomes[huntersToSpawn + i]);
            }
            
            CellsManager.Instance.AddCell(preyCell);
        }
        
        Debug.Log($"Spawned {huntersToSpawn} elite hunters and {preysToSpawn} elite prey from saved genomes");
        
        // Spawn remaining random cells to fill population
        SpawnRemainingRandomCells(huntersToSpawn, preysToSpawn);
    }
    
    void SpawnRemainingRandomCells(int eliteHunters, int elitePrey)
    {
        int remainingHunters = CellsManager.Instance.initialHunterCells - eliteHunters;
        int remainingPrey = CellsManager.Instance.initialPreyCells - elitePrey;
        
        // Spawn remaining hunters with random brains
        for (int i = 0; i < remainingHunters; i++)
        {
            Vector2 spawnPos = new Vector2(Random.Range(-20f, 20f), Random.Range(-20f, 20f));
            GameObject hunter = Object.Instantiate(CellsManager.Instance.cellHunterPrefab.gameObject, spawnPos, Quaternion.identity);
            CellsManager.Instance.AddCell(hunter.GetComponent<CellHunter>());
        }
        
        // Spawn remaining prey with random brains
        for (int i = 0; i < remainingPrey; i++)
        {
            Vector2 spawnPos = new Vector2(Random.Range(-20f, 20f), Random.Range(-20f, 20f));
            GameObject prey = Object.Instantiate(CellsManager.Instance.cellPreyPrefab.gameObject, spawnPos, Quaternion.identity);
            CellsManager.Instance.AddCell(prey.GetComponent<CellPrey>());
        }
        
        Debug.Log($"Spawned {remainingHunters} random hunters and {remainingPrey} random prey to complete population");
    }
}

[System.Serializable]
public class GenomeCollection
{
    public List<Genome> genomes;
}
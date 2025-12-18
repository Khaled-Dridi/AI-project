using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Controls the main menu UI.
/// Handles New Game, Load Game, and save file selection.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Shared path settings (same as used by ReplayRecorder)")]
    public ReplayPathSettings pathSettings;

    [Tooltip("Name of the simulation scene to load")]
    public string simulationSceneName = "SampleScene";

    [Header("Spawn Settings")]
    [Tooltip("Number of top hunters to spawn when loading")]
    public int topHunterCount = 50;

    [Tooltip("Number of top prey to spawn when loading")]
    public int topPreyCount = 150;

    [Tooltip("Apply mutations to loaded genomes")]
    public bool mutateLoadedGenomes = true;

    [Header("UI References")]
    [Tooltip("The main menu panel (New Game / Load Game buttons)")]
    public GameObject mainMenuPanel;

    [Tooltip("The load game panel (shows list of saves)")]
    public GameObject loadGamePanel;

    [Tooltip("Container for save file buttons (should have VerticalLayoutGroup)")]
    public Transform saveListContainer;

    [Tooltip("Prefab for save file entry button")]
    public GameObject saveEntryPrefab;

    [Tooltip("Text to show when no saves found")]
    public TextMeshProUGUI noSavesText;

    // Cached save list
    private List<GenomeLoader.SaveFileInfo> saves = new List<GenomeLoader.SaveFileInfo>();

    void Start()
    {
        // Start with main menu visible, load panel hidden
        ShowMainMenu();
    }

    /// <summary>
    /// Called when "New Game" button is clicked.
    /// </summary>
    public void OnNewGameClicked()
    {
        Debug.Log("[MainMenu] Starting new game with random genomes");

        // Set up GameSession for new game
        GameSession.ResetToNewGame();

        // Load simulation scene
        SceneManager.LoadScene(simulationSceneName);
    }

    /// <summary>
    /// Called when "Load Game" button is clicked.
    /// Shows the save list panel.
    /// </summary>
    public void OnLoadGameClicked()
    {
        ShowLoadGamePanel();
        RefreshSaveList();
    }

    /// <summary>
    /// Called when "Back" button is clicked in load game panel.
    /// </summary>
    public void OnBackClicked()
    {
        ShowMainMenu();
    }

    /// <summary>
    /// Called when a save file is selected from the list.
    /// </summary>
    public void OnSaveSelected(string filePath)
    {
        Debug.Log($"[MainMenu] Loading save: {filePath}");

        // Set up GameSession for loading
        GameSession.SetupLoadGame(
            filePath,
            topHunterCount,
            topPreyCount,
            mutateLoadedGenomes
        );

        // Load simulation scene
        SceneManager.LoadScene(simulationSceneName);
    }

    /// <summary>
    /// Refresh the list of available saves.
    /// </summary>
    public void RefreshSaveList()
    {
        // Clear existing entries
        foreach (Transform child in saveListContainer)
        {
            Destroy(child.gameObject);
        }

        // Get save folder path
        string folderPath = pathSettings != null ? pathSettings.baseFolderPath : "";

        if (string.IsNullOrEmpty(folderPath))
        {
            Debug.LogWarning("[MainMenu] No save folder path configured in ReplayPathSettings");
            ShowNoSavesMessage("No save folder configured.\nSet path in ReplayPathSettings asset.");
            return;
        }

        // Scan for saves
        saves = GenomeLoader.GetAllSaves(folderPath);

        if (saves.Count == 0)
        {
            ShowNoSavesMessage("No saved games found.\nPlay a simulation and save it first!");
            return;
        }

        // Hide "no saves" message
        if (noSavesText != null)
            noSavesText.gameObject.SetActive(false);

        // Create UI entries for each save
        foreach (var save in saves)
        {
            CreateSaveEntry(save);
        }
    }

    /// <summary>
    /// Create a UI entry for a save file.
    /// </summary>
    private void CreateSaveEntry(GenomeLoader.SaveFileInfo save)
    {
        if (saveEntryPrefab == null || saveListContainer == null)
        {
            Debug.LogError("[MainMenu] saveEntryPrefab or saveListContainer not assigned!");
            return;
        }

        GameObject entry = Instantiate(saveEntryPrefab, saveListContainer);

        // Find and set text components
        var texts = entry.GetComponentsInChildren<TextMeshProUGUI>();
        foreach (var text in texts)
        {
            if (text.gameObject.name.Contains("Name") || text.gameObject.name.Contains("Title"))
            {
                text.text = save.SaveName;
            }
            else if (text.gameObject.name.Contains("Date"))
            {
                text.text = save.DateCreated;
            }
            else if (text.gameObject.name.Contains("Info") || text.gameObject.name.Contains("Details"))
            {
                text.text = $"Hunters: {save.HunterCount} | Prey: {save.PreyCount}";
            }
        }

        // If only one text component, show combined info
        if (texts.Length == 1)
        {
            texts[0].text = $"{save.SaveName}\n<size=80%>{save.DateCreated}\nHunters: {save.HunterCount} | Prey: {save.PreyCount}</size>";
        }

        // Set up button click
        var button = entry.GetComponent<Button>();
        if (button != null)
        {
            string filePath = save.FilePath; // Capture for closure
            button.onClick.AddListener(() => OnSaveSelected(filePath));
        }
    }

    private void ShowMainMenu()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
        if (loadGamePanel != null)
            loadGamePanel.SetActive(false);
    }

    private void ShowLoadGamePanel()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
        if (loadGamePanel != null)
            loadGamePanel.SetActive(true);
    }

    private void ShowNoSavesMessage(string message)
    {
        if (noSavesText != null)
        {
            noSavesText.text = message;
            noSavesText.gameObject.SetActive(true);
        }
    }
}

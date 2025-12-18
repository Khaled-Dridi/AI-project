using System.IO;
using TMPro;
using UnityEngine;

/// <summary>
/// Controls the in-simulation UI (buttons, labels, etc.) for the main simulation scene.
/// Provides buttons to start a new simulation with random weights or with brains
/// loaded from a JSON file path entered by the user.
/// </summary>
public class SimulationUIController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject simulationControlsPanel;

    [Header("References")]
    [Tooltip("Reference to the SimulationControl component handling simulation logic.")]
    public SimulationControl simulationControl;

    [Header("Best Brain Input")]
    [Tooltip("Input field where the user pastes the full path to the *_brain.json file.")]
    public TMP_InputField bestBrainsPathInput;

    [Header("Toggle Settings")]
    [Tooltip("Key used to toggle the simulation controls panel visibility.")]
    public KeyCode toggleKey = KeyCode.P;

    private bool _panelVisible = true;

    private void Start()
    {
        // Show the controls panel when entering the simulation scene
        SetPanelVisible(true);
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            SetPanelVisible(!_panelVisible);
        }
    }

    private void SetPanelVisible(bool visible)
    {
        _panelVisible = visible;

        if (simulationControlsPanel != null)
        {
            simulationControlsPanel.SetActive(visible);
        }
    }

    /// <summary>
    /// Button handler: start a new simulation using random weights.
    /// </summary>
    public void OnClickStartRandomSimulation()
    {
        if (simulationControl == null)
        {
            Debug.LogError("[SimulationUIController] SimulationControl reference is not set.");
            return;
        }

        simulationControl.StartNewSimulation();

        // Hide panel after starting the simulation
        SetPanelVisible(false);
    }

    /// <summary>
    /// Button handler: start a new simulation using brains loaded from the JSON
    /// file path entered in the input field.
    /// The input can include quotes like "C:/folder/file_brain.json"; they will be stripped.
    /// </summary>
    public void OnClickStartSimulationWithBestBrains()
    {
        if (simulationControl == null)
        {
            Debug.LogError("[SimulationUIController] SimulationControl reference is not set.");
            return;
        }

        if (bestBrainsPathInput == null)
        {
            Debug.LogError("[SimulationUIController] Best brains path input field is not assigned.");
            return;
        }

        string rawPath = bestBrainsPathInput.text;
        if (string.IsNullOrWhiteSpace(rawPath))
        {
            Debug.LogError("[SimulationUIController] Best brains path is empty. Please paste a *_brain.json path.");
            return;
        }

        // Trim whitespace and surrounding quotes ("path" or 'path')
        string cleanedPath = rawPath.Trim().Trim('"', '\'');

        string folder = Path.GetDirectoryName(cleanedPath);
        string fileName = Path.GetFileName(cleanedPath);

        if (string.IsNullOrEmpty(folder) || string.IsNullOrEmpty(fileName))
        {
            Debug.LogError($"[SimulationUIController] Invalid best brains path: '{rawPath}'.");
            return;
        }

        if (!File.Exists(cleanedPath))
        {
            Debug.LogError($"[SimulationUIController] Best brains file does not exist at path: '{cleanedPath}'.");
            return;
        }

        // Configure SimulationControl to use this folder and file name
        simulationControl.exportFolderPath = folder;
        simulationControl.bestBrainsFileName = fileName;

        // Start simulation using the specified best brains JSON
        simulationControl.StartSimulationFromBestBrains();

        // Hide panel after starting the simulation
        SetPanelVisible(false);

        // Clear the input field so the previous path is not left behind
        bestBrainsPathInput.text = string.Empty;

        Debug.Log("[SimulationUIController] Started simulation with best brains successfully.");
    }
}

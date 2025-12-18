using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Simple scene-switcher menu that can be toggled with a key (default: M).
/// Hook the public methods to UI buttons to load the desired scene.
/// </summary>
public class ChangeSceneUI : MonoBehaviour
{
	[Header("Menu Root")]
	[Tooltip("Root GameObject of the menu UI (e.g. a Panel). It will be enabled/disabled when toggling the menu.")]
	public GameObject menuRoot;

	[Header("Toggle Settings")]
	[Tooltip("Key used to toggle the menu visibility.")]
	public KeyCode toggleKey = KeyCode.M;

	[Header("Scene Names")]
	[Tooltip("Name of the simulation scene as it appears in Build Settings.")]
	public string simulationSceneName;

	[Tooltip("Name of the replay player scene as it appears in Build Settings.")]
	public string replaySceneName;

	[Tooltip("Name of the analysis/exporter scene as it appears in Build Settings.")]
	public string analysisSceneName;

	private bool _isMenuVisible = false;

	private void Start()
	{
		// Hide menu on start unless explicitly left visible in the scene
		SetMenuVisible(false);
	}

	private void Update()
	{
		if (Input.GetKeyDown(toggleKey))
		{
			ToggleMenu();
		}
	}

	private void ToggleMenu()
	{
		SetMenuVisible(!_isMenuVisible);
	}

	private void SetMenuVisible(bool visible)
	{
		_isMenuVisible = visible;

		if (menuRoot != null)
		{
			menuRoot.SetActive(visible);
		}
	}

	// ==================== Button Handlers ====================

	public void LoadSimulationScene()
	{
		if (!string.IsNullOrEmpty(simulationSceneName))
		{
			SceneManager.LoadScene(simulationSceneName);
		}
		else
		{
			Debug.LogError("[ChangeSceneUI] Simulation scene name is not set in the inspector.");
		}
	}

	public void LoadReplayScene()
	{
		if (!string.IsNullOrEmpty(replaySceneName))
		{
			SceneManager.LoadScene(replaySceneName);
		}
		else
		{
			Debug.LogError("[ChangeSceneUI] Replay scene name is not set in the inspector.");
		}
	}

	public void LoadAnalysisScene()
	{
		if (!string.IsNullOrEmpty(analysisSceneName))
		{
			SceneManager.LoadScene(analysisSceneName);
		}
		else
		{
			Debug.LogError("[ChangeSceneUI] Analysis scene name is not set in the inspector.");
		}
	}
}

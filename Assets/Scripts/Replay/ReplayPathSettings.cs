using UnityEngine;

/// <summary>
/// ScriptableObject holding a shared base folder path for replay
/// recording and exports, so you only set it once.
/// </summary>
[CreateAssetMenu(menuName = "AI/Replay Path Settings", fileName = "ReplayPathSettings")]
public class ReplayPathSettings : ScriptableObject
{
    [Tooltip("Base folder path used by ReplayRecorder and exporters (e.g. D:/unity Replay Ai)")]
    public string baseFolderPath = string.Empty;
}

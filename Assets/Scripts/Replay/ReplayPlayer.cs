using System;
using System.Collections.Generic;
using System.IO;
using System.Collections;
using UnityEngine;

/// <summary>
/// Simple replay player that reads a replay file produced by ReplayRecorder
/// and visualizes cell movement using provided hunter/prey prefabs.
/// Attach this in a separate replay scene or disable AI on the prefabs.
/// </summary>
public class ReplayPlayer : MonoBehaviour
{
    [Header("Replay Source")]
    [Tooltip("Full file path to the replay created by ReplayRecorder.")]
    public string replayFilePath = string.Empty;

    [Header("Visual Prefabs")]
    public GameObject hunterVisualPrefab;
    public GameObject preyVisualPrefab;

    [Header("Playback Settings")]
    [Tooltip("If true, playback starts automatically on Start.")]
    public bool autoPlayOnStart = false;

    private float _deltaTime;
    private int _stepsPerFrame = 1;
    private BinaryReader _reader;
    private FileStream _fileStream;
    private bool _isPlaying = false;

    // Map replay cell IDs to spawned visual GameObjects
    private readonly Dictionary<int, GameObject> _idToVisual = new Dictionary<int, GameObject>(1024);
    private readonly HashSet<int> _aliveThisFrame = new HashSet<int>();

    private const string FileMagicV2 = "CELL_REPLAY_V2";
    private const string FileMagicV3 = "CELL_REPLAY_V3";

    private void Start()
    {
        if (autoPlayOnStart && !string.IsNullOrEmpty(replayFilePath))
        {
            PlayReplay(replayFilePath);
        }
    }

    private void OnDestroy()
    {
        StopReplayInternal();
    }

    public void PlayReplay(string filePath)
    {
        if (_isPlaying)
        {
            Debug.LogWarning("[ReplayPlayer] Replay already playing.");
            return;
        }

        if (!File.Exists(filePath))
        {
            Debug.LogError($"[ReplayPlayer] Replay file does not exist: {filePath}");
            return;
        }

        try
        {
            _fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            _reader = new BinaryReader(_fileStream);

            // Read and validate header
            string magic = _reader.ReadString();
            if (magic != FileMagicV3 && magic != FileMagicV2)
            {
                Debug.LogError($"[ReplayPlayer] Invalid replay file magic: {magic}");
                StopReplayInternal();
                return;
            }

            _deltaTime = _reader.ReadSingle();
            
            // V3 format includes stepsPerFrame, V2 defaults to 1
            if (magic == FileMagicV3)
            {
                _stepsPerFrame = _reader.ReadInt32();
                Debug.Log($"[ReplayPlayer] Replay recorded at {_stepsPerFrame}x speed");
            }
            else
            {
                _stepsPerFrame = 1;
                Debug.Log("[ReplayPlayer] V2 replay format, assuming 1x speed");
            }
            
            _isPlaying = true;

            StartCoroutine(PlayCoroutine());
        }
        catch (Exception ex)
        {
            Debug.LogError($"[ReplayPlayer] Failed to start replay: {ex.Message}");
            StopReplayInternal();
        }
    }

    private IEnumerator PlayCoroutine()
    {
        while (_isPlaying && _reader != null && _fileStream != null && _fileStream.Position < _fileStream.Length)
        {
            // Read one frame
            int frameIndex;
            int cellCount;

            try
            {
                frameIndex = _reader.ReadInt32();
                cellCount = _reader.ReadInt32();
            }
            catch (EndOfStreamException)
            {
                break;
            }

            _aliveThisFrame.Clear();

            for (int i = 0; i < cellCount; i++)
            {
                int id = _reader.ReadInt32();
                byte type = _reader.ReadByte();

                float posX = _reader.ReadSingle();
                float posY = _reader.ReadSingle();
                float rotZ = _reader.ReadSingle();

                float stamina = _reader.ReadSingle();
                float health = _reader.ReadSingle();
                float split = _reader.ReadSingle();

                float digestion = _reader.ReadSingle();
                bool isDigesting = _reader.ReadBoolean();

                // AI-related data (currently not used for playback visuals,
                // but consumed by analysis/export tools): rotation, speed, active rays.
                float aiRotation = _reader.ReadSingle();
                float aiSpeed = _reader.ReadSingle();
                int activeRays = _reader.ReadInt32();

                _aliveThisFrame.Add(id);

                GameObject visual = GetOrCreateVisual(id, type);
                if (visual != null)
                {
                    visual.transform.position = new Vector3(posX, posY, 0f);
                    visual.transform.rotation = Quaternion.Euler(0f, 0f, rotZ);
                }
            }

            // Hide visuals that are no longer present this frame (dead cells)
            foreach (var kvp in _idToVisual)
            {
                int id = kvp.Key;
                GameObject go = kvp.Value;
                if (go == null) { continue; }

                bool shouldBeActive = _aliveThisFrame.Contains(id);
                if (go.activeSelf != shouldBeActive)
                {
                    go.SetActive(shouldBeActive);
                }
            }

            // Wait adjusted for recording speed
            // If recorded at Nx speed, each frame represents N simulation steps
            // So we wait deltaTime * stepsPerFrame to match real simulation time
            float waitTime = _deltaTime * _stepsPerFrame;
            if (waitTime > 0f)
            {
                yield return new WaitForSecondsRealtime(waitTime);
            }
            else
            {
                yield return null;
            }
        }

        StopReplayInternal();
    }

    private GameObject GetOrCreateVisual(int id, byte type)
    {
        if (_idToVisual.TryGetValue(id, out GameObject existing) && existing != null)
        {
            if (!existing.activeSelf)
            {
                existing.SetActive(true);
            }
            return existing;
        }

        GameObject prefab = null;
        if (type == 1)
        {
            prefab = hunterVisualPrefab;
        }
        else
        {
            prefab = preyVisualPrefab;
        }

        if (prefab == null)
        {
            Debug.LogWarning($"[ReplayPlayer] No prefab assigned for type {type}. Skipping visual.");
            return null;
        }

        GameObject instance = Instantiate(prefab, Vector3.zero, Quaternion.identity);
        _idToVisual[id] = instance;
        return instance;
    }

    private void StopReplayInternal()
    {
        _isPlaying = false;

        if (_reader != null)
        {
            _reader.Close();
            _reader = null;
        }

        if (_fileStream != null)
        {
            _fileStream.Close();
            _fileStream = null;
        }
    }
}

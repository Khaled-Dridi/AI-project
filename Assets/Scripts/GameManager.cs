using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public UnityAction OnUpdate;
    public UnityAction OnFixedUpdate;
    [SerializeField, Min(0)] private int fixedUpdateRate;
    [SerializeField] private float deltaTime = 1f / 60f;
    public static float DeltaTime => Instance.deltaTime;
    private int _fixedUpdateCounter = 0;
    
    [Header("Speed Control")]
    [Tooltip("Number of simulation steps to run per frame. Higher = faster simulation.")]
    [Range(1, 10)]
    public int stepsPerFrame = 1;

    void Awake()
    {
        Instance = this;
        Physics2D.simulationMode = SimulationMode2D.Script;
        Time.timeScale = 0;
        Physics2D.Simulate(Time.fixedDeltaTime);
        StartCoroutine(LifecycleAsync());
    }
    
    void Update()
    {
        // Speed controls: 1-6 keys
        if (Input.GetKeyDown(KeyCode.Alpha1)) stepsPerFrame = 1;
        if (Input.GetKeyDown(KeyCode.Alpha2)) stepsPerFrame = 2;
        if (Input.GetKeyDown(KeyCode.Alpha3)) stepsPerFrame = 3;
        if (Input.GetKeyDown(KeyCode.Alpha4)) stepsPerFrame = 4;
        if (Input.GetKeyDown(KeyCode.Alpha5)) stepsPerFrame = 6;
        if (Input.GetKeyDown(KeyCode.Alpha6)) stepsPerFrame = 8;
    }

    private IEnumerator LifecycleAsync()
    {
        while (true)
        {
            // Run multiple simulation steps per frame for speedup
            for (int step = 0; step < stepsPerFrame; step++)
            {
                OnUpdate?.Invoke();
                // After all entities updated, record frames for replay and stats (if enabled)
                ReplayRecorder.Instance?.RecordFrame();
                SimulationStatsRecorder.Instance?.RecordFrame();
                _fixedUpdateCounter = (_fixedUpdateCounter + 1) % fixedUpdateRate;
                if (_fixedUpdateCounter == 0)
                {
                    OnFixedUpdate?.Invoke();
                    Physics2D.Simulate(Time.fixedDeltaTime);
                }
            }
            yield return null;
        }
    }
}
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

    void Awake()
    {
        Instance = this;
        Physics2D.simulationMode = SimulationMode2D.Script;
        Time.timeScale = 0;
        Physics2D.Simulate(Time.fixedDeltaTime);
        StartCoroutine(LifecycleAsync());
    }

    private IEnumerator LifecycleAsync()
    {
        while (true)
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
            yield return null;
        }
    }
}
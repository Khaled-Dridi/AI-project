using UnityEngine;
using UnityEngine.Events;

public class RecordingManager : MonoBehaviour, IEntity
{
    public UnityEvent GatherData;

    public void Update()
    {
        GatherData?.Invoke();
    }
}
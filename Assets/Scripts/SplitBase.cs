using UnityEngine;

public abstract class SplitBase : MonoBehaviour
{
    public int maxSplits = 2;
    public float currentSplits;
    public bool CanSplit()
    {
        return currentSplits < maxSplits;
    }
    public abstract void PerformSplit();
    public void ResetSplits()
    {
        currentSplits = 0;
    }
    public abstract void IncreaseSplit();
}

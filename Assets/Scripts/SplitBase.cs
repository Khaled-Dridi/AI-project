using UnityEngine;

/// <summary>
/// 
/// </summary>
[System.Serializable]
public abstract class SplitBase
{
    public int maxSplits = 2;
    public float currentSplits;
    public bool CanSplit()
    {
        return currentSplits < maxSplits;
    }
    /// <summary>
    /// Method to perform the split action.
    /// </summary>
    public abstract void PerformSplit();
    public void ResetSplits()
    {
        currentSplits = 0;
    }
    public abstract void IncreaseSplit();
}

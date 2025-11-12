using UnityEngine;

/// <summary>
/// 
/// </summary>
[System.Serializable]
public abstract class SplitBase
{
    public int maxSplits = 2;
    public float currentSplits;
    public void InitializeSplit()
    {
        currentSplits = 0;
    }
    public bool CanSplit()
    {
        return currentSplits < maxSplits;
    }
    public void ResetSplits()
    {
        currentSplits = 0;
    }
    /// <summary>
    /// Method to perform the split action.
    /// </summary>
    public abstract void PerformSplit();
    /// <summary>
    /// method to increase the split count and check for splitting.
    /// </summary>
    public abstract void IncreaseSplit();
}

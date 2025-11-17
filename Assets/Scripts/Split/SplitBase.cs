using UnityEngine;

/// <summary>
/// 
/// </summary>
[System.Serializable]
public abstract class SplitBase
{
    public int maxSplit = 100;
    public float currentSplit;
    
    public void InitializeSplit()
    {
        currentSplit = 0;
    }
    public bool CanSplit()
    {
        return currentSplit >= maxSplit;
    }
    public void ResetSplit()
    {
        currentSplit = 0;
    }
    /// <summary>
    /// Method to perform the split action.
    /// </summary>
    public abstract void PerformSplit();
    /// <summary>
    /// method to increase the split count and check for splitting.
    /// </summary>
    public abstract void IncreaseSplit();
    
    /// <summary>
    /// Set parent cell reference for AI inheritance
    /// </summary>
    public abstract void SetParentCell(MonoBehaviour parent);
}

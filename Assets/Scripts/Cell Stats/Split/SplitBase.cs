using UnityEngine;

/// <summary>
/// 
/// </summary>
public abstract class SplitBase : CellStat
{
    public void InitializeSplit()
    {
       Value = 0;
    }
    public bool CanSplit()
    {
        return Value >= Cap;
    }
    public void ResetSplit()
    {
        Value = 0;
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

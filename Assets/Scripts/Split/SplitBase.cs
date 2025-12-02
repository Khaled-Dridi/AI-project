using UnityEngine;

/// <summary>
/// 
/// </summary>
public abstract class SplitBase : CellStat
{
    public int maxSplit = 100;
    public float currentSplit;
    public void InitializeSplit()
    {
        currentSplit = 0;
         Cap = maxSplit;
        Value = currentSplit;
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
    /// Triggers evolutionary reproduction through CellsManager
    /// </summary>
    protected void TriggerEvolution()
    {
        CellBase parentCell = GetComponent<CellBase>();
        if (parentCell != null && CellsManager.Instance != null)
        {
            CellsManager.Instance.SpawnOffspring(parentCell);
        }
    }
}

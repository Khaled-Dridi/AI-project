using UnityEngine;
[System.Serializable]
public class SplitHunter : SplitBase
{
    public int splitAdder = 1;
    public override void IncreaseSplit()
    {
        currentSplits += splitAdder;
        if (CanSplit())
        {
            PerformSplit();
        }
    }

    public override void PerformSplit()
    {
        Debug.Log("Performing split! hunter cell.");
        throw new System.NotImplementedException();
    }
}
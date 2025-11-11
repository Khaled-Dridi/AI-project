using UnityEngine;
[System.Serializable]
public class SplitHunter : SplitBase
{
    public int splitAdder = 1;
    public override void IncreaseSplit()
    {
        currentSplits += splitAdder;
    }

    public override void PerformSplit()
    {
        throw new System.NotImplementedException();
    }
}
using UnityEngine;
[System.Serializable]
public class SplitHunter : SplitBase
{
    [Range(0f, 1f)]
    public float splitAdderPercentage = 0.5f;
    public override void IncreaseSplit()
    {
        currentSplit+=maxSplit*splitAdderPercentage;
        if (CanSplit())
        {
            PerformSplit();
        }
    }

    public override void PerformSplit()
    {
        Debug.Log("Hunter cell reproducing with evolved neural network!");
        TriggerEvolution();
        ResetSplit();
    }
}
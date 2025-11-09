using UnityEngine;
public class SplitPrey : SplitBase
{
    [Range(0f, 1f)]
    public float splitIncreaseRate = 0.2f;
    public override void IncreaseSplit()
    {
        currentSplits += splitIncreaseRate * Time.deltaTime;
        currentSplits = Mathf.Clamp(currentSplits, 0, maxSplits);
    }

    public override void PerformSplit()
    {
        throw new System.NotImplementedException();
    }
    void Update()
    {
        if (!CanSplit())
        {
            IncreaseSplit();
        }
        else
        {
            // Logic to perform split can be added here
        }
    }
}
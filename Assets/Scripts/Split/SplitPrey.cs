using UnityEngine;
[System.Serializable]
public class SplitPrey : SplitBase
{
    [Range(0f, 1f)]
    public float splitIncreaseRate = 0.2f;
    public override void IncreaseSplit()
    {
        currentSplit += (splitIncreaseRate*maxSplit) * Time.deltaTime;
        currentSplit = Mathf.Clamp(currentSplit, 0, maxSplit);
    }

    public override void PerformSplit()
    {
        Debug.Log("Prey cell reproducing with evolved neural network!");
        TriggerEvolution();
        ResetSplit();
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
using UnityEngine;
[System.Serializable]
public class SplitPrey : SplitBase
{
    [Range(0f, 1f)]
    public float splitIncreaseRate = 0.2f;
    public override void IncreaseSplit()
    {
        Value += (splitIncreaseRate*Cap) * Time.deltaTime;
        Value = Mathf.Clamp(Value, 0, Cap);
    }

    public override void PerformSplit()
    {
        Debug.Log("Prey cell is splitting!");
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
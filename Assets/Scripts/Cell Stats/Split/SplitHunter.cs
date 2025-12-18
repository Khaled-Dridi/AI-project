using UnityEngine;

[System.Serializable]
public class SplitHunter : SplitBase
{
    [Header("Hunter Split Settings")]
    [Range(0f, 1f)]
    [Tooltip("How much the split bar fills when eating (percentage of cap).")]
    public float splitAdderPercentage = 0.5f;

    public override void IncreaseSplit()
    {
        // Hunter split increases when eating (called from CellHunter.Eat())
        Value += Cap * splitAdderPercentage;
        Value = Mathf.Clamp(Value, 0, Cap);
        
        // Check if ready to split
        if (CanSplit())
        {
            PerformSplit();
        }
    }

    public override void PerformSplit()
    {
        // Check population limit before spawning
        if (CellsManager.Instance != null && !CellsManager.Instance.CanHunterReproduce())
        {
            // Population limit reached - don't spawn but keep split value
            return;
        }

        // Spawn offspring with inherited brain
        GameObject offspring = SpawnOffspring();

        if (offspring != null)
        {
            Debug.Log($"[SplitHunter] {gameObject.name} reproduced! Offspring has mutated brain.");
        }

        // Reset split progress
        ResetSplit();
    }
}
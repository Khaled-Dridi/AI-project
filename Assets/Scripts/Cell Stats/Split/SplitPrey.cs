using UnityEngine;

[System.Serializable]
public class SplitPrey : SplitBase
{
    [Header("Prey Split Settings")]
    [Range(0f, 1f)]
    [Tooltip("How fast the split bar fills (percentage of cap per second).")]
    public float splitIncreaseRate = 0.2f;

    public override void IncreaseSplit()
    {
        Value += (splitIncreaseRate * Cap) * GameManager.DeltaTime;
        Value = Mathf.Clamp(Value, 0, Cap);
    }

    public override void PerformSplit()
    {
        // Check population limit before spawning
        if (CellsManager.Instance != null && !CellsManager.Instance.CanPreyReproduce())
        {
            // Population limit reached - don't spawn but keep split value
            // This creates pressure: prey ready to reproduce but can't
            return;
        }

        // Spawn offspring with inherited brain
        GameObject offspring = SpawnOffspring();

        if (offspring != null)
        {
            Debug.Log($"[SplitPrey] {gameObject.name} reproduced! Offspring has mutated brain.");
        }

        // Reset split progress
        ResetSplit();
    }
}
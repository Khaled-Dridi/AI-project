using UnityEngine;
[System.Serializable]
public class SplitPrey : SplitBase
{
    [Range(0f, 1f)]
    public float splitIncreaseRate = 0.2f;
    
    // Reference to the parent cell for AI inheritance
    private CellBase<StaminaPrey, SplitPrey> parentCell;
    
    public override void SetParentCell(MonoBehaviour parent)
    {
        parentCell = parent as CellBase<StaminaPrey, SplitPrey>;
    }
    
    public override void IncreaseSplit()
    {
        currentSplit += (splitIncreaseRate*maxSplit) * Time.fixedDeltaTime;
        currentSplit = Mathf.Clamp(currentSplit, 0, maxSplit);
    }

    public override void PerformSplit()
    {
        Debug.Log("Prey cell is splitting!");
        
        // Spawn offspring with mutated AI
        if (parentCell != null && parentCell.cellBrain != null)
        {
            SpawnOffspring();
        }
        
        ResetSplit();
    }
    
    private void SpawnOffspring()
    {
        // Spawn new prey cell near parent
        Vector2 spawnPos = (Vector2)parentCell.transform.position + Random.insideUnitCircle * 2f;
        CellPrey offspring = Object.Instantiate(CellsManager.Instance.cellPreyPrefab, spawnPos, Quaternion.identity);
        
        // Pass parent's AI genome to offspring (with mutation)
        if (offspring != null && offspring.cellBrain != null)
        {
            Genome parentGenome = parentCell.cellBrain.GetGenome();
            offspring.cellBrain.Initialize(offspring.cellRayCast, offspring.cellMovement, offspring.cellRotation, parentGenome);
        }
        
        // Add to CellsManager
        CellsManager.Instance.AddCell(offspring);
    }
}
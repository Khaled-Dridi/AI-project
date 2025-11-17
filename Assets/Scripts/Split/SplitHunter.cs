using UnityEngine;
[System.Serializable]
public class SplitHunter : SplitBase
{
    [Range(0f, 1f)]
    public float splitAdderPercentage = 0.5f;
    
    // Reference to the parent cell for AI inheritance
    private CellBase<StaminaHunter, SplitHunter> parentCell;
    
    public override void SetParentCell(MonoBehaviour parent)
    {
        parentCell = parent as CellBase<StaminaHunter, SplitHunter>;
    }
    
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
        Debug.Log("Hunter cell is splitting!");
        
        // Attempt reproduction through the evolution manager
        var cellsManager = CellsManager.Instance;
        if (cellsManager != null && parentCell != null)
        {
            GameObject offspring = cellsManager.AttemptReproduction(parentCell.gameObject, true); // true = hunter
            if (offspring != null)
            {
                Debug.Log($"Hunter successfully created offspring! Generation: {cellsManager.GetCellGeneration(offspring)}");
            }
        }
        
        ResetSplit();
    }
    
    private void SpawnOffspring()
    {
        // Spawn new hunter cell near parent
        Vector2 spawnPos = (Vector2)parentCell.transform.position + Random.insideUnitCircle * 2f;
        GameObject offspring = Object.Instantiate(CellsManager.Instance.cellHunterPrefab.gameObject, spawnPos, Quaternion.identity);
        
        // Pass parent's AI genome to offspring (with mutation)
        CellHunter offspringCell = offspring.GetComponent<CellHunter>();
        if (offspringCell != null && offspringCell.cellBrain != null)
        {
            Genome parentGenome = parentCell.cellBrain.GetGenome();
            offspringCell.cellBrain.Initialize(offspringCell.cellRayCast, offspringCell.cellMovement, offspringCell.cellRotation, parentGenome);
        }
        
        // Add to CellsManager
        CellsManager.Instance.AddCell(offspringCell);
    }
}
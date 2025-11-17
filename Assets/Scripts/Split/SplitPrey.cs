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
        currentSplit += (splitIncreaseRate*maxSplit) * Time.deltaTime;
        currentSplit = Mathf.Clamp(currentSplit, 0, maxSplit);
    }

    public override void PerformSplit()
    {
        Debug.Log("Prey cell is splitting!");
        
        // Attempt reproduction through the evolution manager
        var cellsManager = CellsManager.Instance;
        if (cellsManager != null && parentCell != null)
        {
            GameObject offspring = cellsManager.AttemptReproduction(parentCell.gameObject, false); // false = prey
            if (offspring != null)
            {
                Debug.Log($"Prey successfully created offspring! Generation: {cellsManager.GetCellGeneration(offspring)}");
            }
        }
        
        ResetSplit();
    }
    
    private void SpawnOffspring()
    {
        // Spawn new prey cell near parent
        Vector2 spawnPos = (Vector2)parentCell.transform.position + Random.insideUnitCircle * 2f;
        GameObject offspring = Object.Instantiate(CellsManager.Instance.cellPreyPrefab.gameObject, spawnPos, Quaternion.identity);
        
        // Pass parent's AI genome to offspring (with mutation)
        CellPrey offspringCell = offspring.GetComponent<CellPrey>();
        if (offspringCell != null && offspringCell.cellBrain != null)
        {
            Genome parentGenome = parentCell.cellBrain.GetGenome();
            offspringCell.cellBrain.Initialize(offspringCell.cellRayCast, offspringCell.cellMovement, offspringCell.cellRotation, parentGenome);
        }
        
        // Add to CellsManager
        CellsManager.Instance.AddCell(offspringCell);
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
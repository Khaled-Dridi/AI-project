using UnityEngine;

public class CellStatsChecker : MonoBehaviour
{
    [SerializeField] private LayerMask cellLayer; // Set this in inspector to only detect cell layers
    public StatBar healthBar;
    public StatBar staminaBar;
    public StatBar splitBar;
    public StatBar digestionBar;
    private void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left mouse button
        {
            CheckCellAtMousePosition();
        }
    }

    private void CheckCellAtMousePosition()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // Try multiple detection methods
        Collider2D hit = Physics2D.OverlapPoint(mousePos, cellLayer);

        if (hit == null)
        {
            // Fallback: Use a small circle overlap
            hit = Physics2D.OverlapCircle(mousePos, 0.1f, cellLayer);
        }

        if (hit != null)
        {
            CellBase cell = hit.GetComponent<CellBase>();
            if (cell != null)
            {
                DebugCellStats(cell);
            }
            else
            {
                Debug.Log($"Hit {hit.name} but no CellBase component found");
            }
        }
        else
        {
            Debug.Log("No cell detected at mouse position");
        }
    }

    private void DebugCellStats(CellBase cell)
    {
        // Update Stat Bars
        healthBar.Initialize(cell.health.maxHealth,cell.health.currentHealth);
        staminaBar.Initialize(cell.stamina.maxStamina,cell.stamina.currentStamina);
        splitBar.Initialize(cell.split.maxSplit,cell.split.currentSplit);
        if (cell is CellHunter hunter)
        {
            digestionBar.Initialize(hunter.digestion.maxDigestion, hunter.digestion.currentDigestion);
        }
    }
}
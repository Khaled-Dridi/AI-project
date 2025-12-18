using UnityEngine;

public class CellStatsChecker : MonoBehaviour, IEntity
{
    [SerializeField] private LayerMask cellLayer; // Set this in inspector to only detect cell layers
    public StatBar healthBar;
    public StatBar staminaBar;
    public StatBar splitBar;
    public StatBar digestionBar;

    void Start()
    {
        IEntity.InitEntity(this);
    }

    void OnDestroy()
    {
        IEntity.CleanUp(this);
    }

    public void OnUpdate()
    {
        if (Input.GetMouseButtonDown(0)) // Left mouse button
        {
            Debug.Log("[CellStatsChecker] Mouse click detected!");
            CheckCellAtMousePosition();
        }
    }

    private void CheckCellAtMousePosition()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Debug.Log($"[CellStatsChecker] Checking at world pos: {mousePos}, cellLayer mask: {cellLayer.value}");

        // Try multiple detection methods
        Collider2D hit = Physics2D.OverlapPoint(mousePos, cellLayer);

        if (hit == null)
        {
            // Fallback: Use a small circle overlap
            hit = Physics2D.OverlapCircle(mousePos, 0.5f, cellLayer);
            Debug.Log($"[CellStatsChecker] OverlapPoint missed, trying OverlapCircle: {(hit != null ? hit.name : "null")}");
        }

        if (hit != null)
        {
            CellBase cell = hit.GetComponent<CellBase>();
            if (cell != null)
            {
                Debug.Log($"[CellStatsChecker] Found cell: {cell.gameObject.name}");
                DebugCellStats(cell);
            }
            else
            {
                Debug.Log($"Hit {hit.name} but no CellBase component found");
            }
        }
        else
        {
            Debug.Log($"[CellStatsChecker] No cell detected at mouse position. Try clicking directly on a cell.");
        }
    }

    private void DebugCellStats(CellBase cell)
    {
        // Update Stat Bars
        healthBar.Initialize(cell.health);
        staminaBar.Initialize(cell.stamina);
        splitBar.Initialize(cell.split);
        if (cell is CellHunter hunter)
        {
            digestionBar.gameObject.SetActive(true);  
            digestionBar.Initialize(hunter.digestion);
        }else
        {
            digestionBar.gameObject.SetActive(false);
        }
    }
}
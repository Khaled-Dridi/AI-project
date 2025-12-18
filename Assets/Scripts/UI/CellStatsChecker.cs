using UnityEngine;

public class CellStatsChecker : MonoBehaviour, IEntity
{
    [Header("Detection")]
    [SerializeField] private LayerMask cellLayer; // Set this in inspector to only detect cell layers

    [Header("UI References")]
    [Tooltip("Root panel that contains the stat bars. It will be shown/hidden when selecting cells.")]
    public GameObject statsPanelRoot;

    public StatBar healthBar;
    public StatBar staminaBar;
    public StatBar splitBar;
    public StatBar digestionBar;

    // Currently selected cell and its visuals (for highlight)
    private CellBase _selectedCell;
    private CellVisuals _selectedVisuals;

    private void Start()
    {
        // Register with GameManager so OnUpdate is called from the custom simulation loop
        IEntity.InitEntity(this);

        // Hide the stats panel until a cell is selected
        if (statsPanelRoot != null)
        {
            statsPanelRoot.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        // Unregister from GameManager to avoid dangling delegates
        IEntity.CleanUp(this);
    }
    public void OnUpdate()
    {
        // If we had a selected cell and it died/destroyed, hide the panel and clear highlight
        if (_selectedCell == null)
        {
            // Clear any lingering highlight and ensure panel is hidden
            ClearSelectionAndHidePanel();
        }
        else if (_selectedCell.health == null || _selectedCell.health.Value <= 0)
        {
            ClearSelectionAndHidePanel();
        }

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
                HighlightSelectedCell(cell);
                DebugCellStats(cell);
            }
            // If we hit something without a CellBase, just ignore it silently.
        }
    }

    private void HighlightSelectedCell(CellBase cell)
    {
        // Clear previous selection highlight
        if (_selectedVisuals != null)
        {
            _selectedVisuals.SetHighlighted(false);
        }

        _selectedCell = cell;
        _selectedVisuals = cell.GetComponent<CellVisuals>();

        if (_selectedVisuals != null)
        {
            _selectedVisuals.SetHighlighted(true);
        }
    }

    private void DebugCellStats(CellBase cell)
    {
        // Show stats panel when a cell is selected
        if (statsPanelRoot != null)
        {
            statsPanelRoot.SetActive(true);
        }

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

    private void ClearSelectionAndHidePanel()
    {
        if (_selectedVisuals != null)
        {
            _selectedVisuals.SetHighlighted(false);
            _selectedVisuals = null;
        }

        _selectedCell = null;

        if (statsPanelRoot != null)
        {
            statsPanelRoot.SetActive(false);
        }
    }
}
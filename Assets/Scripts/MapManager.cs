using UnityEngine;
using System.Collections.Generic;

public class MapManager : MonoBehaviour
{
    public static MapManager Instance;
    public GameObject mapBounds;
    private BoxCollider2D box;

    private void Awake()
    {
        Instance = this;
        box = GetComponent<BoxCollider2D>();
    }

    private void FixedUpdate()
    {
        // Robust fallback: Check positions manually every frame
        // This fixes issues where OnTriggerExit2D fails (e.g. fast movement, physics sleep, or spawn outside)
        if (box == null || CellsManager.Instance == null) return;

        Bounds b = box.bounds;
        
        CheckAndWrapList(CellsManager.Instance.hunterCells, b);
        CheckAndWrapList(CellsManager.Instance.preyCells, b);
    }

    private void CheckAndWrapList(List<GameObject> cells, Bounds b)
    {
        for (int i = 0; i < cells.Count; i++)
        {
            if (cells[i] == null) continue;
            WrapPosition(cells[i].transform, b);
        }
    }

    private void WrapPosition(Transform t, Bounds b)
    {
        Vector3 pos = t.position;
        bool wrapped = false;

        // Wrap horizontally
        if (pos.x < b.min.x)
        {
            pos.x = b.max.x; // Move to right edge
            wrapped = true;
        }
        else if (pos.x > b.max.x)
        {
            pos.x = b.min.x; // Move to left edge
            wrapped = true;
        }

        // Wrap vertically
        if (pos.y < b.min.y)
        {
            pos.y = b.max.y; // Move to top edge
            wrapped = true;
        }
        else if (pos.y > b.max.y)
        {
            pos.y = b.min.y; // Move to bottom edge
            wrapped = true;
        }

        if (wrapped)
        {
            t.position = pos;
        }
    }

    // Keep OnTriggerExit2D as a backup or for other objects
    private void OnTriggerExit2D(Collider2D other)
    {
        if (box == null) return;
        WrapPosition(other.transform, box.bounds);
    }
}

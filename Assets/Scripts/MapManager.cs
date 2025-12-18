using UnityEngine;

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
    private void OnTriggerExit2D(Collider2D other)
    {
        Bounds b = box.bounds;
        Vector3 pos = other.transform.position;
        bool wrapped = false;

        // Wrap horizontally
        if (pos.x < b.min.x)
        {
            pos.x = b.max.x;
            wrapped = true;
        }
        else if (pos.x > b.max.x)
        {
            pos.x = b.min.x;
            wrapped = true;
        }

        // Wrap vertically
        if (pos.y < b.min.y)
        {
            pos.y = b.max.y;
            wrapped = true;
        }
        else if (pos.y > b.max.y)
        {
            pos.y = b.min.y;
            wrapped = true;
        }

        if (wrapped)
        {
            other.transform.position = pos;
        }
    }
}

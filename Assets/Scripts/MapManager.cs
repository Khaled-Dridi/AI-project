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
        Vector2 pos = other.transform.position;

        float distLeft = Mathf.Abs(pos.x - b.min.x);
        float distRight = Mathf.Abs(pos.x - b.max.x);
        float distBottom = Mathf.Abs(pos.y - b.min.y);
        float distTop = Mathf.Abs(pos.y - b.max.y);

        // Find smallest distance → that is the exit side
        float smallest = Mathf.Min(distLeft, distRight, distBottom, distTop);

        if (smallest == distLeft)
        {
            Debug.Log($"{other.name} exited LEFT side");
            OnExitLeft(other);
        }
        else if (smallest == distRight)
        {
            Debug.Log($"{other.name} exited RIGHT side");
            OnExitRight(other);
        }
        else if (smallest == distTop)
        {
            Debug.Log($"{other.name} exited TOP side");
            OnExitTop(other);
        }
        else if (smallest == distBottom)
        {
            Debug.Log($"{other.name} exited BOTTOM side");
            OnExitBottom(other);
        }
    }

    // Wrap to opposite side
    protected virtual void OnExitLeft(Collider2D other)
    {
        Vector3 pos = other.transform.position;
        pos.x = box.bounds.max.x;
        other.transform.position = pos;
    }
    
    protected virtual void OnExitRight(Collider2D other)
    {
        Vector3 pos = other.transform.position;
        pos.x = box.bounds.min.x;
        other.transform.position = pos;
    }
    
    protected virtual void OnExitTop(Collider2D other)
    {
        Vector3 pos = other.transform.position;
        pos.y = box.bounds.min.y;
        other.transform.position = pos;
    }
    
    protected virtual void OnExitBottom(Collider2D other)
    {
        Vector3 pos = other.transform.position;
        pos.y = box.bounds.max.y;
        other.transform.position = pos;
    }
}

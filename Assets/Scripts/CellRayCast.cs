using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CellRayCast : MonoBehaviour
{
    [Header("Ray Settings")]
    [Range(1, 360)] public float fovAngle = 90f;     // total cone angle
    public int rayCount = 10;                        // number of rays within the cone
    public float rayLength = 5f;                     // how far rays go
    public LayerMask enemyLayer;
    private UnityEvent<GameObject> OnCellAttack = new UnityEvent<GameObject>();
    Dictionary<Collider2D, int> hitCounts = new Dictionary<Collider2D, int>();
    public void InitializeRayCast(UnityEvent<GameObject> OnCellAttackEvent)
    {
        OnCellAttack = OnCellAttackEvent;
    }
    void Update()
    {
        DrawFovRays();
    }
    public Dictionary<Collider2D, int> GetHitCounts()
    {
        return hitCounts;
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & enemyLayer.value) != 0)
        {
            OnCellAttack.Invoke(collision.gameObject);
        }
    }

    void OnDrawGizmosSelected()
    {
      DrawFovRays();  
    }
    
    // AI Integration: Get normalized distances for neural network
    public float[] GetRayDistances()
    {
        float[] distances = new float[rayCount];
        
        if (rayCount < 2) rayCount = 2;
        float halfFov = fovAngle / 2f;
        float angleStep = fovAngle / (rayCount - 1);
        float startAngle = -halfFov;

        for (int i = 0; i < rayCount; i++)
        {
            float angle = startAngle + (angleStep * i);
            Vector2 rayDirection = (Quaternion.Euler(0, 0, angle) * transform.up).normalized;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, rayDirection, rayLength, enemyLayer);

            if (hit.collider != null)
            {
                // Normalize distance: 1.0 = very close, 0.0 = max range
                distances[i] = 1.0f - (hit.distance / rayLength);
            }
            else
            {
                distances[i] = 0.0f; // No detection
            }
        }
        
        return distances;
    }
    
    // Enhanced AI input with object type encoding
    public float[] GetAIInputs()
    {
        float[] inputs = new float[rayCount * 2]; // Distance + type for each ray
        
        if (rayCount < 2) rayCount = 2;
        float halfFov = fovAngle / 2f;
        float angleStep = fovAngle / (rayCount - 1);
        float startAngle = -halfFov;

        for (int i = 0; i < rayCount; i++)
        {
            float angle = startAngle + (angleStep * i);
            Vector2 rayDirection = (Quaternion.Euler(0, 0, angle) * transform.up).normalized;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, rayDirection, rayLength, enemyLayer);

            float distance = 0f;
            float objectType = 0f;
            
            if (hit.collider != null)
            {
                distance = 1.0f - (hit.distance / rayLength);
                objectType = GetObjectTypeEncoding(hit);
            }
            
            inputs[i * 2] = distance;
            inputs[i * 2 + 1] = objectType;
        }
        
        return inputs;
    }
    
    private float GetObjectTypeEncoding(RaycastHit2D hit)
    {
        if (!hit.collider) return 0f;
        
        // Encode different object types for AI
        if (hit.collider.GetComponent<CellHunter>() != null)
        {
            // If this cell is also a hunter, it's an ally (positive)
            // If this cell is prey, it's an enemy (negative)
            return gameObject.GetComponent<CellHunter>() != null ? 0.5f : -1f;
        }
        else if (hit.collider.GetComponent<CellPrey>() != null)
        {
            // If this cell is prey, it's an ally (positive)
            // If this cell is hunter, it's food (very positive)
            return gameObject.GetComponent<CellPrey>() != null ? 0.5f : 1f;
        }
        
        return -0.5f; // Unknown obstacle
    }

    void DrawFovRays()
    {
        if (rayCount < 2) rayCount = 2;

        float halfFov = fovAngle / 2f;
        float angleStep = fovAngle / (rayCount - 1);
        float startAngle = -halfFov;

        for (int i = 0; i < rayCount; i++)
        {
            float angle = startAngle + (angleStep * i);
            Vector2 rayDirection = (Quaternion.Euler(0, 0, angle) * transform.up).normalized;

            RaycastHit2D hit = Physics2D.Raycast(transform.position, rayDirection, rayLength, enemyLayer);

            if (hit.collider != null)
            {
                Debug.DrawLine(transform.position, hit.point, Color.red);
                if (hitCounts.ContainsKey(hit.collider))
                {
                    hitCounts[hit.collider]++;
                }
                else
                {
                    hitCounts[hit.collider] = 1;
                }
                // Optionally log or trigger AI
                // Debug.Log($"{name} detected {hit.collider.name}");
            }
            else
            {
                Debug.DrawRay(transform.position, rayDirection * rayLength, Color.green);
            }
        }
    }
}

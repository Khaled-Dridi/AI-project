using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CellRayCast : MonoBehaviour, IEntity
{
    [Header("Ray Settings")]
    [Range(1, 360)] public float fovAngle = 90f;     // total cone angle
    public int rayCount = 10;                        // number of rays within the cone
    public float rayLength = 5f;                     // how far rays go
    public LayerMask enemyLayer;

    [Header("Debug")] 
    [Tooltip("If true, draws rays in the editor/game view. Turn off to save FPS.")]
    public bool showDebugRays = true;
    private UnityEvent<GameObject> OnCellAttack = new UnityEvent<GameObject>();
    Dictionary<Collider2D, int> hitCounts = new Dictionary<Collider2D, int>();
    private Vector2[] rayDirections;
    private bool directionsCached = false;

    // Cache for neural network inputs (avoids allocation each frame)
    private float[] neuralInputs;

    public void InitializeRayCast(UnityEvent<GameObject> OnCellAttackEvent)
    {
        OnCellAttack = OnCellAttackEvent;
    }

    public void OnUpdate()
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
        if (showDebugRays)
        {
            DrawFovRaysForEditor();
        }
    }

    void CacheRayDirections()
    {
        if (rayCount < 2) rayCount = 2;

        rayDirections = new Vector2[rayCount];
        float halfFov = fovAngle / 2f;
        float angleStep = fovAngle / (rayCount - 1);
        float startAngle = -halfFov;

        for (int i = 0; i < rayCount; i++)
        {
            float angle = startAngle + (angleStep * i);
            rayDirections[i] = (Quaternion.Euler(0, 0, angle) * Vector2.up).normalized;
        }
        directionsCached = true;
    }

    // Separate method for editor visualization that doesn't use caching
    void DrawFovRaysForEditor()
    {
        if (rayCount < 2) return;

        float halfFov = fovAngle / 2f;
        float angleStep = fovAngle / (rayCount - 1);
        float startAngle = -halfFov;

        for (int i = 0; i < rayCount; i++)
        {
            float angle = startAngle + (angleStep * i);
            Vector2 direction = (Quaternion.Euler(0, 0, angle) * Vector2.up).normalized;
            Vector2 worldDirection = transform.TransformDirection(direction);

            // In editor, just draw the rays without raycasting
            Gizmos.color = Color.green;
            Gizmos.DrawRay(transform.position, worldDirection * rayLength);
        }
    }

    void DrawFovRays()
    {
        if (!directionsCached)
            CacheRayDirections();

        // Initialize neural inputs array if needed
        if (neuralInputs == null || neuralInputs.Length != rayCount)
        {
            neuralInputs = new float[rayCount];
        }

        // Clear previous frame's hit counts
        hitCounts.Clear();

        for (int i = 0; i < rayCount; i++)
        {
            Vector2 worldDirection = transform.TransformDirection(rayDirections[i]);
            RaycastHit2D hit = Physics2D.Raycast(transform.position, worldDirection, rayLength, enemyLayer);

            if (hit.collider != null)
            {
                if (showDebugRays)
                {
                    Debug.DrawLine(transform.position, hit.point, Color.red);
                }
                
                // Neural input: 1.0 = enemy detected
                neuralInputs[i] = 1f;
                
                if (hitCounts.ContainsKey(hit.collider))
                {
                    hitCounts[hit.collider]++;
                }
                else
                {
                    hitCounts[hit.collider] = 1;
                }
            }
            else
            {
                if (showDebugRays)
                {
                    Debug.DrawRay(transform.position, worldDirection * rayLength, Color.green);
                }
                
                // Neural input: 0.0 = nothing detected
                neuralInputs[i] = 0f;
            }
        }
    }

    /// <summary>
    /// Get ray detection data formatted for neural network input.
    /// Returns an array of floats where:
    /// - 1.0 = enemy detected in this ray direction
    /// - 0.0 = nothing detected
    /// Array is ordered from leftmost ray (index 0) to rightmost ray (index rayCount-1)
    /// </summary>
    /// <returns>Array of binary detection values (length = rayCount)</returns>
    public float[] GetNeuralInputs()
    {
        if (neuralInputs == null)
        {
            neuralInputs = new float[rayCount];
        }
        return neuralInputs;
    }

    /// <summary>
    /// Get the number of rays currently detecting an enemy.
    /// Useful for debugging and understanding threat level.
    /// </summary>
    public int GetActiveRayCount()
    {
        if (neuralInputs == null) return 0;
        
        int count = 0;
        for (int i = 0; i < neuralInputs.Length; i++)
        {
            if (neuralInputs[i] > 0.5f) count++;
        }
        return count;
    }

    /// <summary>
    /// Get the number of rays this cell uses.
    /// </summary>
    public int GetRayCount()
    {
        return rayCount;
    }
    
    /// <summary>
    /// Get neural inputs combined with extra inputs (for scenarios like A2).
    /// </summary>
    /// <param name="extraInputs">Additional inputs to append (e.g., stamina). Can be null or empty.</param>
    /// <returns>Combined array: [ray0, ray1, ..., rayN, extra0, extra1, ...]</returns>
    public float[] GetNeuralInputsWithExtras(float[] extraInputs)
    {
        float[] rays = GetNeuralInputs();
        
        // If no extras, just return rays
        if (extraInputs == null || extraInputs.Length == 0)
        {
            return rays;
        }
        
        // Combine rays + extras
        float[] combined = new float[rays.Length + extraInputs.Length];
        
        for (int i = 0; i < rays.Length; i++)
        {
            combined[i] = rays[i];
        }
        
        for (int i = 0; i < extraInputs.Length; i++)
        {
            combined[rays.Length + i] = extraInputs[i];
        }
        
        return combined;
    }
}

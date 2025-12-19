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
    
    [Header("Social Awareness (A3 Scenario)")]
    [Tooltip("Layer for detecting allies (same species). Used in A3 scenario.")]
    public LayerMask allyLayer;
    
    // Current ray encoding mode (set by CellBrain based on scenario)
    private bool useSocialEncoding = false;
    
    private UnityEvent<GameObject> OnCellAttack = new UnityEvent<GameObject>();
    Dictionary<Collider2D, int> hitCounts = new Dictionary<Collider2D, int>();
    private Vector2[] rayDirections;
    private bool directionsCached = false;

    // Cache for neural network inputs (avoids allocation each frame)
    private float[] neuralInputs;

    void Start()
    {
        // Subscribe to GameManager events so OnUpdate gets called
        IEntity.InitEntity(this);
    }

    void OnDestroy()
    {
        // Unsubscribe from GameManager events
        IEntity.CleanUp(this);
    }

    public void InitializeRayCast(UnityEvent<GameObject> OnCellAttackEvent)
    {
        OnCellAttack = OnCellAttackEvent;
    }

    /// <summary>
    /// Enable social encoding mode for A3 scenario.
    /// When enabled, rays return: -1 = ally, 0 = nothing, 1 = enemy
    /// </summary>
    public void SetSocialEncoding(bool enabled)
    {
        useSocialEncoding = enabled;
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
        DrawFovRaysForEditor();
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

        // Combine layers for A3 social encoding (detect both enemies and allies)
        LayerMask detectLayers = useSocialEncoding ? (enemyLayer | allyLayer) : enemyLayer;

        for (int i = 0; i < rayCount; i++)
        {
            Vector2 worldDirection = transform.TransformDirection(rayDirections[i]);
            RaycastHit2D hit = Physics2D.Raycast(transform.position, worldDirection, rayLength, detectLayers);

            if (hit.collider != null)
            {
                // Determine if hit is enemy or ally
                bool isEnemy = ((1 << hit.collider.gameObject.layer) & enemyLayer.value) != 0;
                bool isAlly = ((1 << hit.collider.gameObject.layer) & allyLayer.value) != 0;

                if (isEnemy)
                {
                    Debug.DrawLine(transform.position, hit.point, Color.red);
                    neuralInputs[i] = 1f;  // Enemy = 1
                    
                    // Track enemy hits for attack system
                    if (hitCounts.ContainsKey(hit.collider))
                        hitCounts[hit.collider]++;
                    else
                        hitCounts[hit.collider] = 1;
                }
                else if (isAlly && useSocialEncoding)
                {
                    Debug.DrawLine(transform.position, hit.point, Color.cyan);
                    neuralInputs[i] = -1f;  // Ally = -1 (only in A3)
                }
                else
                {
                    Debug.DrawRay(transform.position, worldDirection * rayLength, Color.green);
                    neuralInputs[i] = 0f;
                }
            }
            else
            {
                Debug.DrawRay(transform.position, worldDirection * rayLength, Color.green);
                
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
}

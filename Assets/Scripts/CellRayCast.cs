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
    
    public void InitializeRayCast(UnityEvent<GameObject> OnCellAttackEvent)
    {
        OnCellAttack = OnCellAttackEvent;
    }
    
    // Perform raycasts on-demand and return binary hit detection (0 = hit, 1 = clear)
    public float[] GetRayHits()
    {
        if (rayCount < 2) rayCount = 2;

        float[] rayHits = new float[rayCount];
        float halfFov = fovAngle / 2f;
        float angleStep = fovAngle / (rayCount - 1);
        float startAngle = -halfFov;

        for (int i = 0; i < rayCount; i++)
        {
            float angle = startAngle + (angleStep * i);
            Vector2 rayDirection = (Quaternion.Euler(0, 0, angle) * transform.up).normalized;

            RaycastHit2D hit = Physics2D.Raycast(transform.position, rayDirection, rayLength, enemyLayer);

            rayHits[i] = (hit.collider != null) ? 0.0f : 1.0f;
        }
        
        return rayHits;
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
            }
            else
            {
                Debug.DrawRay(transform.position, rayDirection * rayLength, Color.green);
            }
        }
    }
}

using UnityEngine;

public enum FovType
{
    Cone,
    Circle
}

public class CellRayCast : MonoBehaviour
{
    [Header("Ray Settings")]
    public int rayCount = 10;
    public float rayLength = 5f;
    public FovType fovType = FovType.Circle;

    [Header("Detection Layers")]
    public LayerMask enemyLayer;

    void Update()
    {
        if (fovType == FovType.Cone)
            DrawConeRays();
        else if (fovType == FovType.Circle)
            DrawCircleRays();
    }

    void DrawConeRays()
    {
        if (rayCount < 2) rayCount = 2;

        float angleStep = 90f / (rayCount - 1);
        float startAngle = -45f;

        for (int i = 0; i < rayCount; i++)
        {
            float angle = startAngle + (angleStep * i);
            Vector2 rayDirection = (Quaternion.Euler(0, 0, angle) * transform.up).normalized;

            // Perform the actual raycast
            RaycastHit2D hit = Physics2D.Raycast(transform.position, rayDirection, rayLength, enemyLayer);

            // If hit something
            if (hit.collider != null)
            {
                // Draw hit ray in RED
                Debug.DrawLine(transform.position, hit.point, Color.red);
                // Optional: show what we hit
                Debug.Log($"{name} hit {hit.collider.name}");
            }
            else
            {
                // Draw non-hit ray in green
                Debug.DrawRay(transform.position, rayDirection * rayLength, Color.green);
            }
        }
    }

    void DrawCircleRays()
    {
        if (rayCount < 1) rayCount = 1;

        float angleStep = 360f / rayCount;

        for (int i = 0; i < rayCount; i++)
        {
            float angle = i * angleStep;
            Vector2 rayDirection = (Quaternion.Euler(0, 0, angle) * transform.up).normalized;

            RaycastHit2D hit = Physics2D.Raycast(transform.position, rayDirection, rayLength, enemyLayer);

            if (hit.collider != null)
            {
                Debug.DrawLine(transform.position, hit.point, Color.red);
                Debug.Log($"{name} detected {hit.collider.name}");
            }
            else
            {
                Debug.DrawRay(transform.position, rayDirection * rayLength, Color.blue);
            }
        }
    }
}
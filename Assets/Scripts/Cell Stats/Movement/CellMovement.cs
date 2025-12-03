using System;
using UnityEngine;

public class CellMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 5f;
    private Vector2 movement;
    
    // Cached bounds
    private Bounds mapBounds;
    private bool hasBounds = false;
    
    private void Start()
    {
        // Cache the map bounds from CellsManager
        if (CellsManager.Instance != null && CellsManager.Instance.mapBounds != null)
        {
            Collider2D boundsCollider = CellsManager.Instance.mapBounds.GetComponent<Collider2D>();
            if (boundsCollider != null)
            {
                mapBounds = boundsCollider.bounds;
                hasBounds = true;
            }
        }
    }
    
    public void SetRigidbody(Rigidbody2D rigidbody)
    {
        rb = rigidbody;
    }
    
    public void Move(Vector2 direction, Transform transform)
    {
        if (rb == null) return;

        // Convert local input direction (WASD) into world space
        Vector2 worldDirection = transform.TransformDirection(direction).normalized;

        rb.linearVelocity = worldDirection * speed;
        
        // Check and wrap position if out of bounds
        WrapPosition();
    }
    
    /// <summary>
    /// Wraps the cell position to the opposite side when going out of bounds.
    /// Handles corners by wrapping both X and Y simultaneously.
    /// </summary>
    private void WrapPosition()
    {
        if (!hasBounds) return;
        
        Vector3 pos = transform.position;
        bool wrapped = false;
        
        // Calculate the width and height of the map
        float mapWidth = mapBounds.max.x - mapBounds.min.x;
        float mapHeight = mapBounds.max.y - mapBounds.min.y;
        
        // Wrap X axis (left/right)
        if (pos.x < mapBounds.min.x)
        {
            // Went too far left, teleport to right
            pos.x = mapBounds.max.x - (mapBounds.min.x - pos.x);
            wrapped = true;
        }
        else if (pos.x > mapBounds.max.x)
        {
            // Went too far right, teleport to left
            pos.x = mapBounds.min.x + (pos.x - mapBounds.max.x);
            wrapped = true;
        }
        
        // Wrap Y axis (up/down)
        if (pos.y < mapBounds.min.y)
        {
            // Went too far down, teleport to top
            pos.y = mapBounds.max.y - (mapBounds.min.y - pos.y);
            wrapped = true;
        }
        else if (pos.y > mapBounds.max.y)
        {
            // Went too far up, teleport to bottom
            pos.y = mapBounds.min.y + (pos.y - mapBounds.max.y);
            wrapped = true;
        }
        
        // Apply the wrapped position
        if (wrapped)
        {
            transform.position = pos;
            
            // Also update rigidbody position to prevent physics issues
            if (rb != null)
            {
                rb.position = new Vector2(pos.x, pos.y);
            }
        }
    }
    
    /// <summary>
    /// Call this in Update or FixedUpdate to continuously check bounds even when not moving via Move()
    /// </summary>
    public void CheckBounds()
    {
        WrapPosition();
    }
    
    private void FixedUpdate()
    {
        // Always check bounds in FixedUpdate to catch any position changes
        if (hasBounds)
        {
            WrapPosition();
        }
    }
    
    public void Stop()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
    
    public bool IsMoving()
    {
        if (rb != null)
        {
            return rb.linearVelocity.magnitude > 0;
        }
        return false;
    }
    
    public Vector2 GetMovementInput()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        return movement;
    }
    
    /// <summary>
    /// Manually refresh bounds (call if map bounds change at runtime)
    /// </summary>
    public void RefreshBounds()
    {
        if (CellsManager.Instance != null && CellsManager.Instance.mapBounds != null)
        {
            Collider2D boundsCollider = CellsManager.Instance.mapBounds.GetComponent<Collider2D>();
            if (boundsCollider != null)
            {
                mapBounds = boundsCollider.bounds;
                hasBounds = true;
            }
        }
    }
}

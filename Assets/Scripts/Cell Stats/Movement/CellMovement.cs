using System;
using UnityEngine;

public class CellMovement : MonoBehaviour, IEntity
{
    private Rigidbody2D rb;
    public float speed = 5f;
    private Vector2 movement;
    
    // AI-controlled movement value (0 to 1)
    private float aiSpeedInput = 0f;
    private bool isAIControlled = false;

    // Cached bounds
    private Bounds mapBounds;
    private bool hasBounds = false;
    
    private void Start()
    {
        IEntity.InitEntity(this);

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

    void OnDestroy()
    {
        IEntity.CleanUp(this);
    }

    public void SetRigidbody(Rigidbody2D rigidbody)
    {
        rb = rigidbody;
    }

    /// <summary>
    /// Enable AI control mode. When enabled, uses SetAISpeed() value instead of keyboard input.
    /// </summary>
    public void SetAIControlled(bool controlled)
    {
        isAIControlled = controlled;
    }

    /// <summary>
    /// Set the speed from neural network output.
    /// Called by CellBrain each frame.
    /// </summary>
    /// <param name="normalizedSpeed">Speed value from -1 (full backward) to 1 (full forward)</param>
    public void SetAISpeed(float normalizedSpeed)
    {
        aiSpeedInput = Mathf.Clamp(normalizedSpeed, -1f, 1f);
    }

    public void Move(Vector2 direction, Transform transform)
    {
        if (rb == null) return;

        // Convert local input direction (WASD) into world space
        Vector2 worldDirection = transform.TransformDirection(direction).normalized;

        rb.linearVelocity = worldDirection * speed;
        
        // Check and wrap position if out of bounds
        //WrapPosition();
    }

    /// <summary>
    /// Move based on AI speed input.
    /// Positive = forward, Negative = backward, Zero = stop.
    /// Called by CellBase for AI-controlled cells.
    /// </summary>
    public void MoveForward(Transform transform)
    {
        if (rb == null) return;

        // AI moves in facing direction at the AI-determined speed
        // Negative aiSpeedInput = backward movement
        Vector2 forwardDirection = transform.up;
        rb.linearVelocity = forwardDirection * speed * aiSpeedInput;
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

    // Note: WrapPosition is called from MoveForward() which is called by CellBase.FixedUpdate()
    // No need for a separate FixedUpdate here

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
            return rb.linearVelocity.magnitude > 0.1f; // Small threshold to account for floating point
        }
        return false;
    }
    
    public Vector2 GetMovementInput()
    {
        // If AI controlled, return forward direction scaled by AI speed
        if (isAIControlled)
        {
            return new Vector2(0, aiSpeedInput);
        }
        
        // Otherwise use keyboard input
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        return movement;
    }

    /// <summary>
    /// Get the current AI speed input (for debugging/UI).
    /// </summary>
    public float GetAISpeedInput()
    {
        return aiSpeedInput;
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

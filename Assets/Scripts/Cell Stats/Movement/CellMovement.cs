using System;
using UnityEngine;

public class CellMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 5f;
    private Vector2 movement;
    
    // AI-controlled movement value (0 to 1)
    private float aiSpeedInput = 0f;
    private bool isAIControlled = false;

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
    /// <param name="normalizedSpeed">Speed value from 0 (stop) to 1 (full speed)</param>
    public void SetAISpeed(float normalizedSpeed)
    {
        aiSpeedInput = Mathf.Clamp01(normalizedSpeed);
    }

    public void Move(Vector2 direction, Transform transform)
    {
        if (rb == null) return;

        // Convert local input direction (WASD) into world space
        Vector2 worldDirection = transform.TransformDirection(direction).normalized;

        rb.linearVelocity = worldDirection * speed;
    }

    /// <summary>
    /// Move forward based on AI speed input.
    /// Called by CellBrain or CellBase for AI-controlled cells.
    /// </summary>
    public void MoveForward(Transform transform)
    {
        if (rb == null) return;

        // AI moves forward (local up direction) at the AI-determined speed
        Vector2 forwardDirection = transform.up;
        rb.linearVelocity = forwardDirection * speed * aiSpeedInput;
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
}

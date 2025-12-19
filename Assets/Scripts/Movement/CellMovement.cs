using System;
using UnityEngine;

public class CellMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 5f;
    private Vector2 movement;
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
    
    public Vector2 GetAIMovementInput(float[] aiOutputs)
    {
        if (aiOutputs.Length >= 2)
        {
            return new Vector2(aiOutputs[0], aiOutputs[1]);
        }
        return Vector2.zero;
    }
    
    /// <summary>
    /// Move forward in the direction the agent is facing.
    /// speedMultiplier should be [0, 1] from neural network sigmoid output.
    /// </summary>
    public void MoveForward(float speedMultiplier, Transform transform)
    {
        if (rb == null) return;
        
        // Clamp speed multiplier to valid range
        speedMultiplier = Mathf.Clamp01(speedMultiplier);
        
        // Move in the direction the agent is facing (transform.up in 2D)
        Vector2 forwardDirection = transform.up;
        rb.linearVelocity = forwardDirection * speed * speedMultiplier;
    }
}

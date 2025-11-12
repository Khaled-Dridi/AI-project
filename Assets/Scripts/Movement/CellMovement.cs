using System;
using UnityEngine;

[System.Serializable]
public class CellMovement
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

}

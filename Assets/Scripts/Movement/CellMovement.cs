using System;
using UnityEngine;

[System.Serializable]
public class CellMovement
{
    private Rigidbody2D rb;
    public float speed = 5f;
    private Vector2 movement;

    [Header("World Boundaries")]
    public float worldWidth = 40f;   // Total world width (-20 to +20)
    public float worldHeight = 40f;  // Total world height (-20 to +20)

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

        // Apply world wraparound
        WrapAroundWorld(transform);
    }

    private void WrapAroundWorld(Transform transform)
    {
        Vector3 pos = transform.position;
        bool wrapped = false;

        // Calculate boundaries (assuming world center is at 0,0)
        float halfWidth = worldWidth / 2f;
        float halfHeight = worldHeight / 2f;

        // Wrap X axis (left-right)
        if (pos.x > halfWidth)
        {
            pos.x = -halfWidth;
            wrapped = true;
        }
        else if (pos.x < -halfWidth)
        {
            pos.x = halfWidth;
            wrapped = true;
        }

        // Wrap Y axis (up-down)
        if (pos.y > halfHeight)
        {
            pos.y = -halfHeight;
            wrapped = true;
        }
        else if (pos.y < -halfHeight)
        {
            pos.y = halfHeight;
            wrapped = true;
        }

        // Apply the wrapped position
        if (wrapped)
        {
            transform.position = pos;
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
    public Vector2 GetMovementInput(int input)
    {
        movement.x = 0;
        movement.y = input;
        return movement;
    }

}

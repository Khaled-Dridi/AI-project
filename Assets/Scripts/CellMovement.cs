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
    public void Move(Vector2 direction)
    {
        // Use velocity instead (better for collision response)
        rb.linearVelocity = direction.normalized * speed;
    }
    public Vector2 GetMovementInput()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        return movement;
    }
    
}

using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CellMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 5f;
    private Vector2 movement;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public void Move(Vector2 direction)
    {
        // Use velocity instead (better for collision response)
        rb.linearVelocity = direction.normalized * speed;
    }
    public void GetMovementInput()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
    }
    void Update()
    {
        GetMovementInput();
    }
    void FixedUpdate()
    {
        Move(movement);
    }
}

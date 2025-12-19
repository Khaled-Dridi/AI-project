using UnityEngine;
public class CellRotation : MonoBehaviour
{
    public float rotaionSpeed = 100f;
    private Vector2 targetDirection = Vector2.zero;
    private float aiRotationInput = 0f; // AI rotation input [-1, +1]
    
    public void SetTargetDirection(Vector2 direction)
    {
        targetDirection = direction.normalized;
    }
    
    /// <summary>
    /// Set AI rotation input directly. Value should be [-1, +1] where:
    /// -1 = turn left, +1 = turn right
    /// </summary>
    public void SetAIRotation(float rotation)
    {
        aiRotationInput = Mathf.Clamp(rotation, -1f, 1f);
    }
    
    /// <summary>
    /// Apply AI-controlled rotation based on direct rotation input.
    /// </summary>
    public void RotateAI(Transform transform)
    {
        if (Mathf.Abs(aiRotationInput) > 0.01f)
        {
            // Negative rotation = left (positive angle), Positive rotation = right (negative angle)
            float rotationAmount = -aiRotationInput * rotaionSpeed * Time.fixedDeltaTime;
            Quaternion rotation = Quaternion.Euler(0f, 0f, rotationAmount);
            transform.rotation *= rotation;
        }
    }
    
    public void Rotate(Transform transform)
    {
        // Manual rotation input (for debugging/testing)
        if (Input.GetKey(KeyCode.E))
        {
            //rotate right
            Quaternion rotation = Quaternion.Euler(0f, 0f, -rotaionSpeed * Time.deltaTime);
            //apply rotation
            transform.rotation *= rotation;
        }
         if(Input.GetKey(KeyCode.Q))
        {
            //rotate left
            Quaternion rotation = Quaternion.Euler(0f, 0f, rotaionSpeed * Time.deltaTime);
            //apply rotation
            transform.rotation *= rotation;
        }
        
        // AI rotation towards target direction
        if (targetDirection.magnitude > 0.1f)
        {
            float targetAngle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg - 90f;
            float currentAngle = transform.eulerAngles.z;
            
            // Calculate the shortest rotation path
            float angleDifference = Mathf.DeltaAngle(currentAngle, targetAngle);
            
            if (Mathf.Abs(angleDifference) > 5f) // Only rotate if difference is significant
            {
                float rotationDirection = Mathf.Sign(angleDifference);
                float rotationAmount = rotationDirection * rotaionSpeed * Time.deltaTime;
                
                // Limit rotation speed to prevent overshooting
                if (Mathf.Abs(rotationAmount) > Mathf.Abs(angleDifference))
                {
                    rotationAmount = angleDifference;
                }
                
                Quaternion rotation = Quaternion.Euler(0f, 0f, rotationAmount);
                transform.rotation *= rotation;
            }
        }
    }
}
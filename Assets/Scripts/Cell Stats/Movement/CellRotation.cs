using UnityEngine;

public class CellRotation : MonoBehaviour
{
    public float rotaionSpeed = 100f;
    
    // AI-controlled rotation value (-1 to 1)
    private float aiRotationInput = 0f;
    private bool isAIControlled = false;

    /// <summary>
    /// Enable AI control mode. When enabled, uses SetAIRotation() value instead of keyboard input.
    /// </summary>
    public void SetAIControlled(bool controlled)
    {
        isAIControlled = controlled;
    }

    /// <summary>
    /// Set the rotation from neural network output.
    /// Called by CellBrain each frame.
    /// </summary>
    /// <param name="normalizedRotation">Rotation value from -1 (full left) to 1 (full right)</param>
    public void SetAIRotation(float normalizedRotation)
    {
        aiRotationInput = Mathf.Clamp(normalizedRotation, -1f, 1f);
    }

    public void Rotate(Transform transform)
    {
        if (isAIControlled)
        {
            // AI-controlled rotation
            RotateAI(transform);
        }
        else
        {
            // Keyboard-controlled rotation (original behavior)
            RotateKeyboard(transform);
        }
    }

    /// <summary>
    /// Apply rotation based on AI input.
    /// Negative = turn left, Positive = turn right
    /// </summary>
    private void RotateAI(Transform transform)
    {
        if (Mathf.Abs(aiRotationInput) > 0.01f) // Small deadzone
        {
            // Negative rotation input = turn left (positive Z rotation)
            // Positive rotation input = turn right (negative Z rotation)
            float rotationAmount = -aiRotationInput * rotaionSpeed * GameManager.DeltaTime;
            transform.Rotate(0f, 0f, rotationAmount);
        }
    }

    /// <summary>
    /// Original keyboard-based rotation.
    /// </summary>
    private void RotateKeyboard(Transform transform)
    {
        if (Input.GetKey(KeyCode.E))
        {
            // Rotate right
            Quaternion rotation = Quaternion.Euler(0f, 0f, -rotaionSpeed * GameManager.DeltaTime);
            transform.rotation *= rotation;
        }
        if (Input.GetKey(KeyCode.Q))
        {
            // Rotate left
            Quaternion rotation = Quaternion.Euler(0f, 0f, rotaionSpeed * GameManager.DeltaTime);
            transform.rotation *= rotation;
        }
    }

    /// <summary>
    /// Get the current AI rotation input (for debugging/UI).
    /// </summary>
    public float GetAIRotationInput()
    {
        return aiRotationInput;
    }
}
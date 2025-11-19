using UnityEngine;
[System.Serializable]
public class CellRotation 
{
    public float rotaionSpeed = 100f;
    public void Rotate(Transform transform)
    {
        if (Input.GetKey(KeyCode.E))
        {
            //rotate right
            Quaternion rotation = Quaternion.Euler(0f, 0f, -rotaionSpeed * Time.fixedDeltaTime);
            //apply rotation
            transform.rotation *= rotation;
        }
         if(Input.GetKey(KeyCode.Q))
        {
            //rotate left
            Quaternion rotation = Quaternion.Euler(0f, 0f, rotaionSpeed * Time.fixedDeltaTime);
            //apply rotation
            transform.rotation *= rotation;
        }
    }

    // AI rotation method with discrete input (-1, 0, 1)
    public void RotateWithInput(int rotationInput, Transform transform)
    {
        if (rotationInput == -1) // Rotate left
        {
            Quaternion rotation = Quaternion.Euler(0f, 0f, rotaionSpeed * Time.fixedDeltaTime);
            transform.rotation *= rotation;
        }
        else if (rotationInput == 1) // Rotate right
        {
            Quaternion rotation = Quaternion.Euler(0f, 0f, -rotaionSpeed * Time.fixedDeltaTime);
            transform.rotation *= rotation;
        }
        // If rotationInput == 0, do nothing (no rotation)
    }
}
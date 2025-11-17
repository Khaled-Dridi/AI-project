using UnityEngine;

[System.Serializable]
public class CellBrain : MonoBehaviour
{
    [Header("Neural Network Settings")]
    public int hiddenLayerSize = 8;
    public float mutationRate = 0.1f;
    public float mutationStrength = 0.3f;
    
    private Genome genome;
    private CellRayCast cellRayCast;
    private CellMovement cellMovement;
    private CellRotation cellRotation;
    
    // Survival tracking
    private float survivalTime = 0f;
    
    // Current AI outputs (discrete values)
    private int currentMovementInput;
    private int currentRotationInput;

    public void Initialize(CellRayCast rayCast, CellMovement movement, CellRotation rotation)
    {
        cellRayCast = rayCast;
        cellMovement = movement;
        cellRotation = rotation;
        
        // Create network: [rayCount + 1 bias] -> [hiddenLayer] -> [2 outputs]
        int inputSize = cellRayCast.rayCount + 1; // rays + bias
        int[] networkShape = { inputSize, hiddenLayerSize, 2 };
        
        genome = new Genome(networkShape);
    }

    public void Initialize(CellRayCast rayCast, CellMovement movement, CellRotation rotation, Genome parentGenome)
    {
        cellRayCast = rayCast;
        cellMovement = movement;
        cellRotation = rotation;
        
        // Create mutated offspring from parent
        genome = parentGenome.CreateOffspring(mutationRate, mutationStrength);
    }
    
    // For loading saved genomes
    public void InitializeWithGenome(Genome savedGenome)
    {
        genome = savedGenome;
        survivalTime = 0f; // Reset survival time for loaded genome
    }

    public void ProcessAIDecision()
    {
        if (genome == null || genome.network == null) return;

        // Get raycast inputs
        float[] inputs = GetRaycastInputs();
        
        // Get AI decision
        float[] outputs = genome.network.FeedForward(inputs);
        
        // Convert continuous outputs (-1 to 1) to discrete actions
        currentMovementInput = ConvertToDiscreteAction(outputs[0]);  // Forward/Backward/Stay
        currentRotationInput = ConvertToDiscreteAction(outputs[1]);  // Left/Right/Stay
    }

    private int ConvertToDiscreteAction(float output)
    {
        // Convert neural network output (-1 to 1) to discrete action (-1, 0, 1)
        if (output < -0.33f) return -1;
        if (output > 0.33f) return 1;
        return 0;
    }

    private float[] GetRaycastInputs()
    {
        int inputSize = cellRayCast.rayCount + 1;
        float[] inputs = new float[inputSize];
        
        // Get ray distances (we need to modify CellRayCast to return distances)
        float[] rayDistances = GetRayDistances();
        
        // Copy ray inputs
        for (int i = 0; i < cellRayCast.rayCount; i++)
        {
            inputs[i] = rayDistances[i];
        }
        
        // Add bias input
        inputs[inputSize - 1] = 1.0f;
        
        return inputs;
    }

    private float[] GetRayDistances()
    {
        // We'll need to modify CellRayCast to return distances instead of just hit counts
        // For now, return dummy data
        float[] distances = new float[cellRayCast.rayCount];
        for (int i = 0; i < distances.Length; i++)
        {
            distances[i] = Random.Range(0f, 1f); // Placeholder
        }
        return distances;
    }

    // Wrapper functions for CellBase integration
    public void AIMove()
    {
        // This wraps your CellBase movement functions
        if (cellMovement != null)
        {
            Vector2 movementVector = cellMovement.GetMovementInput(currentMovementInput);
            cellMovement.Move(movementVector, transform);
        }
    }

    public void AIRotate()
    {
        // This wraps your CellBase rotation functions
        if (cellRotation != null)
        {
            cellRotation.RotateWithInput(currentRotationInput, transform);
        }
    }

    // Get AI movement decision for external use
    public Vector2 GetAIMovementInput()
    {
        return new Vector2(0, currentMovementInput);
    }

    // Get AI rotation decision for external use
    public int GetAIRotationInput()
    {
        return currentRotationInput;
    }

    // Get the genome for inheritance
    public Genome GetGenome()
    {
        return genome;
    }

    void Update()
    {
        ProcessAIDecision();
        
        // Track survival time for fitness
        survivalTime += Time.deltaTime;
        if (genome != null)
        {
            genome.UpdateFitness(survivalTime);
        }
    }
}
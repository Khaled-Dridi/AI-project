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
        
        // Create network: [rayCount * 2 (distance + type) + 3 internal states + 1 bias] -> [hiddenLayer] -> [2 outputs]
        int inputSize = (cellRayCast.rayCount * 2) + 3 + 1; // rays(dist+type) + internal states + bias
        int[] networkShape = { inputSize, hiddenLayerSize, 2 };
        
        genome = new Genome(networkShape);
        
        Debug.Log($"{gameObject.name} AI Brain initialized: {inputSize} inputs -> {hiddenLayerSize} hidden -> 2 outputs");
    }

    public void Initialize(CellRayCast rayCast, CellMovement movement, CellRotation rotation, Genome parentGenome)
    {
        cellRayCast = rayCast;
        cellMovement = movement;
        cellRotation = rotation;
        
        // Create mutated offspring from parent
        genome = parentGenome.CreateOffspring(mutationRate, mutationStrength);
        
        Debug.Log($"{gameObject.name} AI Brain inherited from Generation {parentGenome.generation}");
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
        if (cellRayCast != null)
        {
            // Get enhanced raycast data (distance + type pairs)
            float[] rayData = cellRayCast.GetAIInputs();
            
            // Calculate total input size: rayData + internal states + bias
            int totalInputs = rayData.Length + 3 + 1; // +3 for internal states, +1 for bias
            float[] inputs = new float[totalInputs];
            
            // Copy ray data (distance + type pairs)
            for (int i = 0; i < rayData.Length; i++)
            {
                inputs[i] = rayData[i];
            }
            
            // Add internal states
            int offset = rayData.Length;
            inputs[offset + 0] = GetNormalizedStamina();
            inputs[offset + 1] = GetNormalizedHealth();
            inputs[offset + 2] = GetNormalizedSpecialState(); // Split progress or digestion
            
            // Add bias input
            inputs[totalInputs - 1] = 1.0f;
            
            return inputs;
        }
        
        // Fallback if raycast is null
        Debug.LogWarning($"{gameObject.name}: CellRayCast is null, using minimal inputs!");
        int fallbackSize = 8 * 2 + 3 + 1; // 8 rays * 2 + states + bias
        float[] fallbackInputs = new float[fallbackSize];
        
        // Fill with default values
        for (int i = 0; i < fallbackSize - 4; i++)
        {
            fallbackInputs[i] = 0f; // No detection
        }
        
        // Add internal states
        fallbackInputs[fallbackSize - 4] = GetNormalizedStamina();
        fallbackInputs[fallbackSize - 3] = GetNormalizedHealth();
        fallbackInputs[fallbackSize - 2] = GetNormalizedSpecialState();
        fallbackInputs[fallbackSize - 1] = 1.0f; // Bias
        
        return fallbackInputs;
    }
    
    private float GetNormalizedStamina()
    {
        var cellComponent = GetComponent<CellBase<StaminaBase, SplitBase>>();
        if (cellComponent?.Stamina != null)
        {
            return cellComponent.Stamina.currentStamina / cellComponent.Stamina.maxStamina;
        }
        return 1.0f; // Default full stamina
    }
    
    private float GetNormalizedHealth()
    {
        var cellComponent = GetComponent<CellBase<StaminaBase, SplitBase>>();
        if (cellComponent?.Health != null)
        {
            return cellComponent.Health.currentHealth / cellComponent.Health.maxHealth;
        }
        return 1.0f; // Default full health
    }
    
    private float GetNormalizedSpecialState()
    {
        // For hunters: digestion state, for prey: split progress
        if (GetComponent<CellHunter>() != null)
        {
            var hunter = GetComponent<CellHunter>();
            return hunter.digestion.IsDigesting() ? 1.0f : 0.0f;
        }
        else if (GetComponent<CellPrey>() != null)
        {
            var cellComponent = GetComponent<CellBase<StaminaBase, SplitBase>>();
            if (cellComponent?.Split != null)
            {
                return cellComponent.Split.currentSplit / cellComponent.Split.maxSplit;
            }
        }
        return 0.0f; // Default
    }

    private float[] GetRayDistances()
    {
        if (cellRayCast != null)
        {
            return cellRayCast.GetRayDistances();
        }
        
        // Fallback: return zero array if raycast not available
        Debug.LogWarning($"{gameObject.name}: CellRayCast component missing!");
        float[] fallback = new float[8]; // Default size
        for (int i = 0; i < fallback.Length; i++)
        {
            fallback[i] = 0f;
        }
        return fallback;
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
        survivalTime += Time.deltaTime;
        if (genome != null)
        {
            // Continuous fitness update for real-time evolution
            UpdateContinuousFitness();
        }
    }
    
    private void UpdateContinuousFitness()
    {
        // Base fitness is survival time
        float baseFitness = survivalTime;
        
        // Add performance-based bonuses
        var cellComponent = GetComponent<CellBase<StaminaBase, SplitBase>>();
        if (cellComponent != null)
        {
            // Health bonus (staying healthy is good)
            float healthBonus = (cellComponent.Health.currentHealth / cellComponent.Health.maxHealth) * 5f;
            
            // Energy efficiency bonus
            float energyBonus = (cellComponent.Stamina.currentStamina / cellComponent.Stamina.maxStamina) * 2f;
            
            // Type-specific bonuses
            float typeBonus = 0f;
            if (GetComponent<CellHunter>() != null)
            {
                // Hunter: bonus for successful attacks
                var hunterDigestion = GetComponent<CellHunter>().digestion;
                if (hunterDigestion.IsDigesting())
                {
                    typeBonus += 10f; // Successful hunt bonus
                }
            }
            else if (GetComponent<CellPrey>() != null)
            {
                // Prey: bonus for split progress
                float splitProgress = cellComponent.Split.currentSplit / cellComponent.Split.maxSplit;
                typeBonus += splitProgress * 8f;
            }
            
            genome.UpdateFitness(baseFitness + healthBonus + energyBonus + typeBonus);
        }
        else
        {
            genome.UpdateFitness(baseFitness);
        }
    }
}
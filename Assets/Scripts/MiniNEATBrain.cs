using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class MiniNEATBrain : MonoBehaviour
{
    [Header("Neural Network")]
    public NEATGenome genome;
    
    [Header("Network Configuration")]
    public int inputCount = 12; // 10 rays + health + stamina
    public int outputCount = 2; // movement X, movement Y
    
    [Header("Movement Settings")]
    public float movementAmplifier = 3.0f; // Amplify neural outputs for visible movement
    public float minimumMovementThreshold = 0.1f; // Minimum movement magnitude to apply
    public bool useAdaptiveScaling = true; // Scale outputs based on magnitude
    
    [Header("Debug")]
    public bool showDebugInfo = false;
    public float[] lastInputs;
    public float[] lastOutputs;

    // References
    private CellRayCast raycast;
    private HealthBase health;
    private StaminaBase stamina;

    void Awake()
    {
        // Get references to cell components with debugging
        raycast = GetComponent<CellRayCast>();
        health = GetComponent<HealthBase>();
        stamina = GetComponent<StaminaBase>();
        
        // Debug component availability
        Debug.Log($"[{name}] Component Check - RayCast: {(raycast != null ? "✓" : "✗")}, Health: {(health != null ? "✓" : "✗")}, Stamina: {(stamina != null ? "✓" : "✗")}");
        
        if (raycast == null) Debug.LogError($"[{name}] Missing CellRayCast component! Add it to this GameObject.");
        if (health == null) Debug.LogError($"[{name}] Missing HealthBase component! Add HealthHunter or HealthPrey to this GameObject.");
        if (stamina == null) Debug.LogError($"[{name}] Missing StaminaBase component! Add StaminaHunter or StaminaPrey to this GameObject.");
    }

    void Start()
    {
        InitializeBrain();
    }

    public void InitializeBrain(NEATGenome parentGenome = null)
    {
        if (parentGenome != null)
        {
            // Create offspring from parent
            genome = parentGenome.CreateOffspring();
            genome.Mutate();
            Debug.Log($"[{name}] Brain initialized from parent genome. Generation: {genome.generation}");
        }
        else
        {
            // Create new random genome
            genome = new NEATGenome(inputCount, outputCount);
            Debug.Log($"[{name}] Brain initialized with new random genome. Nodes: {genome.nodes.Count}, Connections: {genome.connections.Count}");
        }

        // Initialize debug arrays
        lastInputs = new float[inputCount];
        lastOutputs = new float[outputCount];
        
        // Debug network structure
        if (showDebugInfo)
        {
            Debug.Log($"[{name}] Neural Network Structure:");
            Debug.Log($"  - Input nodes: {genome.nodes.Count(n => n.type == NEATNode.NodeType.Input)}");
            Debug.Log($"  - Output nodes: {genome.nodes.Count(n => n.type == NEATNode.NodeType.Output)}");
            Debug.Log($"  - Hidden nodes: {genome.nodes.Count(n => n.type == NEATNode.NodeType.Hidden)}");
            Debug.Log($"  - Active connections: {genome.connections.Count(c => c.enabled)}");
        }
    }

    public Vector2 GetMovementDecision()
    {
        if (genome == null)
        {
            Debug.LogError($"[{name}] Neural network genome is null! Cannot make movement decisions.");
            return Vector2.zero;
        }
        
        // Gather sensor inputs
        float[] inputs = GatherInputs();
        if (inputs == null || inputs.All(x => x == 0f))
        {
            Debug.LogWarning($"[{name}] All inputs are zero! Check component initialization.");
        }
        
        // Process through neural network
        float[] outputs = genome.ProcessInputs(inputs);
        
        // Store for debugging
        lastInputs = inputs;
        lastOutputs = outputs;
        
        // Convert outputs to movement vector with amplification
        Vector2 rawMovement = new Vector2(
            Mathf.Clamp(outputs[0], -1f, 1f), // X movement
            Mathf.Clamp(outputs[1], -1f, 1f)  // Y movement
        );
        
        // Apply movement amplification and thresholding
        Vector2 amplifiedMovement = rawMovement * movementAmplifier;
        
        // Apply minimum movement threshold
        Vector2 finalMovement = ApplyMovementThreshold(amplifiedMovement);
        
        // Debug output values and movement
        if (showDebugInfo)
        {
            Debug.Log($"[{name}] Neural outputs: X={outputs[0]:F3}, Y={outputs[1]:F3}");
            Debug.Log($"[{name}] Raw movement: X={rawMovement.x:F3}, Y={rawMovement.y:F3}, magnitude={rawMovement.magnitude:F3}");
            Debug.Log($"[{name}] Amplified: X={amplifiedMovement.x:F3}, Y={amplifiedMovement.y:F3}, magnitude={amplifiedMovement.magnitude:F3}");
            Debug.Log($"[{name}] Final movement: X={finalMovement.x:F3}, Y={finalMovement.y:F3}, magnitude={finalMovement.magnitude:F3}");
        }
        
        // Warn only if final movement is still too small after amplification
        if (finalMovement.magnitude < 0.01f)
        {
            Debug.LogWarning($"[{name}] Movement still very small after amplification: {finalMovement.magnitude:F5}");
        }

        return finalMovement;
    }

    private float[] GatherInputs()
    {
        float[] inputs = new float[inputCount];
        int index = 0;

        // Ray casting inputs (10 rays)
        if (raycast == null)
        {
            Debug.LogError($"[{name}] CellRayCast component is missing! Cannot gather raycast inputs.");
            return new float[inputCount]; // Return zero array
        }
        
        // For each ray, provide normalized distance to closest object
        for (int i = 0; i < 10; i++)
        {
            float rayDistance = GetRayDistance(i);
            float normalizedDistance = rayDistance / raycast.rayLength;
            inputs[index++] = normalizedDistance;
            
            if (showDebugInfo)
                Debug.Log($"[{name}] Ray {i}: distance={rayDistance:F2}, normalized={normalizedDistance:F3}");
        }

        // Health input (normalized)
        if (health == null)
        {
            Debug.LogError($"[{name}] HealthBase component is missing! Cannot gather health input.");
            return new float[inputCount]; // Return zero array
        }
        
        float healthRatio = health.currentHealth / health.maxHealth;
        inputs[index++] = healthRatio;
        
        if (showDebugInfo)
            Debug.Log($"[{name}] Health: {health.currentHealth}/{health.maxHealth} = {healthRatio:F3}");

        // Stamina input (normalized)
        if (stamina == null)
        {
            Debug.LogError($"[{name}] StaminaBase component is missing! Cannot gather stamina input.");
            return new float[inputCount]; // Return zero array
        }
        
        float staminaRatio = stamina.currentStamina / stamina.maxStamina;
        inputs[index++] = staminaRatio;
        
        if (showDebugInfo)
            Debug.Log($"[{name}] Stamina: {stamina.currentStamina}/{stamina.maxStamina} = {staminaRatio:F3}");

        return inputs;
    }

    private float GetRayDistance(int rayIndex)
    {
        // Calculate ray direction (matching CellRayCast logic)
        float halfFov = raycast.fovAngle / 2f;
        float angleStep = raycast.fovAngle / (raycast.rayCount - 1);
        float angle = -halfFov + (angleStep * rayIndex);
        Vector2 rayDirection = (Quaternion.Euler(0, 0, angle) * transform.up).normalized;

        // Cast the ray
        RaycastHit2D hit = Physics2D.Raycast(transform.position, rayDirection, raycast.rayLength, raycast.enemyLayer);

        if (hit.collider != null)
        {
            if (showDebugInfo)
                Debug.Log($"[{name}] Ray {rayIndex} hit {hit.collider.name} at distance {hit.distance:F2}");
            return hit.distance;
        }
        else
        {
            return raycast.rayLength; // No hit, return max distance
        }
    }

    public void UpdateFitness(float deltaTime)
    {
        if (genome != null)
        {
            genome.UpdateFitness(deltaTime);
        }
    }

    public void AddReproduction()
    {
        if (genome != null)
        {
            genome.AddReproduction();
        }
    }

    public NEATGenome GetGenome()
    {
        return genome;
    }

    public float GetFitness()
    {
        return genome != null ? genome.fitness : 0f;
    }
    
    private Vector2 ApplyMovementThreshold(Vector2 movement)
    {
        // If movement magnitude is below threshold, either boost it or zero it
        if (movement.magnitude > 0 && movement.magnitude < minimumMovementThreshold)
        {
            if (useAdaptiveScaling)
            {
                // Scale up small movements to minimum threshold while preserving direction
                return movement.normalized * minimumMovementThreshold;
            }
            else
            {
                // Zero out movements that are too small
                return Vector2.zero;
            }
        }
        
        return movement;
    }

    // Debug visualization
    void OnGUI()
    {
        if (!showDebugInfo || genome == null) return;

        GUILayout.BeginArea(new Rect(10, 10, 300, 400));
        GUILayout.Label($"Cell: {name}");
        GUILayout.Label($"Fitness: {genome.fitness:F2}");
        GUILayout.Label($"Generation: {genome.generation}");
        GUILayout.Label($"Survival Time: {genome.survivalTime:F1}s");
        GUILayout.Label($"Reproductions: {genome.reproductions}");
        
        GUILayout.Space(10);
        GUILayout.Label("Inputs:");
        if (lastInputs != null)
        {
            for (int i = 0; i < lastInputs.Length; i++)
            {
                GUILayout.Label($"  [{i}]: {lastInputs[i]:F2}");
            }
        }
        
        GUILayout.Space(10);
        GUILayout.Label("Outputs:");
        if (lastOutputs != null)
        {
            for (int i = 0; i < lastOutputs.Length; i++)
            {
                GUILayout.Label($"  [{i}]: {lastOutputs[i]:F2}");
            }
        }

        GUILayout.EndArea();
    }
}

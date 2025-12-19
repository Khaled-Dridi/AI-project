using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class MiniNEATBrain : MonoBehaviour
{
    [Header("Neural Network")]
    public NEATGenome genome;
    
    [Header("Scenario Configuration")]
    [Tooltip("Reference to the active scenario settings. If null, uses legacy mode with all inputs.")]
    public ScenarioSettings scenarioSettings;
    
    [Header("Network Configuration")]
    public int inputCount = 12; // Dynamically set based on scenario
    public int outputCount = 2; // rotation (tanh), speed (sigmoid)
    
    [Header("Debug")]
    public bool showDebugInfo = false;
    public float[] lastInputs;
    public float[] lastOutputs;
    
    // Unique brain ID for debugging
    private static int nextBrainId = 0;
    public int brainId;

    // References
    private CellRayCast raycast;
    private HealthBase health;
    private StaminaBase stamina;
    
    // Cached values for scenario-based inputs
    private bool isHunter = false;

    void Awake()
    {
        // Assign unique brain ID for debugging
        brainId = nextBrainId++;
        
        // Get references to cell components with debugging
        raycast = GetComponent<CellRayCast>();
        health = GetComponent<HealthBase>();
        stamina = GetComponent<StaminaBase>();
        
        // Determine if this is a hunter or prey
        isHunter = GetComponent<CellHunter>() != null;
        
        // Try to get scenario settings from ScenarioManager if not assigned
        if (scenarioSettings == null && ScenarioManager.Instance != null)
        {
            scenarioSettings = ScenarioManager.Instance.GetActiveScenario();
        }
        
        // Configure input count based on scenario settings
        ConfigureInputCount();
        
        // Debug component availability
        if (showDebugInfo)
        {
            Debug.Log($"[{name}] Component Check - RayCast: {(raycast != null ? "✓" : "✗")}, Health: {(health != null ? "✓" : "✗")}, Stamina: {(stamina != null ? "✓" : "✗")}");
            Debug.Log($"[{name}] Scenario: {(scenarioSettings != null ? scenarioSettings.GetSummary() : "Legacy Mode")}");
            Debug.Log($"[{name}] Input Count: {inputCount}");
        }
        
        if (raycast == null) Debug.LogError($"[{name}] Missing CellRayCast component! Add it to this GameObject.");
        if (health == null && (scenarioSettings == null || scenarioSettings.includeHealthInput)) 
            Debug.LogError($"[{name}] Missing HealthBase component! Add HealthHunter or HealthPrey to this GameObject.");
        if (stamina == null && (scenarioSettings == null || scenarioSettings.includeStaminaInput)) 
            Debug.LogError($"[{name}] Missing StaminaBase component! Add StaminaHunter or StaminaPrey to this GameObject.");
    }
    
    /// <summary>
    /// Configure input count based on scenario settings and agent type.
    /// </summary>
    private void ConfigureInputCount()
    {
        if (scenarioSettings != null)
        {
            // 1. Configure Raycast Component (if override is enabled)
            if (raycast != null && scenarioSettings.includeRaycastInput)
            {
                if (scenarioSettings.overridePrefabRaySettings)
                {
                    raycast.rayCount = isHunter ? scenarioSettings.hunterRayCount : scenarioSettings.preyRayCount;
                    raycast.fovAngle = isHunter ? scenarioSettings.hunterFovAngle : scenarioSettings.preyFovAngle;
                    raycast.rayLength = scenarioSettings.rayLength;
                }
                // Else: Keep the values defined in the Prefab/Inspector
            }

            // 2. Calculate Input Count based on ACTUAL component state
            inputCount = 0;

            // Rays
            if (scenarioSettings.includeRaycastInput && raycast != null)
            {
                inputCount += raycast.rayCount;
            }

            // Other sensors
            if (scenarioSettings.includeStaminaInput) inputCount++;
            if (scenarioSettings.includeHealthInput) inputCount++;
            if (scenarioSettings.includeDigestionInput) inputCount++;
            if (scenarioSettings.includeOscillatorInput) inputCount++;
            if (scenarioSettings.includeRandomInput) inputCount++;
        }
        else
        {
            // Legacy mode: 10 rays + health + stamina
            inputCount = 12;
        }
    }

    void Start()
    {
        // Only initialize if genome wasn't already set by parent inheritance
        if (genome == null)
        {
            InitializeBrain();
        }
    }

    public void InitializeBrain(NEATGenome parentGenome = null)
    {
        // If already initialized with a genome, don't reinitialize unless explicitly given a parent
        if (genome != null && parentGenome == null)
        {
            return;
        }
        
        // Ensure input count is configured before creating genome
        if (inputCount <= 0)
        {
            ConfigureInputCount();
        }
        
        if (parentGenome != null)
        {
            // Create offspring from parent, passing OUR input/output counts
            // This ensures the offspring genome matches this brain's expected configuration
            genome = parentGenome.CreateOffspring(inputCount, outputCount);
            genome.Mutate();
            
            // Debug: Show weight comparison
            float parentWeightSum = 0f;
            float offspringWeightSum = 0f;
            foreach (var conn in parentGenome.connections) parentWeightSum += conn.weight;
            foreach (var conn in genome.connections) offspringWeightSum += conn.weight;
            
            // Get first 3 weights as fingerprint
            string parentFingerprint = GetWeightFingerprint(parentGenome);
            string offspringFingerprint = GetWeightFingerprint(genome);
            
            Debug.Log($"[Brain#{brainId}] Inherited from parent. Gen: {genome.generation}, " +
                      $"Parent[{parentFingerprint}] → Offspring[{offspringFingerprint}]");
        }
        else
        {
            // Create new random genome
            genome = new NEATGenome(inputCount, outputCount);
            
            // Debug: Show initial weights fingerprint
            string fingerprint = GetWeightFingerprint(genome);
            Debug.Log($"[Brain#{brainId}] New brain Gen0. Weights[{fingerprint}]");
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
        // Legacy method - redirect to new control outputs
        float[] outputs = GetControlOutputs();
        // Convert rotation/speed to approximate direction vector for backwards compatibility
        float rotation = outputs[0];
        float speed = outputs[1];
        return new Vector2(rotation, speed);
    }
    
    /// <summary>
    /// Get the neural network control outputs.
    /// Returns: [0] = Rotation (tanh, [-1, +1]), [1] = Speed (sigmoid, [0, 1])
    /// </summary>
    public float[] GetControlOutputs()
    {
        if (genome == null)
        {
            Debug.LogError($"[{name}] Neural network genome is null! Cannot make movement decisions.");
            return new float[] { 0f, 0.5f }; // Default: no rotation, half speed
        }
        
        // Gather sensor inputs
        float[] inputs = GatherInputs();
        
        // Process through neural network
        float[] rawOutputs = genome.ProcessInputs(inputs);
        
        // Safety check: ensure we have at least 2 outputs
        if (rawOutputs == null || rawOutputs.Length < 2)
        {
            Debug.LogWarning($"[{name}] Invalid outputs from neural network. Length: {rawOutputs?.Length ?? 0}");
            return new float[] { 0f, 0.5f };
        }
        
        // Store for debugging
        lastInputs = inputs;
        lastOutputs = rawOutputs;
        
        // Apply proper activation functions as per document spec:
        // Output 0: Rotation - tanh activation [-1, +1]
        // Output 1: Speed - sigmoid activation [0, 1]
        float rotation = Tanh(rawOutputs[0]);
        float speed = Sigmoid(rawOutputs[1]);
        
        // Debug output values
        if (showDebugInfo)
        {
            Debug.Log($"[{name}] Raw outputs: rot={rawOutputs[0]:F3}, spd={rawOutputs[1]:F3}");
            Debug.Log($"[{name}] Activated outputs: rotation={rotation:F3}, speed={speed:F3}");
        }
        
        return new float[] { rotation, speed };
    }
    
    /// <summary>
    /// Get a fingerprint string of the first few weights for debugging
    /// </summary>
    private string GetWeightFingerprint(NEATGenome g)
    {
        if (g == null || g.connections == null || g.connections.Count == 0)
            return "empty";
        
        // Take first 4 weights as fingerprint
        var weights = g.connections.Take(4).Select(c => c.weight.ToString("F2"));
        return string.Join(",", weights);
    }
    
    private float Tanh(float x)
    {
        return (float)System.Math.Tanh(x);
    }
    
    private float Sigmoid(float x)
    {
        return 1f / (1f + Mathf.Exp(-x));
    }

    private float[] GatherInputs()
    {
        // Use scenario-based input gathering if available
        if (scenarioSettings != null)
        {
            return GatherScenarioInputs();
        }
        
        // Legacy mode: 10 rays + health + stamina
        return GatherLegacyInputs();
    }
    
    /// <summary>
    /// Gather inputs based on the active scenario configuration.
    /// </summary>
    private float[] GatherScenarioInputs()
    {
        float[] inputs = new float[inputCount];
        int index = 0;
        
        // Raycast inputs
        if (scenarioSettings.includeRaycastInput && raycast != null)
        {
            // Use the ACTUAL ray count from the component (which might be from prefab or scenario)
            int rayCount = raycast.rayCount;
            
            for (int i = 0; i < rayCount; i++)
            {
                if (scenarioSettings.useBinaryDetection)
                {
                    // Binary detection: 1 if enemy detected, 0 otherwise
                    inputs[index++] = GetBinaryRayDetection(i) ? 1f : 0f;
                }
                else
                {
                    // Distance-based: normalized distance (0 = touching, 1 = max range)
                    float rayDistance = GetRayDistance(i);
                    inputs[index++] = rayDistance / raycast.rayLength;
                }
            }
        }
        
        // Stamina input (normalized 0-1)
        if (scenarioSettings.includeStaminaInput)
        {
            if (stamina != null)
            {
                float staminaRatio = stamina.currentStamina / stamina.maxStamina;
                inputs[index++] = Mathf.Clamp01(staminaRatio);
                
                if (showDebugInfo)
                    Debug.Log($"[{name}] Stamina: {stamina.currentStamina}/{stamina.maxStamina} = {staminaRatio:F3}");
            }
            else
            {
                inputs[index++] = 1f; // Default to full stamina if missing
            }
        }
        
        // Health input (normalized 0-1)
        if (scenarioSettings.includeHealthInput)
        {
            if (health != null && health.maxHealth > 0)
            {
                float healthRatio = health.currentHealth / health.maxHealth;
                inputs[index++] = Mathf.Clamp01(healthRatio);
                
                if (showDebugInfo)
                    Debug.Log($"[{name}] Health: {health.currentHealth}/{health.maxHealth} = {healthRatio:F3}");
            }
            else
            {
                inputs[index++] = 1f; // Default to full health if missing or not initialized
            }
        }
        
        // Digestion input (future feature - placeholder)
        if (scenarioSettings.includeDigestionInput)
        {
            // TODO: Implement when Digest component exposes progress
            inputs[index++] = 0f;
        }

        // Oscillator input (Sine wave based on time + unique ID offset)
        if (scenarioSettings.includeOscillatorInput)
        {
            // Use brainId as offset so agents don't oscillate in perfect sync
            float oscillation = Mathf.Sin(Time.time + (brainId * 0.1f));
            inputs[index++] = oscillation;
        }

        // Random noise input (White noise)
        if (scenarioSettings.includeRandomInput)
        {
            inputs[index++] = UnityEngine.Random.Range(-1f, 1f);
        }
        
        return inputs;
    }
    
    /// <summary>
    /// Legacy input gathering for backwards compatibility (10 rays + health + stamina).
    /// </summary>
    private float[] GatherLegacyInputs()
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
        if (health == null || health.maxHealth <= 0)
        {
            Debug.LogWarning($"[{name}] HealthBase not ready (maxHealth={health?.maxHealth ?? 0}), using default health.");
            inputs[index++] = 1f; // Default to full health
        }
        else
        {
            float healthRatio = health.currentHealth / health.maxHealth;
            inputs[index++] = Mathf.Clamp01(healthRatio);
            
            if (showDebugInfo)
                Debug.Log($"[{name}] Health: {health.currentHealth}/{health.maxHealth} = {healthRatio:F3}");
        }

        // Stamina input (normalized)
        if (stamina == null || stamina.maxStamina <= 0)
        {
            Debug.LogWarning($"[{name}] StaminaBase not ready, using default stamina.");
            inputs[index++] = 1f; // Default to full stamina
        }
        else
        {
            float staminaRatio = stamina.currentStamina / stamina.maxStamina;
            inputs[index++] = Mathf.Clamp01(staminaRatio);
        
            if (showDebugInfo)
                Debug.Log($"[{name}] Stamina: {stamina.currentStamina}/{stamina.maxStamina} = {staminaRatio:F3}");
        }

        return inputs;
    }
    
    /// <summary>
    /// Check if an enemy is detected on the specified ray (binary detection).
    /// </summary>
    private bool GetBinaryRayDetection(int rayIndex)
    {
        // Use actual component settings
        int rayCount = raycast.rayCount;
        float fovAngle = raycast.fovAngle;
        
        float halfFov = fovAngle / 2f;
        float angleStep = rayCount > 1 ? fovAngle / (rayCount - 1) : 0f;
        float angle = -halfFov + (angleStep * rayIndex);
        Vector2 rayDirection = (Quaternion.Euler(0, 0, angle) * transform.up).normalized;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, rayDirection, raycast.rayLength, raycast.enemyLayer);
        
        if (showDebugInfo && hit.collider != null)
            Debug.Log($"[{name}] Ray {rayIndex} DETECTED {hit.collider.name}");
        
        return hit.collider != null;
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

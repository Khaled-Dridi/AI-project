using UnityEngine;

/// <summary>
/// The CellBrain is the controller that connects:
/// - Sensing (CellRayCast) → inputs
/// - Thinking (NeuralNetwork) → processing
/// - Acting (CellMovement, CellRotation) → outputs
/// 
/// Each cell has its own brain with its own neural network.
/// During reproduction, the brain is cloned and mutated.
/// 
/// Scenario Support:
/// - A1 (Baseline): Raycast inputs only
/// - A2 (Stamina): Raycast inputs + stamina level
/// </summary>
public class CellBrain : MonoBehaviour
{
    [Header("Neural Network")]
    [Tooltip("Reference to the shared settings asset")]
    public NeuralNetworkSettings settings;

    [Header("Scenario Settings")]
    [Tooltip("Reference to the scenario configuration (optional - uses A1 baseline if not set)")]
    public ScenarioSettings scenarioSettings;

    [Header("Debug Info (Read Only)")]
    [SerializeField] private float currentRotation;
    [SerializeField] private float currentSpeed;
    [SerializeField] private int activeRays;

    // The neural network (brain) for this cell
    private NeuralNetwork network;

    // References to cell components (set by CellBase)
    private CellRayCast rayCast;
    private CellMovement movement;
    private CellRotation rotation;
    
    // Reference to stamina (needed for A2 scenario)
    private StaminaBase stamina;

    // Is this brain initialized and ready?
    private bool isInitialized = false;

    // ==================== INITIALIZATION ====================

    /// <summary>
    /// Try to get scenario settings from ScenarioManager if not assigned.
    /// </summary>
    private void EnsureScenarioSettings()
    {
        if (scenarioSettings == null && ScenarioManager.Instance != null)
        {
            scenarioSettings = ScenarioManager.Instance.Settings;
        }
    }

    /// <summary>
    /// Initialize the brain with a NEW random neural network.
    /// Call this for the initial generation of cells.
    /// </summary>
    public void InitializeBrain(CellRayCast cellRayCast, CellMovement cellMovement, 
                                CellRotation cellRotation, StaminaBase cellStamina = null)
    {
        // Store component references
        rayCast = cellRayCast;
        movement = cellMovement;
        rotation = cellRotation;
        stamina = cellStamina;

        // Ensure we have scenario settings (from ScenarioManager if not assigned)
        EnsureScenarioSettings();
        
        // Configure raycast for A3 social encoding if needed
        ConfigureRaycastForScenario();

        // Validate settings
        if (settings == null)
        {
            Debug.LogError($"[CellBrain] No NeuralNetworkSettings assigned on {gameObject.name}!");
            return;
        }

        // Calculate total input size based on scenario
        int rayCount = rayCast.GetRayCount();
        int extraInputs = GetExtraInputCount();
        
        network = new NeuralNetwork(settings, rayCount, extraInputs);

        // Enable AI control mode
        movement.SetAIControlled(true);
        rotation.SetAIControlled(true);

        isInitialized = true;

        string scenarioName = scenarioSettings != null ? scenarioSettings.currentScenario.ToString() : "A1_Baseline";
        Debug.Log($"[CellBrain] {gameObject.name} initialized: {network} (scenario: {scenarioName}, extras: {extraInputs})");
    }

    /// <summary>
    /// Initialize the brain by CLONING from a parent brain.
    /// Call this during reproduction for offspring.
    /// </summary>
    public void InitializeBrainFromParent(CellBrain parentBrain, CellRayCast cellRayCast, 
                                          CellMovement cellMovement, CellRotation cellRotation,
                                          StaminaBase cellStamina = null)
    {
        // Store component references
        rayCast = cellRayCast;
        movement = cellMovement;
        rotation = cellRotation;
        stamina = cellStamina;

        // Use parent's settings if we don't have our own
        if (settings == null)
        {
            settings = parentBrain.settings;
        }
        
        // Inherit scenario settings from parent if not set, or get from manager
        if (scenarioSettings == null)
        {
            scenarioSettings = parentBrain.scenarioSettings;
        }
        EnsureScenarioSettings();
        
        // Configure raycast for A3 social encoding if needed
        ConfigureRaycastForScenario();

        if (parentBrain == null || parentBrain.network == null)
        {
            Debug.LogError($"[CellBrain] Parent brain invalid on {gameObject.name}! Cannot inherit.");
            return;
        }

        // Clone the parent's neural network and mutate
        float parentBlue = parentBrain.network.blueValue;
        network = parentBrain.network.Clone();
        Debug.Log($"[CellBrain] {gameObject.name} cloned from parent, blue before mutation: {network.blueValue:F3}");

        network.Mutate(settings);
        Debug.Log($"[CellBrain] {gameObject.name} after mutation, blue: {network.blueValue:F3}");

        // Enable AI control mode
        movement.SetAIControlled(true);
        rotation.SetAIControlled(true);

        isInitialized = true;

        Debug.Log($"[CellBrain] {gameObject.name} offspring of parent (blue={parentBlue:F3}): {network}");
    }

    /// <summary>
    /// Initialize the brain from a saved genome (previous simulation).
    /// Optionally applies mutations for continued evolution.
    /// </summary>
    public void InitializeBrainFromGenome(
        SimulationStatsRecorder.CellGenome genome,
        CellRayCast cellRayCast,
        CellMovement cellMovement,
        CellRotation cellRotation,
        bool applyMutation = false,
        StaminaBase cellStamina = null)
    {
        // Store component references
        rayCast = cellRayCast;
        movement = cellMovement;
        rotation = cellRotation;
        stamina = cellStamina;

        // Ensure we have scenario settings (for extra inputs during think)
        EnsureScenarioSettings();
        
        // Configure raycast for A3 social encoding if needed
        ConfigureRaycastForScenario();

        // Create network from saved genome weights
        network = new NeuralNetwork(genome);

        // Optionally mutate for continued evolution
        if (applyMutation && settings != null)
        {
            network.Mutate(settings);
            Debug.Log($"[CellBrain] {gameObject.name} loaded from genome + mutated (fitness: {genome.fitnessScore:F2})");
        }
        else
        {
            Debug.Log($"[CellBrain] {gameObject.name} loaded from genome (fitness: {genome.fitnessScore:F2})");
        }

        // Enable AI control mode
        movement.SetAIControlled(true);
        rotation.SetAIControlled(true);

        isInitialized = true;
    }

    // ==================== THINKING (Called Each Frame) ====================

    /// <summary>
    /// Process sensory input through the neural network and apply outputs.
    /// Call this in FixedUpdate for consistent physics behavior.
    /// </summary>
    public void Think()
    {
        if (!isInitialized || network == null)
        {
            return;
        }

        // STEP 1: SENSE - Get inputs from raycasting
        float[] rayInputs = rayCast.GetNeuralInputs();
        
        // STEP 1.5: BUILD EXTRA INPUTS (scenario-dependent)
        float[] extraInputs = BuildExtraInputs();
        
        // Combine ray inputs with extra inputs
        float[] allInputs;
        if (extraInputs != null && extraInputs.Length > 0)
        {
            allInputs = new float[rayInputs.Length + extraInputs.Length];
            rayInputs.CopyTo(allInputs, 0);
            extraInputs.CopyTo(allInputs, rayInputs.Length);
        }
        else
        {
            allInputs = rayInputs;
        }

        // STEP 2: THINK - Feed through neural network
        float[] outputs = network.FeedForward(allInputs);

        // STEP 3: ACT - Apply outputs to movement and rotation
        float rotationOutput = outputs[0];  // Range: [-1, 1]
        float speedOutput = outputs[1];      // Range: [0, 1]

        rotation.SetAIRotation(rotationOutput);
        movement.SetAISpeed(speedOutput);

        // Update debug info
        currentRotation = rotationOutput;
        currentSpeed = speedOutput;
        activeRays = rayCast.GetActiveRayCount();
    }

    // ==================== SCENARIO SUPPORT ====================

    /// <summary>
    /// Configure the raycast component based on current scenario.
    /// A3 scenario enables social encoding (ally/enemy detection).
    /// </summary>
    private void ConfigureRaycastForScenario()
    {
        if (rayCast == null) return;
        
        bool useSocial = scenarioSettings != null && scenarioSettings.UseSocialRayEncoding;
        rayCast.SetSocialEncoding(useSocial);
    }

    /// <summary>
    /// Get the number of extra inputs for the current scenario.
    /// </summary>
    private int GetExtraInputCount()
    {
        if (scenarioSettings == null)
        {
            return 0;  // Default to A1 baseline (no extra inputs)
        }
        return scenarioSettings.ExtraInputCount;
    }

    /// <summary>
    /// Build the extra inputs array based on the current scenario.
    /// </summary>
    private float[] BuildExtraInputs()
    {
        if (scenarioSettings == null)
        {
            return null;  // A1 baseline - no extra inputs
        }

        int extraCount = scenarioSettings.ExtraInputCount;
        if (extraCount == 0)
        {
            return null;
        }

        float[] extras = new float[extraCount];
        int index = 0;

        // A2 Scenario: Add stamina input
        if (scenarioSettings.IncludeStaminaInput && stamina != null)
        {
            // Normalize stamina to [0, 1] range
            extras[index++] = Mathf.Clamp01(stamina.Value / stamina.Cap);
        }

        return extras;
    }

    // ==================== ACCESSORS ====================

    /// <summary>
    /// Get the neural network (for saving, analysis, etc.)
    /// </summary>
    public NeuralNetwork GetNetwork()
    {
        return network;
    }

    /// <summary>
    /// Check if the brain is initialized and ready to think.
    /// </summary>
    public bool IsInitialized()
    {
        return isInitialized;
    }

    /// <summary>
    /// Get the current rotation output (for debugging/UI).
    /// </summary>
    public float GetCurrentRotation()
    {
        return currentRotation;
    }

    /// <summary>
    /// Get the current speed output (for debugging/UI).
    /// </summary>
    public float GetCurrentSpeed()
    {
        return currentSpeed;
    }
}

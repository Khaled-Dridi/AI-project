using UnityEngine;

/// <summary>
/// The CellBrain is the controller that connects:
/// - Sensing (CellRayCast) → inputs
/// - Thinking (NeuralNetwork) → processing
/// - Acting (CellMovement, CellRotation) → outputs
/// 
/// Each cell has its own brain with its own neural network.
/// During reproduction, the brain is cloned and mutated.
/// </summary>
public class CellBrain : MonoBehaviour
{
    [Header("Neural Network")]
    [Tooltip("Reference to the shared settings asset")]
    public NeuralNetworkSettings settings;
    
    [Header("Scenario")]
    [Tooltip("Optional: Defines which inputs are used (A1=baseline, A2=stamina input, etc.)")]
    public ScenarioSettings scenarioSettings;

    [Header("Debug Info (Read Only)")]
    [SerializeField] private float currentRotation;
    [SerializeField] private float currentSpeed;
    [SerializeField] private int activeRays;

    // The neural network (brain) for this cell
    private NeuralNetwork network;

    // References to cell components (set during initialization)
    private CellRayCast rayCast;
    private CellMovement movement;
    private CellRotation rotation;
    private StaminaBase stamina;

    // Is this brain initialized and ready?
    private bool isInitialized = false;
    
    // Cache for extra inputs (avoids allocation each frame)
    private float[] extraInputs;

    // ==================== INITIALIZATION ====================

    /// <summary>
    /// Initialize the brain with a NEW random neural network.
    /// Call this for the initial generation of cells.
    /// </summary>
    public void InitializeBrain(CellRayCast cellRayCast, CellMovement cellMovement, CellRotation cellRotation, StaminaBase cellStamina = null)
    {
        // Store component references
        rayCast = cellRayCast;
        movement = cellMovement;
        rotation = cellRotation;
        stamina = cellStamina;

        // Validate settings
        if (settings == null)
        {
            Debug.LogError($"[CellBrain] No NeuralNetworkSettings assigned on {gameObject.name}!");
            return;
        }

        // Calculate total input count: rays + extra inputs (based on scenario)
        int rayCount = rayCast.GetRayCount();
        int extraCount = (scenarioSettings != null) ? scenarioSettings.ExtraInputCount : 0;
        int totalInputCount = rayCount + extraCount;
        
        // Initialize extra inputs cache
        extraInputs = new float[extraCount];

        // Create network (NeuralNetwork adds +1 internally for bias)
        network = new NeuralNetwork(settings, totalInputCount);

        // Enable AI control mode
        movement.SetAIControlled(true);
        rotation.SetAIControlled(true);

        isInitialized = true;

        string scenario = (scenarioSettings != null) ? scenarioSettings.GetScenarioName() : "A1-Baseline";
        Debug.Log($"[CellBrain] {gameObject.name} initialized ({scenario}): {network}");
    }

    /// <summary>
    /// Initialize the brain by CLONING from a parent brain.
    /// Call this during reproduction for offspring.
    /// </summary>
    public void InitializeBrainFromParent(CellBrain parentBrain, CellRayCast cellRayCast, 
                                          CellMovement cellMovement, CellRotation cellRotation, StaminaBase cellStamina = null)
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
        
        // Use parent's scenario settings if we don't have our own
        if (scenarioSettings == null && parentBrain.scenarioSettings != null)
        {
            scenarioSettings = parentBrain.scenarioSettings;
        }

        if (parentBrain == null || parentBrain.network == null)
        {
            Debug.LogWarning($"[CellBrain] Parent brain invalid, creating random network.");
            InitializeBrain(cellRayCast, cellMovement, cellRotation, cellStamina);
            return;
        }
        
        // Initialize extra inputs cache
        int extraCount = (scenarioSettings != null) ? scenarioSettings.ExtraInputCount : 0;
        extraInputs = new float[extraCount];

        // Clone the parent's neural network and mutate
        network = parentBrain.network.Clone();
        network.Mutate(settings);

        // Enable AI control mode
        movement.SetAIControlled(true);
        rotation.SetAIControlled(true);

        isInitialized = true;

        Debug.Log($"[CellBrain] {gameObject.name} offspring: {network}");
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

        // Build extra inputs based on scenario
        BuildExtraInputs();

        // STEP 1: SENSE - Get inputs from raycasting (+ extras)
        float[] inputs = rayCast.GetNeuralInputsWithExtras(extraInputs);

        // STEP 2: THINK - Feed through neural network
        float[] outputs = network.FeedForward(inputs);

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
    
    /// <summary>
    /// Build the extra inputs array based on scenario settings.
    /// </summary>
    private void BuildExtraInputs()
    {
        if (scenarioSettings == null || extraInputs == null || extraInputs.Length == 0)
        {
            return;
        }
        
        int index = 0;
        
        // A2: Include normalized stamina (0 to 1)
        if (scenarioSettings.includeStaminaInput && stamina != null)
        {
            extraInputs[index++] = stamina.Value / stamina.Cap;
        }
        
        // Future: Add more inputs here for other scenarios (A3: digestion, etc.)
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

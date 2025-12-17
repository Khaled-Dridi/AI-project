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

    // Is this brain initialized and ready?
    private bool isInitialized = false;

    // ==================== INITIALIZATION ====================

    /// <summary>
    /// Initialize the brain with a NEW random neural network.
    /// Call this for the initial generation of cells.
    /// </summary>
    public void InitializeBrain(CellRayCast cellRayCast, CellMovement cellMovement, CellRotation cellRotation)
    {
        // Store component references
        rayCast = cellRayCast;
        movement = cellMovement;
        rotation = cellRotation;

        // Validate settings
        if (settings == null)
        {
            Debug.LogError($"[CellBrain] No NeuralNetworkSettings assigned on {gameObject.name}!");
            return;
        }

        // Create network using actual ray count from raycast component
        int rayCount = rayCast.GetRayCount();
        network = new NeuralNetwork(settings, rayCount);

        // Enable AI control mode
        movement.SetAIControlled(true);
        rotation.SetAIControlled(true);

        isInitialized = true;

        Debug.Log($"[CellBrain] {gameObject.name} initialized: {network}");
    }

    /// <summary>
    /// Initialize the brain by CLONING from a parent brain.
    /// Call this during reproduction for offspring.
    /// </summary>
    public void InitializeBrainFromParent(CellBrain parentBrain, CellRayCast cellRayCast, 
                                          CellMovement cellMovement, CellRotation cellRotation)
    {
        // Store component references
        rayCast = cellRayCast;
        movement = cellMovement;
        rotation = cellRotation;

        // Use parent's settings if we don't have our own
        if (settings == null)
        {
            settings = parentBrain.settings;
        }

        if (parentBrain == null || parentBrain.network == null)
        {
            Debug.LogWarning($"[CellBrain] Parent brain invalid, creating random network.");
            InitializeBrain(cellRayCast, cellMovement, cellRotation);
            return;
        }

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

        // STEP 1: SENSE - Get inputs from raycasting
        float[] rayInputs = rayCast.GetNeuralInputs();

        // STEP 2: THINK - Feed through neural network
        float[] outputs = network.FeedForward(rayInputs);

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

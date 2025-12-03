using UnityEngine;

/// <summary>
/// ScriptableObject that holds neural network parameters.
/// Create via: Right-click in Project → Create → AI → Neural Network Settings
/// 
/// Note: Ray count is automatically read from each cell's CellRayCast component,
/// allowing hunters and prey to have different numbers of rays.
/// </summary>
[CreateAssetMenu(fileName = "NeuralNetworkSettings", menuName = "AI/Neural Network Settings")]
public class NeuralNetworkSettings : ScriptableObject
{
    [Header("Network Architecture")]
    [Tooltip("Number of neurons in the hidden layer.")]
    [Range(4, 20)]
    public int hiddenLayerSize = 8;

    [Header("Mutation Settings")]
    [Tooltip("Probability that each weight gets mutated (0.0 to 1.0).")]
    [Range(0f, 1f)]
    public float mutationRate = 0.1f;

    [Tooltip("Maximum amount a weight can change during perturbation mutation.")]
    [Range(0.01f, 1f)]
    public float mutationStrength = 0.3f;

    [Tooltip("Probability that a mutation is a small perturbation vs complete replacement.")]
    [Range(0f, 1f)]
    public float perturbationChance = 0.8f;

    [Header("Weight Constraints")]
    [Tooltip("Minimum value for weights.")]
    public float weightClampMin = -2f;

    [Tooltip("Maximum value for weights.")]
    public float weightClampMax = 2f;

    [Tooltip("Range for initial random weights.")]
    public float initialWeightRange = 1f;

    // ==================== COMPUTED PROPERTIES ====================

    /// <summary>
    /// Hidden layer neurons
    /// </summary>
    public int HiddenSize => hiddenLayerSize;

    /// <summary>
    /// Output neurons: rotation and speed
    /// </summary>
    public int OutputSize => 2;
}

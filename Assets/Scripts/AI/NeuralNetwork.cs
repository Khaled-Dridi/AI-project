using System;
using UnityEngine;

/// <summary>
/// A simple feedforward neural network for agent control.
///
/// Architecture:
/// - Input Layer:  [rayCount + extraInputs + 1 bias] neurons
/// - Hidden Layer: [hiddenSize] neurons with Tanh activation
/// - Output Layer: [2] neurons (rotation: Tanh [-1,1], speed: Tanh [-1,1])
///
/// Speed output: -1 = full backward, 0 = stop, +1 = full forward
/// Actual velocity = base speed × neural output (capped by base speed)
///
/// Extra inputs allow scenario-specific data:
/// - A1 Baseline: 0 extra inputs
/// - A2 Stamina:  1 extra input (normalized stamina level)
///
/// This network does NOT use backpropagation. Learning occurs through
/// evolutionary mutation when agents reproduce.
/// </summary>
[Serializable]
public class NeuralNetwork
{
    // ==================== NETWORK STRUCTURE ====================

    /// <summary>
    /// Weights from input layer to hidden layer.
    /// Dimensions: [inputSize, hiddenSize]
    /// </summary>
    public float[,] weightsInputHidden;

    /// <summary>
    /// Weights from hidden layer to output layer.
    /// Dimensions: [hiddenSize + 1 (bias), outputSize]
    /// </summary>
    public float[,] weightsHiddenOutput;

    // Store sizes for reference
    private int inputSize;
    private int hiddenSize;
    private int outputSize;

    /// <summary>
    /// Genome color signature (blue channel value 0-1).
    /// Used for visualizing genetic lineages - similar values = similar ancestry.
    /// First generation starts at 0, diverges through mutation drift.
    /// </summary>
    public float blueValue = 0f;

    // ==================== CONSTRUCTORS ====================

    /// <summary>
    /// Create a new neural network with random weights.
    /// Use this for the initial generation of agents.
    /// </summary>
    /// <param name="settings">Configuration settings for the network</param>
    /// <param name="rayCount">Actual ray count from the cell's CellRayCast component</param>
    /// <param name="extraInputs">Number of additional inputs (scenario-dependent, e.g., stamina)</param>
    public NeuralNetwork(NeuralNetworkSettings settings, int rayCount, int extraInputs = 0)
    {
        inputSize = rayCount + extraInputs + 1; // rays + extras + bias
        hiddenSize = settings.HiddenSize;
        outputSize = settings.OutputSize;

        // Initialize weight matrices
        weightsInputHidden = new float[inputSize, hiddenSize];
        weightsHiddenOutput = new float[hiddenSize + 1, outputSize]; // +1 for bias

        // Fill with random values
        RandomizeWeights(settings.initialWeightRange);

        // First generation starts with pure color (blue = 0)
        blueValue = 0f;
    }

    /// <summary>
    /// Create a neural network by cloning a parent network.
    /// Use this during reproduction to create offspring.
    /// </summary>
    /// <param name="parent">The parent network to clone</param>
    public NeuralNetwork(NeuralNetwork parent)
    {
        inputSize = parent.inputSize;
        hiddenSize = parent.hiddenSize;
        outputSize = parent.outputSize;

        // Create new arrays with same dimensions
        weightsInputHidden = new float[inputSize, hiddenSize];
        weightsHiddenOutput = new float[hiddenSize + 1, outputSize];

        // Copy all weights from parent
        CopyWeightsFrom(parent);

        // Inherit parent's genome color
        this.blueValue = parent.blueValue;
    }

    /// <summary>
    /// Create a neural network from saved genome data.
    /// Use this when loading best performers from previous simulations.
    /// </summary>
    /// <param name="genome">Genome data loaded from JSON file</param>
    public NeuralNetwork(SimulationStatsRecorder.CellGenome genome)
    {
        this.inputSize = genome.inputSize;
        this.hiddenSize = genome.hiddenSize;
        this.outputSize = 2; // Always 2 (rotation, speed)

        // Reconstruct 2D weight matrices from flattened arrays
        weightsInputHidden = Unflatten2DArray(
            genome.weightsInputHidden, inputSize, hiddenSize);
        weightsHiddenOutput = Unflatten2DArray(
            genome.weightsHiddenOutput, hiddenSize + 1, outputSize);

        this.blueValue = genome.blueValue;
    }

    /// <summary>
    /// Unflatten a 1D array back to 2D matrix.
    /// </summary>
    private static float[,] Unflatten2DArray(float[] flat, int rows, int cols)
    {
        float[,] array = new float[rows, cols];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                array[i, j] = flat[i * cols + j];
        return array;
    }

    // ==================== FEEDFORWARD ====================

    /// <summary>
    /// Process inputs through the network and get outputs.
    ///
    /// Flow:
    /// 1. inputs (with bias) → weightsInputHidden → tanh → hidden activations
    /// 2. hidden (with bias) → weightsHiddenOutput → tanh → outputs
    /// </summary>
    /// <param name="rayInputs">Binary ray detections (0 or 1), length must match rayCount</param>
    /// <returns>Array of [rotation, speed] where both are [-1, 1]</returns>
    public float[] FeedForward(float[] rayInputs)
    {
        // Step 1: Prepare input layer (rays + bias)
        float[] inputs = new float[inputSize];
        
        // Copy ray inputs
        int rayCount = inputSize - 1; // Subtract 1 for bias
        for (int i = 0; i < rayCount && i < rayInputs.Length; i++)
        {
            inputs[i] = rayInputs[i];
        }
        
        // Add bias neuron (always 1)
        inputs[inputSize - 1] = 1f;

        // Step 2: Calculate hidden layer activations
        float[] hidden = new float[hiddenSize];
        
        for (int h = 0; h < hiddenSize; h++)
        {
            float sum = 0f;
            
            // Sum weighted inputs
            for (int i = 0; i < inputSize; i++)
            {
                sum += inputs[i] * weightsInputHidden[i, h];
            }
            
            // Apply Tanh activation
            hidden[h] = Tanh(sum);
        }

        // Step 3: Prepare hidden layer with bias for output calculation
        float[] hiddenWithBias = new float[hiddenSize + 1];
        
        for (int h = 0; h < hiddenSize; h++)
        {
            hiddenWithBias[h] = hidden[h];
        }
        
        // Add bias neuron
        hiddenWithBias[hiddenSize] = 1f;

        // Step 4: Calculate output layer
        float[] outputRaw = new float[outputSize];
        
        for (int o = 0; o < outputSize; o++)
        {
            float sum = 0f;
            
            // Sum weighted hidden activations
            for (int h = 0; h < hiddenSize + 1; h++)
            {
                sum += hiddenWithBias[h] * weightsHiddenOutput[h, o];
            }
            
            outputRaw[o] = sum;
        }

        // Step 5: Apply output activations
        float[] outputs = new float[2];
        outputs[0] = Tanh(outputRaw[0]);      // Rotation: [-1, 1]

        // Speed: Use tanh for full range including backward movement
        // -1 = full backward, 0 = stop, +1 = full forward
        // The 1.5x multiplier gives good variation while keeping smooth transitions
        outputs[1] = Tanh(outputRaw[1] * 1.5f);  // Speed: [-1, 1]

        return outputs;
    }

    // ==================== MUTATION ====================

    /// <summary>
    /// Apply mutations to this network's weights.
    /// Call this on offspring after cloning from parent.
    /// 
    /// Two types of mutations:
    /// 1. Perturbation (80%): Add small random value to existing weight
    /// 2. Replacement (20%): Replace weight with new random value
    /// </summary>
    /// <param name="settings">Mutation parameters</param>
    public void Mutate(NeuralNetworkSettings settings)
    {
        float signedWeightChange = 0f;  // Track NET change (positive - negative)
        int mutationCount = 0;

        // Mutate input→hidden weights
        for (int i = 0; i < inputSize; i++)
        {
            for (int h = 0; h < hiddenSize; h++)
            {
                if (UnityEngine.Random.value < settings.mutationRate)
                {
                    float oldWeight = weightsInputHidden[i, h];
                    weightsInputHidden[i, h] = MutateWeight(
                        weightsInputHidden[i, h],
                        settings.mutationStrength,
                        settings.perturbationChance,
                        settings.initialWeightRange,
                        settings.weightClampMin,
                        settings.weightClampMax
                    );
                    // Track SIGNED change (can be positive or negative)
                    signedWeightChange += weightsInputHidden[i, h] - oldWeight;
                    mutationCount++;
                }
            }
        }

        // Mutate hidden→output weights
        for (int h = 0; h < hiddenSize + 1; h++)
        {
            for (int o = 0; o < outputSize; o++)
            {
                if (UnityEngine.Random.value < settings.mutationRate)
                {
                    float oldWeight = weightsHiddenOutput[h, o];
                    weightsHiddenOutput[h, o] = MutateWeight(
                        weightsHiddenOutput[h, o],
                        settings.mutationStrength,
                        settings.perturbationChance,
                        settings.initialWeightRange,
                        settings.weightClampMin,
                        settings.weightClampMax
                    );
                    // Track SIGNED change (can be positive or negative)
                    signedWeightChange += weightsHiddenOutput[h, o] - oldWeight;
                    mutationCount++;
                }
            }
        }

        // Add color drift based on mutations - STRONGER for visible changes
        // More mutations = more drift, creating faster visual divergence
        if (mutationCount > 0)
        {
            // Base drift ±0.1 plus ±0.02 per mutation (scales with mutation count)
            float baseDrift = UnityEngine.Random.Range(-0.1f, 0.1f);
            float scaledDrift = mutationCount * UnityEngine.Random.Range(-0.02f, 0.02f);
            blueValue = Mathf.Clamp01(blueValue + baseDrift + scaledDrift);
        }
    }

    /// <summary>
    /// Apply mutation to a single weight.
    /// </summary>
    private float MutateWeight(float weight, float strength, float perturbChance, 
                               float initRange, float clampMin, float clampMax)
    {
        if (UnityEngine.Random.value < perturbChance)
        {
            // Perturbation: small adjustment to existing weight
            float perturbation = UnityEngine.Random.Range(-strength, strength);
            weight += perturbation;
            
            // Clamp to prevent explosion
            weight = Mathf.Clamp(weight, clampMin, clampMax);
        }
        else
        {
            // Replacement: completely new random weight
            weight = UnityEngine.Random.Range(-initRange, initRange);
        }

        return weight;
    }

    // ==================== HELPER METHODS ====================

    /// <summary>
    /// Fill all weights with random values.
    /// </summary>
    private void RandomizeWeights(float range)
    {
        // Randomize input→hidden weights
        for (int i = 0; i < inputSize; i++)
        {
            for (int h = 0; h < hiddenSize; h++)
            {
                weightsInputHidden[i, h] = UnityEngine.Random.Range(-range, range);
            }
        }

        // Randomize hidden→output weights
        for (int h = 0; h < hiddenSize + 1; h++)
        {
            for (int o = 0; o < outputSize; o++)
            {
                weightsHiddenOutput[h, o] = UnityEngine.Random.Range(-range, range);
            }
        }
    }

    /// <summary>
    /// Copy weights from another network.
    /// </summary>
    private void CopyWeightsFrom(NeuralNetwork source)
    {
        // Copy input→hidden weights
        for (int i = 0; i < inputSize; i++)
        {
            for (int h = 0; h < hiddenSize; h++)
            {
                weightsInputHidden[i, h] = source.weightsInputHidden[i, h];
            }
        }

        // Copy hidden→output weights
        for (int h = 0; h < hiddenSize + 1; h++)
        {
            for (int o = 0; o < outputSize; o++)
            {
                weightsHiddenOutput[h, o] = source.weightsHiddenOutput[h, o];
            }
        }
    }

    /// <summary>
    /// Create a deep copy of this network.
    /// </summary>
    public NeuralNetwork Clone()
    {
        return new NeuralNetwork(this);
    }

    // ==================== ACTIVATION FUNCTIONS ====================

    /// <summary>
    /// Hyperbolic tangent activation function.
    /// Output range: [-1, 1]
    /// Used for hidden layer and rotation output.
    /// </summary>
    private float Tanh(float x)
    {
        // Using Math.Tanh for precision, cast to float
        return (float)Math.Tanh(x);
    }

    /// <summary>
    /// Sigmoid activation function.
    /// Output range: [0, 1]
    /// Used for speed output.
    /// </summary>
    private float Sigmoid(float x)
    {
        return 1f / (1f + (float)Math.Exp(-x));
    }

    // ==================== DEBUG / INFO ====================

    /// <summary>
    /// Get total number of weights in the network.
    /// Useful for debugging and logging.
    /// </summary>
    public int GetTotalWeights()
    {
        return (inputSize * hiddenSize) + ((hiddenSize + 1) * outputSize);
    }

    /// <summary>
    /// Get network architecture as string.
    /// </summary>
    public override string ToString()
    {
        return $"NeuralNetwork [{inputSize - 1} rays + bias → {hiddenSize} hidden → {outputSize} outputs] ({GetTotalWeights()} weights)";
    }
}

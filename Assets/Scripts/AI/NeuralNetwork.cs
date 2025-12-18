using System;
using UnityEngine;

/// <summary>
/// A simple feedforward neural network for agent control.
/// 
/// Architecture:
/// - Input Layer:  [rayCount + 1 bias] neurons
/// - Hidden Layer: [hiddenSize] neurons with Tanh activation
/// - Output Layer: [2] neurons (rotation: Tanh, speed: Sigmoid)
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

    // ==================== CONSTRUCTORS ====================

    /// <summary>
    /// Create a new neural network with random weights.
    /// Use this for the initial generation of agents.
    /// </summary>
    /// <param name="settings">Configuration settings for the network</param>
    /// <param name="rayCount">Actual ray count from the cell's CellRayCast component</param>
    public NeuralNetwork(NeuralNetworkSettings settings, int rayCount)
    {
        inputSize = rayCount + 1; // rays + bias
        hiddenSize = settings.HiddenSize;
        outputSize = settings.OutputSize;

        // Initialize weight matrices
        weightsInputHidden = new float[inputSize, hiddenSize];
        weightsHiddenOutput = new float[hiddenSize + 1, outputSize]; // +1 for bias

        // Fill with random values
        RandomizeWeights(settings.initialWeightRange);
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
    }

    // ==================== FEEDFORWARD ====================

    /// <summary>
    /// Process inputs through the network and get outputs.
    /// 
    /// Flow:
    /// 1. inputs (with bias) → weightsInputHidden → tanh → hidden activations
    /// 2. hidden (with bias) → weightsHiddenOutput → tanh/sigmoid → outputs
    /// </summary>
    /// <param name="rayInputs">Binary ray detections (0 or 1), length must match rayCount</param>
    /// <returns>Array of [rotation, speed] where rotation is [-1,1] and speed is [0,1]</returns>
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
        outputs[1] = Tanh(outputRaw[1]);      // Speed: [-1, 1] (negative = backward)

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
        // Mutate input→hidden weights
        for (int i = 0; i < inputSize; i++)
        {
            for (int h = 0; h < hiddenSize; h++)
            {
                if (UnityEngine.Random.value < settings.mutationRate)
                {
                    weightsInputHidden[i, h] = MutateWeight(
                        weightsInputHidden[i, h],
                        settings.mutationStrength,
                        settings.perturbationChance,
                        settings.initialWeightRange,
                        settings.weightClampMin,
                        settings.weightClampMax
                    );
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
                    weightsHiddenOutput[h, o] = MutateWeight(
                        weightsHiddenOutput[h, o],
                        settings.mutationStrength,
                        settings.perturbationChance,
                        settings.initialWeightRange,
                        settings.weightClampMin,
                        settings.weightClampMax
                    );
                }
            }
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

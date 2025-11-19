using System;
using UnityEngine;

[Serializable]
public class NeuralNetwork
{
    [SerializeField] private int[] layerSizes;
    [SerializeField] private float[][] neurons;
    [SerializeField] private float[][][] weights;
    [SerializeField] private float[][] biases;

    public NeuralNetwork(int[] layers)
    {
        layerSizes = (int[])layers.Clone();
        InitializeNetwork();
        RandomizeWeights();
    }

    private void InitializeNetwork()
    {
        // Initialize neurons
        neurons = new float[layerSizes.Length][];
        for (int i = 0; i < layerSizes.Length; i++)
        {
            neurons[i] = new float[layerSizes[i]];
        }

        // Initialize weights and biases
        weights = new float[layerSizes.Length - 1][][];
        biases = new float[layerSizes.Length - 1][];

        for (int i = 0; i < layerSizes.Length - 1; i++)
        {
            int currentLayerSize = layerSizes[i];
            int nextLayerSize = layerSizes[i + 1];

            weights[i] = new float[nextLayerSize][];
            biases[i] = new float[nextLayerSize];

            for (int j = 0; j < nextLayerSize; j++)
            {
                weights[i][j] = new float[currentLayerSize];
            }
        }
    }

    private void RandomizeWeights()
    {
        for (int i = 0; i < weights.Length; i++)
        {
            for (int j = 0; j < weights[i].Length; j++)
            {
                biases[i][j] = UnityEngine.Random.Range(-1f, 1f);
                for (int k = 0; k < weights[i][j].Length; k++)
                {
                    weights[i][j][k] = UnityEngine.Random.Range(-1f, 1f);
                }
            }
        }
    }

    public float[] FeedForward(float[] inputs)
    {
        if (inputs.Length != layerSizes[0])
        {
            Debug.LogError($"Input size mismatch: expected {layerSizes[0]}, got {inputs.Length}");
            return new float[layerSizes[layerSizes.Length - 1]];
        }

        // Set input layer
        for (int i = 0; i < inputs.Length; i++)
        {
            neurons[0][i] = inputs[i];
        }

        // Feed forward through layers
        for (int layer = 1; layer < layerSizes.Length; layer++)
        {
            for (int neuron = 0; neuron < layerSizes[layer]; neuron++)
            {
                float value = biases[layer - 1][neuron];

                for (int prevNeuron = 0; prevNeuron < layerSizes[layer - 1]; prevNeuron++)
                {
                    value += neurons[layer - 1][prevNeuron] * weights[layer - 1][neuron][prevNeuron];
                }

                neurons[layer][neuron] = ActivationFunctions.Tanh(value);
            }
        }

        return neurons[neurons.Length - 1];
    }

    public NeuralNetwork CreateMutatedCopy(float mutationRate, float mutationStrength)
    {
        NeuralNetwork copy = new (layerSizes);

        // Copy and mutate weights
        for (int i = 0; i < weights.Length; i++)
        {
            for (int j = 0; j < weights[i].Length; j++)
            {
                copy.biases[i][j] = biases[i][j];
                if (UnityEngine.Random.value < mutationRate)
                {
                    copy.biases[i][j] += UnityEngine.Random.Range(-mutationStrength, mutationStrength);
                    copy.biases[i][j] = Mathf.Clamp(copy.biases[i][j], -2f, 2f);
                }

                for (int k = 0; k < weights[i][j].Length; k++)
                {
                    copy.weights[i][j][k] = weights[i][j][k];
                    if (UnityEngine.Random.value < mutationRate)
                    {
                        copy.weights[i][j][k] += UnityEngine.Random.Range(-mutationStrength, mutationStrength);
                        copy.weights[i][j][k] = Mathf.Clamp(copy.weights[i][j][k], -2f, 2f);
                    }
                }
            }
        }

        return copy;
    }
    
    public float GetWeightSum()
    {
    float sum = 0f;
    
    // Sum all weights
    for (int i = 0; i < weights.Length; i++)
    {
        for (int j = 0; j < weights[i].Length; j++)
        {
            for (int k = 0; k < weights[i][j].Length; k++)
            {
                sum += weights[i][j][k];
            }
        }
    }
    
    // Optionally include biases
    for (int i = 0; i < biases.Length; i++)
    {
        for (int j = 0; j < biases[i].Length; j++)
        {
            sum += biases[i][j];
        }
    }
    
    return sum;
    }
}
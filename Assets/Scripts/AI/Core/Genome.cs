using System;
using UnityEngine;

[Serializable]
public class Genome
{
    public NeuralNetwork network;
    public float fitness;
    public int generation;

    public Genome(int[] networkStructure)
    {
        network = new NeuralNetwork(networkStructure);
        fitness = 0f;
        generation = 0;
    }

    public Genome(NeuralNetwork parentNetwork, int parentGeneration = 0)
    {
        network = parentNetwork;
        fitness = 0f;
        generation = parentGeneration + 1;
    }
 
    public Genome CreateOffspring(float mutationRate = 0.1f, float mutationStrength = 0.3f)
    {
        NeuralNetwork childNetwork = network.CreateMutatedCopy(mutationRate, mutationStrength);
        return new Genome(childNetwork, generation);
    }

    public void UpdateFitness(float newFitness)
    {
        fitness = newFitness;
    }
}
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class NEATGenome
{
    public int genomeId;
    public List<NEATNode> nodes;
    public List<NEATConnection> connections;
    public float fitness;
    public int species;

    // Network topology
    public int inputCount;
    public int outputCount;
    
    // Evolution tracking
    public int generation;
    public float survivalTime;
    public int reproductions;

    // Innovation tracking (static for all genomes)
    public static int nextNodeId = 0;
    public static int nextConnectionId = 0;
    public static int nextInnovation = 0;

    public NEATGenome(int inputs, int outputs, int id = 0)
    {
        genomeId = id;
        inputCount = inputs;
        outputCount = outputs;
        fitness = 0f;
        species = 0;
        generation = 0;
        survivalTime = 0f;
        reproductions = 0;

        nodes = new List<NEATNode>();
        connections = new List<NEATConnection>();

        InitializeMinimalNetwork();
    }

    private void InitializeMinimalNetwork()
    {
        // Create input nodes (includes bias)
        for (int i = 0; i < inputCount; i++)
        {
            NEATNode inputNode = new NEATNode(nextNodeId++, NEATNode.NodeType.Input);
            if (i == inputCount - 1) // Last input is bias
            {
                inputNode.bias = 1f;
            }
            nodes.Add(inputNode);
        }

        // Create output nodes
        for (int i = 0; i < outputCount; i++)
        {
            NEATNode outputNode = new NEATNode(nextNodeId++, NEATNode.NodeType.Output);
            nodes.Add(outputNode);
        }

        // Create sparse initial connections (not fully connected)
        // Connect some random inputs to outputs
        for (int outputIndex = inputCount; outputIndex < inputCount + outputCount; outputIndex++)
        {
            // Each output gets 2-3 random input connections
            int connectionCount = Random.Range(2, 4);
            List<int> availableInputIndices = Enumerable.Range(0, inputCount).ToList();
            
            for (int c = 0; c < connectionCount && availableInputIndices.Count > 0; c++)
            {
                int randomIndex = Random.Range(0, availableInputIndices.Count);
                int inputIndex = availableInputIndices[randomIndex];
                availableInputIndices.RemoveAt(randomIndex);

                // Use actual node IDs, not array indices
                int fromNodeId = nodes[inputIndex].id;
                int toNodeId = nodes[outputIndex].id;

                NEATConnection connection = new NEATConnection(
                    nextConnectionId++,
                    fromNodeId,
                    toNodeId,
                    Random.Range(-2f, 2f), // Wider initial weight range for stronger signals
                    nextInnovation++
                );

                connections.Add(connection);
                nodes[inputIndex].AddOutputConnection(connection.id);
                nodes[outputIndex].AddInputConnection(connection.id);
            }
        }
    }

    public NEATGenome CreateOffspring()
    {
        // Create a copy of this genome
        NEATGenome offspring = new NEATGenome(inputCount, outputCount, genomeId);
        offspring.generation = generation + 1;

        // Copy nodes
        offspring.nodes.Clear();
        foreach (NEATNode node in nodes)
        {
            NEATNode newNode = new NEATNode(node.id, node.type);
            newNode.bias = node.bias;
            offspring.nodes.Add(newNode);
        }

        // Copy connections
        offspring.connections.Clear();
        foreach (NEATConnection conn in connections)
        {
            NEATConnection newConn = new NEATConnection(conn);
            offspring.connections.Add(newConn);
        }

        // Rebuild node connection references
        foreach (NEATConnection conn in offspring.connections)
        {
            NEATNode fromNode = offspring.nodes.Find(n => n.id == conn.fromNodeId);
            NEATNode toNode = offspring.nodes.Find(n => n.id == conn.toNodeId);
            
            if (fromNode != null && toNode != null)
            {
                fromNode.AddOutputConnection(conn.id);
                toNode.AddInputConnection(conn.id);
            }
        }

        return offspring;
    }

    public void Mutate()
    {
        // Weight mutation (high probability)
        if (Random.Range(0f, 1f) < 0.8f)
        {
            MutateWeights();
        }

        // Add connection mutation (medium probability)
        if (Random.Range(0f, 1f) < 0.3f)
        {
            MutateAddConnection();
        }

        // Add node mutation (low probability)
        if (Random.Range(0f, 1f) < 0.1f)
        {
            MutateAddNode();
        }

        // Bias mutation (medium probability)
        if (Random.Range(0f, 1f) < 0.4f)
        {
            MutateBias();
        }
    }

    private void MutateWeights()
    {
        foreach (NEATConnection connection in connections)
        {
            connection.MutateWeight(0.9f, 0.1f);
        }
    }

    private void MutateAddConnection()
    {
        // Find two nodes that aren't connected
        List<NEATNode> fromCandidates = nodes.Where(n => n.type != NEATNode.NodeType.Output).ToList();
        List<NEATNode> toCandidates = nodes.Where(n => n.type != NEATNode.NodeType.Input).ToList();

        for (int attempts = 0; attempts < 10; attempts++)
        {
            NEATNode fromNode = fromCandidates[Random.Range(0, fromCandidates.Count)];
            NEATNode toNode = toCandidates[Random.Range(0, toCandidates.Count)];

            // Check if connection already exists
            bool connectionExists = connections.Any(c => c.fromNodeId == fromNode.id && c.toNodeId == toNode.id);
            
            if (!connectionExists && fromNode.id != toNode.id)
            {
                NEATConnection newConnection = new NEATConnection(
                    nextConnectionId++,
                    fromNode.id,
                    toNode.id,
                    Random.Range(-1f, 1f),
                    nextInnovation++
                );

                connections.Add(newConnection);
                fromNode.AddOutputConnection(newConnection.id);
                toNode.AddInputConnection(newConnection.id);
                break;
            }
        }
    }

    private void MutateAddNode()
    {
        if (connections.Count == 0) return;

        // Pick a random connection to split
        NEATConnection connectionToSplit = connections[Random.Range(0, connections.Count)];
        
        if (!connectionToSplit.enabled) return;

        // Disable the old connection
        connectionToSplit.enabled = false;

        // Create new hidden node
        NEATNode newNode = new NEATNode(nextNodeId++, NEATNode.NodeType.Hidden);
        nodes.Add(newNode);

        // Create two new connections through the new node
        NEATConnection conn1 = new NEATConnection(
            nextConnectionId++,
            connectionToSplit.fromNodeId,
            newNode.id,
            1f, // Weight of 1 to preserve signal
            nextInnovation++
        );

        NEATConnection conn2 = new NEATConnection(
            nextConnectionId++,
            newNode.id,
            connectionToSplit.toNodeId,
            connectionToSplit.weight, // Use original weight
            nextInnovation++
        );

        connections.Add(conn1);
        connections.Add(conn2);

        // Update node connections
        NEATNode fromNode = nodes.Find(n => n.id == connectionToSplit.fromNodeId);
        NEATNode toNode = nodes.Find(n => n.id == connectionToSplit.toNodeId);

        if (fromNode != null) fromNode.AddOutputConnection(conn1.id);
        newNode.AddInputConnection(conn1.id);
        newNode.AddOutputConnection(conn2.id);
        if (toNode != null) toNode.AddInputConnection(conn2.id);
    }

    private void MutateBias()
    {
        foreach (NEATNode node in nodes)
        {
            if (Random.Range(0f, 1f) < 0.3f)
            {
                node.bias += Random.Range(-0.1f, 0.1f);
                node.bias = Mathf.Clamp(node.bias, -2f, 2f);
            }
        }
    }

    public float[] ProcessInputs(float[] inputs)
    {
        if (inputs.Length != inputCount)
        {
            Debug.LogError($"Input size mismatch! Expected {inputCount}, got {inputs.Length}");
            return new float[outputCount];
        }

        // Reset all node values
        foreach (NEATNode node in nodes)
        {
            node.Reset();
        }

        // Set input values
        for (int i = 0; i < inputCount; i++)
        {
            nodes[i].value = inputs[i];
        }

        // Process hidden and output nodes in topological order
        ProcessNodesForward();

        // Extract output values
        float[] outputs = new float[outputCount];
        for (int i = 0; i < outputCount; i++)
        {
            outputs[i] = nodes[inputCount + i].value;
        }

        return outputs;
    }

    private void ProcessNodesForward()
    {
        // Simple approach: process all connections multiple times to handle complex topologies
        for (int iteration = 0; iteration < 3; iteration++)
        {
            foreach (NEATConnection connection in connections)
            {
                if (!connection.enabled) continue;

                NEATNode fromNode = nodes.Find(n => n.id == connection.fromNodeId);
                NEATNode toNode = nodes.Find(n => n.id == connection.toNodeId);

                if (fromNode != null && toNode != null && toNode.type != NEATNode.NodeType.Input)
                {
                    toNode.value += fromNode.value * connection.weight;
                }
            }

            // Apply activation function to hidden and output nodes
            foreach (NEATNode node in nodes)
            {
                if (node.type != NEATNode.NodeType.Input)
                {
                    node.value = NEATNode.Tanh(node.value + node.bias);
                }
            }
        }
    }

    public void UpdateFitness(float deltaTime)
    {
        survivalTime += deltaTime;
        fitness = survivalTime + (reproductions * 10f); // Simple fitness: survival time + reproduction bonus
    }

    public void AddReproduction()
    {
        reproductions++;
    }
}

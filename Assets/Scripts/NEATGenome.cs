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

        // Create fully connected initial network for stronger initial signals
        // Connect ALL inputs to ALL outputs to ensure movement happens
        for (int outputIndex = inputCount; outputIndex < inputCount + outputCount; outputIndex++)
        {
            for (int inputIndex = 0; inputIndex < inputCount; inputIndex++)
            {
                int fromNodeId = nodes[inputIndex].id;
                int toNodeId = nodes[outputIndex].id;

                // Use stronger initial weights to ensure visible movement
                float weight = Random.Range(-2.0f, 2.0f);
                
                // Bias connection (last input) - Randomize fully to prevent uniform "forward" bias
                if (inputIndex == inputCount - 1)
                {
                    weight = Random.Range(-2.0f, 2.0f);
                }

                NEATConnection connection = new NEATConnection(
                    nextConnectionId++,
                    fromNodeId,
                    toNodeId,
                    weight,
                    nextInnovation++
                );

                connections.Add(connection);
                nodes[inputIndex].AddOutputConnection(connection.id);
                nodes[outputIndex].AddInputConnection(connection.id);
            }
        }
    }

    public NEATGenome CreateOffspring(int offspringInputCount = -1, int offspringOutputCount = -1)
    {
        // Use provided counts or inherit from parent
        int newInputCount = offspringInputCount > 0 ? offspringInputCount : inputCount;
        int newOutputCount = offspringOutputCount > 0 ? offspringOutputCount : outputCount;
        
        // Create offspring with correct input/output counts
        NEATGenome offspring = new NEATGenome(newInputCount, newOutputCount, genomeId);
        offspring.generation = generation + 1;
        
        // If input/output counts match parent, copy the evolved structure
        if (newInputCount == inputCount && newOutputCount == outputCount && nodes.Count > 0)
        {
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
        }
        // If counts differ, offspring already has fresh minimal network from constructor
        // The evolved weights are lost but that's necessary for different network topology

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

        // Safety check: ensure we have candidates to connect
        if (fromCandidates.Count == 0 || toCandidates.Count == 0)
        {
            return;
        }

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
        // Safety check: ensure we have a valid network structure
        if (nodes == null || nodes.Count == 0 || inputCount == 0 || outputCount == 0)
        {
            Debug.LogWarning($"ProcessInputs: Invalid network structure. Nodes: {nodes?.Count ?? 0}, InputCount: {inputCount}, OutputCount: {outputCount}");
            return new float[] { 0f, 0.5f }; // Default: no rotation, half speed
        }
        
        if (inputs.Length != inputCount)
        {
            Debug.LogError($"Input size mismatch! Expected {inputCount}, got {inputs.Length}");
            return new float[] { 0f, 0.5f }; // Default: no rotation, half speed
        }
        
        // Ensure we have enough nodes for inputs + outputs
        if (nodes.Count < inputCount + outputCount)
        {
            Debug.LogError($"Not enough nodes! Have {nodes.Count}, need at least {inputCount + outputCount}");
            return new float[] { 0f, 0.5f };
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
        // Iterative propagation to handle arbitrary topologies (including potential cycles)
        // We use a double-buffer approach: calculate all sums based on current values, then update.
        // 3 iterations is usually enough for signals to propagate from Input -> Hidden -> Output
        
        Dictionary<int, float> nextStepValues = new Dictionary<int, float>();

        for (int iteration = 0; iteration < 3; iteration++)
        {
            nextStepValues.Clear();

            // 1. Accumulate signals from connections
            foreach (NEATConnection connection in connections)
            {
                if (!connection.enabled) continue;

                NEATNode fromNode = nodes.Find(n => n.id == connection.fromNodeId);
                NEATNode toNode = nodes.Find(n => n.id == connection.toNodeId);

                if (fromNode != null && toNode != null && toNode.type != NEATNode.NodeType.Input)
                {
                    if (!nextStepValues.ContainsKey(toNode.id))
                    {
                        nextStepValues[toNode.id] = 0f;
                    }
                    nextStepValues[toNode.id] += fromNode.value * connection.weight;
                }
            }

            // 2. Apply activation and update node values
            foreach (NEATNode node in nodes)
            {
                if (node.type != NEATNode.NodeType.Input)
                {
                    float sum = nextStepValues.ContainsKey(node.id) ? nextStepValues[node.id] : 0f;
                    // Apply bias and activation
                    node.value = NEATNode.Tanh(sum + node.bias);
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

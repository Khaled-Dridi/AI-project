using System.Collections.Generic;

[System.Serializable]
public class NEATNode
{
    public enum NodeType
    {
        Input,
        Hidden,
        Output
    }

    public int id;
    public NodeType type;
    public float value;
    public float bias;
    public List<int> inputConnections;
    public List<int> outputConnections;

    public NEATNode(int nodeId, NodeType nodeType)
    {
        id = nodeId;
        type = nodeType;
        value = 0f;
        bias = 0f;
        inputConnections = new List<int>();
        outputConnections = new List<int>();
    }

    public void AddInputConnection(int connectionId)
    {
        if (!inputConnections.Contains(connectionId))
        {
            inputConnections.Add(connectionId);
        }
    }

    public void AddOutputConnection(int connectionId)
    {
        if (!outputConnections.Contains(connectionId))
        {
            outputConnections.Add(connectionId);
        }
    }

    public void RemoveInputConnection(int connectionId)
    {
        inputConnections.Remove(connectionId);
    }

    public void RemoveOutputConnection(int connectionId)
    {
        outputConnections.Remove(connectionId);
    }

    public void Reset()
    {
        value = 0f;
    }

    // Sigmoid activation function
    public static float Sigmoid(float x)
    {
        return 1f / (1f + UnityEngine.Mathf.Exp(-x));
    }

    // Tanh activation function (alternative)
    public static float Tanh(float x)
    {
        // Manual implementation of Tanh for Unity compatibility with scaled output
        if (x > 4f) return 1f;
        if (x < -4f) return -1f;
        
        float exp2x = UnityEngine.Mathf.Exp(2f * x);
        float tanh = (exp2x - 1f) / (exp2x + 1f);
        
        // Scale tanh output slightly to reduce clustering around 0
        return tanh * 1.2f; // Amplify the output range slightly
    }
}

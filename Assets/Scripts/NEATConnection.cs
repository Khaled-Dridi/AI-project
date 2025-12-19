[System.Serializable]
public class NEATConnection
{
    public int id;
    public int fromNodeId;
    public int toNodeId;
    public float weight;
    public bool enabled;
    public int innovation;

    public NEATConnection(int connectionId, int from, int to, float connectionWeight, int innovationNumber)
    {
        id = connectionId;
        fromNodeId = from;
        toNodeId = to;
        weight = connectionWeight;
        enabled = true;
        innovation = innovationNumber;
    }

    public NEATConnection(NEATConnection original)
    {
        id = original.id;
        fromNodeId = original.fromNodeId;
        toNodeId = original.toNodeId;
        weight = original.weight;
        enabled = original.enabled;
        innovation = original.innovation;
    }

    public void MutateWeight(float mutationRate, float mutationPower)
    {
        if (UnityEngine.Random.Range(0f, 1f) < mutationRate)
        {
            if (UnityEngine.Random.Range(0f, 1f) < 0.1f) // 10% chance for new random weight
            {
                weight = UnityEngine.Random.Range(-2f, 2f);
            }
            else // 90% chance for adjustment - increased power for more noticeable changes
            {
                weight += UnityEngine.Random.Range(-mutationPower * 5f, mutationPower * 5f);
                weight = UnityEngine.Mathf.Clamp(weight, -5f, 5f); // Clamp to prevent extreme values
            }
        }
    }

    public void Toggle()
    {
        enabled = !enabled;
    }
}

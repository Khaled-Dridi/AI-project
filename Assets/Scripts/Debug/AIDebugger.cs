using UnityEngine;

/// <summary>
/// Debug component to help test the AI neural network input/output system
/// Add this to a cell prefab to see AI decision making in real-time
/// </summary>
public class AIDebugger : MonoBehaviour
{
    [Header("Debug Settings")]
    public bool showDebugInfo = true;
    public bool showRaycastInputs = false;
    public bool showNeuralNetworkOutputs = true;
    
    [Header("Debug Display")]
    public float debugUpdateInterval = 2f;
    
    private CellBrain brain;
    private CellRayCast rayCast;
    private float lastDebugTime = 0f;
    
    void Start()
    {
        brain = GetComponent<CellBrain>();
        rayCast = GetComponent<CellRayCast>();
        
        if (brain == null)
        {
            Debug.LogWarning($"{gameObject.name}: No CellBrain component found!");
        }
        
        if (rayCast == null)
        {
            Debug.LogWarning($"{gameObject.name}: No CellRayCast component found!");
        }
        
        Debug.Log($"AIDebugger attached to {gameObject.name}");
    }
    
    void Update()
    {
        if (!showDebugInfo || Time.time - lastDebugTime < debugUpdateInterval)
            return;
            
        lastDebugTime = Time.time;
        
        if (brain?.GetGenome()?.network != null)
        {
            LogNetworkInfo();
        }
        
        if (showRaycastInputs && rayCast != null)
        {
            LogRaycastInfo();
        }
    }
    
    private void LogNetworkInfo()
    {
        var genome = brain.GetGenome();
        string cellType = GetComponent<CellHunter>() != null ? "Hunter" : "Prey";
        
        string info = $"{gameObject.name} ({cellType}) AI Status:\n" +
                     $"Generation: {genome.generation}\n" +
                     $"Fitness: {genome.fitness:F2}\n" +
                     $"Survival Time: {Time.time:F1}s\n" +
                     $"AI Decisions: Mov={brain.GetAIRotationInput()}, Rot={brain.GetAIRotationInput()}";
        
        Debug.Log(info);
    }
    
    private void LogRaycastInfo()
    {
        if (rayCast != null)
        {
            float[] rayInputs = rayCast.GetAIInputs();
            string rayInfo = $"{gameObject.name} Raycast Data ({rayInputs.Length} inputs):\n";
            
            // Show first 5 rays only to avoid spam
            for (int i = 0; i < rayInputs.Length && i < 10; i += 2)
            {
                if (i + 1 < rayInputs.Length)
                {
                    rayInfo += $"Ray {i/2}: Distance={rayInputs[i]:F2}, Object={rayInputs[i+1]:F2}\n";
                }
            }
            
            Debug.Log(rayInfo);
        }
    }
    
    void OnDrawGizmosSelected()
    {
        if (!showDebugInfo) return;
        
        // Draw AI status visualization above the cell
        Vector3 pos = transform.position + Vector3.up * 3f;
        
        if (brain?.GetGenome() != null)
        {
            var genome = brain.GetGenome();
            
            // Color based on fitness: Red (low) -> Yellow (medium) -> Green (high)
            if (genome.fitness < 5f)
                Gizmos.color = Color.red;
            else if (genome.fitness < 20f)
                Gizmos.color = Color.yellow;
            else
                Gizmos.color = Color.green;
                
            Gizmos.DrawSphere(pos, 0.3f);
            
            // Draw generation indicator
            Gizmos.color = Color.white;
            for (int i = 0; i < genome.generation && i < 5; i++)
            {
                Gizmos.DrawWireCube(pos + Vector3.right * (i * 0.3f - 0.6f), Vector3.one * 0.1f);
            }
        }
    }
}
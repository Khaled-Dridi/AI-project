# Darwin's Lab - Two Scenarios Implementation Handover

## Overview

This document provides complete details for integrating the **scenario selection system**, **headless mode**, and **speed control** features into the Darwin's Lab Unity project. These changes enable switching between experimental configurations and running simulations faster for training.

---

## Branch Information

- **Branch Name:** `two-scenarios`
- **Base Project:** Darwin's Lab Unity neuroevolution simulation
- **Date:** December 2024

---

## Architecture Summary

```
┌─────────────────────────────────────────────────────────────────┐
│                        SCENARIO SYSTEM                          │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  ScenarioSettings (ScriptableObject)                           │
│       │                                                         │
│       ▼                                                         │
│  CellBrain ──────► Builds extra inputs based on scenario       │
│       │                                                         │
│       ▼                                                         │
│  CellRayCast.GetNeuralInputsWithExtras()                       │
│       │                                                         │
│       ▼                                                         │
│  NeuralNetwork.FeedForward(combinedInputs)                     │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                     TRAINING CONTROLS                           │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  GameManager.stepsPerFrame  ◄──── Keys 1-6 (1x to 8x speed)   │
│       │                                                         │
│       ▼                                                         │
│  LifecycleAsync() runs N iterations per frame                  │
│                                                                 │
│  TrainingMode.cs ──► Headless toggle (H key)                   │
│       │              Disables camera + SpriteRenderers         │
│       ▼                                                         │
│  Displays: Hunter/Prey counts, Speed, Headless status          │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

---

## Implemented Scenarios

| ID | Name | Neural Inputs | Description |
|----|------|---------------|-------------|
| A1 | Baseline | Raycasts only | Original behavior - rays detect walls/hunters/prey |
| A2 | Stamina Input | Raycasts + Stamina | Cell knows its own stamina level (0-1 normalized) |

---

## Files Overview

### New Files (2)

| File | Purpose |
|------|---------|
| `Assets/Scripts/AI/ScenarioSettings.cs` | ScriptableObject for scenario configuration |
| `Assets/Scripts/AI/TrainingMode.cs` | Headless mode toggle and simulation info UI |

### Modified Files (4)

| File | Changes |
|------|---------|
| `Assets/Scripts/AI/CellBrain.cs` | Added scenario support, extra inputs building |
| `Assets/Scripts/Cells/CellRayCast.cs` | Added `GetNeuralInputsWithExtras()` method |
| `Assets/Scripts/Cells/CellBase.cs` | Pass stamina reference to brain initialization |
| `Assets/Scripts/GameManager.cs` | Added `stepsPerFrame` and speed control |

---

## Complete Code - New Files

### ScenarioSettings.cs

**Location:** `Assets/Scripts/AI/ScenarioSettings.cs`

```csharp
using UnityEngine;

/// <summary>
/// ScriptableObject that defines which extra inputs are enabled for a scenario.
/// Create instances via Assets > Create > Darwin > Scenario Settings
/// </summary>
[CreateAssetMenu(fileName = "NewScenario", menuName = "Darwin/Scenario Settings")]
public class ScenarioSettings : ScriptableObject
{
    [Header("Scenario Identification")]
    public string scenarioName = "Baseline";
    
    [Header("Extra Neural Inputs")]
    [Tooltip("A2: Include cell's own stamina as neural input (normalized 0-1)")]
    public bool includeStaminaInput = false;
    
    // Future scenario flags:
    // public bool includeDigestionInput = false;    // A3
    // public bool includeHealthInput = false;       // B2
    // public bool includeFoodProximity = false;     // C2
    
    /// <summary>
    /// Returns the total count of extra inputs enabled by this scenario.
    /// Used by CellBrain to size the extraInputs array.
    /// </summary>
    public int ExtraInputCount
    {
        get
        {
            int count = 0;
            if (includeStaminaInput) count++;
            // Add future inputs here
            return count;
        }
    }
}
```

### TrainingMode.cs

**Location:** `Assets/Scripts/AI/TrainingMode.cs`

```csharp
using UnityEngine;
using System.Collections.Generic;
using TMPro;

/// <summary>
/// Provides headless mode toggle and displays simulation info.
/// Attach to a UI Canvas in the scene.
/// </summary>
public class TrainingMode : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private TextMeshProUGUI infoText;
    [SerializeField] private GameManager gameManager;
    
    [Header("State")]
    private bool headlessMode = false;
    private List<SpriteRenderer> allRenderers = new List<SpriteRenderer>();
    
    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
            
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();
    }
    
    void Update()
    {
        // Toggle headless mode with H key
        if (Input.GetKeyDown(KeyCode.H))
        {
            headlessMode = !headlessMode;
            SetHeadlessMode(headlessMode);
        }
        
        UpdateInfoDisplay();
    }
    
    void SetHeadlessMode(bool enabled)
    {
        // Toggle main camera
        if (mainCamera != null)
            mainCamera.enabled = !enabled;
        
        // Toggle all sprite renderers
        allRenderers.Clear();
        allRenderers.AddRange(FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None));
        
        foreach (var renderer in allRenderers)
        {
            if (renderer != null)
                renderer.enabled = !enabled;
        }
        
        Debug.Log($"Headless mode: {(enabled ? "ON" : "OFF")}");
    }
    
    void UpdateInfoDisplay()
    {
        if (infoText == null) return;
        
        int hunterCount = 0;
        int preyCount = 0;
        
        var hunters = FindObjectsByType<HunterCell>(FindObjectsSortMode.None);
        var prey = FindObjectsByType<PreyCell>(FindObjectsSortMode.None);
        
        hunterCount = hunters.Length;
        preyCount = prey.Length;
        
        int speed = gameManager != null ? gameManager.stepsPerFrame : 1;
        string speedText = speed == 1 ? "1x" : $"{speed}x";
        
        infoText.text = $"Hunters: {hunterCount} | Prey: {preyCount}\n" +
                        $"Speed: {speedText} (Keys 1-6)\n" +
                        $"Headless: {(headlessMode ? "ON" : "OFF")} (H)";
    }
}
```

---

## Complete Code - Modified Files

### GameManager.cs Changes

**Location:** `Assets/Scripts/GameManager.cs`

Add this field at the top of the class:

```csharp
[Header("Training")]
[Range(1, 10)]
public int stepsPerFrame = 1;
```

Add this `Update()` method:

```csharp
void Update()
{
    // Speed control keys
    if (Input.GetKeyDown(KeyCode.Alpha1)) stepsPerFrame = 1;
    if (Input.GetKeyDown(KeyCode.Alpha2)) stepsPerFrame = 2;
    if (Input.GetKeyDown(KeyCode.Alpha3)) stepsPerFrame = 3;
    if (Input.GetKeyDown(KeyCode.Alpha4)) stepsPerFrame = 4;
    if (Input.GetKeyDown(KeyCode.Alpha5)) stepsPerFrame = 6;
    if (Input.GetKeyDown(KeyCode.Alpha6)) stepsPerFrame = 8;
}
```

Modify the `LifecycleAsync()` method to run multiple steps:

```csharp
IEnumerator LifecycleAsync()
{
    yield return new WaitForSeconds(3);
    
    while (true)
    {
        // Run multiple simulation steps per frame for speed
        for (int i = 0; i < stepsPerFrame; i++)
        {
            // Existing lifecycle code here:
            // - Physics2D.Simulate(fixedDeltaTime)
            // - OnSimulationStep broadcast
            // - Tick cells
            // - etc.
        }
        
        yield return null;
    }
}
```

### CellBrain.cs Changes

**Location:** `Assets/Scripts/AI/CellBrain.cs`

Add these fields:

```csharp
[Header("Scenario")]
public ScenarioSettings scenarioSettings;

// Runtime references
private StaminaBase stamina;
private float[] extraInputs;
```

Modify `InitializeBrain()` to accept stamina:

```csharp
public void InitializeBrain(NeuralNetworkSettings settings, NeuralNetwork parentBrain, StaminaBase staminaRef)
{
    this.settings = settings;
    this.stamina = staminaRef;
    
    // Initialize extra inputs array based on scenario
    int extraCount = scenarioSettings != null ? scenarioSettings.ExtraInputCount : 0;
    extraInputs = new float[extraCount];
    
    // Calculate total input size
    int rayInputs = cellRaycast != null ? cellRaycast.RayCount * 3 : 0;
    int totalInputs = rayInputs + extraCount;
    
    if (parentBrain != null)
    {
        brain = parentBrain.Clone();
        brain.Mutate(settings.mutationRate, settings.mutationStrength);
    }
    else
    {
        brain = new NeuralNetwork(totalInputs, settings.hiddenLayerSize, 2); // 2 outputs: turn, speed
    }
}
```

Add the `BuildExtraInputs()` method:

```csharp
private void BuildExtraInputs()
{
    if (scenarioSettings == null || extraInputs == null) return;
    
    int index = 0;
    
    // A2: Stamina input
    if (scenarioSettings.includeStaminaInput && stamina != null)
    {
        extraInputs[index++] = stamina.CurrentStamina / stamina.maxStamina; // Normalize to 0-1
    }
    
    // Future inputs would be added here:
    // if (scenarioSettings.includeDigestionInput) { ... }
}
```

Modify `Think()` to use combined inputs:

```csharp
public void Think()
{
    if (brain == null || cellRaycast == null) return;
    
    // Build extra inputs for current scenario
    BuildExtraInputs();
    
    // Get combined inputs (rays + extras)
    float[] inputs = cellRaycast.GetNeuralInputsWithExtras(extraInputs);
    
    // Feed forward through neural network
    float[] outputs = brain.FeedForward(inputs);
    
    // Apply outputs to movement
    movement.SetDesiredDirection(outputs[0]);  // Turn amount
    movement.SetSpeedMultiplier(outputs[1]);   // Speed
}
```

### CellRayCast.cs Changes

**Location:** `Assets/Scripts/Cells/CellRayCast.cs`

Add this method (can be placed near `GetNeuralInputs()`):

```csharp
/// <summary>
/// Returns ray inputs combined with extra scenario inputs.
/// Used by CellBrain when scenario has additional inputs enabled.
/// </summary>
public float[] GetNeuralInputsWithExtras(float[] extraInputs)
{
    float[] rayInputs = GetNeuralInputs();
    
    if (extraInputs == null || extraInputs.Length == 0)
        return rayInputs;
    
    // Combine ray inputs + extra inputs
    float[] combined = new float[rayInputs.Length + extraInputs.Length];
    
    // Copy ray inputs first
    for (int i = 0; i < rayInputs.Length; i++)
        combined[i] = rayInputs[i];
    
    // Then extra inputs
    for (int i = 0; i < extraInputs.Length; i++)
        combined[rayInputs.Length + i] = extraInputs[i];
    
    return combined;
}
```

### CellBase.cs Changes

**Location:** `Assets/Scripts/Cells/CellBase.cs`

In `Start()` method, pass stamina to brain:

```csharp
protected virtual void Start()
{
    // ... existing initialization ...
    
    if (brain != null)
    {
        brain.InitializeBrain(neuralNetworkSettings, null, stamina);
    }
}
```

In `InitializeAsOffspring()` method, pass stamina to brain:

```csharp
public virtual void InitializeAsOffspring(NeuralNetwork parentBrain)
{
    // ... existing code ...
    
    if (brain != null)
    {
        brain.InitializeBrain(neuralNetworkSettings, parentBrain, stamina);
    }
}
```

---

## Neural Network Input Structure

### A1 - Baseline Scenario

| Index | Input Type |
|-------|------------|
| 0-2 | Ray 0: distance, isHunter, isPrey |
| 3-5 | Ray 1: distance, isHunter, isPrey |
| ... | ... |
| N*3-1 | Ray N: distance, isHunter, isPrey |

**Hunter:** 7 rays × 3 = 21 inputs
**Prey:** 16 rays × 3 = 48 inputs

### A2 - Stamina Input Scenario

Same as A1, plus:

| Index | Input Type |
|-------|------------|
| Last | Stamina (normalized 0-1) |

**Hunter:** 21 + 1 = 22 inputs
**Prey:** 48 + 1 = 49 inputs

---

## Unity Setup Instructions

### 1. Create ScriptableObject Assets

1. **Right-click** in Project window → `Assets/`
2. Select **Create > Darwin > Scenario Settings**
3. Create two scenarios:

**ScenarioBaseline.asset:**
- Scenario Name: "Baseline"
- Include Stamina Input: ❌ (unchecked)

**ScenarioStaminaInput.asset:**
- Scenario Name: "Stamina Input"
- Include Stamina Input: ✅ (checked)

### 2. Assign Scenario to Prefabs

1. Open **Hunter prefab** (`Assets/Prefabs/HunterCell.prefab`)
2. Select the **CellBrain** component
3. Assign your desired **Scenario Settings** asset
4. Repeat for **Prey prefab**

### 3. Set Up Training Mode UI

1. Create **Canvas** in scene if not exists
2. Create empty GameObject, add **TrainingMode.cs**
3. Create **TextMeshPro - Text** UI element
4. Assign references:
   - Main Camera → scene camera
   - Info Text → TextMeshPro element
   - Game Manager → GameManager object

### 4. Configure GameManager

1. Select **GameManager** object in scene
2. Verify `stepsPerFrame` field exists (default: 1)
3. Speed can be changed at runtime with keys 1-6

---

## Runtime Controls

| Key | Action |
|-----|--------|
| `1` | Speed 1x (normal) |
| `2` | Speed 2x |
| `3` | Speed 3x |
| `4` | Speed 4x |
| `5` | Speed 6x |
| `6` | Speed 8x |
| `H` | Toggle headless mode |

---

## Extending for New Scenarios

### Adding A3 - Digestion Input

1. **ScenarioSettings.cs** - Add flag:
```csharp
[Tooltip("A3: Include digestion progress as neural input")]
public bool includeDigestionInput = false;
```

2. **ScenarioSettings.cs** - Update ExtraInputCount:
```csharp
public int ExtraInputCount
{
    get
    {
        int count = 0;
        if (includeStaminaInput) count++;
        if (includeDigestionInput) count++;
        return count;
    }
}
```

3. **CellBrain.cs** - Add to BuildExtraInputs():
```csharp
if (scenarioSettings.includeDigestionInput && digestion != null)
{
    extraInputs[index++] = digestion.Progress; // Assumes 0-1 normalized
}
```

4. **Create new ScriptableObject** with the flag enabled

---

## Key Design Decisions

1. **ScriptableObjects for Scenarios**: Allows creating multiple scenario configurations without code changes

2. **Extra Inputs Array**: Dynamic sizing based on scenario flags, future-proofs for additional inputs

3. **stepsPerFrame instead of Time.timeScale**: The project uses a custom game loop with `Time.timeScale = 0`, so speed control must be done by running multiple simulation steps per frame

4. **Headless Mode**: Disables rendering for maximum simulation speed during training

5. **Asymmetric Ray Counts**: Hunters have 7 rays, Prey have 16 rays - this is intentional game design

---

## Troubleshooting

### Neural network input size mismatch
- Ensure all prefabs have the same ScenarioSettings assigned
- Check that `ExtraInputCount` matches the inputs being added in `BuildExtraInputs()`

### Speed control not working
- Verify GameManager has `stepsPerFrame` field
- Check that the custom game loop runs `stepsPerFrame` iterations
- Do NOT use `Time.timeScale` - it's set to 0 in this project

### Headless mode not disabling all renderers
- TrainingMode finds renderers at toggle time
- Newly spawned objects won't be affected until next toggle

### Stamina input always 0
- Ensure `stamina` reference is passed to `InitializeBrain()`
- Check that CellBase.Start() and InitializeAsOffspring() pass the stamina component

---

## File Dependencies Graph

```
NeuralNetworkSettings.asset
        │
        ▼
┌───────────────┐
│   CellBase    │──────────────────┐
└───────┬───────┘                  │
        │ has                      │ has
        ▼                          ▼
┌───────────────┐          ┌──────────────┐
│   CellBrain   │◄─────────│  StaminaBase │
└───────┬───────┘          └──────────────┘
        │ uses
        ▼
┌───────────────────┐      ┌──────────────────────┐
│ ScenarioSettings  │      │     CellRayCast      │
│  (ScriptableObj)  │      │ GetNeuralInputsWithExtras() │
└───────────────────┘      └──────────────────────┘
```

---

## Contact

For questions about this implementation, refer to the original conversation or the commit history on the `two-scenarios` branch.

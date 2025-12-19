# Integration Handover: Speed Control, Headless Mode & Scenario System

## Overview

This document describes the integration of three key features into the Darwin's Lab simulation:

1. **Speed Control** - Accelerate simulation up to 32x for faster training
2. **Headless Mode** - Disable rendering for maximum performance
3. **Scenario System** - Switch between A1 (baseline) and A2 (stamina input) experimental configurations

## Files Created/Modified

### New Files

| File | Purpose |
|------|---------|
| [Scripts/AI/ScenarioSettings.cs](../Assets/Scripts/AI/ScenarioSettings.cs) | ScriptableObject defining A1/A2 scenarios |
| [Scripts/AI/ScenarioManager.cs](../Assets/Scripts/AI/ScenarioManager.cs) | Runtime scenario management and logging |
| [Scripts/TrainingMode.cs](../Assets/Scripts/TrainingMode.cs) | Speed control (1-6 keys) and headless toggle (H key) |

### Modified Files

| File | Changes |
|------|---------|
| [Scripts/GameManager.cs](../Assets/Scripts/GameManager.cs) | Added `stepsPerFrame` and `SetStepsPerFrame()` method |
| [Scripts/AI/NeuralNetwork.cs](../Assets/Scripts/AI/NeuralNetwork.cs) | Constructor now accepts `extraInputs` parameter |
| [Scripts/AI/CellBrain.cs](../Assets/Scripts/AI/CellBrain.cs) | Added scenario support with stamina input |
| [Scripts/Cell/CellBase.cs](../Assets/Scripts/Cell/CellBase.cs) | Passes stamina reference to brain initialization |
| [Scripts/UI/GameSession.cs](../Assets/Scripts/UI/GameSession.cs) | Added `CurrentScenario` for scene data passing |
| [Scripts/UI/MainMenuController.cs](../Assets/Scripts/UI/MainMenuController.cs) | Added scenario dropdown support |

---

## Setup Instructions

### Step 1: Add TrainingMode to Simulation Scene

1. Open `SampleScene` (your simulation scene)
2. Select the GameObject with `GameManager` component
3. Add Component → `TrainingMode`
4. (Optional) Assign `Main Camera` reference if not auto-detected
5. (Optional) Assign UI Text references for speed/headless display

### Step 2: Add ScenarioManager to Simulation Scene

1. Select the same GameObject (or create a new one)
2. Add Component → `ScenarioManager`
3. Leave `Scenario Settings` empty (created at runtime) OR:
   - Create → AI → Scenario Settings
   - Assign the created asset

### Step 3: Add Scenario Dropdown to Main Menu (Optional)

1. Open your MainMenu scene
2. Select the MainMenuController GameObject
3. Create a TMP_Dropdown in your UI
4. Assign it to `Scenario Dropdown` field in MainMenuController

---

## How It Works

### Speed Control System

```
GameManager                    TrainingMode
    │                              │
    │  LifecycleAsync()           │  HandleInput()
    │  ┌──────────────────┐       │  ┌──────────────────┐
    │  │ for (step < N)   │◄──────┤  │ Keys 1-6 pressed │
    │  │   OnUpdate()     │       │  │ SetSpeedLevel()  │
    │  │   Physics step   │       │  └──────────────────┘
    │  └──────────────────┘       │
    │                              │
    │  SetStepsPerFrame(N)◄───────┤
```

**Speed Levels:**
| Key | Level | Steps/Frame | Effective Speed |
|-----|-------|-------------|-----------------|
| 1   | 1     | 1           | 1x (normal)     |
| 2   | 2     | 2           | 2x              |
| 3   | 3     | 4           | 4x              |
| 4   | 4     | 8           | 8x              |
| 5   | 5     | 16          | 16x             |
| 6   | 6     | 32          | 32x (max)       |

### Headless Mode

Press **H** to toggle headless mode:
- Disables main camera rendering
- Simulation continues running (physics, AI, recording)
- Useful for overnight training runs
- Press H again to re-enable visuals

### Scenario System

```
MainMenu                  GameSession              ScenarioManager         CellBrain
    │                         │                         │                      │
    │ User selects A2         │                         │                      │
    │───────────────────────►│                         │                      │
    │                         │ CurrentScenario=A2     │                      │
    │                         │────────────────────────►│                      │
    │                         │                         │ Settings.currentScenario=A2
    │                         │                         │                      │
    │                         │                         │ Cell spawns          │
    │                         │                         │──────────────────────►│
    │                         │                         │                      │ EnsureScenarioSettings()
    │                         │                         │                      │ GetExtraInputCount() → 1
    │                         │                         │                      │ BuildExtraInputs() → [stamina]
```

**Scenarios:**

| Scenario | Extra Inputs | Neural Input Format |
|----------|--------------|---------------------|
| A1 - Baseline | 0 | `[ray0, ray1, ..., rayN, bias]` |
| A2 - Stamina | 1 | `[ray0, ray1, ..., rayN, stamina, bias]` |

---

## Runtime Controls

| Key | Action |
|-----|--------|
| 1 | Speed 1x (normal) |
| 2 | Speed 2x |
| 3 | Speed 4x |
| 4 | Speed 8x |
| 5 | Speed 16x |
| 6 | Speed 32x (max) |
| H | Toggle headless mode |

---

## Architecture Notes

### Neural Network Input Size

The input size is now dynamic:
```
inputSize = rayCount + extraInputs + 1(bias)
```

For example:
- **Hunter A1**: 7 rays + 0 extras + 1 bias = 8 inputs
- **Hunter A2**: 7 rays + 1 extra (stamina) + 1 bias = 9 inputs
- **Prey A1**: 16 rays + 0 extras + 1 bias = 17 inputs
- **Prey A2**: 16 rays + 1 extra (stamina) + 1 bias = 18 inputs

### Recording Compatibility

Recording systems (ReplayRecorder, SimulationStatsRecorder) are called **once per frame** after all simulation steps complete:

```csharp
// GameManager.LifecycleAsync()
for (int step = 0; step < stepsPerFrame; step++)
{
    OnUpdate?.Invoke();
    // Physics...
}
// Record ONCE after all steps
ReplayRecorder.Instance?.RecordFrame();
SimulationStatsRecorder.Instance?.RecordFrame();
```

This means at 32x speed, recordings capture every 32nd simulation frame - important for replay file sizes.

---

## Testing Checklist

- [ ] Speed controls work (keys 1-6)
- [ ] Headless mode toggles (H key)
- [ ] Scenario dropdown shows in MainMenu (if added)
- [ ] A1 baseline works (raycast only)
- [ ] A2 stamina input works (cells respond to energy)
- [ ] Cells spawn and evolve normally
- [ ] Recording systems still work
- [ ] Save/Load genome files work across scenarios

---

## Troubleshooting

### Speed Control Not Working
- Ensure `TrainingMode` component is in scene
- Check Console for "GameManager not found" warning
- Verify GameManager has `SetStepsPerFrame()` method

### Scenario Not Applied
- Check if `ScenarioManager` is in scene
- Verify CellBrain has `scenarioSettings` (auto-fetched from manager)
- Check Console for "[ScenarioManager] CURRENT SCENARIO CONFIGURATION" log

### Stamina Input Not Working (A2)
- Ensure `stamina` component exists on cells
- Check CellBase passes stamina to `InitializeBrain()`
- Verify `BuildExtraInputs()` returns stamina value

---

## Future Extensions

The scenario system is designed for easy extension:

```csharp
public enum Scenario
{
    A1_Baseline,
    A2_Stamina,
    // Add new scenarios here:
    A3_Health,      // Add health as input
    A4_Distance,    // Add distance to nearest enemy
    A5_Velocity,    // Add self velocity
}
```

Update `ExtraInputCount` and `BuildExtraInputs()` in CellBrain to support new scenarios.

# Darwin's Lab - Simulation Tweaks & Improvements

This document tracks all changes made to improve the neuroevolutionary simulation for better, more natural results.

---

## 1. Neural Network Fixes

### 1.1 Speed Output Was Being Ignored (CRITICAL BUG)
**Problem:** The neural network's speed output was completely ignored. All entities moved at the same constant speed.

**Root Cause:** `CellBase.FixedUpdate()` called `Move()` which normalized the direction vector, losing the speed value.

**Fix:** Changed to use `MoveForward()` which correctly applies `aiSpeedInput`:
```csharp
// Before (broken):
cellMovement.Move(cellMovement.GetMovementInput(), transform);

// After (fixed):
cellMovement.MoveForward(transform);
```

**File:** `CellBase.cs`

---

### 1.2 Added Backward Movement
**Problem:** Speed output was [0, 1] using sigmoid - entities could only move forward or stop.

**Fix:** Changed speed activation to tanh [-1, 1]:
```csharp
// Before:
outputs[1] = Sigmoid(outputRaw[1]);  // [0, 1] forward only

// After:
outputs[1] = Tanh(outputRaw[1] * 1.5f);  // [-1, 1] backward/stop/forward
```

**Files:** `NeuralNetwork.cs`, `CellMovement.cs`

---

### 1.3 Improved Initial Behavior Variation
**Problem:** Sigmoid activation clustered outputs around 0.5 - all entities started with similar behavior.

**Fix:** Used scaled tanh with 1.5x multiplier for steeper curve, pushing values toward extremes.

**File:** `NeuralNetwork.cs`

---

## 2. Genome Color Visualization

### 2.1 Initial Color Fixed
**Problem:** Entities started with blue values around 0.5-0.9 instead of pure red/green.

**Fix:** Set `blueValue = 0f` as field initializer and in constructor:
```csharp
public float blueValue = 0f;  // Field initializer
```

**File:** `NeuralNetwork.cs`

---

### 2.2 Stronger Color Drift
**Problem:** Color changes were too subtle to see (only ~11% blue after many generations).

**Fix:** Increased drift from +/-0.05 to +/-0.1 base plus scaled by mutation count:
```csharp
float baseDrift = UnityEngine.Random.Range(-0.1f, 0.1f);
float scaledDrift = mutationCount * UnityEngine.Random.Range(-0.02f, 0.02f);
blueValue = Mathf.Clamp01(blueValue + baseDrift + scaledDrift);
```

**File:** `NeuralNetwork.cs`

---

## 3. Stamina System Improvements

### 3.1 Prey Cooldown Mechanic
**Problem:** Prey experienced rapid start/stop stuttering when stamina hit 0. They would stop, immediately regenerate, then move again.

**Fix:** Added cooldown state - prey must regenerate to 30% before moving again:
```csharp
public float cooldownExitThreshold = 0.3f;
protected bool isInCooldown = false;

public bool IsStaminaDepleted()
{
    if (isInCooldown && Value >= Cap * cooldownExitThreshold)
    {
        isInCooldown = false;
    }
    return Value <= 0 || isInCooldown;
}
```

**File:** `StaminaBase.cs`

---

### 3.2 Hunter Speed-Based Stamina Depletion (PENDING)
**Problem:** Hunters always depleted stamina at full rate, even when stationary. This makes "waiting" strategies impossible.

**Planned Fix:** Stamina depletion will scale with movement speed:
- Stationary: 30% of normal depletion rate
- Full speed: 100% of normal depletion rate
- Gradual scaling in between

```csharp
// TODO: Implement after recording
float depletionMultiplier = Mathf.Lerp(0.3f, 1f, speedFactor);
Value -= staminaDepletionRate * depletionMultiplier * GameManager.DeltaTime;
```

**Files:** `StaminaHunter.cs`, `CellHunter.cs`

**Status:** Reverted for recording. Re-implement after capturing current state.

---

## 4. Population Control

### 4.1 Population Caps
**Problem:** Unlimited reproduction caused performance lag when too many entities spawned.

**Fix:** Added configurable population limits:
```csharp
public int maxPreyCount = 100;
public int maxHunterCount = 50;

public bool CanPreyReproduce()
{
    if (maxPreyCount <= 0) return true; // No limit
    return preyCells.Count < maxPreyCount;
}
```

**Files:** `CellsManager.cs`, `SplitPrey.cs`, `SplitHunter.cs`

---

## 5. Visual Improvements

### 5.1 Eye Sprites Added
**Problem:** Entities were just colored shapes - hard to see which direction they're facing.

**Fix:** Added eye sprites as child objects that face forward:
- Hunter eyes: Cat eyes (`icons8-cat-eyes-100.png`)
- Prey eyes: Cartoon eyes (`icons8-eyes-cartoon-100.png`)

```csharp
[Header("Eye Sprites")]
public Sprite hunterEyesSprite;
public Sprite preyEyesSprite;
public float eyeScale = 2f;           // Size of eyes
public float eyeForwardOffset = 0.2f; // Position toward front
```

**Features:**
- Eyes automatically created as child of visual
- Eyes face forward (same direction entity moves)
- Eyes render on top of body (higher sorting order)
- Each entity type gets its own eye style
- Configurable size and position

**File:** `CellVisuals.cs`

---

## 6. Code Cleanup

### 6.1 Removed Fallback Code
**Problem:** Silent fallbacks masked errors and created unexpected behavior.

**Fix:** Replaced fallbacks with explicit error logging:
```csharp
// Before:
if (parentBrain == null)
{
    InitializeBrain(...);  // Silent fallback
    return;
}

// After:
if (parentBrain == null)
{
    Debug.LogError("Parent brain invalid! Cannot inherit.");
    return;
}
```

**Files:** `CellBrain.cs`, `CellBase.cs`

---

## 7. Selection Pressure Summary

### Hunters
| Behavior | Effect |
|----------|--------|
| Moving fast | High stamina drain, can catch prey |
| Moving slow | Medium stamina drain, harder to catch prey |
| Stationary | Full stamina drain (PENDING: reduce to 30%) |
| Catching prey | Stamina regen (+30%), split progress |
| Stamina = 0 | Death |

### Prey
| Behavior | Effect |
|----------|--------|
| Moving | Stamina drain, split progress increases |
| Stationary | Stamina regen, NO split progress |
| Stamina = 0 | Stop (cooldown), regenerate to 30% |
| Being caught | Death |

---

## 8. Neural Network Architecture

```
INPUT LAYER (11 neurons)
├── Ray 0-9: Binary detection (0 = nothing, 1 = enemy)
└── Bias: Always 1.0

HIDDEN LAYER (8 neurons)
└── Activation: Tanh [-1, 1]

OUTPUT LAYER (2 neurons)
├── Rotation: Tanh [-1, 1] → Left/Right turning
└── Speed: Tanh [-1, 1] → Backward/Stop/Forward

Total weights: 106
```

---

## 9. Mutation Parameters

| Parameter | Value | Effect |
|-----------|-------|--------|
| Mutation Rate | 5% | Only 5% of weights mutate per reproduction |
| Perturbation Chance | 90% | 90% of mutations are small tweaks |
| Mutation Strength | 0.2 | Max perturbation amount |
| Replacement Range | +/-1.0 | Range for complete weight replacement |
| Weight Clamp | [-2, 2] | Prevents weight explosion |

---

## 10. Training Recommendations

- **30 min - 1 hour:** Basic behavioral divergence visible
- **2-4 hours:** Refined behaviors, visible color tribes
- **8+ hours:** Well-evolved predator-prey dynamics

**Signs of successful evolution:**
- Prey actively avoiding hunters
- Hunters pursuing prey
- Color variation showing distinct lineages
- Balanced population (not all prey or all hunters)
- Speed variation (some fast, some slow, some stationary)

---

## 11. Files Modified Summary

| File | Changes |
|------|---------|
| `NeuralNetwork.cs` | Speed output [-1,1], blueValue=0, color drift |
| `CellBase.cs` | Uses MoveForward(), removed fallbacks |
| `CellMovement.cs` | Backward movement support, speed clamping |
| `CellBrain.cs` | Error logging instead of fallbacks |
| `StaminaBase.cs` | Cooldown mechanic |
| `StaminaHunter.cs` | TODO: Speed-based depletion |
| `StaminaPrey.cs` | Unchanged |
| `CellHunter.cs` | Standard stamina depletion |
| `CellPrey.cs` | Movement-based reproduction |
| `CellsManager.cs` | Population limits |
| `SplitPrey.cs` | Population check before spawn |
| `SplitHunter.cs` | Population check before spawn |
| `CellVisuals.cs` | Eye sprites, genome coloring |

---

## 12. Pending Tasks

- [ ] Implement hunter speed-based stamina depletion (after recording)
- [ ] Consider adding distance-based ray inputs (closer = higher value)
- [ ] Add simulation speed controls for faster training

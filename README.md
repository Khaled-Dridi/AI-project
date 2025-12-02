# 🧬 AI Predator-Prey Ecosystem with Evolutionary Neural Networks

## 📋 Project Overview

This Unity project implements a **predator-prey ecosystem simulation** where autonomous agents learn to survive and reproduce using **evolutionary neural networks**. The system uses a **Mini-NEAT-inspired** approach where neural networks evolve both their weights and structure over generations without traditional backpropagation, creating emergent behaviors through natural selection.

## 🎯 Project Goals

- **Simulate realistic ecosystem dynamics** with predator-prey interactions
- **Implement evolutionary AI** that adapts through natural selection rather than supervised learning  
- **Visualize evolution in real-time** through color mutations and behavioral changes
- **Create emergent behaviors** where survival strategies develop organically
- **Built entirely in Unity C#** with no external AI libraries required

## 🏗️ Project Structure

### **Core Architecture**
```
AI-project/
├── Assets/
│   ├── Scripts/
│   │   ├── Cell/                    # Core cell entities
│   │   ├── Movement/                # Physics-based movement system
│   │   ├── Split/                   # Reproduction mechanics
│   │   ├── Stamina/                 # Energy management
│   │   ├── UI/                      # User interface components
│   │   ├── Neural Network Files/    # Mini-NEAT implementation
│   │   └── Managers/                # Scene and population management
│   ├── Scenes/                      # Unity scene files
│   ├── Prefabs/                     # Reusable game objects
│   └── Art/                         # Visual assets
└── ProjectSettings/                 # Unity configuration
```

## 🔬 Original System Architecture

### **Pre-Evolution System (Original Codebase)**

**Cell System:**
- **`CellBase.cs`** - Abstract base class for all cell entities with manual input controls
- **`CellHunter.cs`** - Predator cells that hunt prey and manage digestion
- **`CellPrey.cs`** - Prey cells that avoid predators and regenerate stamina

**Core Systems:**
- **`CellMovement.cs`** - Physics-based movement using Rigidbody2D with WASD input
- **`CellRotation.cs`** - Manual rotation controls (Q/E keys)  
- **`CellRayCast.cs`** - FOV-based environmental detection system
- **`HealthBase.cs`** - Health management and death mechanics
- **`StaminaBase.cs`** - Energy depletion and regeneration
- **`SplitBase.cs`** - Reproduction system triggered by split bars

**Management:**
- **`CellsManager.cs`** - Population spawning and tracking
- **`MapManager.cs`** - Environment boundaries and spawning zones

**UI System:**
- **`StatBar.cs`** - Visual health/stamina/split progress bars
- **`CellStatsChecker.cs`** - Detailed cell information display

## 🧠 Implemented Neural Network Evolution

### **Mini-NEAT Architecture**

**Core Neural Network Classes:**

1. **`NEATNode.cs`**
   - Represents individual neurons (Input/Hidden/Output)
   - Implements activation functions (Sigmoid, Tanh)
   - Manages connection relationships

2. **`NEATConnection.cs`**
   - Weighted connections between neurons
   - Mutation capabilities (weight adjustment, enable/disable)
   - Innovation number tracking for evolution

3. **`NEATGenome.cs`**
   - Complete neural network representation
   - Sparse initialization (not fully connected)
   - Mutation operations:
     - Weight mutations (90% probability)
     - Add connection (30% probability)  
     - Add hidden node (10% probability)
   - Fitness tracking based on survival time + reproduction success

4. **`MiniNEATBrain.cs`**
   - Unity MonoBehaviour component
   - Integrates with existing cell systems
   - Processes 12 inputs: 10 raycasting sensors + health + stamina
   - Outputs 2 values: movement X & Y coordinates

### **Evolution Integration**

**Modified Systems:**
- **`CellBase.cs`** - Now uses AI decision making instead of manual input
- **`CellMovement.cs`** - Enhanced with AI input processing methods  
- **`CellRotation.cs`** - Smart rotation towards movement targets
- **`SplitBase.cs`** - Reproduction creates evolved offspring
- **`CellsManager.cs`** - Population management with evolution tracking

**Reproduction Process:**
1. Cell's split bar reaches 100%
2. `TriggerEvolution()` called
3. Parent genome copied and mutated
4. Offspring spawned with new neural network
5. Slight color mutation indicates genetic changes

## 🎮 Simulation Features

### **Agent Capabilities**
- **Environmental Awareness:** 10-ray FOV system for obstacle/prey/predator detection
- **Autonomous Movement:** AI-controlled navigation based on neural network decisions
- **Energy Management:** Stamina depletion/regeneration affects survival
- **Predator Behaviors:** Hunting, eating, digestion cycles
- **Prey Behaviors:** Evasion, energy conservation, reproduction focus
- **Reproduction:** Successful agents create mutated offspring

### **Evolution Mechanics**
- **Natural Selection:** Only successful agents reproduce
- **Mutation Visualization:** Color changes indicate genetic modifications
- **Fitness Function:** Survival time + reproduction bonuses
- **Population Dynamics:** Configurable population limits and spawn rates
- **Real-time Statistics:** Generation tracking, average fitness, population growth

### **UI Monitoring System**
- **Individual Stats:** Health, stamina, split progress, digestion status
- **Evolution Metrics:** Population count, generation number, average fitness, total reproductions
- **Visual Feedback:** Color-coded mutation indicators and progress bars

## 🔧 Implementation Highlights

### **Smart Integration Design**
- **Backward Compatibility:** Manual input fallback when no AI brain present
- **Modular Architecture:** Neural network can be added/removed per agent
- **Performance Optimized:** Efficient feedforward processing for real-time simulation
- **Unity Native:** No external dependencies, pure C# implementation

### **Testing Configuration**
- **Single Agent Mode:** Start with 1 hunter for evolution observation
- **Population Scaling:** Configurable growth limits (1 → 10+ agents)
- **Fast Reproduction:** Adjustable split rates for rapid evolution testing
- **Debug Visualization:** Neural network state display and ray casting visualization

## 📊 Current Status

**✅ Completed Features:**
- Complete Mini-NEAT neural network implementation
- AI integration with existing cell systems  
- Evolution-based reproduction mechanics
- Real-time fitness tracking and population management
- UI system for monitoring evolution progress
- Single-agent testing configuration

**🔄 Testing Phase:**
- Single agent evolution validation
- Neural network behavior verification
- Population growth dynamics testing
- UI integration with TextMeshPro components

**🎯 Next Steps:**
- Multi-agent population testing
- Predator-prey interaction dynamics
- Advanced evolution metrics tracking
- Performance optimization for larger populations

## 🚀 Getting Started

### **Setup Requirements**
1. **Unity Version:** 6.2 or higher
2. **Required Packages:** TextMeshPro, 2D Physics
3. **Platform:** Windows, Mac, Linux supported

### **Running the Simulation**
1. **Open scene:** `Assets/Scenes/SampleScene`
2. **Configure CellsManager:** Assign hunter/prey prefabs
3. **Add MiniNEATBrain:** Component to cell prefabs  
4. **Setup UI:** Assign EvolutionUI script to Canvas
5. **Press Play:** Watch evolution in action

### **Monitoring Evolution**
- **Population Growth:** Watch cells reproduce and create offspring
- **Behavioral Diversity:** Observe different movement patterns emerge
- **Fitness Progress:** Track survival times and reproduction success
- **Generation Advancement:** Monitor neural network complexity growth

## 🧬 Evolution Mechanics Details

**Mutation Types:**
- **Weight Mutations:** Small adjustments to connection strengths
- **Structural Mutations:** Addition of new neurons and connections
- **Bias Mutations:** Modification of neuron activation thresholds

**Selection Pressure:**
- **Survival Time:** Longer-lived agents have higher fitness
- **Reproduction Success:** Agents that reproduce pass on genes
- **Energy Efficiency:** Smart stamina management improves survival
- **Environmental Adaptation:** Better sensor utilization leads to success

**Emergence Expectations:**
- **Movement Strategies:** Efficient navigation patterns
- **Predator Behaviors:** Hunting optimization, energy conservation
- **Prey Behaviors:** Evasion tactics, hiding strategies  
- **Population Dynamics:** Natural boom/bust cycles
- **Behavioral Diversity:** Multiple successful strategies co-existing

## 📈 Research Potential

This simulation provides a platform for studying:
- **Evolutionary Algorithm Effectiveness**
- **Emergent Behavior Development** 
- **Population Dynamics in AI Systems**
- **Real-time Neural Network Evolution**
- **Predator-Prey Coevolution Patterns**

The system demonstrates how complex behaviors can emerge from simple rules and evolutionary pressure, providing insights into both artificial intelligence and biological evolution principles.
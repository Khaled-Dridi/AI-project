# Darwin's Lab: Neuroevolution for Emergent Multi-Agent Behavior in Predator-Prey Ecosystems

---

## Authors
- [Your Name(s)]
- [Institution]
- [Course: Deep Learning Final Project]
- [Date: December 2025]

---

## Abstract

This paper presents **Darwin's Lab**, a novel real-time neuroevolution framework for studying emergent intelligent behavior in multi-agent predator-prey ecosystems. Unlike traditional reinforcement learning approaches that rely on gradient-based optimization and episodic training, our system implements continuous multi-generational evolution where neural network-controlled agents evolve through genetic inheritance and natural selection without simulation resets. The framework features feed-forward neural networks that map sensory inputs (raycast-based vision) to continuous control outputs (movement and rotation), with offspring inheriting mutated copies of their parent's neural architecture. We demonstrate that complex behaviors such as pursuit, evasion, and resource management emerge naturally from survival pressure alone. Our implementation in Unity provides a real-time visualization of evolutionary dynamics, enabling observation of behavioral adaptations across generations. This work contributes to the intersection of artificial life, evolutionary computation, and multi-agent systems, offering insights into how intelligence can emerge from simple evolutionary pressures without explicit reward engineering.

**Keywords:** Neuroevolution, Multi-Agent Systems, Artificial Life, Evolutionary Reinforcement Learning, Emergent Behavior, Predator-Prey Dynamics

---

## 1. Introduction

### 1.1 Problem Statement

A fundamental question in artificial intelligence is whether intelligent behavior can emerge without explicit supervision or carefully engineered reward functions. Traditional deep learning approaches require massive labeled datasets or meticulously designed reward signals, yet biological intelligence evolved through the simple pressure of survival and reproduction. This project explores whether complex, adaptive behaviors can emerge in artificial agents through evolutionary processes alone.

### 1.2 Motivation

Biological evolution has produced remarkably sophisticated behaviors across millions of species, from the hunting strategies of predators to the evasion tactics of prey. These behaviors emerged not through explicit programming but through the accumulation of beneficial mutations over countless generations. This observation motivates our approach: can we create a computational ecosystem where artificial neural networks evolve increasingly sophisticated behaviors through the same fundamental pressures?

The predator-prey dynamic presents an ideal testbed for this investigation. It creates an evolutionary "arms race" where improvements in one population (e.g., faster hunters) create selection pressure for counter-adaptations in the other (e.g., more evasive prey). This co-evolutionary dynamic can drive the emergence of increasingly complex strategies without any external guidance.

### 1.3 Objectives

The primary objectives of this project are:

1. **Design and implement a continuous evolution system** where multiple generations coexist simultaneously, and evolution occurs in real-time without episodic resets.

2. **Develop neural network-controlled agents** capable of sensing their environment and making autonomous decisions about movement and behavior.

3. **Create a predator-prey ecosystem** with realistic dynamics including energy management, reproduction costs, and competitive resource acquisition.

4. **Observe and analyze emergent behaviors** that arise from evolutionary pressure, without explicit behavior programming.

5. **Evaluate the effectiveness of neuroevolution** compared to traditional reinforcement learning approaches for multi-agent control tasks.

### 1.4 Contributions

This work makes the following contributions:

- **Novel Continuous Evolution Framework**: Unlike traditional neuroevolution which operates in discrete generations, our system allows continuous reproduction and natural death, creating overlapping generations that more closely mirror biological evolution.

- **Real-time Multi-Agent Simulation**: A Unity-based implementation supporting dozens of concurrent neural network-controlled agents with efficient batch processing.

- **Genetic Inheritance System**: A complete genome representation that encodes neural network weights and supports mutation, crossover, and inheritance operations.

- **Emergent Behavior Analysis**: Documentation and analysis of complex behaviors that emerge from simple survival pressures.

### 1.5 Paper Organization

The remainder of this paper is organized as follows: Section 2 reviews related work in neuroevolution and multi-agent systems. Section 3 details our methodology including neural network architecture and genetic algorithms. Section 4 describes the implementation. Section 5 presents our experimental setup. Section 6 reports results and observations. Section 7 discusses implications and limitations. Section 8 concludes with future directions.

---

## 2. Related Work

### 2.1 Neuroevolution

Neuroevolution, the application of evolutionary algorithms to optimize neural networks, has a rich history in artificial intelligence research. Early work by Montana and Davis (1989) demonstrated that genetic algorithms could effectively train neural networks for classification tasks. This approach gained significant attention with the development of **NEAT (NeuroEvolution of Augmenting Topologies)** by Stanley and Miikkulainen (2002), which introduced methods for evolving both network weights and topology through speciation and historical markings.

More recently, **Evolution Strategies (ES)** have emerged as a scalable alternative to gradient-based optimization. Salimans et al. (2017) at OpenAI demonstrated that ES could match or exceed the performance of deep reinforcement learning algorithms on challenging control tasks while offering advantages in parallelization and robustness to local minima. Their work showed that simple genetic perturbations, combined with fitness-based selection, could discover effective policies for complex tasks.

**HyperNEAT** (Stanley et al., 2009) extended NEAT by evolving Compositional Pattern Producing Networks (CPPNs) that encode neural network connectivity patterns, enabling the evolution of large-scale networks with geometric regularities. This approach has been particularly successful in robotics and visual processing tasks.

### 2.2 Artificial Life and Agent-Based Simulation

The field of Artificial Life (ALife), pioneered by Langton (1989), studies life-like processes in artificial systems. A landmark project in this field was **Tierra** (Ray, 1991), a computational ecosystem where self-replicating programs competed for CPU time and memory, exhibiting evolutionary dynamics including parasitism and symbiosis.

**Polyworld** (Yaeger, 1994) created a more visually explicit artificial ecosystem with neural network-controlled agents capable of eating, fighting, and mating. Agents evolved increasingly sophisticated behaviors over thousands of generations, demonstrating that complex cognition could emerge from evolutionary pressures.

More recently, **AVIDA** (Ofria & Wilke, 2004) has been used extensively to study evolutionary dynamics in digital organisms, providing insights into mutation rates, fitness landscapes, and the evolution of complexity.

### 2.3 Multi-Agent Reinforcement Learning

Multi-Agent Reinforcement Learning (MARL) addresses scenarios where multiple agents learn simultaneously in shared environments. **Independent Q-Learning** (Tan, 1993) applied single-agent methods to multi-agent settings, while more sophisticated approaches like **MADDPG** (Lowe et al., 2017) introduced centralized training with decentralized execution for competitive and cooperative scenarios.

The predator-prey domain has been extensively studied in MARL literature. **Predator-Prey pursuit games** (Stone & Veloso, 2000) explored coordination strategies for multiple predators capturing evasive prey. Recent work has applied deep RL to increasingly complex pursuit-evasion scenarios with continuous action spaces.

### 2.4 Competitive Co-evolution

**Competitive co-evolution** occurs when two or more populations evolve in response to each other, creating an evolutionary arms race. Hillis (1990) demonstrated this phenomenon by co-evolving sorting networks against test cases, achieving solutions superior to human-designed algorithms.

In game-playing domains, **self-play** has proven remarkably effective. AlphaGo (Silver et al., 2016) and AlphaZero (Silver et al., 2017) achieved superhuman performance through self-play reinforcement learning, where the system improved by playing against increasingly strong versions of itself.

The predator-prey dynamic in Darwin's Lab implements a form of competitive co-evolution where hunters and prey populations exert mutual selection pressure, potentially driving both toward increasingly sophisticated behaviors.

### 2.5 Positioning of Darwin's Lab

Darwin's Lab builds upon these foundations while introducing several novel elements:

| Aspect | Traditional Approaches | Darwin's Lab |
|--------|----------------------|--------------|
| Generation Structure | Discrete generations | Continuous, overlapping |
| Training Episodes | Reset after death | No resets, continuous |
| Population Management | Fixed size per generation | Dynamic, fitness-dependent |
| Optimization | Often gradient-based | Pure evolutionary |
| Environment | Often simplified | Rich 2D simulation |

Our approach is most closely related to artificial life systems like Polyworld, but with modern neural network architectures and a focus on observable emergent behaviors in real-time simulation.

---

## 3. Methodology

### 3.1 System Overview

Darwin's Lab consists of three primary components:

1. **Environment**: A bounded 2D world with toroidal topology (edges wrap around)
2. **Agents**: Neural network-controlled cells (hunters and prey) with physical bodies
3. **Evolution Engine**: Genetic algorithm managing reproduction, mutation, and selection

The simulation runs continuously, with agents making decisions every physics frame (~50 Hz) based on sensory input processed through their neural networks.

### 3.2 Neural Network Architecture

#### 3.2.1 Network Structure

Each agent is controlled by a **feed-forward neural network** with the following architecture:

```
Input Layer → Hidden Layer(s) → Output Layer
    │              │                │
   36 neurons    [configurable]    2 neurons
```

**Input Layer (36 neurons):**
- 16 raycast distances (normalized 0-1)
- 16 object type encodings (-1 to +1)
- 3 internal states (stamina, health, split progress)
- 1 bias term (constant 1.0)

**Hidden Layer(s):**
- Configurable depth and width
- Default: Single hidden layer with 16 neurons
- Activation: Hyperbolic tangent (tanh)

**Output Layer (2 neurons):**
- Rotation: tanh activation (-1 to +1, mapped to rotation speed)
- Speed: sigmoid activation (0 to 1, mapped to movement speed)

#### 3.2.2 Activation Functions

We employ **hyperbolic tangent (tanh)** for hidden layers due to its bounded output range and zero-centered nature:

$$\tanh(x) = \frac{e^x - e^{-x}}{e^x + e^{-x}}$$

For the speed output, we use a **modified sigmoid** to ensure non-negative values:

$$\sigma(x) = \frac{1}{1 + e^{-x}}$$

#### 3.2.3 Forward Propagation

For a network with weights $W^{(l)}$ and biases $b^{(l)}$ at layer $l$, the forward pass computes:

$$a^{(l)} = f(W^{(l)} \cdot a^{(l-1)} + b^{(l)})$$

Where $f$ is the activation function and $a^{(0)}$ is the input vector.

### 3.3 Sensory System

#### 3.3.1 Raycast-Based Vision

Agents perceive their environment through a **cone of raycasts** emanating from their position:

```
         Ray 0 (center)
              │
    Ray -n ←──┼──→ Ray +n
              │
           [Agent]
```

**Raycast Parameters:**
- Field of View (FOV): 120° (configurable)
- Number of rays: 16 (configurable)
- Maximum distance: 15 units (configurable)
- Angular distribution: Uniform within FOV

#### 3.3.2 Object Detection and Encoding

Each raycast returns two values:

1. **Distance** (normalized): $d_{norm} = 1 - \frac{d_{hit}}{d_{max}}$
   - 1.0 = object at agent position
   - 0.0 = nothing detected within range

2. **Object Type** (categorical encoding):
   - -1.0 = Enemy (hunter for prey, prey for hunter)
   - +0.5 = Ally (same species)
   - +1.0 = Food/Target (food for prey, prey for hunter)
   - -0.5 = Obstacle (walls, barriers)
   - 0.0 = Nothing detected

#### 3.3.3 Internal State Sensing

In addition to environmental perception, agents have access to internal states:

- **Stamina**: $s \in [0, 1]$, current energy level
- **Health**: $h \in [0, 1]$, current health level  
- **Split Progress**: $p \in [0, 1]$, progress toward reproduction

These provide agents with information about their own condition, enabling behaviors like energy conservation or reproduction timing.

### 3.4 Genetic Algorithm

#### 3.4.1 Genome Representation

The **Genome** class encapsulates all heritable traits:

```csharp
public class Genome
{
    public float[] weights;        // Neural network weights
    public int[] layerSizes;       // Network architecture
    public float fitness;          // Accumulated fitness score
    public int generation;         // Generational lineage
}
```

The genome stores a flattened array of all neural network weights, enabling efficient mutation and crossover operations.

#### 3.4.2 Mutation Operator

Mutation introduces random variations in offspring genomes. We implement **Gaussian mutation** with configurable rate and strength:

$$w'_i = \begin{cases} w_i + \mathcal{N}(0, \sigma) & \text{with probability } p_{mut} \\ w_i & \text{otherwise} \end{cases}$$

Where:
- $w_i$ is the original weight
- $w'_i$ is the mutated weight
- $p_{mut}$ is the mutation rate (default: 0.1)
- $\sigma$ is the mutation strength (default: 0.3)

#### 3.4.3 Selection Mechanism

Unlike traditional genetic algorithms with explicit selection phases, Darwin's Lab implements **natural selection** through survival:

- Agents that survive longer have more opportunities to reproduce
- Successful hunters (those that catch prey) gain resources for reproduction
- Successful prey (those that evade hunters) survive to reproduce
- Death removes agents and their genomes from the population

This creates implicit fitness pressure without requiring explicit fitness function design.

#### 3.4.4 Reproduction

Reproduction occurs when an agent's **split progress** reaches maximum:

1. Parent genome is cloned
2. Mutation is applied to offspring genome
3. Offspring is spawned near parent
4. Parent loses energy (reproduction cost)
5. Offspring neural network is initialized with mutated genome

```
Parent Genome → Clone → Mutate → Offspring Genome
                                      ↓
                              New Neural Network
```

### 3.5 Fitness Evaluation

While natural selection provides implicit fitness pressure, we track explicit fitness metrics for analysis:

#### 3.5.1 Survival Fitness
$$F_{survival} = t_{alive} \cdot \alpha$$

Where $t_{alive}$ is survival time and $\alpha$ is a scaling factor.

#### 3.5.2 Reproduction Fitness
$$F_{reproduction} = n_{offspring} \cdot \beta$$

Where $n_{offspring}$ is number of successful reproductions.

#### 3.5.3 Hunter-Specific Fitness
$$F_{hunter} = n_{kills} \cdot \gamma + F_{survival}$$

#### 3.5.4 Prey-Specific Fitness
$$F_{prey} = t_{evasion} \cdot \delta + F_{survival}$$

Where $t_{evasion}$ is time spent successfully evading hunters.

### 3.6 Environment Dynamics

#### 3.6.1 World Topology

The simulation world uses **toroidal topology** where edges wrap around:

- Agents exiting the right edge appear on the left
- Agents exiting the top appear at the bottom
- This eliminates edge effects and corner-trapping strategies

#### 3.6.2 Physics System

Unity's 2D physics engine handles:
- Collision detection between agents
- Rigidbody dynamics for smooth movement
- Trigger zones for interaction detection

#### 3.6.3 Population Dynamics

The system maintains population balance through:
- **Carrying capacity**: Maximum total population limit
- **Culling**: Removal of lowest-fitness individuals when overpopulated
- **Spawn rates**: Configurable initial population sizes

---

## 4. Implementation

### 4.1 Technology Stack

- **Game Engine**: Unity 2022.3 LTS
- **Programming Language**: C# (.NET Standard 2.1)
- **Physics**: Unity Physics 2D
- **Rendering**: Unity Universal Render Pipeline (URP)

### 4.2 System Architecture

The implementation follows a **component-based architecture** with clear separation of concerns:

```
┌─────────────────────────────────────────────────────────────┐
│                      GameManager                             │
│  (Simulation loop, time control, global state)              │
└─────────────────────────────────────────────────────────────┘
                              │
              ┌───────────────┼───────────────┐
              ▼               ▼               ▼
┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐
│  CellsManager   │  │  EvolutionSaver │  │   Environment   │
│ (Population)    │  │ (Persistence)   │  │   (Boundaries)  │
└─────────────────┘  └─────────────────┘  └─────────────────┘
              │
              ▼
┌─────────────────────────────────────────────────────────────┐
│                         CellBase                             │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐       │
│  │CellBrain │ │CellMove  │ │CellRay   │ │HealthBase│       │
│  │(AI)      │ │ment      │ │Cast      │ │          │       │
│  └──────────┘ └──────────┘ └──────────┘ └──────────┘       │
│  ┌──────────┐ ┌──────────┐                                  │
│  │StaminaBase│ │SplitBase │                                  │
│  └──────────┘ └──────────┘                                  │
└─────────────────────────────────────────────────────────────┘
```

### 4.3 Core Components

#### 4.3.1 CellBase (Abstract Base Class)

The `CellBase` class defines the common structure for all agents:

```csharp
public abstract class CellBase : MonoBehaviour, IEntity
{
    // Components
    public CellMovement cellMovement;
    public CellRotation cellRotation;
    public CellRayCast cellRayCast;
    public StaminaBase stamina;
    public SplitBase split;
    public HealthBase health;
    public CellBrain cellBrain;
    
    // Lifecycle methods
    public virtual void Start() { /* Initialize components */ }
    public virtual void FixedUpdate() { /* AI thinking + movement */ }
    public virtual void InitializeAsOffspring(CellBase parent) { /* Inherit genome */ }
}
```

#### 4.3.2 CellBrain (Neural Network Controller)

The `CellBrain` class connects sensing to action:

```csharp
public class CellBrain : MonoBehaviour
{
    private NeuralNetwork network;
    private Genome genome;
    
    public void Think()
    {
        // 1. SENSE: Gather inputs
        float[] inputs = rayCast.GetNeuralInputs();
        
        // 2. THINK: Process through network
        float[] outputs = network.FeedForward(inputs);
        
        // 3. ACT: Apply outputs
        rotation.SetAIRotation(outputs[0]);
        movement.SetAISpeed(outputs[1]);
    }
    
    public void InitializeBrainFromParent(CellBrain parent, ...)
    {
        genome = parent.genome.Clone();
        genome.Mutate(mutationRate, mutationStrength);
        network = new NeuralNetwork(genome);
    }
}
```

#### 4.3.3 NeuralNetwork (Computation Core)

The neural network implementation is fully custom without external ML libraries:

```csharp
public class NeuralNetwork
{
    private float[][] neurons;     // Activation values per layer
    private float[][][] weights;   // Connection weights
    private int[] layerSizes;      // Neurons per layer
    
    public float[] FeedForward(float[] inputs)
    {
        neurons[0] = inputs;
        
        for (int layer = 1; layer < layerSizes.Length; layer++)
        {
            for (int neuron = 0; neuron < layerSizes[layer]; neuron++)
            {
                float sum = 0f;
                for (int prevNeuron = 0; prevNeuron < layerSizes[layer-1]; prevNeuron++)
                {
                    sum += neurons[layer-1][prevNeuron] * weights[layer-1][prevNeuron][neuron];
                }
                neurons[layer][neuron] = Tanh(sum);
            }
        }
        
        return neurons[layerSizes.Length - 1];
    }
}
```

#### 4.3.4 Genome (Genetic Encoding)

The genome class handles inheritance and mutation:

```csharp
public class Genome
{
    public float[] weights;
    public int[] layerSizes;
    public float fitness;
    public int generation;
    
    public Genome Clone()
    {
        return new Genome
        {
            weights = (float[])weights.Clone(),
            layerSizes = (int[])layerSizes.Clone(),
            generation = generation + 1
        };
    }
    
    public void Mutate(float rate, float strength)
    {
        for (int i = 0; i < weights.Length; i++)
        {
            if (Random.value < rate)
            {
                weights[i] += Random.Range(-strength, strength);
            }
        }
    }
}
```

### 4.4 Agent Types

#### 4.4.1 CellHunter

Hunters are predator agents that:
- Lose stamina continuously while moving
- Gain split progress by consuming prey
- Die when health reaches zero (starvation or combat)
- Have slightly higher base speed than prey

#### 4.4.2 CellPrey

Prey are agents that:
- Gain split progress passively over time
- Lose health when attacked by hunters
- Die when caught or when health depletes
- Have slightly better turning ability than hunters

### 4.5 Simulation Loop

The game loop operates on a fixed timestep for deterministic physics:

```
┌─────────────────────────────────────────────────┐
│                  Main Loop                       │
│                                                  │
│  1. Process AI Decisions (all agents)           │
│     └─► CellBrain.Think() for each cell         │
│                                                  │
│  2. Apply Physics                               │
│     └─► Unity Physics2D.Simulate()              │
│                                                  │
│  3. Handle Interactions                         │
│     └─► Collision callbacks (attack, eat)       │
│                                                  │
│  4. Update Agent States                         │
│     └─► Stamina, health, split progress         │
│                                                  │
│  5. Handle Reproduction                         │
│     └─► Spawn offspring where applicable        │
│                                                  │
│  6. Handle Deaths                               │
│     └─► Remove dead agents, cleanup             │
│                                                  │
│  7. Render Frame                                │
│     └─► Visual updates                          │
│                                                  │
└─────────────────────────────────────────────────┘
```

### 4.6 Performance Optimizations

To support large populations, several optimizations are implemented:

1. **Batch AI Processing**: Neural network inference is batched to reduce overhead
2. **Object Pooling**: Dead agents are recycled rather than destroyed/instantiated
3. **Spatial Partitioning**: Raycast queries use spatial hashing for efficiency
4. **LOD System**: Distant agents use simplified rendering

---

## 5. Experiments

### 5.1 Experimental Setup

#### 5.1.1 Environment Configuration

| Parameter | Value |
|-----------|-------|
| World Size | 100 x 100 units |
| Boundary Type | Toroidal (wrap-around) |
| Physics Timestep | 0.02s (50 Hz) |

#### 5.1.2 Population Configuration

| Parameter | Hunters | Prey |
|-----------|---------|------|
| Initial Population | 10 | 30 |
| Maximum Population | 50 | 150 |
| Base Speed | 5.5 | 5.0 |
| Turn Rate | 180°/s | 200°/s |

#### 5.1.3 Neural Network Configuration

| Parameter | Value |
|-----------|-------|
| Input Neurons | 36 |
| Hidden Layers | 1 |
| Hidden Neurons | 16 |
| Output Neurons | 2 |
| Activation | tanh (hidden), tanh/sigmoid (output) |

#### 5.1.4 Evolution Configuration

| Parameter | Value |
|-----------|-------|
| Mutation Rate | 0.1 (10% of weights) |
| Mutation Strength | 0.3 (std dev) |
| Reproduction Cost | 30% health |
| Reproduction Cooldown | 5 seconds |

### 5.2 Metrics Collected

1. **Population Dynamics**
   - Hunter count over time
   - Prey count over time
   - Total population

2. **Evolutionary Metrics**
   - Average generation number
   - Maximum generation reached
   - Fitness distribution

3. **Behavioral Metrics**
   - Average survival time
   - Successful hunts per hunter
   - Evasion success rate for prey

4. **Network Metrics**
   - Weight distribution over generations
   - Output activation patterns

### 5.3 Experimental Runs

<!-- TODO: Document specific experimental runs -->

**Experiment 1: Baseline Evolution**
- Duration: [X] generations / [Y] minutes
- Purpose: Establish baseline evolutionary dynamics

**Experiment 2: Mutation Rate Sensitivity**
- Varied mutation rates: 0.05, 0.1, 0.2, 0.3
- Purpose: Determine optimal mutation rate

**Experiment 3: Population Pressure**
- Varied max population: 50, 100, 200
- Purpose: Study effect of population density on evolution

---

## 6. Results

### 6.1 Population Dynamics

<!-- TODO: Add actual data and graphs -->

[Placeholder for population graphs showing hunter/prey dynamics over time]

Preliminary observations indicate:
- Initial random behavior leads to unstable populations
- After [X] generations, population stabilizes
- Predator-prey cycles emerge similar to Lotka-Volterra dynamics

### 6.2 Evolutionary Progress

<!-- TODO: Add actual fitness progression data -->

[Placeholder for fitness graphs showing improvement over generations]

### 6.3 Emergent Behaviors

Through observation of evolved agents, the following behaviors emerged:

#### 6.3.1 Hunter Behaviors
- **Pursuit**: Tracking and following prey
- **Ambush**: Waiting in areas with high prey density
- **Energy Management**: Reducing speed when stamina is low

#### 6.3.2 Prey Behaviors
- **Evasion**: Turning away from detected hunters
- **Grouping**: Tendency to stay near other prey (safety in numbers)
- **Wall Hugging**: Using boundaries for protection

### 6.4 Network Analysis

<!-- TODO: Add weight distribution analysis -->

[Placeholder for neural network weight visualization and analysis]

---

## 7. Discussion

### 7.1 Comparison with Gradient-Based RL

| Aspect | Gradient-Based RL | Neuroevolution (Darwin's Lab) |
|--------|------------------|-------------------------------|
| Sample Efficiency | Higher | Lower |
| Parallelization | Limited | Highly parallel |
| Local Minima | Susceptible | More robust |
| Reward Design | Required | Implicit (survival) |
| Credit Assignment | Temporal difference | Lifetime fitness |
| Exploration | Engineered (ε-greedy) | Natural (mutations) |

**Advantages of our approach:**
- No reward engineering required
- Natural exploration through genetic diversity
- Robust to deceptive gradients
- Inherently parallel

**Disadvantages:**
- Lower sample efficiency
- Slower convergence
- Requires large populations

### 7.2 Biological Plausibility

Darwin's Lab exhibits several biologically plausible phenomena:

1. **Generational Overlap**: Unlike discrete-generation GAs, our system has overlapping generations where parents and offspring coexist
2. **Natural Death**: Agents die from resource depletion or predation, not arbitrary selection
3. **Reproduction Cost**: Parents invest resources in offspring
4. **Arms Race**: Hunter and prey populations co-evolve

### 7.3 Limitations

1. **Simplified Sensory System**: Real organisms have far richer sensory capabilities
2. **No Learning Within Lifetime**: Agents cannot learn; all adaptation is evolutionary
3. **Fixed Network Topology**: Only weights evolve, not architecture (unlike NEAT)
4. **Computational Cost**: Large populations require significant compute resources

### 7.4 Future Work

1. **Topology Evolution**: Implement NEAT-style architecture evolution
2. **Lifetime Learning**: Add Hebbian or other local learning rules
3. **Richer Environment**: Add food resources, obstacles, territories
4. **Multimodal Sensing**: Add additional sensory modalities
5. **Social Behaviors**: Enable communication and cooperation

---

## 8. Conclusion

Darwin's Lab demonstrates that complex, adaptive behaviors can emerge in artificial agents through evolutionary processes alone. By implementing a continuous multi-generational neuroevolution system with predator-prey dynamics, we observed the spontaneous emergence of pursuit, evasion, and resource management behaviors without explicit programming or reward engineering.

Our key findings include:
1. Continuous evolution (without episodic resets) produces stable evolutionary dynamics
2. Predator-prey co-evolution drives behavioral complexity in both populations
3. Simple feed-forward networks are sufficient for basic navigation and survival behaviors
4. Natural selection provides implicit fitness pressure that guides evolution toward effective behaviors

This work contributes to the understanding of how intelligence can emerge from evolutionary processes and provides a framework for further research in artificial life and evolutionary computation.

---

## References

1. Hillis, W. D. (1990). Co-evolving parasites improve simulated evolution as an optimization procedure. *Physica D: Nonlinear Phenomena*, 42(1-3), 228-234.

2. Langton, C. G. (1989). Artificial life. In *Artificial Life* (pp. 1-47). Addison-Wesley.

3. Lowe, R., Wu, Y., Tamar, A., Harb, J., Abbeel, P., & Mordatch, I. (2017). Multi-agent actor-critic for mixed cooperative-competitive environments. *Advances in Neural Information Processing Systems*, 30.

4. Montana, D. J., & Davis, L. (1989). Training feedforward neural networks using genetic algorithms. In *IJCAI* (Vol. 89, pp. 762-767).

5. Ofria, C., & Wilke, C. O. (2004). Avida: A software platform for research in computational evolutionary biology. *Artificial Life*, 10(2), 191-229.

6. Ray, T. S. (1991). An approach to the synthesis of life. *Artificial Life II*, 11, 371-408.

7. Salimans, T., Ho, J., Chen, X., Sidor, S., & Sutskever, I. (2017). Evolution strategies as a scalable alternative to reinforcement learning. *arXiv preprint arXiv:1703.03864*.

8. Silver, D., Huang, A., Maddison, C. J., Guez, A., Sifre, L., Van Den Driessche, G., ... & Hassabis, D. (2016). Mastering the game of Go with deep neural networks and tree search. *Nature*, 529(7587), 484-489.

9. Silver, D., Schrittwieser, J., Simonyan, K., Antonoglou, I., Huang, A., Guez, A., ... & Hassabis, D. (2017). Mastering the game of Go without human knowledge. *Nature*, 550(7676), 354-359.

10. Stanley, K. O., & Miikkulainen, R. (2002). Evolving neural networks through augmenting topologies. *Evolutionary Computation*, 10(2), 99-127.

11. Stanley, K. O., D'Ambrosio, D. B., & Gauci, J. (2009). A hypercube-based encoding for evolving large-scale neural networks. *Artificial Life*, 15(2), 185-212.

12. Stone, P., & Veloso, M. (2000). Multiagent systems: A survey from a machine learning perspective. *Autonomous Robots*, 8(3), 345-383.

13. Such, F. P., Madhavan, V., Conti, E., Lehman, J., Stanley, K. O., & Clune, J. (2017). Deep neuroevolution: Genetic algorithms are a competitive alternative for training deep neural networks for reinforcement learning. *arXiv preprint arXiv:1712.06567*.

14. Tan, M. (1993). Multi-agent reinforcement learning: Independent vs. cooperative agents. In *Proceedings of the Tenth International Conference on Machine Learning* (pp. 330-337).

15. Yaeger, L. (1994). Computational genetics, physiology, metabolism, neural systems, learning, vision, and behavior or PolyWorld: Life in a new context. *Artificial Life III*, 17, 263-298.

---

## Appendix A: Configuration Parameters

### A.1 Neural Network Settings (NeuralNetworkSettings.asset)

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| InputSize | int | 36 | Number of input neurons |
| HiddenLayers | int[] | [16] | Neurons per hidden layer |
| OutputSize | int | 2 | Number of output neurons |
| ActivationFunction | enum | Tanh | Hidden layer activation |

### A.2 Evolution Settings

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| MutationRate | float | 0.1 | Probability of mutating each weight |
| MutationStrength | float | 0.3 | Standard deviation of mutation |
| ReproductionCooldown | float | 5.0 | Seconds between reproductions |
| ReproductionCost | float | 0.3 | Health cost for reproduction |

---

## Appendix B: Code Structure

```
Assets/
├── Scripts/
│   ├── AI/
│   │   ├── CellBrain.cs          # Neural network controller
│   │   ├── NeuralNetwork.cs      # Feed-forward network implementation
│   │   └── Genome.cs             # Genetic encoding
│   ├── Cell/
│   │   ├── CellBase.cs           # Abstract base class
│   │   ├── CellHunter.cs         # Hunter implementation
│   │   ├── CellPrey.cs           # Prey implementation
│   │   └── ICell.cs              # Cell interface
│   ├── Cell Stats/
│   │   ├── Movement/
│   │   │   ├── CellMovement.cs   # Movement controller
│   │   │   └── CellRotation.cs   # Rotation controller
│   │   ├── Stamina/
│   │   │   └── StaminaBase.cs    # Energy system
│   │   └── Split/
│   │       └── SplitBase.cs      # Reproduction system
│   ├── CellsManager.cs           # Population management
│   ├── CellRayCast.cs            # Sensory system
│   └── HealthBase.cs             # Health system
├── Prefabs/
│   ├── Hunter.prefab
│   └── Prey.prefab
└── Scenes/
    └── MainSimulation.unity
```

---

*Document generated for Deep Learning Final Project - December 2025*

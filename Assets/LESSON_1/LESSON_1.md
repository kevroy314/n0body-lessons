# Lesson 1: Fields as Visual Objects

## Why This Lesson Exists

In Lesson 0, you learned to write colors to textures. Now we transform that texture into a **field**—a grid of values with physical meaning.

A field isn't just pixels. It's **state**. Each cell holds information: temperature, density, alive/dead, velocity. When you stop thinking "texture" and start thinking "field," simulation becomes intuitive.

---

## Learning Objectives

By the end of this lesson, you will:

1. Understand the difference between **scalar fields** (one value per cell) and **vector fields** (direction per cell)
2. Generate procedural noise fields on the GPU
3. Implement **cellular automata** (Game of Life) as your first simulation
4. Build a **diffusion simulation** with continuous values
5. Add **mouse interaction** to write into fields
6. Create **obstacle masks** that modify simulation behavior

---

## Part 1: What Is a Field?

### Scalar Fields

A scalar field assigns **one number** to each point in space:

```
Temperature Field:          Density Field:
┌─────┬─────┬─────┐        ┌─────┬─────┬─────┐
│ 20° │ 22° │ 25° │        │ 0.1 │ 0.3 │ 0.8 │
├─────┼─────┼─────┤        ├─────┼─────┼─────┤
│ 18° │ 21° │ 24° │        │ 0.2 │ 0.5 │ 0.7 │
├─────┼─────┼─────┤        ├─────┼─────┼─────┤
│ 15° │ 19° │ 22° │        │ 0.4 │ 0.6 │ 0.9 │
└─────┴─────┴─────┘        └─────┴─────┴─────┘
```

In a texture: store in one channel (e.g., R channel) or use `RWTexture2D<float>`.

### Vector Fields

A vector field assigns **direction and magnitude** to each point:

```
Velocity Field:
┌─────┬─────┬─────┐
│  →  │  ↗  │  ↑  │    Each cell stores (vx, vy)
├─────┼─────┼─────┤
│  →  │  →  │  ↑  │    e.g., (0.5, 0.0) = moving right
├─────┼─────┼─────┤
│  ↘  │  →  │  ↗  │    e.g., (0.0, -1.0) = moving down
└─────┴─────┴─────┘
```

In a texture: store in RG channels as `float2`, or RGBA as `float4` for 3D + extra data.

### Fields vs. Textures

| Texture Thinking | Field Thinking |
|------------------|----------------|
| "Pixel color" | "Cell state" |
| "Image to display" | "Data to simulate" |
| "Static asset" | "Evolving system" |
| "Sample for rendering" | "Read, compute, write back" |

---

## Part 2: Generating Fields

### Noise as a Starting Point

Procedural noise creates organic-looking patterns without storing image data. It's perfect for:
- Initial conditions (random starting states)
- Terrain generation
- Variation and randomness

**Key insight:** Noise is a **function** of position, not stored data. Given the same (x, y), it always returns the same value.

### The Gradient

The **gradient** of a scalar field is a vector field pointing toward increasing values:

```
Scalar Field:              Gradient (direction of increase):
┌─────┬─────┬─────┐        ┌─────┬─────┬─────┐
│  1  │  2  │  3  │        │  →  │  →  │  →  │
├─────┼─────┼─────┤   →    ├─────┼─────┼─────┤
│  1  │  2  │  3  │        │  →  │  →  │  →  │
├─────┼─────┼─────┤        ├─────┼─────┼─────┤
│  1  │  2  │  3  │        │  →  │  →  │  →  │
└─────┴─────┴─────┘        └─────┴─────┴─────┘
Values increase rightward   Gradient points right
```

Computing gradient: sample neighbors, find the direction of steepest ascent.

---

## Part 3: Iteration = Simulation

### The Core Pattern

Every simulation follows this pattern:

```
1. Read current state from field
2. Compute new state based on rules
3. Write new state to field
4. Repeat next frame
```

This is why we learned ping-pong in Lesson 0. Now we'll use it for actual physics.

### Discrete vs. Continuous

**Discrete fields** (Game of Life):
- Cells are ON or OFF
- Rules are logical: "if exactly 3 neighbors are alive..."
- State changes are abrupt

**Continuous fields** (Diffusion):
- Cells hold real numbers (0.0 to 1.0, or unbounded)
- Rules are mathematical: "new value = average of neighbors"
- State changes are gradual

Both use the same GPU infrastructure. The difference is in the update rules.

---

## Part 4: Boundary Conditions

What happens at the edge of your field?

### Common Approaches

| Type | Behavior | Use Case |
|------|----------|----------|
| **Clamp** | Edge values repeat | Bounded simulations |
| **Wrap** | Opposite edge connects | Infinite/tiling worlds |
| **Zero** | Outside = 0 | Open boundaries |
| **Reflect** | Mirror at edge | Enclosed containers |

### Obstacles

Beyond edges, you can have **internal boundaries**—obstacles that:
- Block flow
- Reflect particles
- Modify rules locally

We'll implement these as a **mask texture**: 0 = empty, 1 = solid.

---

## Part 5: Visualization as Debugging

You can't `Debug.Log()` a million cells. Instead:

| What to check | Visualization |
|---------------|---------------|
| Values present? | Grayscale (black = 0, white = 1) |
| Range correct? | Heatmap (blue = low, red = high) |
| Gradients smooth? | Look for banding or discontinuities |
| Updates happening? | Should change over time |
| Boundaries working? | Check edges and obstacles |

Always start with "can I see anything?" before debugging logic.

---

## Exercises Overview

This lesson has **5 exercises**, each in its own folder:

| Exercise | Concept | What You Build |
|----------|---------|----------------|
| 1. Static Fields | Noise generation | Perlin noise visualizer |
| 2. Game of Life | Discrete simulation | Classic cellular automaton |
| 3. Diffusion | Continuous simulation | Heat spreading |
| 4. Interaction | User input | Paint into fields with mouse |
| 5. Obstacles | Boundary conditions | Walls that block diffusion |

Each exercise has its own scripts and shaders. No code is shared between exercises—you can work on them independently.

---

## Exercise 1: Static Fields (Noise)

**Goal:** Generate and visualize a noise field entirely on the GPU.

**Location:** `Exercise_1_StaticFields/`

### Concepts to Understand First

1. **Noise functions** take a position and return a pseudo-random but smooth value
2. **Octaves** layer multiple noise scales for natural-looking patterns
3. The noise value at any position is **deterministic**—same input = same output

### What You'll Implement

1. A compute shader that writes noise values to a texture
2. A simple hash function for pseudo-randomness
3. Smooth interpolation between grid points

### Verification Questions

1. Why does noise need to be "smooth"? What would happen if each pixel was independently random?
2. If you zoom in on a noise field, what do you expect to see?
3. How would you make the noise pattern move over time?

---

## Exercise 2: Game of Life

**Goal:** Implement Conway's Game of Life as a GPU simulation.

**Location:** `Exercise_2_GameOfLife/`

### Concepts to Understand First

1. Each cell is either **alive (1)** or **dead (0)**
2. Rules depend on counting **live neighbors**
3. All cells update **simultaneously** (that's why we need ping-pong!)

### The Rules

```
For each cell:
  Count live neighbors (8 surrounding cells)
  
  If cell is ALIVE:
    - 2 or 3 neighbors → stays alive
    - Otherwise → dies (underpopulation or overpopulation)
  
  If cell is DEAD:
    - Exactly 3 neighbors → becomes alive (reproduction)
    - Otherwise → stays dead
```

### What You'll Implement

1. Neighbor counting in the compute shader
2. Rule application based on count
3. Random initial state

### Verification Questions

1. What happens if you don't use ping-pong? (Try it!)
2. Why do the rules specify "exactly 3" for birth but "2 or 3" for survival?
3. If you start with a single live cell, what happens? What about two adjacent cells?

---

## Exercise 3: Diffusion

**Goal:** Simulate heat spreading across a surface.

**Location:** `Exercise_3_Diffusion/`

### Concepts to Understand First

1. **Diffusion** moves values from high-concentration to low-concentration areas
2. Mathematically: each cell moves toward the **average of its neighbors**
3. A **diffusion rate** controls how fast this happens

### The Math

```
new_value = current_value + diffusion_rate * (neighbor_average - current_value)
```

Or equivalently:
```
new_value = lerp(current_value, neighbor_average, diffusion_rate)
```

### What You'll Implement

1. Sample the 4 cardinal neighbors (or 8 including diagonals)
2. Compute their average
3. Blend current value toward that average
4. Write result to output

### Verification Questions

1. What happens if diffusion_rate > 1.0? What about negative values?
2. If you place a "hot spot" in the center, how does it evolve over time?
3. Does the simulation ever reach a final state? What would that look like?

---

## Exercise 4: Interaction

**Goal:** Paint values into the field using the mouse.

**Location:** `Exercise_4_Interaction/`

### Concepts to Understand First

1. Mouse position must be **converted to texture coordinates**
2. You can write to specific cells based on distance from mouse
3. Interaction happens **before** simulation step

### Pipeline

```
1. Get mouse position (screen space)
2. Convert to UV (0-1)
3. Convert to texture pixel (0 to width-1)
4. Pass to compute shader
5. Shader writes value at/near that position
6. Then run normal diffusion update
```

### What You'll Implement

1. Mouse position tracking in C#
2. Passing position to shader via SetVector
3. Distance-based writing (brush effect)

### Verification Questions

1. What coordinate system is mouse position in? How do you convert it?
2. If your brush writes a constant value, what happens with diffusion running? Without diffusion?
3. How would you implement an "eraser" (write zeros)?

---

## Exercise 5: Obstacles

**Goal:** Add walls that block diffusion.

**Location:** `Exercise_5_Obstacles/`

### Concepts to Understand First

1. An **obstacle mask** is a separate texture (0 = empty, 1 = solid)
2. When sampling neighbors, skip cells that are solid
3. Solid cells don't update their own values

### Implementation Approaches

**Approach A: Skip in neighbor sampling**
```
If neighbor is solid, don't include in average
```

**Approach B: Zero flux boundary**
```
If neighbor is solid, use current cell's value instead
```

Both create walls, but with slightly different behavior at boundaries.

### What You'll Implement

1. A second texture for the obstacle mask
2. Modified diffusion that respects obstacles
3. Simple obstacle drawing (circles or rectangles)

### Verification Questions

1. What happens to heat trapped in a box? Does it diffuse to zero or stay?
2. If an obstacle is 1 pixel thick, does heat leak through? Should it?
3. How would you make obstacles that *source* heat instead of blocking it?

---

## Deliverables Checklist

Before moving to Lesson 2, ensure you have:

- [ ] Exercise 1: A noise field generator
- [ ] Exercise 2: Working Game of Life
- [ ] Exercise 3: Heat diffusion simulation  
- [ ] Exercise 4: Mouse painting into fields
- [ ] Exercise 5: Obstacles that block diffusion
- [ ] Answers to all verification questions

---

## Key Takeaways

1. **Fields are state, not images.** The texture is just storage.

2. **Iteration is simulation.** Read → compute → write → repeat.

3. **Discrete vs. continuous** is about your rules, not your infrastructure.

4. **Boundaries matter.** Edge behavior affects the whole simulation.

5. **Visualization is debugging.** If you can't see it, you can't fix it.

---

## Glossary

| Term | Definition |
|------|------------|
| **Scalar Field** | Grid where each cell holds one number |
| **Vector Field** | Grid where each cell holds a direction (2D or 3D vector) |
| **Cellular Automaton** | Discrete simulation where cells follow rules based on neighbors |
| **Diffusion** | Process where values spread from high to low concentration |
| **Obstacle Mask** | Texture marking which cells are solid/impassable |
| **Gradient** | Vector field pointing in direction of increasing values |
| **Boundary Condition** | Rule for what happens at edges (clamp, wrap, zero, reflect) |


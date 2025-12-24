# Lesson 0: Shader Mental Model & Tooling

## Why This Lesson Exists

Before you write a single line of simulation code, you need to understand **how the GPU thinks**. The GPU is not a faster CPU—it's a fundamentally different machine with different constraints, different strengths, and different failure modes.

This lesson will save you *weeks* of debugging later. Every concept here will resurface in every lesson that follows.

---

## Learning Objectives

By the end of this lesson, you will:

1. Understand the relationship between **threads**, **thread groups**, and **dispatches**
2. Know how data lives on the GPU (textures, buffers) and how the CPU talks to it
3. Implement the **ping-pong pattern** for iterative updates
4. Build a visualization pipeline to debug GPU state
5. Internalize the mantra: **"Everything is parallel; order must be explicit"**

---

## Part 1: The GPU Execution Model

### Concept: Threads and Thread Groups

The GPU executes code in **massive parallelism**. When you dispatch a compute shader, you're launching thousands (or millions) of threads simultaneously.

```
┌─────────────────────────────────────────────────────────────┐
│                      DISPATCH                                │
│  ┌─────────┐ ┌─────────┐ ┌─────────┐ ┌─────────┐           │
│  │ Group   │ │ Group   │ │ Group   │ │ Group   │  ...      │
│  │ (0,0)   │ │ (1,0)   │ │ (2,0)   │ │ (3,0)   │           │
│  └─────────┘ └─────────┘ └─────────┘ └─────────┘           │
│  ┌─────────┐ ┌─────────┐ ┌─────────┐ ┌─────────┐           │
│  │ Group   │ │ Group   │ │ Group   │ │ Group   │  ...      │
│  │ (0,1)   │ │ (1,1)   │ │ (2,1)   │ │ (3,1)   │           │
│  └─────────┘ └─────────┘ └─────────┘ └─────────┘           │
└─────────────────────────────────────────────────────────────┘

Each Group contains a fixed number of threads (e.g., 8×8 = 64 threads):

┌─────────────────────────┐
│  Thread Group (8×8)     │
│  ┌─┬─┬─┬─┬─┬─┬─┬─┐     │
│  ├─┼─┼─┼─┼─┼─┼─┼─┤     │
│  ├─┼─┼─┼─┼─┼─┼─┼─┤     │
│  ├─┼─┼─┼─┼─┼─┼─┼─┤     │
│  ├─┼─┼─┼─┼─┼─┼─┼─┤     │
│  ├─┼─┼─┼─┼─┼─┼─┼─┤     │
│  ├─┼─┼─┼─┼─┼─┼─┼─┤     │
│  ├─┼─┼─┼─┼─┼─┼─┼─┤     │
│  └─┴─┴─┴─┴─┴─┴─┴─┘     │
└─────────────────────────┘
```

**Key Terms:**

| Term | Meaning |
|------|---------|
| **Thread** | A single execution of your shader code |
| **Thread Group** | A batch of threads that execute together and can share memory | <USER_NOTE>What are the limits on this shared memory?</USER_NOTE>
| **numthreads(X,Y,Z)** | Declares how many threads per group (in the shader) |
| **Dispatch(X,Y,Z)** | Declares how many groups to launch (from C#) |

**Critical Formula:**

```
Total Threads = Dispatch(X,Y,Z) × numthreads(X,Y,Z)
```

For a 512×512 texture with `[numthreads(8,8,1)]`: <USER_NOTE>Why 8, 8, 1 here? Is that like we're saying we're operating with an 8x8 'image kernel'? I get how the math adds up, but why would we break 512x512 up by 8 first?</USER_NOTE>
- You need `512/8 = 64` groups in X
- You need `512/8 = 64` groups in Y
- Dispatch: `(64, 64, 1)`
- Total threads: `64 × 64 × 8 × 8 = 262,144` (one per pixel!)

### Concept: Global Thread ID

Inside your shader, you identify which thread you are using:

```hlsl
[numthreads(8,8,1)]
void CSMain (uint3 id : SV_DispatchThreadID)
{
    // id.xy gives you coordinates from (0,0) to (width-1, height-1)
    // This is the GLOBAL position across all thread groups
}
```

There are other ID semantics you'll see:

| Semantic | Meaning |
|----------|---------|
| `SV_DispatchThreadID` | Global thread position across entire dispatch |
| `SV_GroupID` | Which thread group this thread belongs to |
| `SV_GroupThreadID` | Position within the thread group |
| `SV_GroupIndex` | Flattened index within the group |

For most texture work, you only need `SV_DispatchThreadID`.

---

## Part 2: GPU Memory Types

### RWTexture2D (Read-Write Texture)

This is the workhorse for field simulations. It's a 2D grid of values that both the GPU and CPU can access.

```hlsl
// In compute shader:
RWTexture2D<float4> Result;  // RGBA texture, read AND write

// Writing to it:
Result[id.xy] = float4(1, 0, 0, 1);  // Red pixel at position id.xy
```

**Important:** Unlike regular textures, RWTextures don't use samplers. You access them with integer coordinates.

### StructuredBuffer / RWStructuredBuffer

For non-grid data (particle lists, arbitrary structs):

```hlsl
struct Particle {
    float2 position;
    float2 velocity;
};

RWStructuredBuffer<Particle> particles;

// Access:
Particle p = particles[index];
```

### CPU ↔ GPU Synchronization

**This is expensive.** Every time you:
- Read GPU data back to CPU
- Upload new data to GPU
- Change shader parameters

...you create a **synchronization point** where the CPU waits for the GPU (or vice versa).

**Rule of Thumb:** Upload once, compute many times, download rarely.

---

## Part 3: The Ping-Pong Pattern

### The Problem

Imagine this shader:

```hlsl
[numthreads(8,8,1)]
void CSMain (uint3 id : SV_DispatchThreadID)
{
    // Read neighbors
    float left = Texture[id.xy + int2(-1, 0)];
    float right = Texture[id.xy + int2(1, 0)];
    
    // Write result
    Texture[id.xy] = (left + right) / 2.0;  // RACE CONDITION!
}
```

**What's wrong?** Threads execute in *undefined order*. When thread (5,5) reads from (4,5), that value might be:
- The *old* value (before this frame)
- The *new* value (another thread already wrote)
- Something in between (during the write)

### The Solution: Ping-Pong

Use **two textures**. Read from one, write to the other. Swap every frame.

```
Frame N:   Read A → Write B
Frame N+1: Read B → Write A
Frame N+2: Read A → Write B
...
```

```hlsl
Texture2D<float4> Input;      // Read-only this frame
RWTexture2D<float4> Output;   // Write-only this frame

[numthreads(8,8,1)]
void CSMain (uint3 id : SV_DispatchThreadID)
{
    float left = Input[id.xy + int2(-1, 0)];
    float right = Input[id.xy + int2(1, 0)];
    
    Output[id.xy] = (left + right) / 2.0;  // Safe!
}
```

---

## Part 4: Debugging Without Print Statements

You can't `Debug.Log()` from a shader. Your debugging tools are:

1. **Visualization** - Render your data as colors
2. **Specific Test Cases** - Set up inputs with known correct outputs
3. **Single-Thread Testing** - Dispatch only 1 thread, check that one pixel
4. **Color-Coding States** - Use distinct colors for different conditions

### Example: Visualizing Coordinates

```hlsl
// Turn position into color
float4 color = float4(
    id.x / (float)width,   // Red increases left→right
    id.y / (float)height,  // Green increases bottom→top
    0,                      // No blue
    1                       // Full alpha
);
```

This should produce a gradient: black (bottom-left) → red (bottom-right) → green (top-left) → yellow (top-right).

---

## Exercise 1: Hello Compute

**Goal:** Write a compute shader that fills a texture with `(x, y)` coordinates as colors.

### Setup

1. Create a new Unity scene
2. Add the scripts and shaders from this lesson's folder
3. Attach `ComputeController.cs` to an empty GameObject

### Your Tasks

Open `Shaders/HelloCompute.compute` and complete the `TODO` sections:

1. **Declare the output texture** with the correct type
2. **Calculate the UV coordinates** (0 to 1 range)
3. **Write the color** to the output texture

### Expected Result

You should see a gradient texture:
- Bottom-left: Black
- Bottom-right: Red  
- Top-left: Green
- Top-right: Yellow

### Verification Questions

Before moving on, answer these:

1. If your texture is 256×256 and your thread group is 8×8, how many groups do you dispatch in X? In Y?
2. What happens if you dispatch too few groups? (Try it!)
3. What happens if a thread writes outside the texture bounds?

---

## Exercise 2: Ping-Pong Update

**Goal:** Create two textures that ping-pong. Each frame, increment every pixel's value by a small amount.

### Your Tasks

Open `Shaders/HelloCompute.compute` and find the `PingPong` kernel:

1. **Sample the input texture** at the current position
2. **Increment the value** by a small amount (0.01)
3. **Clamp the result** to prevent overflow
4. **Write to the output texture**

In `Scripts/ComputeController.cs`:

1. **Create two RenderTextures** instead of one
2. **Implement the swap logic** after each dispatch
3. **Bind the correct textures** before dispatch

### Expected Result

The texture should slowly fade from black to white over several seconds.

### Verification Questions

1. What happens if you read and write to the same texture? (Comment out the swap and try it!)
2. Why do we need `enableRandomWrite = true` on the textures?
3. What's the relationship between `Dispatch()` arguments and `numthreads`?

---

## Exercise 3: Visualization Shader

**Goal:** Create a fragment shader that displays your compute output with a colormap.

### Your Tasks

Open `Shaders/Visualizer.shader` and complete:

1. **Sample the texture** in the fragment shader
2. **Apply a simple colormap** (we'll use grayscale → heat map)
3. **Display on a quad** that fills the screen

### Expected Result

Your ping-pong texture displayed with a heat map:
- Low values: Dark blue/purple
- Medium values: Red/orange  
- High values: Yellow/white

---

## Deliverables Checklist

Before moving to Lesson 1, ensure you have:

- [ ] A working compute shader that writes to a texture
- [ ] A ping-pong system that updates state over time
- [ ] A visualization shader that displays GPU data
- [ ] A C# script that ties everything together
- [ ] Answers to all verification questions (write them down!)

---

## Key Takeaways

1. **Threads execute in parallel, not in sequence.** Never assume order.

2. **Thread groups are your unit of dispatch.** Match them to your texture size.

3. **Ping-pong prevents race conditions.** Read from A, write to B, swap.

4. **CPU↔GPU transfers are expensive.** Minimize them.

5. **Visualization is your debugger.** Learn to read colors as data.

---

## Common Mistakes (And How to Fix Them)

| Symptom | Likely Cause | Fix |
|---------|--------------|-----|
| Black texture | Wrong dispatch size or texture not bound | Check Dispatch() matches texture size ÷ numthreads |
| Checkerboard pattern | Reading/writing same texture | Implement ping-pong |
| Only corner updated | Dispatch is (1,1,1) | Dispatch enough groups for entire texture |
| Garbage/noise | Texture not initialized | Clear texture on creation |
| Crash on play | Null compute shader reference | Assign shader in Inspector |

---

## Next Steps

Once you've completed all exercises and can explain the verification questions, you're ready for **Lesson 1: Fields as Visual Objects**, where we'll use these tools to build actual simulations.

---

## Glossary

| Term | Definition |
|------|------------|
| **Compute Shader** | A GPU program that runs arbitrary computation (not tied to rendering) |
| **Dispatch** | The CPU command that launches thread groups on the GPU |
| **Thread Group** | A batch of threads that execute together; size defined by `numthreads` |
| **RWTexture2D** | A 2D texture that can be both read and written by shaders |
| **Ping-Pong** | Double-buffering technique: read from A, write to B, swap each frame |
| **UAV** | Unordered Access View; the DirectX term for writable GPU resources |
| **SV_DispatchThreadID** | Semantic that gives each thread its unique global position |


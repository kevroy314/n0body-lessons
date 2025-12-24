# Lesson 0: Answer Key

> **⚠️ STOP!** Only read this after attempting the exercises yourself. Struggling with the code is part of learning!

---

## Exercise 1: HelloCompute.compute - CSMain Kernel

### Declaring the Output Texture

```hlsl
RWTexture2D<float4> Result;
```

**Why this works:**
- `RWTexture2D` = Read-Write 2D Texture (can both sample and write)
- `<float4>` = Each pixel stores 4 floats (RGBA)
- `Result` = Name must match what C# binds via `SetTexture()`

### Calculating UV Coordinates

```hlsl
float u = id.x / (float)TextureWidth;
float v = id.y / (float)TextureHeight;
```

**Why the cast to float?**
- `id.x` is a `uint`, `TextureWidth` is an `int`
- Integer division truncates: `5 / 10 = 0`, not `0.5`
- Cast one operand to float to force floating-point division

**Alternative (also correct):**
```hlsl
float u = (float)id.x / TextureWidth;
// or
float u = id.x / (TextureWidth * 1.0);
```

### Writing the Color

```hlsl
Result[id.xy] = float4(u, v, 0, 1);
```

**Why this works:**
- `id.xy` gives us the 2D coordinate (a `uint2`)
- `float4(u, v, 0, 1)` creates RGBA color
- `Result[id.xy] = ...` writes to that pixel

---

## Exercise 1: ComputeController.cs - Initialization

### Creating the RenderTexture

```csharp
_textureA = new RenderTexture(textureSize, textureSize, 0, RenderTextureFormat.ARGBFloat);
_textureA.enableRandomWrite = true;
_textureA.Create();
```

**Critical Points:**
- `depth: 0` - We don't need a depth buffer for compute output
- `ARGBFloat` - 32-bit per channel, matches `float4` in shader
- `enableRandomWrite = true` - **REQUIRED** for compute shader writes
- `Create()` - Actually allocates GPU memory

### Binding and Dispatching

```csharp
void DispatchHelloCompute()
{
    computeShader.SetTexture(_kernelCSMain, "Result", _textureA);
    
    int groups = textureSize / 8;
    computeShader.Dispatch(_kernelCSMain, groups, groups, 1);
}
```

**Why `textureSize / 8`?**
- Shader uses `[numthreads(8, 8, 1)]`
- For 512×512 texture: 512 / 8 = 64 groups in each dimension
- Total groups: 64 × 64 = 4,096
- Total threads: 64 × 64 × 8 × 8 = 262,144 (one per pixel!)

---

## Exercise 2: HelloCompute.compute - PingPong Kernel

### Sampling the Input Texture

```hlsl
float4 current = Input.Load(int3(id.xy, 0));
```

**Why `.Load()` instead of indexing?**
- `Texture2D` (non-RW) requires `.Load()` or a sampler
- `int3(id.xy, 0)` = x, y position, mip level 0
- `.Load()` does nearest-neighbor sampling (exact pixel)

**Alternative using a sampler:**
```hlsl
// Would need: SamplerState sampler_Input;
// float4 current = Input.SampleLevel(sampler_Input, uv, 0);
// More complex, Load() is simpler for integer coordinates
```

### Incrementing and Clamping

```hlsl
float4 next = current + float4(0.01, 0.01, 0.01, 0);
next = saturate(next);
```

**Why not increment alpha?**
- Alpha = 1 means fully opaque
- Incrementing it has no visual effect (already maxed)
- Keeps our math clean

**What does `saturate()` do?**
- Clamps all components to [0, 1]
- Equivalent to: `clamp(next, 0.0, 1.0)`
- Prevents values > 1 from wrapping or causing issues

---

## Exercise 2: ComputeController.cs - Ping-Pong

### Creating Both Textures

```csharp
_textureA = new RenderTexture(textureSize, textureSize, 0, RenderTextureFormat.ARGBFloat);
_textureA.enableRandomWrite = true;
_textureA.Create();

_textureB = new RenderTexture(textureSize, textureSize, 0, RenderTextureFormat.ARGBFloat);
_textureB.enableRandomWrite = true;
_textureB.Create();
```

### Binding and Swapping

```csharp
void DispatchPingPong()
{
    RenderTexture input = _pingPongFlip ? _textureB : _textureA;
    RenderTexture output = _pingPongFlip ? _textureA : _textureB;
    
    computeShader.SetTexture(_kernelPingPong, "Input", input);
    computeShader.SetTexture(_kernelPingPong, "Output", output);
    
    int groups = textureSize / 8;
    computeShader.Dispatch(_kernelPingPong, groups, groups, 1);
    
    _pingPongFlip = !_pingPongFlip;
    
    UpdateDisplayTexture();
}
```

**Why swap AFTER dispatch?**
- Dispatch is asynchronous (returns immediately)
- But the swap is about C# state, not GPU state
- We swap so NEXT frame knows which texture to read/write

---

## Exercise 3: Visualizer.shader

### Sampling the Texture

```hlsl
float4 texColor = tex2D(_MainTex, i.uv);
```

**Why `tex2D()` here but `Load()` in compute?**
- Fragment shaders use samplers (hardware texture filtering)
- `tex2D()` can do bilinear interpolation, mipmapping, etc.
- Compute shaders typically want exact pixel values

### Heatmap Implementation

Simple approach:
```hlsl
float4 Heatmap(float value)
{
    // Simple RGB ramp
    float r = saturate(value * 2.0);              // 0→0.5: 0→1, 0.5→1: 1
    float g = saturate(2.0 - abs(value - 0.5) * 4.0); // Peaks at 0.5
    float b = saturate(1.0 - value * 2.0);        // 0→0.5: 1→0, then 0
    
    return float4(r, g, b, 1);
}
```

Better "jet" colormap:
```hlsl
float4 Heatmap(float value)
{
    float4 color;
    
    if (value < 0.25)
    {
        // Blue to Cyan
        color = lerp(float4(0, 0, 0.5, 1), float4(0, 1, 1, 1), value * 4.0);
    }
    else if (value < 0.5)
    {
        // Cyan to Green
        color = lerp(float4(0, 1, 1, 1), float4(0, 1, 0, 1), (value - 0.25) * 4.0);
    }
    else if (value < 0.75)
    {
        // Green to Yellow
        color = lerp(float4(0, 1, 0, 1), float4(1, 1, 0, 1), (value - 0.5) * 4.0);
    }
    else
    {
        // Yellow to Red
        color = lerp(float4(1, 1, 0, 1), float4(1, 0, 0, 1), (value - 0.75) * 4.0);
    }
    
    return color;
}
```

---

## Verification Question Answers

### Exercise 1 Questions

**Q: If your texture is 256×256 and your thread group is 8×8, how many groups do you dispatch in X? In Y?**

A: 256 / 8 = **32 groups in X**, **32 groups in Y**. Total: 32 × 32 = 1,024 groups, launching 32 × 32 × 8 × 8 = 65,536 threads.

**Q: What happens if you dispatch too few groups?**

A: Only part of the texture gets processed. If you dispatch (16, 16, 1) for a 256×256 texture, only a 128×128 corner (16 × 8 = 128) gets written. The rest stays black/uninitialized.

**Q: What happens if a thread writes outside the texture bounds?**

A: Undefined behavior! Could be:
- Ignored (best case)
- Write to random memory (bad)
- Crash the GPU driver (worst)

That's why we have the safety check:
```hlsl
if (id.x >= (uint)TextureWidth || id.y >= (uint)TextureHeight)
    return;
```

### Exercise 2 Questions

**Q: What happens if you read and write to the same texture?**

A: Race condition! Some threads will read old values, some will read values written by other threads. Results are:
- Non-deterministic (different each run)
- Often shows "striping" or "checkerboard" patterns
- Simulation becomes unstable

**Q: Why do we need `enableRandomWrite = true`?**

A: By default, textures are optimized for sequential reading (rendering). `enableRandomWrite` tells Unity/DirectX to allocate the texture as a UAV (Unordered Access View), which allows compute shaders to write to arbitrary locations.

**Q: What's the relationship between Dispatch() arguments and numthreads?**

A: 
```
Total Threads = Dispatch(X,Y,Z) × numthreads(X,Y,Z)
```

For a texture of size W×H with numthreads(TX, TY, 1):
```
Dispatch(W/TX, H/TY, 1)
```

Dispatch controls HOW MANY groups. numthreads controls HOW BIG each group is.

---

## Common Mistakes

### Mistake 1: Integer Division

```hlsl
// WRONG
float u = id.x / TextureWidth;  // Always 0!

// RIGHT
float u = id.x / (float)TextureWidth;
```

### Mistake 2: Wrong Texture Name

```csharp
// In C#:
computeShader.SetTexture(kernel, "Output", texture);

// In shader:
RWTexture2D<float4> Result;  // MISMATCH! Should be "Output"
```

### Mistake 3: Forgetting enableRandomWrite

```csharp
// WRONG
_texture = new RenderTexture(512, 512, 0);
_texture.Create();  // Can't be written by compute shader!

// RIGHT
_texture = new RenderTexture(512, 512, 0);
_texture.enableRandomWrite = true;
_texture.Create();
```

### Mistake 4: Wrong Dispatch Math

```csharp
// WRONG (dispatches individual threads, not groups)
computeShader.Dispatch(kernel, textureSize, textureSize, 1);
// This would launch 512 × 8 = 4096 threads per axis = 16 million threads!

// RIGHT
int groups = textureSize / 8;  // 64 groups
computeShader.Dispatch(kernel, groups, groups, 1);
```

### Mistake 5: Not Releasing Textures

```csharp
// MEMORY LEAK - creates new texture every frame!
void Update()
{
    _texture = new RenderTexture(...);  // BAD!
}

// CORRECT - create once in Start, release in OnDestroy
void Start()
{
    _texture = new RenderTexture(...);
}

void OnDestroy()
{
    _texture.Release();
}
```

---

## Congratulations!

If you've completed all exercises and understand these answers, you have the foundation needed for GPU simulation work. The concepts here—thread dispatch, ping-pong buffers, visualization as debugging—will appear in every subsequent lesson.

**Next up: Lesson 1 - Fields as Visual Objects**


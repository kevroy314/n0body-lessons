# Lesson 0: Unity Setup Guide

Follow these steps to set up your Unity project for this lesson.

---

## Step 1: Create a New Scene

1. **File → New Scene** (or Ctrl+N)
2. Save it as `Lesson0_ComputeShaders.unity` in your project

---

## Step 2: Import the Lesson Files

Make sure the `LESSON_0` folder is in your Unity project's `Assets` folder:

```
Assets/
└── LESSON_0/
    ├── Scripts/
    │   ├── ComputeController.cs
    │   └── FullscreenQuad.cs
    ├── Shaders/
    │   ├── HelloCompute.compute
    │   └── Visualizer.shader
    ├── LESSON_0.md
    ├── LESSON_0_ANSWERS.md
    └── SETUP_GUIDE.md (this file)
```

---

## Step 3: Create the Material

1. **Right-click in Project window → Create → Material**
2. Name it `VisualizerMaterial`
3. In the Inspector, change the shader:
   - Click the "Shader" dropdown
   - Navigate to **Lesson0 → Visualizer**
4. Leave the texture slot empty for now (we'll set it from code)

---

## Step 4: Set Up the Controller

1. **GameObject → Create Empty**
2. Name it `ComputeController`
3. **Add Component → ComputeController** (your script)
4. In the Inspector, assign:
   - **Compute Shader**: Drag `HelloCompute.compute` here
   - **Texture Size**: 512 (or start with 256 for testing)
   - **Display Material**: Drag `VisualizerMaterial` here
   - **Current Exercise**: HelloCompute

---

## Step 5: Set Up the Display Quad

### Option A: Using the FullscreenQuad Script

1. **GameObject → Create Empty**
2. Name it `DisplayQuad`
3. **Add Component → FullscreenQuad**
4. In the Inspector, assign:
   - **Display Material**: Same `VisualizerMaterial`
   - **Distance From Camera**: 5

### Option B: Using Unity's Built-in Quad

1. **GameObject → 3D Object → Quad**
2. Position it at (0, 0, 5) so it's in front of the camera
3. Scale it to (10, 10, 1) or larger to fill the view
4. Drag `VisualizerMaterial` onto the quad

---

## Step 6: Adjust the Camera

1. Select the **Main Camera**
2. Set **Position** to (0, 0, 0)
3. Set **Rotation** to (0, 0, 0)
4. Ensure **Clear Flags** is set to "Solid Color"
5. Set **Background** to a dark color (so errors are visible)

---

## Step 7: Test the Setup

1. **Press Play**
2. You should see... probably a black or magenta quad (because we haven't filled in the code yet!)
3. Check the Console for any errors

---

## Troubleshooting

### "Shader Visualizer not found"
- Make sure `Visualizer.shader` is in `Assets/LESSON_0/Shaders/`
- Unity needs to compile it first - wait a moment after importing

### "Compute shader is null"
- Drag `HelloCompute.compute` into the Compute Shader slot on the controller

### Black quad
- This is expected until you complete Exercise 1!
- Check that the material's shader is set to `Lesson0/Visualizer`

### Magenta quad
- Shader compilation error
- Check Console for shader errors
- Make sure the Visualizer.shader file is complete

### Nothing visible
- Check that the quad is in front of the camera
- Check that the material is assigned to the quad
- Try increasing the quad scale

---

## Project Hierarchy

When complete, your hierarchy should look like:

```
Scene: Lesson0_ComputeShaders
├── Main Camera
├── Directional Light (optional, can delete)
├── ComputeController
└── DisplayQuad
```

---

## Ready to Code!

Once you see the quad (even if it's black), you're ready to start filling in the `TODO` sections:

1. Open `LESSON_0.md` and read through Part 1-4
2. Open `Shaders/HelloCompute.compute` in your code editor
3. Start with Exercise 1

Remember: **Don't look at the answers until you've tried!**

---

## Hotkeys You'll Use Often

| Action | Windows | Mac |
|--------|---------|-----|
| Play/Stop | Ctrl+P | Cmd+P |
| Save Scene | Ctrl+S | Cmd+S |
| Open Script | Double-click in Project | Double-click in Project |
| Reimport Shader | Right-click → Reimport | Right-click → Reimport |

---

## Next Steps

After completing all three exercises:

1. Experiment! Try changing:
   - Thread group sizes (8,8,1 → 16,16,1)
   - Texture sizes (powers of 2: 128, 256, 512, 1024)
   - Increment rates in ping-pong
   - Visualization modes

2. Break things intentionally:
   - What happens with wrong dispatch counts?
   - What happens without ping-pong?
   - What happens with non-power-of-2 textures?

3. Move on to **Lesson 1: Fields as Visual Objects**


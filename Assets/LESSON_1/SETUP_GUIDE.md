# Lesson 1: Setup Guide

## Folder Structure

```
Assets/LESSON_1/
├── LESSON_1.md           # Main lesson (read this first)
├── SETUP_GUIDE.md        # You are here
├── LESSON_1_ANSWERS.md   # Answer key (read AFTER attempting)
│
├── Exercise_1_StaticFields/
│   ├── StaticFieldController.cs
│   ├── NoiseField.compute
│   └── FieldVisualizer.shader
│
├── Exercise_2_GameOfLife/
│   ├── GameOfLifeController.cs
│   └── GameOfLife.compute
│
├── Exercise_3_Diffusion/
│   ├── DiffusionController.cs
│   └── Diffusion.compute
│
├── Exercise_4_Interaction/
│   ├── InteractionController.cs
│   └── InteractiveField.compute
│
└── Exercise_5_Obstacles/
    ├── ObstacleController.cs
    └── ObstacleField.compute
```

---

## General Setup (Same for All Exercises)

### Step 1: Create a New Scene

For each exercise, create a fresh scene:
1. **File → New Scene**
2. Save as `Exercise_X_[Name].unity`

### Step 2: Scene Setup

1. **Create the Controller**
   - GameObject → Create Empty
   - Name it `Controller`
   - Add the appropriate script (e.g., `StaticFieldController.cs`)

2. **Create the Display Quad**
   - You can reuse `FullscreenQuad.cs` from Lesson 0
   - Or: GameObject → 3D Object → Quad, position at (0, 0, 5), scale to (10, 10, 1)

3. **Create the Material**
   - Right-click in Project → Create → Material
   - Assign the appropriate shader
   - Drag onto the quad

4. **Assign References**
   - In the Controller's Inspector, assign:
     - Compute Shader
     - Display Material

### Step 3: Camera Setup

- Main Camera at (0, 0, 0)
- Looking at (0, 0, 1) — forward
- Clear color: dark gray or black

---

## Exercise-Specific Notes

### Exercise 1: Static Fields

**Shader to use:** `Exercise_1_StaticFields/FieldVisualizer.shader`

This exercise only needs a single texture (no ping-pong) since we're generating static noise.

**Test:** You should see a grainy, organic-looking pattern.

---

### Exercise 2: Game of Life

**Shader to use:** Reuse `FieldVisualizer.shader` from Exercise 1 (copy it over)

This exercise needs:
- Two textures (ping-pong)
- Random initial state
- Space key to reset

**Test:** You should see cells flicker and form stable or oscillating patterns.

---

### Exercise 3: Diffusion

**Shader to use:** Reuse `FieldVisualizer.shader`

This exercise needs:
- Two textures (ping-pong)
- Initial "hot spot" in center
- Diffusion rate parameter in Inspector

**Test:** You should see a dot spread outward and fade over time.

---

### Exercise 4: Interaction

**Shader to use:** Reuse `FieldVisualizer.shader`

This exercise needs:
- Everything from Exercise 3
- Mouse position tracking
- Brush size parameter

**Test:** Clicking/dragging should paint bright spots that then diffuse.

---

### Exercise 5: Obstacles

**Shader to use:** Reuse `FieldVisualizer.shader`

This exercise needs:
- Everything from Exercise 4
- Second texture for obstacle mask
- Way to place obstacles (right-click or preset shapes)

**Test:** Heat should stop at obstacles, not pass through.

---

## Troubleshooting

### Black screen
- Check that the material is assigned to the quad
- Check that the compute shader is assigned to the controller
- Check that textures are created with `enableRandomWrite = true`

### No interaction with mouse
- Check that mouse position is being read in Update()
- Verify coordinate conversion (screen space → UV → pixel)
- Log the mouse position to console to verify

### Simulation not updating
- Make sure you're in Play mode
- Check that Dispatch is called every frame (in Update)
- Verify ping-pong swap is happening

### Weird patterns / artifacts
- Check boundary handling (don't read outside texture)
- Verify ping-pong is working (not reading/writing same texture)
- Check diffusion rate is reasonable (0 to 1)

---

## Recommended Order

1. **Exercise 1** first — establishes the basic pattern
2. **Exercise 2** second — introduces iteration
3. **Exercise 3** third — continuous values
4. **Exercise 4** fourth — interaction
5. **Exercise 5** fifth — builds on everything

Each exercise builds conceptually on the previous, even though the code is independent.


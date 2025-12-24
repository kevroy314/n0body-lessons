# PM-Gravity 2D Planet Simulation

A Unity-based 2D particle-mesh gravity simulation with emergent planet physics, atmosphere/water stripping, and destructible terrain.

## Features

- **Poisson-based Particle Mesh (PM) Gravity**: Real gravity field computation using FFT-based Poisson solver
- **Conservative Material Transport**: Flux-based finite-volume updates preserving mass and momentum
- **Multiple Material Types**: Rock (solid), Water (liquid), Gas (atmosphere)
- **Destructible Planets**: Weapons can create craters, strip atmospheres, vaporize material
- **Leapfrog Integration**: Symplectic integrator for stable orbits
- **Game Asset Collision**: Unity colliders can interact with the simulation
- **Layer Visualization**: Customizable colors for each field layer

## Quick Start

### Method 1: Auto Setup

1. Open Unity and load the project
2. Open the scene `Assets/PMGravity/Scenes/PMGravityDemo.unity`
3. Create an empty GameObject and add the `SimulationSetup` component
4. Assign the `PMGravity.compute` shader to the Gravity Compute Shader field
5. Assign the `FieldVisualization.shader` to the Field Visualization Shader field
6. Press Play - the simulation will auto-create all required components

### Method 2: Manual Setup

1. Create the following GameObjects with components:
   - **SimulationManager**: Core simulation controller
   - **FieldRenderer**: Renders the field visualization (needs MeshRenderer + MeshFilter)
   - **WeaponController**: Handles weapon input
   - **UIController**: Provides runtime UI
   - **CameraController**: Add to Main Camera

2. Assign references:
   - SimulationManager needs the `PMGravity.compute` shader
   - FieldRenderer needs the `FieldVisualization.mat` material
   - Link all components to SimulationManager

3. Create a `SimulationConfig` asset (Create > PMGravity > Simulation Config)

## Controls

### Camera
- **WASD / Arrow Keys**: Pan camera
- **Mouse Wheel**: Zoom in/out
- **Middle Mouse**: Drag to pan
- **Home**: Reset view
- **F**: Focus on center

### Weapons
- **1**: Explosion (removes rock, injects momentum)
- **2**: Laser (continuous heat - vaporizes material)
- **3**: Gravity Well (pulls material toward cursor)
- **Left Click**: Fire current weapon

### Layer Toggles
- **F2**: Toggle Rock layer
- **F3**: Toggle Water layer
- **F4**: Toggle Gas/Atmosphere layer
- **F5**: Toggle Gravity field visualization
- **F6**: Toggle Potential field visualization
- **F7**: Toggle Surface outline

### Simulation
- **Space**: Pause/Resume
- **Ctrl+R**: Reset simulation
- **Tab**: Toggle UI

## Configuration (SimulationConfig)

### Grid Settings
- `gridSize`: Resolution of simulation grid (must be power of 2, default: 512)
- `cellSize`: Physical size of each cell in world units

### Simulation Settings
- `fixedDeltaTime`: Physics timestep
- `substeps`: Number of physics steps per frame (higher = more stable)
- `gravityStrength`: Gravity multiplier

### Planet Defaults
- `defaultPlanetRadius`: Initial planet size
- `atmosphereRadiusMultiplier`: How far atmosphere extends
- `waterLevelCells`: Thickness of water layer
- `coreDensity`: Density of planet core

## Adding Game Asset Collision

To make Unity GameObjects interact with the simulation:

1. Add a `CollisionMaskGenerator` component to your scene
2. Give your collision objects 2D Colliders (BoxCollider2D, CircleCollider2D, etc.)
3. Set the appropriate layer mask in the CollisionMaskGenerator
4. Objects will automatically contribute mass to the gravity simulation

## Color Presets

Use the UI or call `FieldRenderer.ApplyColorPreset()` with:
- **Earthlike**: Blue water, brown rock, white atmosphere
- **Volcanic**: Lava oceans, dark rock, ash atmosphere
- **Ice**: Frozen water, grey rock, thin atmosphere
- **Alien**: Purple water, green rock, neon atmosphere
- **Scientific**: High contrast with gravity/potential visualization

## Technical Details

### Compute Shader Kernels

1. **DepositMass**: Collects mass from all materials into density field
2. **FFT_Horizontal/Vertical**: Forward FFT for Poisson solve
3. **ApplyGreenFunction**: Applies gravity Green's function in frequency domain
4. **IFFT_Horizontal/Vertical**: Inverse FFT to get gravitational potential
5. **ComputeGravityField**: Computes g = -∇φ
6. **TransportMaterials**: Conservative flux-based advection
7. **ApplyGravityToMaterials**: Updates momentum from gravity
8. **IntegrateParticles**: Leapfrog integration for debris
9. **ApplyWeaponImpact**: Handles weapon effects
10. **InitializePlanet**: Creates initial planet configuration

### Conservation Properties

| Quantity | Status |
|----------|--------|
| Mass | Conserved |
| Linear Momentum | Conserved (up to FP error) |
| Angular Momentum | Approximately conserved |
| Orbital Energy | Bounded drift |

## Performance Tips

- Start with 512x512 grid for testing
- Use 1024x1024 for production quality
- 2048x2048 requires modern GPU
- Reduce substeps if performance is an issue
- Disable gravity/potential visualization for better performance

## File Structure

```
Assets/PMGravity/
├── Materials/
│   └── FieldVisualization.mat
├── Prefabs/
│   └── SimulationSetup.prefab
├── Scenes/
│   └── PMGravityDemo.unity
├── Scripts/
│   ├── CameraController.cs
│   ├── CollisionMaskGenerator.cs
│   ├── FieldRenderer.cs
│   ├── SimulationConfig.cs
│   ├── SimulationManager.cs
│   ├── SimulationSetup.cs
│   ├── UIController.cs
│   └── WeaponController.cs
├── Shaders/
│   ├── FieldVisualization.shader
│   └── PMGravity.compute
├── PMGravity.asmdef
├── SimulationConfig.asset
└── README.md
```

## Extending the Simulation

### Adding New Materials

1. Add new RenderTexture fields in SimulationManager
2. Add transport logic in PMGravity.compute `TransportMaterials` kernel
3. Add visualization in FieldVisualization.shader
4. Update FieldRenderer with new color/opacity controls

### Adding New Weapons

1. Add new enum value to `WeaponType`
2. Add weapon logic in PMGravity.compute `ApplyWeaponImpact` kernel
3. Add UI controls in WeaponController

### Custom Collision Objects

Create a script that implements custom mass distribution:

```csharp
public class CustomCollisionObject : MonoBehaviour
{
    public float density = 5f;
    
    void Start()
    {
        var generator = FindObjectOfType<CollisionMaskGenerator>();
        generator?.AddCollider(GetComponent<Collider2D>());
    }
}
```

## Known Limitations

- Grid-based simulation has finite resolution
- FFT solver uses periodic boundaries
- Large timesteps may cause instability
- Very high densities may cause numerical issues

## License

Part of the n0body project. See main project license.


using UnityEngine;

namespace PMGravity
{
    /// <summary>
    /// Configuration settings for the PM-Gravity simulation.
    /// </summary>
    [CreateAssetMenu(fileName = "SimulationConfig", menuName = "PMGravity/Simulation Config")]
    public class SimulationConfig : ScriptableObject
    {
        [Header("Grid Settings")]
        [Tooltip("Grid resolution (must be power of 2)")]
        [Range(128, 2048)]
        public int gridSize = 512;
        
        [Tooltip("Physical size of each cell in world units")]
        [Range(0.01f, 1f)]
        public float cellSize = 0.1f;
        
        [Header("Simulation Settings")]
        [Tooltip("Fixed timestep for physics")]
        [Range(0.001f, 0.1f)]
        public float fixedDeltaTime = 0.016f;
        
        [Tooltip("Number of substeps per frame")]
        [Range(1, 10)]
        public int substeps = 2;
        
        [Tooltip("Gravity strength multiplier")]
        [Range(0.1f, 100f)]
        public float gravityStrength = 10f;
        
        [Header("Planet Defaults")]
        [Tooltip("Default planet radius in cells")]
        [Range(10, 200)]
        public int defaultPlanetRadius = 80;
        
        [Tooltip("Atmosphere radius multiplier")]
        [Range(1f, 2f)]
        public float atmosphereRadiusMultiplier = 1.3f;
        
        [Tooltip("Water level thickness in cells")]
        [Range(0, 50)]
        public int waterLevelCells = 10;
        
        [Tooltip("Core density value")]
        [Range(1f, 100f)]
        public float coreDensity = 10f;
        
        [Header("Material Properties")]
        [Tooltip("Rock viscosity (0 = fluid, 1 = solid)")]
        [Range(0.9f, 1f)]
        public float rockViscosity = 0.99f;
        
        [Tooltip("Water viscosity")]
        [Range(0.9f, 1f)]
        public float waterViscosity = 0.995f;
        
        [Tooltip("Gas diffusion rate")]
        [Range(0f, 0.5f)]
        public float gasDiffusion = 0.1f;
        
        [Header("Particle Settings")]
        [Tooltip("Maximum number of debris particles")]
        [Range(0, 10000)]
        public int maxParticles = 1000;
        
        [Header("Performance")]
        [Tooltip("Enable async GPU readback for debugging")]
        public bool enableAsyncReadback = false;
        
        /// <summary>
        /// World size in world units
        /// </summary>
        public float WorldSize => gridSize * cellSize;
        
        /// <summary>
        /// Default planet radius in world units
        /// </summary>
        public float DefaultPlanetRadiusWorld => defaultPlanetRadius * cellSize;
        
        /// <summary>
        /// Atmosphere radius in world units
        /// </summary>
        public float AtmosphereRadiusWorld => DefaultPlanetRadiusWorld * atmosphereRadiusMultiplier;
        
        /// <summary>
        /// Water level in world units
        /// </summary>
        public float WaterLevelWorld => waterLevelCells * cellSize;
        
        /// <summary>
        /// Validates that grid size is power of 2
        /// </summary>
        public bool IsValid()
        {
            return (gridSize & (gridSize - 1)) == 0 && gridSize > 0;
        }
        
        private void OnValidate()
        {
            // Ensure grid size is power of 2
            if (!IsValid())
            {
                int log2 = Mathf.RoundToInt(Mathf.Log(gridSize, 2));
                gridSize = Mathf.ClosestPowerOfTwo(gridSize);
                Debug.LogWarning($"Grid size must be power of 2. Adjusted to {gridSize}");
            }
        }
    }
}


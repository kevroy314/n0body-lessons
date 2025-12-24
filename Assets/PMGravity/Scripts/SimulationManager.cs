using UnityEngine;
using UnityEngine.Rendering;

namespace PMGravity
{
    /// <summary>
    /// Main manager for the PM-Gravity simulation.
    /// Handles compute shader dispatch and field management.
    /// </summary>
    public class SimulationManager : MonoBehaviour
    {
        [Header("Configuration")]
        public SimulationConfig config;
        
        [Header("Compute Shader")]
        public ComputeShader gravityCompute;
        
        [Header("Collision Objects")]
        [Tooltip("Texture representing collision objects from game assets")]
        public Texture2D collisionMaskTexture;
        
        [Header("Runtime State")]
        public bool isSimulating = true;
        public bool isPaused = false;
        
        [Header("Debug")]
        [Tooltip("Use simpler Jacobi solver instead of FFT (more stable, slower)")]
        public bool useSimpleGravity = true;
        public bool logDebugInfo = true;
        
        [Header("Status (Read Only)")]
        [SerializeField] private int frameCount = 0;
        [SerializeField] private int stepCount = 0;
        
        // Render textures for fields
        private RenderTexture massDensityRT;
        private RenderTexture potentialRT;
        private RenderTexture gravityFieldRT;
        private RenderTexture fftBufferRT;
        private RenderTexture fftBufferTempRT;
        
        private RenderTexture rockDensityRT;
        private RenderTexture rockMomentumRT;
        private RenderTexture waterDensityRT;
        private RenderTexture waterMomentumRT;
        private RenderTexture gasDensityRT;
        private RenderTexture gasMomentumRT;
        
        private RenderTexture tempDensityRT;
        private RenderTexture tempMomentumRT;
        private RenderTexture planetSdfRT;
        
        // Particle buffer
        private ComputeBuffer particleBuffer;
        
        // Kernel indices
        private int clearFieldsKernel;
        private int depositMassKernel;
        private int fftHorizontalKernel;
        private int fftVerticalKernel;
        private int ifftHorizontalKernel;
        private int ifftVerticalKernel;
        private int applyGreenKernel;
        private int computeGravityKernel;
        private int transportMaterialsKernel;
        private int applyGravityKernel;
        private int integrateParticlesKernel;
        private int applyWeaponKernel;
        private int initializePlanetKernel;
        private int jacobiIterationKernel;
        private int computeLocalGravityKernel;
        
        private bool isInitialized = false;
        
        // Thread group sizes
        private int threadGroupSize8;
        private int threadGroupSize64;
        
        // Public accessors for rendering
        public RenderTexture RockDensity => rockDensityRT;
        public RenderTexture WaterDensity => waterDensityRT;
        public RenderTexture GasDensity => gasDensityRT;
        public RenderTexture GravityField => gravityFieldRT;
        public RenderTexture Potential => potentialRT;
        public RenderTexture PlanetSDF => planetSdfRT;
        
        public int GridSize => config?.gridSize ?? 512;
        public float CellSize => config?.cellSize ?? 0.1f;
        public float WorldSize => config?.WorldSize ?? 51.2f;
        
        // Singleton pattern
        public static SimulationManager Instance { get; private set; }
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }
        
        private void Start()
        {
            // Delay initialization to Start so that other scripts can assign references first
            if (!isInitialized)
            {
                TryInitialize();
            }
        }
        
        /// <summary>
        /// Call this manually if you need to initialize after setting up references
        /// </summary>
        public void TryInitialize()
        {
            if (isInitialized) return;
            
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<SimulationConfig>();
                Debug.LogWarning("SimulationManager: No SimulationConfig assigned, using defaults.");
            }
            
            if (gravityCompute == null)
            {
                Debug.LogError("SimulationManager: Cannot initialize - gravityCompute is null!");
                return;
            }
            
            InitializeSimulation();
        }
        
        private void OnDestroy()
        {
            ReleaseResources();
            if (Instance == this)
            {
                Instance = null;
            }
        }
        
        private void InitializeSimulation()
        {
            if (gravityCompute == null)
            {
                Debug.LogError("SimulationManager: Gravity compute shader not assigned!");
                return;
            }
            
            if (logDebugInfo) Debug.Log($"SimulationManager: Initializing with grid size {config.gridSize}");
            
            // Get kernel indices
            try
            {
                clearFieldsKernel = gravityCompute.FindKernel("ClearFields");
                depositMassKernel = gravityCompute.FindKernel("DepositMass");
                fftHorizontalKernel = gravityCompute.FindKernel("FFT_Horizontal");
                fftVerticalKernel = gravityCompute.FindKernel("FFT_Vertical");
                ifftHorizontalKernel = gravityCompute.FindKernel("IFFT_Horizontal");
                ifftVerticalKernel = gravityCompute.FindKernel("IFFT_Vertical");
                applyGreenKernel = gravityCompute.FindKernel("ApplyGreenFunction");
                computeGravityKernel = gravityCompute.FindKernel("ComputeGravityField");
                transportMaterialsKernel = gravityCompute.FindKernel("TransportMaterials");
                applyGravityKernel = gravityCompute.FindKernel("ApplyGravityToMaterials");
                integrateParticlesKernel = gravityCompute.FindKernel("IntegrateParticles");
                applyWeaponKernel = gravityCompute.FindKernel("ApplyWeaponImpact");
                initializePlanetKernel = gravityCompute.FindKernel("InitializePlanet");
                jacobiIterationKernel = gravityCompute.FindKernel("JacobiIteration");
                computeLocalGravityKernel = gravityCompute.FindKernel("ComputeLocalGravity");
                
                if (logDebugInfo) Debug.Log("SimulationManager: All kernels found successfully");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"SimulationManager: Failed to find kernel - {e.Message}");
                return;
            }
            
            // Calculate thread groups
            threadGroupSize8 = Mathf.CeilToInt(config.gridSize / 8f);
            threadGroupSize64 = Mathf.CeilToInt(config.gridSize / 64f);
            
            // Create render textures
            CreateRenderTextures();
            if (logDebugInfo) Debug.Log("SimulationManager: Render textures created");
            
            // Create particle buffer
            CreateParticleBuffer();
            
            // Bind all textures to compute shader
            BindTexturesToCompute();
            if (logDebugInfo) Debug.Log("SimulationManager: Textures bound to compute shader");
            
            // Set initial parameters
            SetComputeParameters();
            
            // Initialize with a default planet
            InitializeDefaultPlanet();
            
            isInitialized = true;
            if (logDebugInfo) Debug.Log($"SimulationManager: Initialization complete. WorldSize={WorldSize}");
        }
        
        private void CreateRenderTextures()
        {
            int size = config.gridSize;
            
            // Scalar fields (R float)
            massDensityRT = CreateRT(size, RenderTextureFormat.RFloat, "MassDensity");
            potentialRT = CreateRT(size, RenderTextureFormat.RFloat, "Potential");
            rockDensityRT = CreateRT(size, RenderTextureFormat.RFloat, "RockDensity");
            waterDensityRT = CreateRT(size, RenderTextureFormat.RFloat, "WaterDensity");
            gasDensityRT = CreateRT(size, RenderTextureFormat.RFloat, "GasDensity");
            tempDensityRT = CreateRT(size, RenderTextureFormat.RFloat, "TempDensity");
            planetSdfRT = CreateRT(size, RenderTextureFormat.RFloat, "PlanetSDF");
            
            // Vector fields (RG float)
            gravityFieldRT = CreateRT(size, RenderTextureFormat.RGFloat, "GravityField");
            rockMomentumRT = CreateRT(size, RenderTextureFormat.RGFloat, "RockMomentum");
            waterMomentumRT = CreateRT(size, RenderTextureFormat.RGFloat, "WaterMomentum");
            gasMomentumRT = CreateRT(size, RenderTextureFormat.RGFloat, "GasMomentum");
            tempMomentumRT = CreateRT(size, RenderTextureFormat.RGFloat, "TempMomentum");
            
            // Complex FFT buffers
            fftBufferRT = CreateRT(size, RenderTextureFormat.RGFloat, "FFTBuffer");
            fftBufferTempRT = CreateRT(size, RenderTextureFormat.RGFloat, "FFTBufferTemp");
        }
        
        private RenderTexture CreateRT(int size, RenderTextureFormat format, string name)
        {
            var rt = new RenderTexture(size, size, 0, format)
            {
                enableRandomWrite = true,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Repeat,
                name = name
            };
            rt.Create();
            return rt;
        }
        
        private void CreateParticleBuffer()
        {
            int stride = sizeof(float) * 5 + sizeof(int); // position(2) + velocity(2) + mass(1) + active(1)
            particleBuffer = new ComputeBuffer(config.maxParticles, stride);
            
            // Initialize particles as inactive
            var particles = new ParticleData[config.maxParticles];
            for (int i = 0; i < particles.Length; i++)
            {
                particles[i] = new ParticleData { active = 0 };
            }
            particleBuffer.SetData(particles);
        }
        
        private struct ParticleData
        {
            public Vector2 position;
            public Vector2 velocity;
            public float mass;
            public int active;
        }
        
        private void BindTexturesToCompute()
        {
            // Bind to all relevant kernels
            int[] allKernels = {
                clearFieldsKernel, depositMassKernel, applyGreenKernel,
                computeGravityKernel, transportMaterialsKernel, applyGravityKernel,
                applyWeaponKernel, initializePlanetKernel,
                jacobiIterationKernel, computeLocalGravityKernel
            };
            
            foreach (int kernel in allKernels)
            {
                gravityCompute.SetTexture(kernel, "_MassDensity", massDensityRT);
                gravityCompute.SetTexture(kernel, "_Potential", potentialRT);
                gravityCompute.SetTexture(kernel, "_GravityField", gravityFieldRT);
                gravityCompute.SetTexture(kernel, "_FFTBuffer", fftBufferRT);
                gravityCompute.SetTexture(kernel, "_FFTBufferTemp", fftBufferTempRT);
                gravityCompute.SetTexture(kernel, "_RockDensity", rockDensityRT);
                gravityCompute.SetTexture(kernel, "_RockMomentum", rockMomentumRT);
                gravityCompute.SetTexture(kernel, "_WaterDensity", waterDensityRT);
                gravityCompute.SetTexture(kernel, "_WaterMomentum", waterMomentumRT);
                gravityCompute.SetTexture(kernel, "_GasDensity", gasDensityRT);
                gravityCompute.SetTexture(kernel, "_GasMomentum", gasMomentumRT);
                gravityCompute.SetTexture(kernel, "_TempDensity", tempDensityRT);
                gravityCompute.SetTexture(kernel, "_TempMomentum", tempMomentumRT);
                gravityCompute.SetTexture(kernel, "_PlanetSDF", planetSdfRT);
            }
            
            // FFT kernels
            gravityCompute.SetTexture(fftHorizontalKernel, "_FFTBuffer", fftBufferRT);
            gravityCompute.SetTexture(fftVerticalKernel, "_FFTBuffer", fftBufferRT);
            gravityCompute.SetTexture(fftVerticalKernel, "_FFTBufferTemp", fftBufferTempRT);
            gravityCompute.SetTexture(ifftHorizontalKernel, "_FFTBuffer", fftBufferRT);
            gravityCompute.SetTexture(ifftVerticalKernel, "_FFTBuffer", fftBufferRT);
            gravityCompute.SetTexture(ifftVerticalKernel, "_FFTBufferTemp", fftBufferTempRT);
            gravityCompute.SetTexture(ifftVerticalKernel, "_Potential", potentialRT);
            
            // Particle kernel
            gravityCompute.SetBuffer(integrateParticlesKernel, "_Particles", particleBuffer);
            gravityCompute.SetTexture(integrateParticlesKernel, "_GravityField", gravityFieldRT);
            gravityCompute.SetTexture(integrateParticlesKernel, "_RockDensity", rockDensityRT);
            gravityCompute.SetTexture(integrateParticlesKernel, "_WaterDensity", waterDensityRT);
            gravityCompute.SetTexture(integrateParticlesKernel, "_RockMomentum", rockMomentumRT);
            
            // Set collision mask if available
            if (collisionMaskTexture != null)
            {
                gravityCompute.SetTexture(depositMassKernel, "_CollisionMask", collisionMaskTexture);
            }
        }
        
        private void SetComputeParameters()
        {
            gravityCompute.SetInt("_GridSize", config.gridSize);
            gravityCompute.SetFloat("_CellSize", config.cellSize);
            gravityCompute.SetFloat("_DeltaTime", config.fixedDeltaTime);
            gravityCompute.SetFloat("_GravityStrength", config.gravityStrength);
            gravityCompute.SetFloat("_CoreDensity", config.coreDensity);
            gravityCompute.SetInt("_ParticleCount", config.maxParticles);
        }
        
        private void InitializeDefaultPlanet()
        {
            Vector2 center = new Vector2(WorldSize * 0.5f, WorldSize * 0.5f);
            InitializePlanet(center, config.DefaultPlanetRadiusWorld, config.AtmosphereRadiusWorld, config.WaterLevelWorld);
        }
        
        public void InitializePlanet(Vector2 center, float radius, float atmosphereRadius, float waterLevel)
        {
            gravityCompute.SetVector("_PlanetCenter", center);
            gravityCompute.SetFloat("_PlanetRadius", radius);
            gravityCompute.SetFloat("_AtmosphereRadius", atmosphereRadius);
            gravityCompute.SetFloat("_WaterLevel", waterLevel);
            gravityCompute.SetFloat("_CoreDensity", config.coreDensity);
            
            gravityCompute.Dispatch(initializePlanetKernel, threadGroupSize8, threadGroupSize8, 1);
        }
        
        private void FixedUpdate()
        {
            if (!isInitialized || !isSimulating || isPaused || gravityCompute == null) return;
            
            frameCount++;
            for (int i = 0; i < config.substeps; i++)
            {
                StepSimulation();
                stepCount++;
            }
        }
        
        private void StepSimulation()
        {
            // 1. Deposit mass from all materials
            gravityCompute.Dispatch(depositMassKernel, threadGroupSize8, threadGroupSize8, 1);
            
            if (useSimpleGravity)
            {
                // Use direct N-body style gravity (simpler, more stable for debugging)
                gravityCompute.Dispatch(computeLocalGravityKernel, threadGroupSize8, threadGroupSize8, 1);
            }
            else
            {
                // 2. Solve Poisson equation via FFT
                // Forward FFT
                gravityCompute.Dispatch(fftHorizontalKernel, 1, config.gridSize, 1);
                gravityCompute.Dispatch(fftVerticalKernel, config.gridSize, 1, 1);
                
                // Apply Green's function
                gravityCompute.Dispatch(applyGreenKernel, threadGroupSize8, threadGroupSize8, 1);
                
                // Inverse FFT
                gravityCompute.Dispatch(ifftHorizontalKernel, 1, config.gridSize, 1);
                gravityCompute.Dispatch(ifftVerticalKernel, config.gridSize, 1, 1);
                
                // 3. Compute gravity field from potential
                gravityCompute.Dispatch(computeGravityKernel, threadGroupSize8, threadGroupSize8, 1);
            }
            
            // 4. Apply gravity to material momentum
            gravityCompute.Dispatch(applyGravityKernel, threadGroupSize8, threadGroupSize8, 1);
            
            // 5. Transport materials (conservative flux)
            gravityCompute.Dispatch(transportMaterialsKernel, threadGroupSize8, threadGroupSize8, 1);
            
            // 6. Integrate particles (leapfrog)
            int particleGroups = Mathf.CeilToInt(config.maxParticles / 64f);
            gravityCompute.Dispatch(integrateParticlesKernel, particleGroups, 1, 1);
        }
        
        /// <summary>
        /// Apply a weapon impact at the specified world position
        /// </summary>
        public void ApplyWeapon(Vector2 worldPosition, float radius, float strength, WeaponType type)
        {
            gravityCompute.SetVector("_WeaponPosition", worldPosition);
            gravityCompute.SetFloat("_WeaponRadius", radius);
            gravityCompute.SetFloat("_WeaponStrength", strength);
            gravityCompute.SetInt("_WeaponType", (int)type);
            
            gravityCompute.Dispatch(applyWeaponKernel, threadGroupSize8, threadGroupSize8, 1);
        }
        
        /// <summary>
        /// Set a custom collision mask texture
        /// </summary>
        public void SetCollisionMask(Texture2D mask)
        {
            collisionMaskTexture = mask;
            if (mask != null)
            {
                gravityCompute.SetTexture(depositMassKernel, "_CollisionMask", mask);
            }
        }
        
        /// <summary>
        /// Clear all fields and reset simulation
        /// </summary>
        public void ResetSimulation()
        {
            gravityCompute.Dispatch(clearFieldsKernel, threadGroupSize8, threadGroupSize8, 1);
            InitializeDefaultPlanet();
        }
        
        private void ReleaseResources()
        {
            void ReleaseRT(RenderTexture rt)
            {
                if (rt != null)
                {
                    rt.Release();
                }
            }
            
            ReleaseRT(massDensityRT);
            ReleaseRT(potentialRT);
            ReleaseRT(gravityFieldRT);
            ReleaseRT(fftBufferRT);
            ReleaseRT(fftBufferTempRT);
            ReleaseRT(rockDensityRT);
            ReleaseRT(rockMomentumRT);
            ReleaseRT(waterDensityRT);
            ReleaseRT(waterMomentumRT);
            ReleaseRT(gasDensityRT);
            ReleaseRT(gasMomentumRT);
            ReleaseRT(tempDensityRT);
            ReleaseRT(tempMomentumRT);
            ReleaseRT(planetSdfRT);
            
            particleBuffer?.Release();
        }
    }
    
    public enum WeaponType
    {
        Explosion = 0,
        Laser = 1,
        GravityWell = 2
    }
}


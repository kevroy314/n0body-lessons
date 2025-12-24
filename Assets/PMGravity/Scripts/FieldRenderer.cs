using UnityEngine;

namespace PMGravity
{
    /// <summary>
    /// Renders the simulation fields to a quad in the scene.
    /// Supports layer toggling and color customization.
    /// </summary>
    [RequireComponent(typeof(MeshRenderer))]
    [RequireComponent(typeof(MeshFilter))]
    public class FieldRenderer : MonoBehaviour
    {
        [Header("References")]
        public SimulationManager simulationManager;
        
        [Header("Layer Colors")]
        [ColorUsage(true, true)]
        public Color rockColor = new Color(0.6f, 0.4f, 0.2f, 1f);
        
        [ColorUsage(true, true)]
        public Color waterColor = new Color(0.2f, 0.5f, 0.9f, 1f);
        
        [ColorUsage(true, true)]
        public Color gasColor = new Color(0.8f, 0.9f, 1.0f, 0.5f);
        
        [ColorUsage(true, true)]
        public Color gravityColor = new Color(1f, 0.3f, 0.5f, 1f);
        
        [ColorUsage(true, true)]
        public Color potentialColorLow = new Color(0f, 0f, 0.5f, 1f);
        
        [ColorUsage(true, true)]
        public Color potentialColorHigh = new Color(1f, 1f, 0f, 1f);
        
        [ColorUsage(true, true)]
        public Color backgroundColor = new Color(0.02f, 0.02f, 0.05f, 1f);
        
        [ColorUsage(true, true)]
        public Color surfaceColor = new Color(1f, 1f, 1f, 1f);
        
        [Header("Layer Visibility")]
        [Range(0, 1)] public float rockOpacity = 1f;
        [Range(0, 1)] public float waterOpacity = 1f;
        [Range(0, 1)] public float gasOpacity = 1f;
        [Range(0, 1)] public float gravityOpacity = 0f;
        [Range(0, 1)] public float potentialOpacity = 0f;
        [Range(0, 1)] public float surfaceOpacity = 1f;
        
        [Header("Display Settings")]
        [Range(0.1f, 10f)] public float densityScale = 1f;
        [Range(1f, 100f)] public float gravityScale = 10f;
        [Range(0.01f, 1f)] public float potentialScale = 0.1f;
        [Range(0.001f, 0.1f)] public float surfaceThickness = 0.02f;
        
        [Header("Debug")]
        [Tooltip("Use simple shader to verify textures are working")]
        public bool useSimpleShader = true;
        public enum SimpleDisplayMode { Rock, Water, Gas, Gravity, Potential, SDF }
        public SimpleDisplayMode simpleDisplayMode = SimpleDisplayMode.Rock;
        
        private MeshRenderer meshRenderer;
        private MeshFilter meshFilter;
        private Material instanceMaterial;
        private bool initialized = false;
        
        // Shader property IDs
        private static readonly int RockTexId = Shader.PropertyToID("_RockTex");
        private static readonly int WaterTexId = Shader.PropertyToID("_WaterTex");
        private static readonly int GasTexId = Shader.PropertyToID("_GasTex");
        private static readonly int GravityTexId = Shader.PropertyToID("_GravityTex");
        private static readonly int PotentialTexId = Shader.PropertyToID("_PotentialTex");
        private static readonly int SDFTexId = Shader.PropertyToID("_SDFTex");
        
        private static readonly int RockColorId = Shader.PropertyToID("_RockColor");
        private static readonly int WaterColorId = Shader.PropertyToID("_WaterColor");
        private static readonly int GasColorId = Shader.PropertyToID("_GasColor");
        private static readonly int GravityColorId = Shader.PropertyToID("_GravityColor");
        private static readonly int PotentialColorLowId = Shader.PropertyToID("_PotentialColorLow");
        private static readonly int PotentialColorHighId = Shader.PropertyToID("_PotentialColorHigh");
        private static readonly int BackgroundColorId = Shader.PropertyToID("_BackgroundColor");
        private static readonly int SurfaceColorId = Shader.PropertyToID("_SurfaceColor");
        
        private static readonly int RockOpacityId = Shader.PropertyToID("_RockOpacity");
        private static readonly int WaterOpacityId = Shader.PropertyToID("_WaterOpacity");
        private static readonly int GasOpacityId = Shader.PropertyToID("_GasOpacity");
        private static readonly int GravityOpacityId = Shader.PropertyToID("_GravityOpacity");
        private static readonly int PotentialOpacityId = Shader.PropertyToID("_PotentialOpacity");
        private static readonly int SurfaceOpacityId = Shader.PropertyToID("_SurfaceOpacity");
        
        private static readonly int DensityScaleId = Shader.PropertyToID("_DensityScale");
        private static readonly int GravityScaleId = Shader.PropertyToID("_GravityScale");
        private static readonly int PotentialScaleId = Shader.PropertyToID("_PotentialScale");
        private static readonly int SurfaceThicknessId = Shader.PropertyToID("_SurfaceThickness");
        
        private void Awake()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            meshFilter = GetComponent<MeshFilter>();
        }
        
        private void Start()
        {
            StartCoroutine(DelayedInit());
        }
        
        private System.Collections.IEnumerator DelayedInit()
        {
            // Wait for SimulationManager
            yield return null;
            yield return null;
            
            if (simulationManager == null)
            {
                simulationManager = SimulationManager.Instance;
            }
            
            if (simulationManager == null)
            {
                Debug.LogError("FieldRenderer: No SimulationManager found!");
                yield break;
            }
            
            float worldSize = simulationManager.WorldSize;
            
            // Create mesh with world-space coordinates (same approach as working test)
            CreateQuadMesh(worldSize);
            
            // Position at origin (mesh already has world coords)
            transform.position = Vector3.zero;
            transform.rotation = Quaternion.identity;
            transform.localScale = Vector3.one;
            
            // Create material
            CreateMaterial();
            
            initialized = true;
            Debug.Log($"FieldRenderer: Initialized. WorldSize={worldSize}");
        }
        
        private void CreateQuadMesh(float size)
        {
            Mesh mesh = new Mesh();
            mesh.name = "FieldQuad";
            
            // Create quad from (0,0) to (size,size) - same as working test
            mesh.vertices = new Vector3[]
            {
                new Vector3(0, 0, 0),
                new Vector3(size, 0, 0),
                new Vector3(size, size, 0),
                new Vector3(0, size, 0)
            };
            
            mesh.uv = new Vector2[]
            {
                new Vector2(0, 0),
                new Vector2(1, 0),
                new Vector2(1, 1),
                new Vector2(0, 1)
            };
            
            mesh.triangles = new int[] { 0, 2, 1, 0, 3, 2 };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            
            meshFilter.mesh = mesh;
        }
        
        private void CreateMaterial()
        {
            Shader shader;
            
            if (useSimpleShader)
            {
                // Use simple unlit texture shader (same as working test)
                shader = Shader.Find("Unlit/Texture");
                Debug.Log("FieldRenderer: Using simple Unlit/Texture shader for debugging");
            }
            else
            {
                // Try to find the visualization shader
                shader = Shader.Find("PMGravity/FieldVisualization");
                
                if (shader == null)
                {
                    Debug.LogWarning("FieldRenderer: PMGravity/FieldVisualization shader not found, using fallback");
                    shader = Shader.Find("Unlit/Texture");
                }
            }
            
            if (shader != null)
            {
                instanceMaterial = new Material(shader);
                meshRenderer.material = instanceMaterial;
                Debug.Log($"FieldRenderer: Using shader: {shader.name}");
            }
            else
            {
                Debug.LogError("FieldRenderer: No shader found!");
            }
        }
        
        private void Update()
        {
            if (!initialized || instanceMaterial == null || simulationManager == null) return;
            
            if (useSimpleShader)
            {
                // Simple mode: just show selected texture directly
                UpdateSimpleVisualization();
            }
            else
            {
                // Full visualization shader
                UpdateFullVisualization();
            }
        }
        
        private void UpdateSimpleVisualization()
        {
            RenderTexture tex = null;
            
            switch (simpleDisplayMode)
            {
                case SimpleDisplayMode.Rock:
                    tex = simulationManager.RockDensity;
                    break;
                case SimpleDisplayMode.Water:
                    tex = simulationManager.WaterDensity;
                    break;
                case SimpleDisplayMode.Gas:
                    tex = simulationManager.GasDensity;
                    break;
                case SimpleDisplayMode.Gravity:
                    tex = simulationManager.GravityField;
                    break;
                case SimpleDisplayMode.Potential:
                    tex = simulationManager.Potential;
                    break;
                case SimpleDisplayMode.SDF:
                    tex = simulationManager.PlanetSDF;
                    break;
            }
            
            if (tex != null)
            {
                instanceMaterial.mainTexture = tex;
            }
            else
            {
                Debug.LogWarning($"FieldRenderer: Texture for {simpleDisplayMode} is null!");
            }
        }
        
        [ContextMenu("Diagnose Connection")]
        public void DiagnoseConnection()
        {
            Debug.Log("=== FieldRenderer Diagnosis ===");
            Debug.Log($"Initialized: {initialized}");
            Debug.Log($"SimulationManager ref: {(simulationManager != null ? simulationManager.name : "NULL")}");
            Debug.Log($"SimulationManager.Instance: {(SimulationManager.Instance != null ? SimulationManager.Instance.name : "NULL")}");
            
            if (simulationManager != null)
            {
                Debug.Log($"  WorldSize: {simulationManager.WorldSize}");
                Debug.Log($"  GridSize: {simulationManager.GridSize}");
                Debug.Log($"  RockDensity: {(simulationManager.RockDensity != null ? $"OK ({simulationManager.RockDensity.width}x{simulationManager.RockDensity.height})" : "NULL")}");
                Debug.Log($"  WaterDensity: {(simulationManager.WaterDensity != null ? "OK" : "NULL")}");
                Debug.Log($"  GasDensity: {(simulationManager.GasDensity != null ? "OK" : "NULL")}");
                Debug.Log($"  GravityField: {(simulationManager.GravityField != null ? "OK" : "NULL")}");
                Debug.Log($"  PlanetSDF: {(simulationManager.PlanetSDF != null ? "OK" : "NULL")}");
                
                if (simulationManager.RockDensity != null)
                {
                    Debug.Log($"  RockDensity.IsCreated: {simulationManager.RockDensity.IsCreated()}");
                }
            }
            
            Debug.Log($"Material: {(instanceMaterial != null ? instanceMaterial.shader.name : "NULL")}");
            Debug.Log($"MeshRenderer: {(meshRenderer != null ? "OK" : "NULL")}");
            
            if (meshRenderer != null && meshRenderer.sharedMaterial != null)
            {
                Debug.Log($"  Assigned material: {meshRenderer.sharedMaterial.name}");
                Debug.Log($"  Material texture: {(meshRenderer.sharedMaterial.mainTexture != null ? meshRenderer.sharedMaterial.mainTexture.name : "NULL")}");
            }
        }
        
        private void UpdateFullVisualization()
        {
            // Bind simulation textures
            instanceMaterial.SetTexture(RockTexId, simulationManager.RockDensity);
            instanceMaterial.SetTexture(WaterTexId, simulationManager.WaterDensity);
            instanceMaterial.SetTexture(GasTexId, simulationManager.GasDensity);
            instanceMaterial.SetTexture(GravityTexId, simulationManager.GravityField);
            instanceMaterial.SetTexture(PotentialTexId, simulationManager.Potential);
            instanceMaterial.SetTexture(SDFTexId, simulationManager.PlanetSDF);
            
            // Update colors
            instanceMaterial.SetColor(RockColorId, rockColor);
            instanceMaterial.SetColor(WaterColorId, waterColor);
            instanceMaterial.SetColor(GasColorId, gasColor);
            instanceMaterial.SetColor(GravityColorId, gravityColor);
            instanceMaterial.SetColor(PotentialColorLowId, potentialColorLow);
            instanceMaterial.SetColor(PotentialColorHighId, potentialColorHigh);
            instanceMaterial.SetColor(BackgroundColorId, backgroundColor);
            instanceMaterial.SetColor(SurfaceColorId, surfaceColor);
            
            // Update opacities
            instanceMaterial.SetFloat(RockOpacityId, rockOpacity);
            instanceMaterial.SetFloat(WaterOpacityId, waterOpacity);
            instanceMaterial.SetFloat(GasOpacityId, gasOpacity);
            instanceMaterial.SetFloat(GravityOpacityId, gravityOpacity);
            instanceMaterial.SetFloat(PotentialOpacityId, potentialOpacity);
            instanceMaterial.SetFloat(SurfaceOpacityId, surfaceOpacity);
            
            // Update scales
            instanceMaterial.SetFloat(DensityScaleId, densityScale);
            instanceMaterial.SetFloat(GravityScaleId, gravityScale);
            instanceMaterial.SetFloat(PotentialScaleId, potentialScale);
            instanceMaterial.SetFloat(SurfaceThicknessId, surfaceThickness);
        }
        
        private void OnDestroy()
        {
            if (instanceMaterial != null)
            {
                Destroy(instanceMaterial);
            }
        }
        
        // Public methods for runtime control
        
        public void SetLayerVisibility(LayerType layer, float opacity)
        {
            switch (layer)
            {
                case LayerType.Rock: rockOpacity = opacity; break;
                case LayerType.Water: waterOpacity = opacity; break;
                case LayerType.Gas: gasOpacity = opacity; break;
                case LayerType.Gravity: gravityOpacity = opacity; break;
                case LayerType.Potential: potentialOpacity = opacity; break;
                case LayerType.Surface: surfaceOpacity = opacity; break;
            }
        }
        
        public void SetLayerColor(LayerType layer, Color color)
        {
            switch (layer)
            {
                case LayerType.Rock: rockColor = color; break;
                case LayerType.Water: waterColor = color; break;
                case LayerType.Gas: gasColor = color; break;
                case LayerType.Gravity: gravityColor = color; break;
                case LayerType.Surface: surfaceColor = color; break;
            }
        }
        
        public void ToggleLayer(LayerType layer)
        {
            switch (layer)
            {
                case LayerType.Rock: rockOpacity = rockOpacity > 0.5f ? 0f : 1f; break;
                case LayerType.Water: waterOpacity = waterOpacity > 0.5f ? 0f : 1f; break;
                case LayerType.Gas: gasOpacity = gasOpacity > 0.5f ? 0f : 1f; break;
                case LayerType.Gravity: gravityOpacity = gravityOpacity > 0.5f ? 0f : 0.5f; break;
                case LayerType.Potential: potentialOpacity = potentialOpacity > 0.5f ? 0f : 0.5f; break;
                case LayerType.Surface: surfaceOpacity = surfaceOpacity > 0.5f ? 0f : 1f; break;
            }
        }
        
        public void ApplyColorPreset(ColorPreset preset)
        {
            switch (preset)
            {
                case ColorPreset.Earthlike:
                    rockColor = new Color(0.45f, 0.35f, 0.25f, 1f);
                    waterColor = new Color(0.1f, 0.4f, 0.8f, 1f);
                    gasColor = new Color(0.7f, 0.85f, 1f, 0.4f);
                    backgroundColor = new Color(0.01f, 0.01f, 0.03f, 1f);
                    surfaceColor = Color.white;
                    break;
                    
                case ColorPreset.Volcanic:
                    rockColor = new Color(0.3f, 0.15f, 0.1f, 1f);
                    waterColor = new Color(1f, 0.3f, 0.1f, 1f);
                    gasColor = new Color(0.4f, 0.3f, 0.2f, 0.6f);
                    backgroundColor = new Color(0.05f, 0.02f, 0.01f, 1f);
                    surfaceColor = new Color(1f, 0.5f, 0.2f, 1f);
                    break;
                    
                case ColorPreset.Ice:
                    rockColor = new Color(0.5f, 0.55f, 0.6f, 1f);
                    waterColor = new Color(0.6f, 0.8f, 1f, 1f);
                    gasColor = new Color(0.9f, 0.95f, 1f, 0.3f);
                    backgroundColor = new Color(0.02f, 0.03f, 0.05f, 1f);
                    surfaceColor = new Color(0.8f, 0.9f, 1f, 1f);
                    break;
                    
                case ColorPreset.Alien:
                    rockColor = new Color(0.2f, 0.4f, 0.3f, 1f);
                    waterColor = new Color(0.5f, 0.2f, 0.6f, 1f);
                    gasColor = new Color(0.3f, 1f, 0.5f, 0.4f);
                    backgroundColor = new Color(0.02f, 0.01f, 0.03f, 1f);
                    surfaceColor = new Color(0.5f, 1f, 0.7f, 1f);
                    break;
                    
                case ColorPreset.Scientific:
                    rockColor = new Color(1f, 1f, 1f, 1f);
                    waterColor = new Color(0f, 0.5f, 1f, 1f);
                    gasColor = new Color(1f, 1f, 0f, 0.3f);
                    backgroundColor = Color.black;
                    surfaceColor = new Color(0f, 1f, 0f, 1f);
                    gravityOpacity = 0.3f;
                    potentialOpacity = 0.2f;
                    break;
            }
        }
    }
    
    public enum LayerType
    {
        Rock,
        Water,
        Gas,
        Gravity,
        Potential,
        Surface
    }
    
    public enum ColorPreset
    {
        Earthlike,
        Volcanic,
        Ice,
        Alien,
        Scientific
    }
}

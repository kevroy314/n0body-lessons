using UnityEngine;

namespace PMGravity
{
    /// <summary>
    /// Minimal debug renderer to isolate rendering issues.
    /// Use this instead of FieldRenderer to test basic functionality.
    /// </summary>
    [ExecuteInEditMode]
    public class DebugFieldRenderer : MonoBehaviour
    {
        public enum RenderMode
        {
            SolidColor,
            ShowUV,
            RockDensity,
            WaterDensity,
            GasDensity,
            GravityMagnitude,
            PlanetSDF
        }
        
        [Header("Debug Settings")]
        public RenderMode mode = RenderMode.RockDensity;
        public Color solidColor = Color.green;
        
        [Header("Size")]
        public float quadSize = 51.2f; // Default world size
        public bool autoSizeFromSimulation = true;
        
        [Header("References")]
        public SimulationManager simulationManager;
        
        private MeshFilter meshFilter;
        private MeshRenderer meshRenderer;
        private Material debugMaterial;
        
        private static readonly int MainTexId = Shader.PropertyToID("_MainTex");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int ModeId = Shader.PropertyToID("_Mode");
        
        void OnEnable()
        {
            SetupComponents();
        }
        
        void SetupComponents()
        {
            // Get or add required components
            meshFilter = GetComponent<MeshFilter>();
            if (meshFilter == null)
                meshFilter = gameObject.AddComponent<MeshFilter>();
            
            meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer == null)
                meshRenderer = gameObject.AddComponent<MeshRenderer>();
            
            // Create the quad mesh
            CreateQuad();
            
            // Create debug material
            CreateMaterial();
            
            Debug.Log("DebugFieldRenderer: Components setup complete");
        }
        
        void CreateQuad()
        {
            Mesh mesh = new Mesh();
            mesh.name = "DebugQuad";
            
            // Simple quad vertices - centered at origin, 1x1 size
            mesh.vertices = new Vector3[]
            {
                new Vector3(0, 0, 0),
                new Vector3(1, 0, 0),
                new Vector3(1, 1, 0),
                new Vector3(0, 1, 0)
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
            
            Debug.Log($"DebugFieldRenderer: Quad mesh created with {mesh.vertexCount} vertices");
        }
        
        void CreateMaterial()
        {
            // Try to find debug shader
            Shader shader = Shader.Find("PMGravity/DebugVisualization");
            
            if (shader == null)
            {
                // Fallback to built-in unlit
                shader = Shader.Find("Unlit/Color");
                Debug.LogWarning("DebugFieldRenderer: Using fallback Unlit/Color shader");
            }
            
            if (shader != null)
            {
                debugMaterial = new Material(shader);
                meshRenderer.material = debugMaterial;
                Debug.Log($"DebugFieldRenderer: Material created with shader: {shader.name}");
            }
            else
            {
                Debug.LogError("DebugFieldRenderer: Could not find any shader!");
            }
        }
        
        void Start()
        {
            if (simulationManager == null)
            {
                simulationManager = SimulationManager.Instance;
            }
            
            UpdateTransform();
        }
        
        void UpdateTransform()
        {
            float size = quadSize;
            
            if (autoSizeFromSimulation && simulationManager != null)
            {
                size = simulationManager.WorldSize;
            }
            
            // Position at origin, scale to world size
            transform.position = Vector3.zero;
            transform.rotation = Quaternion.identity;
            transform.localScale = new Vector3(size, size, 1);
            
            Debug.Log($"DebugFieldRenderer: Transform set - pos={transform.position}, scale={transform.localScale}");
        }
        
        void Update()
        {
            if (debugMaterial == null) return;
            
            // Update size if needed
            if (autoSizeFromSimulation && simulationManager != null)
            {
                float size = simulationManager.WorldSize;
                if (Mathf.Abs(transform.localScale.x - size) > 0.1f)
                {
                    UpdateTransform();
                }
            }
            
            // Set shader mode based on render mode
            switch (mode)
            {
                case RenderMode.SolidColor:
                    debugMaterial.SetFloat(ModeId, 0);
                    debugMaterial.SetColor(ColorId, solidColor);
                    break;
                    
                case RenderMode.ShowUV:
                    debugMaterial.SetFloat(ModeId, 2);
                    break;
                    
                case RenderMode.RockDensity:
                    SetTextureMode(simulationManager?.RockDensity, Color.white);
                    break;
                    
                case RenderMode.WaterDensity:
                    SetTextureMode(simulationManager?.WaterDensity, new Color(0.2f, 0.5f, 1f));
                    break;
                    
                case RenderMode.GasDensity:
                    SetTextureMode(simulationManager?.GasDensity, new Color(0.8f, 0.9f, 1f));
                    break;
                    
                case RenderMode.GravityMagnitude:
                    SetTextureMode(simulationManager?.GravityField, Color.red);
                    break;
                    
                case RenderMode.PlanetSDF:
                    SetTextureMode(simulationManager?.PlanetSDF, Color.green);
                    break;
            }
        }
        
        void SetTextureMode(Texture tex, Color tint)
        {
            if (tex != null)
            {
                debugMaterial.SetFloat(ModeId, 1);
                debugMaterial.SetTexture(MainTexId, tex);
                debugMaterial.SetColor(ColorId, tint);
            }
            else
            {
                // No texture - show magenta to indicate error
                debugMaterial.SetFloat(ModeId, 0);
                debugMaterial.SetColor(ColorId, Color.magenta);
            }
        }
        
        void OnDestroy()
        {
            if (debugMaterial != null)
            {
                if (Application.isPlaying)
                    Destroy(debugMaterial);
                else
                    DestroyImmediate(debugMaterial);
            }
        }
        
        // Context menu helpers
        [ContextMenu("Force Refresh")]
        void ForceRefresh()
        {
            SetupComponents();
            UpdateTransform();
        }
        
        [ContextMenu("Log Status")]
        void LogStatus()
        {
            Debug.Log($"=== DebugFieldRenderer Status ===");
            Debug.Log($"Mode: {mode}");
            Debug.Log($"Transform: pos={transform.position}, scale={transform.localScale}");
            Debug.Log($"MeshFilter: {(meshFilter != null ? "OK" : "MISSING")}");
            Debug.Log($"MeshRenderer: {(meshRenderer != null ? "OK" : "MISSING")}");
            Debug.Log($"Material: {(debugMaterial != null ? debugMaterial.shader.name : "MISSING")}");
            Debug.Log($"SimulationManager: {(simulationManager != null ? "Found" : "MISSING")}");
            
            if (simulationManager != null)
            {
                Debug.Log($"  WorldSize: {simulationManager.WorldSize}");
                Debug.Log($"  RockDensity RT: {(simulationManager.RockDensity != null ? "OK" : "NULL")}");
            }
        }
    }
}


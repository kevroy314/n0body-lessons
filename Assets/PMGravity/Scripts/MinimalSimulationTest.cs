using UnityEngine;

namespace PMGravity
{
    /// <summary>
    /// Minimal test script to verify each component works.
    /// Add this to a GameObject and use the context menu to run tests.
    /// </summary>
    public class MinimalSimulationTest : MonoBehaviour
    {
        [Header("Test Components")]
        public ComputeShader gravityCompute;
        
        [Header("Test Results")]
        public bool computeShaderWorks = false;
        public bool renderTexturesWork = false;
        public bool quadRenderingWorks = false;
        public bool simulationRuns = false;
        
        [Header("Debug Visuals")]
        public RenderTexture testTexture;
        
        private Material testMaterial;
        private MeshFilter meshFilter;
        private MeshRenderer meshRenderer;
        
        [ContextMenu("Step 1: Test Compute Shader")]
        public void TestComputeShader()
        {
            if (gravityCompute == null)
            {
                Debug.LogError("TEST FAILED: No compute shader assigned!");
                computeShaderWorks = false;
                return;
            }
            
            try
            {
                // Try to find a kernel
                int kernel = gravityCompute.FindKernel("InitializePlanet");
                Debug.Log($"TEST PASSED: Found InitializePlanet kernel (index {kernel})");
                computeShaderWorks = true;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"TEST FAILED: Compute shader error - {e.Message}");
                computeShaderWorks = false;
            }
        }
        
        [ContextMenu("Step 2: Test Render Textures")]
        public void TestRenderTextures()
        {
            try
            {
                // Create a simple render texture
                testTexture = new RenderTexture(256, 256, 0, RenderTextureFormat.RFloat);
                testTexture.enableRandomWrite = true;
                testTexture.Create();
                
                if (testTexture.IsCreated())
                {
                    Debug.Log("TEST PASSED: RenderTexture created successfully");
                    renderTexturesWork = true;
                }
                else
                {
                    Debug.LogError("TEST FAILED: RenderTexture not created");
                    renderTexturesWork = false;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"TEST FAILED: RenderTexture error - {e.Message}");
                renderTexturesWork = false;
            }
        }
        
        [ContextMenu("Step 3: Test Quad Rendering")]
        public void TestQuadRendering()
        {
            try
            {
                // Ensure we have mesh components
                meshFilter = GetComponent<MeshFilter>();
                if (meshFilter == null) meshFilter = gameObject.AddComponent<MeshFilter>();
                
                meshRenderer = GetComponent<MeshRenderer>();
                if (meshRenderer == null) meshRenderer = gameObject.AddComponent<MeshRenderer>();
                
                // Create simple quad
                Mesh mesh = new Mesh();
                mesh.vertices = new Vector3[]
                {
                    new Vector3(0, 0, 0),
                    new Vector3(50, 0, 0),
                    new Vector3(50, 50, 0),
                    new Vector3(0, 50, 0)
                };
                mesh.uv = new Vector2[]
                {
                    new Vector2(0, 0),
                    new Vector2(1, 0),
                    new Vector2(1, 1),
                    new Vector2(0, 1)
                };
                mesh.triangles = new int[] { 0, 2, 1, 0, 3, 2 };
                mesh.RecalculateBounds();
                meshFilter.mesh = mesh;
                
                // Create simple unlit material
                Shader shader = Shader.Find("Unlit/Color");
                if (shader == null)
                {
                    Debug.LogError("TEST FAILED: Could not find Unlit/Color shader");
                    quadRenderingWorks = false;
                    return;
                }
                
                testMaterial = new Material(shader);
                testMaterial.color = Color.green;
                meshRenderer.material = testMaterial;
                
                // Position at origin
                transform.position = Vector3.zero;
                
                Debug.Log("TEST PASSED: Quad created. You should see a green 50x50 square at origin.");
                Debug.Log("Check Scene view - camera should be at around (25, 25, -10) looking at Z+");
                quadRenderingWorks = true;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"TEST FAILED: Quad rendering error - {e.Message}");
                quadRenderingWorks = false;
            }
        }
        
        [ContextMenu("Step 4: Test Full Simulation Init")]
        public void TestSimulationInit()
        {
            if (!computeShaderWorks)
            {
                Debug.LogError("Run Step 1 first!");
                return;
            }
            
            try
            {
                // Create simulation config
                SimulationConfig config = ScriptableObject.CreateInstance<SimulationConfig>();
                config.gridSize = 256; // Smaller for testing
                config.cellSize = 0.2f;
                
                Debug.Log($"Config: grid={config.gridSize}, cell={config.cellSize}, world={config.WorldSize}");
                
                // Create textures manually
                int size = config.gridSize;
                RenderTexture rockRT = new RenderTexture(size, size, 0, RenderTextureFormat.RFloat);
                rockRT.enableRandomWrite = true;
                rockRT.Create();
                
                // Try to run init kernel
                int initKernel = gravityCompute.FindKernel("InitializePlanet");
                
                gravityCompute.SetInt("_GridSize", size);
                gravityCompute.SetFloat("_CellSize", config.cellSize);
                gravityCompute.SetFloat("_CoreDensity", 10f);
                
                float worldSize = config.WorldSize;
                gravityCompute.SetVector("_PlanetCenter", new Vector4(worldSize * 0.5f, worldSize * 0.5f, 0, 0));
                gravityCompute.SetFloat("_PlanetRadius", worldSize * 0.3f);
                gravityCompute.SetFloat("_AtmosphereRadius", worldSize * 0.4f);
                gravityCompute.SetFloat("_WaterLevel", worldSize * 0.02f);
                
                gravityCompute.SetTexture(initKernel, "_RockDensity", rockRT);
                gravityCompute.SetTexture(initKernel, "_RockMomentum", CreateVector2RT(size));
                gravityCompute.SetTexture(initKernel, "_WaterDensity", CreateFloatRT(size));
                gravityCompute.SetTexture(initKernel, "_WaterMomentum", CreateVector2RT(size));
                gravityCompute.SetTexture(initKernel, "_GasDensity", CreateFloatRT(size));
                gravityCompute.SetTexture(initKernel, "_GasMomentum", CreateVector2RT(size));
                gravityCompute.SetTexture(initKernel, "_PlanetSDF", CreateFloatRT(size));
                
                int groups = Mathf.CeilToInt(size / 8f);
                gravityCompute.Dispatch(initKernel, groups, groups, 1);
                
                // Store for visualization
                testTexture = rockRT;
                
                Debug.Log("TEST PASSED: Simulation initialized!");
                Debug.Log("Now use Step 5 to display the result.");
                simulationRuns = true;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"TEST FAILED: Simulation init error - {e.Message}");
                simulationRuns = false;
            }
        }
        
        RenderTexture CreateFloatRT(int size)
        {
            var rt = new RenderTexture(size, size, 0, RenderTextureFormat.RFloat);
            rt.enableRandomWrite = true;
            rt.Create();
            return rt;
        }
        
        RenderTexture CreateVector2RT(int size)
        {
            var rt = new RenderTexture(size, size, 0, RenderTextureFormat.RGFloat);
            rt.enableRandomWrite = true;
            rt.Create();
            return rt;
        }
        
        [ContextMenu("Step 5: Display Test Texture")]
        public void DisplayTestTexture()
        {
            if (testTexture == null)
            {
                Debug.LogError("No test texture - run Step 4 first!");
                return;
            }
            
            // Update material to show texture
            meshFilter = GetComponent<MeshFilter>();
            meshRenderer = GetComponent<MeshRenderer>();
            
            if (meshFilter == null || meshRenderer == null)
            {
                Debug.Log("Running Step 3 first...");
                TestQuadRendering();
            }
            
            // Find or create material with texture support
            Shader shader = Shader.Find("Unlit/Texture");
            if (shader == null)
            {
                shader = Shader.Find("UI/Default");
            }
            
            if (shader != null)
            {
                testMaterial = new Material(shader);
                testMaterial.mainTexture = testTexture;
                meshRenderer.material = testMaterial;
                Debug.Log("TEST: Displaying test texture on quad");
            }
            else
            {
                Debug.LogError("Could not find texture shader!");
            }
        }
        
        [ContextMenu("Reset Camera")]
        public void ResetCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                Debug.LogError("No main camera!");
                return;
            }
            
            // For a 50x50 quad at origin, camera should be centered
            cam.orthographic = true;
            cam.orthographicSize = 30;
            cam.transform.position = new Vector3(25, 25, -10);
            cam.transform.rotation = Quaternion.identity;
            cam.backgroundColor = new Color(0.1f, 0.1f, 0.2f);
            
            Debug.Log($"Camera reset: pos={cam.transform.position}, orthoSize={cam.orthographicSize}");
        }
        
        void OnDestroy()
        {
            if (testMaterial != null) Destroy(testMaterial);
            if (testTexture != null) testTexture.Release();
        }
    }
}


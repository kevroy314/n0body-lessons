// =============================================================================
// EXERCISE 5: Obstacles - Controller
// =============================================================================
// Adds obstacles that block diffusion.
// Uses a second texture as an obstacle mask.
// =============================================================================

using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    [Header("Compute Shader")]
    public ComputeShader obstacleShader;
    
    [Header("Simulation Settings")]
    public int resolution = 256;
    
    [Range(0f, 1f)]
    public float diffusionRate = 0.1f;
    
    [Header("Brush Settings")]
    [Range(5, 50)]
    public int brushSize = 15;
    
    [Header("Display")]
    public Material displayMaterial;
    [Tooltip("Material for showing obstacles (optional)")]
    public Material obstacleMaterial;
    
    [Header("References")]
    public Camera mainCamera;
    
    // Kernels
    private int _kernelClearHeat;
    private int _kernelClearObstacles;
    private int _kernelPaintHeat;
    private int _kernelPaintObstacle;
    private int _kernelDiffuseWithObstacles;
    
    // Heat textures (ping-pong)
    private RenderTexture _heatA;
    private RenderTexture _heatB;
    private bool _pingPong = false;
    
    // Obstacle mask (no ping-pong needed - obstacles don't diffuse)
    private RenderTexture _obstacles;
    
    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
            
        InitializeKernels();
        InitializeTextures();
        ClearAll();
        CreateDefaultObstacles();
    }
    
    void Update()
    {
        HandleInput();
        StepDiffusion();
    }
    
    void OnDestroy()
    {
        if (_heatA != null) _heatA.Release();
        if (_heatB != null) _heatB.Release();
        if (_obstacles != null) _obstacles.Release();
    }
    
    void InitializeKernels()
    {
        _kernelClearHeat = obstacleShader.FindKernel("ClearHeat");
        _kernelClearObstacles = obstacleShader.FindKernel("ClearObstacles");
        _kernelPaintHeat = obstacleShader.FindKernel("PaintHeat");
        _kernelPaintObstacle = obstacleShader.FindKernel("PaintObstacle");
        _kernelDiffuseWithObstacles = obstacleShader.FindKernel("DiffuseWithObstacles");
    }
    
    void InitializeTextures()
    {
        // EXERCISE: Create three textures
        // - _heatA and _heatB for ping-pong heat diffusion
        // - _obstacles for the obstacle mask (single texture, no ping-pong)
        
        // YOUR CODE HERE - create _heatA
        
        
        // YOUR CODE HERE - create _heatB
        
        
        // YOUR CODE HERE - create _obstacles
        
        
        obstacleShader.SetInt("Resolution", resolution);
        UpdateDisplayTexture();
    }
    
    void HandleInput()
    {
        // Clear all with Space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ClearAll();
            return;
        }
        
        // Clear just heat with H
        if (Input.GetKeyDown(KeyCode.H))
        {
            ClearHeat();
            return;
        }
        
        // Left click = paint heat
        if (Input.GetMouseButton(0))
        {
            Vector2 texCoord = GetTextureCoordinate();
            PaintHeat((int)texCoord.x, (int)texCoord.y, 1f);
        }
        
        // Right click = paint obstacles
        if (Input.GetMouseButton(1))
        {
            Vector2 texCoord = GetTextureCoordinate();
            PaintObstacle((int)texCoord.x, (int)texCoord.y);
        }
        
        // Middle click = erase obstacles
        if (Input.GetMouseButton(2))
        {
            Vector2 texCoord = GetTextureCoordinate();
            EraseObstacle((int)texCoord.x, (int)texCoord.y);
        }
    }
    
    Vector2 GetTextureCoordinate()
    {
        // EXERCISE: Convert mouse position to texture coordinates
        //
        // Same as Exercise 4:
        // 1. Input.mousePosition gives screen position
        // 2. Divide by Screen.width/height for 0-1 range
        // 3. Multiply by resolution for texture pixels
        
        // YOUR CODE HERE
        return Vector2.zero; // Replace this
    }
    
    void CreateDefaultObstacles()
    {
        // Create a box outline as default obstacle
        int margin = resolution / 8;
        int thickness = 5;
        
        // This is done on CPU for simplicity - you could also do it with a shader
        // For now, we'll just draw a few circles using the paint shader
        
        // Draw some circle obstacles
        PaintObstacle(resolution / 4, resolution / 2, 30);
        PaintObstacle(3 * resolution / 4, resolution / 2, 30);
        PaintObstacle(resolution / 2, resolution / 4, 20);
        PaintObstacle(resolution / 2, 3 * resolution / 4, 20);
    }
    
    void PaintHeat(int x, int y, float intensity)
    {
        obstacleShader.SetInt("BrushX", x);
        obstacleShader.SetInt("BrushY", y);
        obstacleShader.SetInt("BrushSize", brushSize);
        obstacleShader.SetFloat("BrushIntensity", intensity);
        
        RenderTexture target = _pingPong ? _heatB : _heatA;
        obstacleShader.SetTexture(_kernelPaintHeat, "HeatTarget", target);
        
        int groups = resolution / 8;
        obstacleShader.Dispatch(_kernelPaintHeat, groups, groups, 1);
    }
    
    void PaintObstacle(int x, int y, int size = -1)
    {
        obstacleShader.SetInt("BrushX", x);
        obstacleShader.SetInt("BrushY", y);
        obstacleShader.SetInt("BrushSize", size > 0 ? size : brushSize);
        obstacleShader.SetFloat("ObstacleValue", 1f);
        obstacleShader.SetTexture(_kernelPaintObstacle, "Obstacles", _obstacles);
        
        int groups = resolution / 8;
        obstacleShader.Dispatch(_kernelPaintObstacle, groups, groups, 1);
    }
    
    void EraseObstacle(int x, int y)
    {
        obstacleShader.SetInt("BrushX", x);
        obstacleShader.SetInt("BrushY", y);
        obstacleShader.SetInt("BrushSize", brushSize);
        obstacleShader.SetFloat("ObstacleValue", 0f);
        obstacleShader.SetTexture(_kernelPaintObstacle, "Obstacles", _obstacles);
        
        int groups = resolution / 8;
        obstacleShader.Dispatch(_kernelPaintObstacle, groups, groups, 1);
    }
    
    void StepDiffusion()
    {
        // EXERCISE: Dispatch diffusion with obstacle checking
        //
        // Similar to Exercise 3/4, but also bind the Obstacles texture
        // so the shader can check which cells are blocked
        
        obstacleShader.SetFloat("DiffusionRate", diffusionRate);
        
        RenderTexture input = _pingPong ? _heatB : _heatA;
        RenderTexture output = _pingPong ? _heatA : _heatB;
        
        // YOUR CODE HERE
        // 1. Set "Input" texture = input
        // 2. Set "Output" texture = output
        // 3. Set "ObstacleMask" texture = _obstacles
        // 4. Dispatch the DiffuseWithObstacles kernel
        // 5. Flip _pingPong
        // 6. Update display
        
        
        _pingPong = !_pingPong;
        UpdateDisplayTexture();
    }
    
    void ClearHeat()
    {
        RenderTexture target = _pingPong ? _heatB : _heatA;
        obstacleShader.SetTexture(_kernelClearHeat, "Result", target);
        
        int groups = resolution / 8;
        obstacleShader.Dispatch(_kernelClearHeat, groups, groups, 1);
    }
    
    void ClearAll()
    {
        ClearHeat();
        
        obstacleShader.SetTexture(_kernelClearObstacles, "Result", _obstacles);
        int groups = resolution / 8;
        obstacleShader.Dispatch(_kernelClearObstacles, groups, groups, 1);
    }
    
    void UpdateDisplayTexture()
    {
        if (displayMaterial == null) return;
        
        RenderTexture display = _pingPong ? _heatB : _heatA;
        displayMaterial.SetTexture("_MainTex", display);
        displayMaterial.SetFloat("_Mode", 1); // Heatmap
        
        // Optionally show obstacles on a second display
        if (obstacleMaterial != null)
        {
            obstacleMaterial.SetTexture("_MainTex", _obstacles);
            obstacleMaterial.SetFloat("_Mode", 0); // Grayscale
        }
    }
    
    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 300, 200));
        GUILayout.Label("Exercise 5: Obstacles");
        GUILayout.Label($"Resolution: {resolution}x{resolution}");
        GUILayout.Label($"Brush Size: {brushSize}");
        GUILayout.Label("LEFT CLICK = Paint heat");
        GUILayout.Label("RIGHT CLICK = Paint obstacle");
        GUILayout.Label("MIDDLE CLICK = Erase obstacle");
        GUILayout.Label("H = Clear heat only");
        GUILayout.Label("SPACE = Clear all");
        GUILayout.EndArea();
    }
}


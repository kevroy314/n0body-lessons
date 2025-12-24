// =============================================================================
// EXERCISE 3: Diffusion - Controller
// =============================================================================
// Simulates heat diffusion across a 2D surface.
// Heat spreads from high-temperature regions to low-temperature regions.
// =============================================================================

using UnityEngine;

public class DiffusionController : MonoBehaviour
{
    [Header("Compute Shader")]
    public ComputeShader diffusionShader;
    
    [Header("Simulation Settings")]
    [Tooltip("Resolution of the simulation grid")]
    public int resolution = 256;
    
    [Tooltip("How fast heat spreads (0-1, higher = faster)")]
    [Range(0f, 1f)]
    public float diffusionRate = 0.2f;
    
    [Header("Initial Conditions")]
    [Tooltip("Size of the initial hot spot (in pixels)")]
    [Range(5, 50)]
    public int hotSpotSize = 20;
    
    [Header("Display")]
    public Material displayMaterial;
    
    // Kernels
    private int _kernelInitialize;
    private int _kernelDiffuse;
    
    // Ping-pong textures
    private RenderTexture _textureA;
    private RenderTexture _textureB;
    private bool _pingPong = false;
    
    void Start()
    {
        InitializeKernels();
        InitializeTextures();
        InitializeField();
    }
    
    void Update()
    {
        // Run diffusion every frame
        StepDiffusion();
        
        // Space to reset
        if (Input.GetKeyDown(KeyCode.Space))
        {
            InitializeField();
        }
    }
    
    void OnDestroy()
    {
        if (_textureA != null) _textureA.Release();
        if (_textureB != null) _textureB.Release();
    }
    
    void InitializeKernels()
    {
        _kernelInitialize = diffusionShader.FindKernel("Initialize");
        _kernelDiffuse = diffusionShader.FindKernel("Diffuse");
    }
    
    void InitializeTextures()
    {
        // EXERCISE: Create the two ping-pong textures
        // Same pattern as Exercise 2
        
        // YOUR CODE HERE (create _textureA)
        
        
        // YOUR CODE HERE (create _textureB)
        
        
        // Set resolution parameter
        diffusionShader.SetInt("Resolution", resolution);
        
        UpdateDisplayTexture();
    }
    
    void InitializeField()
    {
        // Set up initial hot spot in center
        diffusionShader.SetInt("HotSpotSize", hotSpotSize);
        
        RenderTexture target = _pingPong ? _textureB : _textureA;
        diffusionShader.SetTexture(_kernelInitialize, "Result", target);
        
        int groups = resolution / 8;
        diffusionShader.Dispatch(_kernelInitialize, groups, groups, 1);
        
        UpdateDisplayTexture();
    }
    
    void StepDiffusion()
    {
        // EXERCISE: Implement the diffusion step
        //
        // This is similar to Game of Life, but with continuous values.
        //
        // Steps:
        // 1. Set the diffusion rate parameter
        // 2. Determine input and output textures based on _pingPong
        // 3. Set "Input" and "Output" textures on the Diffuse kernel
        // 4. Dispatch the kernel
        // 5. Flip _pingPong
        // 6. Update display
        
        // YOUR CODE HERE
        
    }
    
    void UpdateDisplayTexture()
    {
        if (displayMaterial == null) return;
        
        RenderTexture display = _pingPong ? _textureB : _textureA;
        displayMaterial.SetTexture("_MainTex", display);
        displayMaterial.SetFloat("_Mode", 1); // Heatmap mode
    }
    
    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 300, 150));
        GUILayout.Label("Exercise 3: Heat Diffusion");
        GUILayout.Label($"Resolution: {resolution}x{resolution}");
        GUILayout.Label($"Diffusion Rate: {diffusionRate:F2}");
        GUILayout.Label("SPACE = Reset");
        GUILayout.EndArea();
    }
}


// =============================================================================
// EXERCISE 2: Game of Life - Controller
// =============================================================================
// This controller runs Conway's Game of Life on the GPU.
// Uses ping-pong buffers for simultaneous cell updates.
// =============================================================================

using UnityEngine;

public class GameOfLifeController : MonoBehaviour
{
    [Header("Compute Shader")]
    public ComputeShader gameOfLifeShader;
    
    [Header("Simulation Settings")]
    [Tooltip("Resolution of the simulation grid")]
    public int resolution = 256;
    
    [Tooltip("Initial density of live cells (0-1)")]
    [Range(0f, 1f)]
    public float initialDensity = 0.3f;
    
    [Tooltip("Simulation steps per second")]
    [Range(1, 60)]
    public int stepsPerSecond = 10;
    
    [Header("Display")]
    public Material displayMaterial;
    
    // Kernels
    private int _kernelInitialize;
    private int _kernelSimulate;
    
    // Ping-pong textures
    private RenderTexture _textureA;
    private RenderTexture _textureB;
    private bool _pingPong = false;
    
    // Timing
    private float _stepTimer = 0f;
    
    void Start()
    {
        InitializeKernels();
        InitializeTextures();
        RandomizeField();
    }
    
    void Update()
    {
        // Step the simulation at fixed rate
        _stepTimer += Time.deltaTime;
        float stepInterval = 1f / stepsPerSecond;
        
        if (_stepTimer >= stepInterval)
        {
            _stepTimer -= stepInterval;
            StepSimulation();
        }
        
        // Space to randomize
        if (Input.GetKeyDown(KeyCode.Space))
        {
            RandomizeField();
        }
        
        // C to clear
        if (Input.GetKeyDown(KeyCode.C))
        {
            ClearField();
        }
    }
    
    void OnDestroy()
    {
        if (_textureA != null) _textureA.Release();
        if (_textureB != null) _textureB.Release();
    }
    
    void InitializeKernels()
    {
        _kernelInitialize = gameOfLifeShader.FindKernel("Initialize");
        _kernelSimulate = gameOfLifeShader.FindKernel("Simulate");
    }
    
    void InitializeTextures()
    {
        // EXERCISE: Create two render textures for ping-pong
        // Both need:
        // - Size: resolution x resolution
        // - Format: RFloat or ARGBFloat 
        // - enableRandomWrite = true
        // - Call Create()
        
        // YOUR CODE HERE (create _textureA)
        
        
        // YOUR CODE HERE (create _textureB)
        
        
        // Set common parameters
        gameOfLifeShader.SetInt("Resolution", resolution);
        
        UpdateDisplayTexture();
    }
    
    void RandomizeField()
    {
        // EXERCISE: Set up and dispatch the Initialize kernel
        // 
        // Parameters to set:
        // - "Density" (float) = initialDensity
        // - "Seed" (float) = some random value
        // - "Result" (texture) = current output texture
        //
        // Then dispatch with appropriate thread groups
        
        // YOUR CODE HERE
        
        
        UpdateDisplayTexture();
    }
    
    void ClearField()
    {
        // Similar to RandomizeField but with density = 0
        gameOfLifeShader.SetFloat("Density", 0f);
        gameOfLifeShader.SetFloat("Seed", Random.value * 1000f);
        
        RenderTexture current = _pingPong ? _textureB : _textureA;
        gameOfLifeShader.SetTexture(_kernelInitialize, "Result", current);
        
        int groups = resolution / 8;
        gameOfLifeShader.Dispatch(_kernelInitialize, groups, groups, 1);
        
        UpdateDisplayTexture();
    }
    
    void StepSimulation()
    {
        // EXERCISE: Implement one step of the simulation using ping-pong
        //
        // Steps:
        // 1. Determine which texture is input (read) and which is output (write)
        //    based on _pingPong boolean
        // 2. Set the textures on the Simulate kernel:
        //    - "Input" = the read texture
        //    - "Output" = the write texture
        // 3. Dispatch the Simulate kernel
        // 4. Flip the _pingPong boolean
        // 5. Call UpdateDisplayTexture()
        
        // YOUR CODE HERE
        
    }
    
    void UpdateDisplayTexture()
    {
        if (displayMaterial == null) return;
        
        // Display the texture that was most recently written to
        RenderTexture display = _pingPong ? _textureB : _textureA;
        displayMaterial.SetTexture("_MainTex", display);
        displayMaterial.SetFloat("_Mode", 2); // Binary mode for Game of Life
    }
    
    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 300, 150));
        GUILayout.Label("Exercise 2: Game of Life");
        GUILayout.Label($"Resolution: {resolution}x{resolution}");
        GUILayout.Label($"Steps/sec: {stepsPerSecond}");
        GUILayout.Label("SPACE = Randomize");
        GUILayout.Label("C = Clear");
        GUILayout.EndArea();
    }
}


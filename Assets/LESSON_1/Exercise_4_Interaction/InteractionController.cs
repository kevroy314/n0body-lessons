// =============================================================================
// EXERCISE 4: Interaction - Controller
// =============================================================================
// Adds mouse interaction to the diffusion simulation.
// Click to paint heat, right-click to erase.
// =============================================================================

using UnityEngine;

public class InteractionController : MonoBehaviour
{
    [Header("Compute Shader")]
    public ComputeShader interactionShader;
    
    [Header("Simulation Settings")]
    public int resolution = 256;
    
    [Range(0f, 1f)]
    public float diffusionRate = 0.1f;
    
    [Header("Brush Settings")]
    [Tooltip("Size of the brush in pixels")]
    [Range(5, 50)]
    public int brushSize = 15;
    
    [Tooltip("Intensity of the brush (how much heat to add)")]
    [Range(0.1f, 2f)]
    public float brushIntensity = 1f;
    
    [Header("Display")]
    public Material displayMaterial;
    
    [Header("References")]
    [Tooltip("The camera used for mouse position conversion")]
    public Camera mainCamera;
    
    // Kernels
    private int _kernelClear;
    private int _kernelPaint;
    private int _kernelDiffuse;
    
    // Textures
    private RenderTexture _textureA;
    private RenderTexture _textureB;
    private bool _pingPong = false;
    
    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
            
        InitializeKernels();
        InitializeTextures();
        ClearField();
    }
    
    void Update()
    {
        HandleInput();
        StepDiffusion();
    }
    
    void OnDestroy()
    {
        if (_textureA != null) _textureA.Release();
        if (_textureB != null) _textureB.Release();
    }
    
    void InitializeKernels()
    {
        _kernelClear = interactionShader.FindKernel("Clear");
        _kernelPaint = interactionShader.FindKernel("Paint");
        _kernelDiffuse = interactionShader.FindKernel("Diffuse");
    }
    
    void InitializeTextures()
    {
        // EXERCISE: Create the two ping-pong textures (same as Exercise 3)
        
        // YOUR CODE HERE
        
        
        interactionShader.SetInt("Resolution", resolution);
        UpdateDisplayTexture();
    }
    
    void HandleInput()
    {
        // EXERCISE: Handle mouse input
        //
        // When the left mouse button is held:
        // 1. Get the mouse position in screen space
        // 2. Convert it to viewport coordinates (0-1)
        // 3. Convert viewport to pixel coordinates in the texture
        // 4. Call the Paint kernel at that position
        //
        // When right mouse button is held, paint with negative intensity (erase)
        // When Space is pressed, clear the field
        
        // Handle clear
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ClearField();
            return;
        }
        
        // EXERCISE: Detect mouse button state and call PaintAtPosition
        //
        // Left mouse = add heat (positive intensity)
        // Right mouse = remove heat (negative intensity)
        //
        // To convert mouse position:
        // 1. Input.mousePosition gives screen position in pixels
        // 2. Divide by Screen.width/height to get 0-1 range
        // 3. Multiply by resolution to get texture pixel coordinates
        
        if (Input.GetMouseButton(0) || Input.GetMouseButton(1))
        {
            // YOUR CODE HERE
            // 1. Calculate texture coordinates from mouse position
            // 2. Determine intensity (positive for left click, negative for right)
            // 3. Call PaintAtPosition(textureX, textureY, intensity)
        }
    }
    
    void PaintAtPosition(int x, int y, float intensity)
    {
        // EXERCISE: Set up and dispatch the Paint kernel
        //
        // Parameters to set:
        // - "BrushX" (int) = x position
        // - "BrushY" (int) = y position  
        // - "BrushSize" (int) = brushSize
        // - "BrushIntensity" (float) = intensity
        // - "Target" (texture) = current texture
        //
        // Note: Paint writes to the CURRENT texture (not ping-pong)
        // because we want to add heat to the existing state
        
        // YOUR CODE HERE
        
    }
    
    void ClearField()
    {
        RenderTexture target = _pingPong ? _textureB : _textureA;
        interactionShader.SetTexture(_kernelClear, "Result", target);
        
        int groups = resolution / 8;
        interactionShader.Dispatch(_kernelClear, groups, groups, 1);
        
        UpdateDisplayTexture();
    }
    
    void StepDiffusion()
    {
        // Same diffusion logic as Exercise 3
        interactionShader.SetFloat("DiffusionRate", diffusionRate);
        
        RenderTexture input = _pingPong ? _textureB : _textureA;
        RenderTexture output = _pingPong ? _textureA : _textureB;
        
        interactionShader.SetTexture(_kernelDiffuse, "Input", input);
        interactionShader.SetTexture(_kernelDiffuse, "Output", output);
        
        int groups = resolution / 8;
        interactionShader.Dispatch(_kernelDiffuse, groups, groups, 1);
        
        _pingPong = !_pingPong;
        UpdateDisplayTexture();
    }
    
    void UpdateDisplayTexture()
    {
        if (displayMaterial == null) return;
        
        RenderTexture display = _pingPong ? _textureB : _textureA;
        displayMaterial.SetTexture("_MainTex", display);
        displayMaterial.SetFloat("_Mode", 1); // Heatmap
    }
    
    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 300, 180));
        GUILayout.Label("Exercise 4: Interactive Diffusion");
        GUILayout.Label($"Resolution: {resolution}x{resolution}");
        GUILayout.Label($"Brush Size: {brushSize}");
        GUILayout.Label($"Diffusion Rate: {diffusionRate:F2}");
        GUILayout.Label("LEFT CLICK = Add heat");
        GUILayout.Label("RIGHT CLICK = Remove heat");
        GUILayout.Label("SPACE = Clear");
        GUILayout.EndArea();
    }
}


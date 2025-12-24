using UnityEngine;

public class ComputeController : MonoBehaviour
{
    [Header("Compute Shader")]
    [Tooltip("Drag your HelloCompute.compute shader here")]
    public ComputeShader computeShader;
    
    [Header("Texture Settings")]
    [Tooltip("Width and height of the simulation texture")]
    public int textureSize = 512;
    
    [Header("Visualization")]
    [Tooltip("Drag a material using the Visualizer shader here")]
    public Material displayMaterial;
    
    [Tooltip("0 = Raw, 1 = Grayscale, 2 = Heatmap")]
    [Range(0, 2)]
    public int visualizationMode = 0;
    
    [Header("Exercise Selection")]
    [Tooltip("Which exercise to run")]
    public Exercise currentExercise = Exercise.HelloCompute;
    
    public enum Exercise
    {
        HelloCompute,
        PingPong
    }
    private int _kernelCSMain;
    private int _kernelPingPong;
    
    private RenderTexture _textureA;
    private RenderTexture _textureB;
    
    private bool _pingPongFlip = false;
    
    void Start()
    {
        InitializeKernels();
        InitializeTextures();
        
        if (currentExercise == Exercise.HelloCompute)
        {
            DispatchHelloCompute();
        }
    }
    
    void Update()
    {
        if (currentExercise == Exercise.PingPong)
        {
            DispatchPingPong();
        }
        
        if (displayMaterial != null)
        {
            displayMaterial.SetFloat("_Mode", visualizationMode);
        }
    }
    
    void OnDestroy()
    {
        ReleaseTextures();
    }
    
    void InitializeKernels()
    {
        _kernelCSMain = computeShader.FindKernel("CSMain");
        _kernelPingPong = computeShader.FindKernel("PingPong");
        
        if (_kernelCSMain < 0) Debug.LogError("Kernel 'CSMain' not found!");
        if (_kernelPingPong < 0) Debug.LogError("Kernel 'PingPong' not found!");
    }
    
    void InitializeTextures()
    {
        _textureA = new RenderTexture(textureSize, textureSize, 0, RenderTextureFormat.ARGBFloat);
        _textureA.enableRandomWrite = true;
        _textureA.Create();

        _textureB = new RenderTexture(textureSize, textureSize, 0, RenderTextureFormat.ARGBFloat);
        _textureB.enableRandomWrite = true;
        _textureB.Create();
        
        computeShader.SetInt("TextureWidth", textureSize);
        computeShader.SetInt("TextureHeight", textureSize);
        
        UpdateDisplayTexture();
    }
    
    void ReleaseTextures()
    {
        if (_textureA != null)
        {
            _textureA.Release();
            _textureA = null;
        }
        
        if (_textureB != null)
        {
            _textureB.Release();
            _textureB = null;
        }
    }
    
    void DispatchHelloCompute()
    {
        computeShader.SetTexture(_kernelCSMain, "Output", _textureA);
        computeShader.Dispatch(_kernelCSMain, 64, 64, 1);
        UpdateDisplayTexture();
    }
    
    void DispatchPingPong()
    {
        RenderTexture input = _pingPongFlip ? _textureB : _textureA;
        RenderTexture output = _pingPongFlip ? _textureA : _textureB;

        computeShader.SetTexture(_kernelPingPong, "Input", output);
        computeShader.SetTexture(_kernelPingPong, "Output", output);

        computeShader.Dispatch(_kernelPingPong, 64, 64, 1);
        _pingPongFlip = !_pingPongFlip;
        
        UpdateDisplayTexture();
    }
    
    void UpdateDisplayTexture()
    {
        if (displayMaterial == null) return;
        RenderTexture displayTex;
        
        if (currentExercise == Exercise.HelloCompute)
        {
            displayTex = _textureA;
        }
        else
        {
            displayTex = _pingPongFlip ? _textureA : _textureB;
        }
        
        displayMaterial.SetTexture("_MainTex", displayTex);
    }
    
    void OnGUI()
    {
        // Display helpful information on screen
        GUILayout.BeginArea(new Rect(10, 10, 300, 200));
        GUILayout.Label($"Exercise: {currentExercise}");
        GUILayout.Label($"Texture Size: {textureSize}x{textureSize}");
        GUILayout.Label($"Thread Groups: {textureSize/8}x{textureSize/8}");
        GUILayout.Label($"Total Threads: {textureSize * textureSize}");
        GUILayout.Label($"Visualization: {(VisualizationName)visualizationMode}");
        GUILayout.EndArea();
    }
    
    enum VisualizationName { Raw, Grayscale, Heatmap }
}

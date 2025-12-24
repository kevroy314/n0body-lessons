// =============================================================================
// EXERCISE 1: Static Fields - Controller
// =============================================================================
// This controller generates a noise field once and displays it.
// Unlike later exercises, there's no iteration—just a single compute dispatch.
// =============================================================================

using UnityEngine;

public class StaticFieldController : MonoBehaviour
{
    [Header("Compute Shader")]
    public ComputeShader noiseShader;
    
    [Header("Field Settings")]
    [Tooltip("Resolution of the noise texture")]
    public int resolution = 512;
    
    [Tooltip("Scale of the noise pattern (higher = more zoomed out)")]
    [Range(1f, 100f)]
    public float noiseScale = 20f;
    
    [Tooltip("Number of noise octaves (layers of detail)")]
    [Range(1, 8)]
    public int octaves = 4;
    
    [Tooltip("How much each octave contributes")]
    [Range(0f, 1f)]
    public float persistence = 0.5f;
    
    [Header("Display")]
    public Material displayMaterial;
    
    // Kernel index
    private int _kernelNoise;
    
    // Output texture
    private RenderTexture _noiseTexture;
    
    // Track if we need to regenerate
    private float _lastNoiseScale;
    private int _lastOctaves;
    private float _lastPersistence;
    
    void Start()
    {
        InitializeKernel();
        InitializeTexture();
        GenerateNoise();
    }
    
    void Update()
    {
        // Regenerate if parameters changed
        if (noiseScale != _lastNoiseScale || 
            octaves != _lastOctaves || 
            persistence != _lastPersistence)
        {
            GenerateNoise();
        }
        
        // Space to regenerate with new random seed
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GenerateNoise();
        }
    }
    
    void OnDestroy()
    {
        if (_noiseTexture != null)
        {
            _noiseTexture.Release();
        }
    }
    
    void InitializeKernel()
    {
        _kernelNoise = noiseShader.FindKernel("GenerateNoise");
    }
    
    void InitializeTexture()
    {
        _noiseTexture = new RenderTexture(resolution, resolution, 0, RenderTextureFormat.ARGBFloat);
        _noiseTexture.enableRandomWrite = true;
        _noiseTexture.Create();
        
        // Update display material
        if (displayMaterial != null)
        {
            displayMaterial.SetTexture("_MainTex", _noiseTexture);
        }
    }
    
    void GenerateNoise()
    {
        // Remember current parameters
        _lastNoiseScale = noiseScale;
        _lastOctaves = octaves;
        _lastPersistence = persistence;
        
        noiseShader.SetInt("Octaves", octaves);
        noiseShader.SetFloat("Persistence", persistence);
        noiseShader.SetFloat("Seed", Time.time);
        noiseShader.SetInt("Resolution", resolution);
        noiseShader.SetTexture(_kernelNoise, "Result", _noiseTexture);
        int groups = resolution / 8;
        noiseShader.Dispatch(_kernelNoise, groups, groups, 1);
    }
    
    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 300, 150));
        GUILayout.Label("Exercise 1: Static Noise Field");
        GUILayout.Label($"Resolution: {resolution}x{resolution}");
        GUILayout.Label($"Scale: {noiseScale:F1}");
        GUILayout.Label($"Octaves: {octaves}");
        GUILayout.Label($"Persistence: {persistence:F2}");
        GUILayout.Label("Press SPACE to regenerate");
        GUILayout.EndArea();
    }
}


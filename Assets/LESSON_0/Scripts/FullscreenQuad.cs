// =============================================================================
// LESSON 0: Fullscreen Quad Display
// =============================================================================
// This utility script creates a quad that fills the camera view, perfect for
// displaying our compute shader output as a full-screen image.
//
// Attach this to an empty GameObject in your scene.
// =============================================================================

using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class FullscreenQuad : MonoBehaviour
{
    // =========================================================================
    // INSPECTOR FIELDS
    // =========================================================================
    
    [Tooltip("Material using the Visualizer shader")]
    public Material displayMaterial;
    
    [Tooltip("Camera to fill (uses Camera.main if not set)")]
    public Camera targetCamera;
    
    [Tooltip("Distance from camera - must be > near clip plane")]
    public float distanceFromCamera = 5f;
    
    [Tooltip("Automatically track camera position each frame")]
    public bool trackCamera = true;
    
    // Private
    private MeshRenderer _meshRenderer;
    
    // =========================================================================
    // UNITY LIFECYCLE
    // =========================================================================
    
    void Start()
    {
        // Find camera if not assigned
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
        
        if (targetCamera == null)
        {
            Debug.LogError("FullscreenQuad: No camera found! Assign targetCamera or tag a camera as MainCamera.");
            return;
        }
        
        CreateQuad();
        PositionQuadForCamera();
    }
    
    void LateUpdate()
    {
        if (trackCamera && targetCamera != null)
        {
            PositionQuadForCamera();
        }
    }
    
    // =========================================================================
    // QUAD CREATION
    // =========================================================================
    
    void CreateQuad()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();
        _meshRenderer = GetComponent<MeshRenderer>();
        
        // Create a simple quad mesh
        Mesh mesh = new Mesh();
        mesh.name = "FullscreenQuad";
        
        // Unit quad centered at origin
        mesh.vertices = new Vector3[]
        {
            new Vector3(-0.5f, -0.5f, 0),
            new Vector3( 0.5f, -0.5f, 0),
            new Vector3(-0.5f,  0.5f, 0),
            new Vector3( 0.5f,  0.5f, 0)
        };
        
        mesh.uv = new Vector2[]
        {
            new Vector2(0, 0),
            new Vector2(1, 0),
            new Vector2(0, 1),
            new Vector2(1, 1)
        };
        
        mesh.triangles = new int[]
        {
            0, 2, 1,
            2, 3, 1
        };
        
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        meshFilter.mesh = mesh;
        
        // Assign material
        if (displayMaterial != null)
        {
            _meshRenderer.sharedMaterial = displayMaterial;
        }
    }
    
    void PositionQuadForCamera()
    {
        if (targetCamera == null) return;
        
        // Ensure we're beyond the near clip plane
        float actualDistance = Mathf.Max(distanceFromCamera, targetCamera.nearClipPlane + 0.1f);
        
        // Calculate size to fill the camera view at this distance
        float height, width;
        
        if (targetCamera.orthographic)
        {
            // Orthographic: size is independent of distance
            height = targetCamera.orthographicSize * 2f;
            width = height * targetCamera.aspect;
        }
        else
        {
            // Perspective: size depends on FOV and distance
            height = 2f * actualDistance * Mathf.Tan(targetCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            width = height * targetCamera.aspect;
        }
        
        // Position in front of camera
        transform.position = targetCamera.transform.position + targetCamera.transform.forward * actualDistance;
        transform.rotation = targetCamera.transform.rotation;
        transform.localScale = new Vector3(width, height, 1);
    }
    
    // =========================================================================
    // PUBLIC API
    // =========================================================================
    
    /// <summary>
    /// Get the material instance for setting textures at runtime.
    /// </summary>
    public Material GetMaterialInstance()
    {
        if (_meshRenderer == null)
            _meshRenderer = GetComponent<MeshRenderer>();
        
        // Return the instance (creates one if using sharedMaterial)
        return _meshRenderer.material;
    }
    
    /// <summary>
    /// Set the texture displayed on this quad.
    /// </summary>
    public void SetTexture(Texture texture)
    {
        GetMaterialInstance().SetTexture("_MainTex", texture);
    }
}

// =============================================================================
// ALTERNATIVE: Use Unity's Built-in Quad
// =============================================================================
// Instead of this script, you can:
// 1. GameObject → 3D Object → Quad
// 2. Position it in front of the camera
// 3. Assign your material to it
//
// This script just automates that process and keeps the quad filling the screen.
// =============================================================================


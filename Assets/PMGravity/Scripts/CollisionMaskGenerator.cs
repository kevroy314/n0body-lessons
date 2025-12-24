using UnityEngine;
using System.Collections.Generic;

namespace PMGravity
{
    /// <summary>
    /// Generates a collision mask texture from game objects with colliders.
    /// This allows game assets to interact with the PM-Gravity simulation.
    /// </summary>
    public class CollisionMaskGenerator : MonoBehaviour
    {
        [Header("Configuration")]
        public SimulationManager simulationManager;
        
        [Tooltip("Layer mask for objects that should contribute to collision")]
        public LayerMask collisionLayers = -1;
        
        [Tooltip("Tag filter (empty = all tagged objects)")]
        public string collisionTag = "";
        
        [Header("Generation Settings")]
        [Tooltip("How often to update the collision mask (0 = every frame)")]
        public float updateInterval = 0.1f;
        
        [Tooltip("Density value for collision objects")]
        [Range(0.1f, 100f)]
        public float collisionDensity = 10f;
        
        [Tooltip("Anti-aliasing samples for smoother edges")]
        [Range(1, 4)]
        public int antiAliasingSamples = 2;
        
        [Header("Debug")]
        public bool showDebugGizmos = false;
        
        private Texture2D collisionMask;
        private Color[] pixels;
        private float lastUpdateTime;
        private List<Collider2D> trackedColliders = new List<Collider2D>();
        
        private void Start()
        {
            if (simulationManager == null)
            {
                simulationManager = SimulationManager.Instance;
            }
            
            InitializeTexture();
            GatherColliders();
        }
        
        private void InitializeTexture()
        {
            if (simulationManager == null) return;
            
            int size = simulationManager.GridSize;
            collisionMask = new Texture2D(size, size, TextureFormat.RFloat, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            
            pixels = new Color[size * size];
            
            // Clear to zero
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.clear;
            }
            
            collisionMask.SetPixels(pixels);
            collisionMask.Apply();
            
            simulationManager.SetCollisionMask(collisionMask);
        }
        
        private void GatherColliders()
        {
            trackedColliders.Clear();
            
            // Find all 2D colliders
            Collider2D[] allColliders = FindObjectsOfType<Collider2D>();
            
            foreach (var col in allColliders)
            {
                // Check layer
                if ((collisionLayers.value & (1 << col.gameObject.layer)) == 0)
                    continue;
                
                // Check tag
                if (!string.IsNullOrEmpty(collisionTag) && !col.CompareTag(collisionTag))
                    continue;
                
                // Skip trigger colliders
                if (col.isTrigger)
                    continue;
                
                trackedColliders.Add(col);
            }
            
            Debug.Log($"CollisionMaskGenerator: Tracking {trackedColliders.Count} colliders");
        }
        
        private void Update()
        {
            if (simulationManager == null || collisionMask == null) return;
            
            if (updateInterval > 0 && Time.time - lastUpdateTime < updateInterval)
                return;
            
            lastUpdateTime = Time.time;
            UpdateCollisionMask();
        }
        
        private void UpdateCollisionMask()
        {
            int size = simulationManager.GridSize;
            float cellSize = simulationManager.CellSize;
            float worldSize = simulationManager.WorldSize;
            
            // Clear pixels
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.clear;
            }
            
            // Sample each cell
            float sampleOffset = 1f / (antiAliasingSamples + 1);
            float sampleWeight = 1f / (antiAliasingSamples * antiAliasingSamples);
            
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float density = 0f;
                    
                    // Multi-sample for anti-aliasing
                    for (int sy = 0; sy < antiAliasingSamples; sy++)
                    {
                        for (int sx = 0; sx < antiAliasingSamples; sx++)
                        {
                            float worldX = (x + sampleOffset * (sx + 1)) * cellSize;
                            float worldY = (y + sampleOffset * (sy + 1)) * cellSize;
                            Vector2 worldPos = new Vector2(worldX, worldY);
                            
                            // Check if point is inside any collider
                            foreach (var col in trackedColliders)
                            {
                                if (col == null || !col.enabled) continue;
                                
                                if (IsPointInCollider(worldPos, col))
                                {
                                    density += sampleWeight;
                                    break; // Only count once per sample
                                }
                            }
                        }
                    }
                    
                    pixels[y * size + x] = new Color(density * collisionDensity, 0, 0, 1);
                }
            }
            
            collisionMask.SetPixels(pixels);
            collisionMask.Apply();
        }
        
        private bool IsPointInCollider(Vector2 point, Collider2D collider)
        {
            // Use Unity's built-in overlap check
            return collider.OverlapPoint(point);
        }
        
        /// <summary>
        /// Force refresh of tracked colliders
        /// </summary>
        public void RefreshColliders()
        {
            GatherColliders();
        }
        
        /// <summary>
        /// Add a collider to track
        /// </summary>
        public void AddCollider(Collider2D collider)
        {
            if (!trackedColliders.Contains(collider))
            {
                trackedColliders.Add(collider);
            }
        }
        
        /// <summary>
        /// Remove a collider from tracking
        /// </summary>
        public void RemoveCollider(Collider2D collider)
        {
            trackedColliders.Remove(collider);
        }
        
        private void OnDestroy()
        {
            if (collisionMask != null)
            {
                Destroy(collisionMask);
            }
        }
        
        private void OnDrawGizmos()
        {
            if (!showDebugGizmos || simulationManager == null) return;
            
            Gizmos.color = new Color(1, 0, 0, 0.2f);
            
            foreach (var col in trackedColliders)
            {
                if (col == null) continue;
                Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
            }
        }
    }
}


using UnityEngine;

namespace PMGravity
{
    /// <summary>
    /// Camera controller for navigating the 2D simulation.
    /// Supports pan, zoom, and focus features.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        [Header("References")]
        public SimulationManager simulationManager;
        
        [Header("Zoom Settings")]
        [Range(1f, 100f)] public float minOrthoSize = 5f;
        [Range(10f, 500f)] public float maxOrthoSize = 100f;
        [Range(1f, 50f)] public float zoomSpeed = 10f;
        [Range(0.01f, 1f)] public float zoomSmoothness = 0.1f;
        
        [Header("Pan Settings")]
        [Range(1f, 100f)] public float panSpeed = 20f;
        [Range(0.01f, 1f)] public float panSmoothness = 0.1f;
        public bool invertPan = false;
        
        [Header("Bounds")]
        public bool constrainToBounds = true;
        public float boundsPadding = 5f;
        
        [Header("Input")]
        public KeyCode panKey = KeyCode.Mouse2; // Middle mouse
        public KeyCode altPanKey = KeyCode.Mouse1; // Right mouse (when holding shift)
        public KeyCode resetKey = KeyCode.Home;
        public KeyCode focusPlanetKey = KeyCode.F;
        
        private Camera cam;
        private float targetOrthoSize;
        private Vector3 targetPosition;
        private Vector3 lastMousePosition;
        private bool isPanning;
        
        private void Awake()
        {
            cam = GetComponent<Camera>();
            targetOrthoSize = cam.orthographicSize;
            targetPosition = transform.position;
        }
        
        private void Start()
        {
            if (simulationManager == null)
            {
                simulationManager = SimulationManager.Instance;
            }
            
            // Initialize camera to center of simulation
            if (simulationManager != null)
            {
                float worldSize = simulationManager.WorldSize;
                targetPosition = new Vector3(worldSize * 0.5f, worldSize * 0.5f, transform.position.z);
                targetOrthoSize = worldSize * 0.5f;
                
                // Snap immediately on start
                transform.position = targetPosition;
                cam.orthographicSize = targetOrthoSize;
            }
        }
        
        private void Update()
        {
            HandleZoom();
            HandlePan();
            HandleHotkeys();
            
            ApplySmoothing();
            ConstrainCamera();
        }
        
        private void HandleZoom()
        {
            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                targetOrthoSize -= scroll * zoomSpeed * (targetOrthoSize / 50f);
                targetOrthoSize = Mathf.Clamp(targetOrthoSize, minOrthoSize, maxOrthoSize);
            }
        }
        
        private void HandlePan()
        {
            bool shouldPan = Input.GetKey(panKey) || 
                            (Input.GetKey(altPanKey) && Input.GetKey(KeyCode.LeftShift));
            
            if (shouldPan)
            {
                if (!isPanning)
                {
                    isPanning = true;
                    lastMousePosition = Input.mousePosition;
                }
                
                Vector3 delta = Input.mousePosition - lastMousePosition;
                lastMousePosition = Input.mousePosition;
                
                // Convert screen delta to world delta
                float worldScale = cam.orthographicSize * 2f / Screen.height;
                Vector3 worldDelta = new Vector3(-delta.x, -delta.y, 0) * worldScale;
                
                if (invertPan)
                {
                    worldDelta = -worldDelta;
                }
                
                targetPosition += worldDelta;
            }
            else
            {
                isPanning = false;
            }
            
            // WASD pan
            Vector3 wasdDelta = Vector3.zero;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
                wasdDelta.y += 1;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
                wasdDelta.y -= 1;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
                wasdDelta.x += 1;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
                wasdDelta.x -= 1;
            
            if (wasdDelta.sqrMagnitude > 0)
            {
                targetPosition += wasdDelta.normalized * panSpeed * (targetOrthoSize / 50f) * Time.deltaTime * 60f;
            }
        }
        
        private void HandleHotkeys()
        {
            // Reset view
            if (Input.GetKeyDown(resetKey))
            {
                ResetView();
            }
            
            // Focus on planet center
            if (Input.GetKeyDown(focusPlanetKey))
            {
                FocusOnCenter();
            }
            
            // Number keys for zoom presets
            if (Input.GetKeyDown(KeyCode.Keypad1) || (Input.GetKeyDown(KeyCode.Alpha1) && Input.GetKey(KeyCode.LeftControl)))
            {
                SetZoomLevel(1f); // Close up
            }
            if (Input.GetKeyDown(KeyCode.Keypad2) || (Input.GetKeyDown(KeyCode.Alpha2) && Input.GetKey(KeyCode.LeftControl)))
            {
                SetZoomLevel(0.5f); // Medium
            }
            if (Input.GetKeyDown(KeyCode.Keypad3) || (Input.GetKeyDown(KeyCode.Alpha3) && Input.GetKey(KeyCode.LeftControl)))
            {
                SetZoomLevel(0f); // Full view
            }
        }
        
        private void ApplySmoothing()
        {
            // Smooth zoom - snap if close enough
            float zoomDiff = Mathf.Abs(cam.orthographicSize - targetOrthoSize);
            if (zoomDiff < 0.01f)
                cam.orthographicSize = targetOrthoSize;
            else
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetOrthoSize, zoomSmoothness);
            
            // Smooth pan - snap if close enough to prevent jitter
            Vector3 posDiff = targetPosition - transform.position;
            posDiff.z = 0;
            if (posDiff.magnitude < 0.001f)
            {
                // Snap to target
                Vector3 snappedPos = targetPosition;
                snappedPos.z = transform.position.z;
                transform.position = snappedPos;
            }
            else
            {
                Vector3 newPos = Vector3.Lerp(transform.position, targetPosition, panSmoothness);
                newPos.z = transform.position.z;
                transform.position = newPos;
            }
        }
        
        private void ConstrainCamera()
        {
            if (!constrainToBounds || simulationManager == null) return;
            
            float worldSize = simulationManager.WorldSize;
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            
            float minX = halfWidth - boundsPadding;
            float maxX = worldSize - halfWidth + boundsPadding;
            float minY = halfHeight - boundsPadding;
            float maxY = worldSize - halfHeight + boundsPadding;
            
            // Clamp target position
            targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
            targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);
        }
        
        /// <summary>
        /// Reset camera to default view showing entire simulation
        /// </summary>
        public void ResetView()
        {
            if (simulationManager == null) return;
            
            float worldSize = simulationManager.WorldSize;
            targetPosition = new Vector3(worldSize * 0.5f, worldSize * 0.5f, transform.position.z);
            targetOrthoSize = worldSize * 0.55f; // Slight padding
        }
        
        /// <summary>
        /// Focus camera on center of simulation
        /// </summary>
        public void FocusOnCenter()
        {
            if (simulationManager == null) return;
            
            float worldSize = simulationManager.WorldSize;
            targetPosition = new Vector3(worldSize * 0.5f, worldSize * 0.5f, transform.position.z);
        }
        
        /// <summary>
        /// Focus camera on a specific world position
        /// </summary>
        public void FocusOnPosition(Vector2 worldPos)
        {
            targetPosition = new Vector3(worldPos.x, worldPos.y, transform.position.z);
        }
        
        /// <summary>
        /// Set zoom level (0 = full view, 1 = closest)
        /// </summary>
        public void SetZoomLevel(float level)
        {
            level = Mathf.Clamp01(level);
            targetOrthoSize = Mathf.Lerp(maxOrthoSize, minOrthoSize, level);
        }
        
        /// <summary>
        /// Get current world position under mouse cursor
        /// </summary>
        public Vector2 GetMouseWorldPosition()
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = -transform.position.z;
            Vector3 worldPos = cam.ScreenToWorldPoint(mousePos);
            return new Vector2(worldPos.x, worldPos.y);
        }
    }
}


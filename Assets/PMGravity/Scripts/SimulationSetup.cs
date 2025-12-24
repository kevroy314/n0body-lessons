using UnityEngine;

namespace PMGravity
{
    /// <summary>
    /// Helper script to set up the PM-Gravity simulation scene.
    /// Attach to a GameObject to automatically create all necessary components.
    /// </summary>
    public class SimulationSetup : MonoBehaviour
    {
        [Header("Setup Options")]
        public bool autoSetupOnStart = true;
        public bool createDefaultPlanet = true;
        
        [Header("References (Auto-populated if null)")]
        public ComputeShader gravityComputeShader;
        public Shader fieldVisualizationShader;
        public SimulationConfig config;
        
        [Header("Created Objects")]
        public SimulationManager simulationManager;
        public FieldRenderer fieldRenderer;
        public WeaponController weaponController;
        public CameraController cameraController;
        public UIController uiController;
        public CollisionMaskGenerator collisionMaskGenerator;
        
        private void Start()
        {
            if (autoSetupOnStart)
            {
                SetupSimulation();
            }
        }
        
        [ContextMenu("Setup Simulation")]
        public void SetupSimulation()
        {
            // Create or find config
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<SimulationConfig>();
                config.name = "RuntimeConfig";
            }
            
            // Setup SimulationManager
            SetupSimulationManager();
            
            // Setup FieldRenderer
            SetupFieldRenderer();
            
            // Setup WeaponController
            SetupWeaponController();
            
            // Setup Camera
            SetupCamera();
            
            // Setup UI
            SetupUI();
            
            // Setup CollisionMaskGenerator
            SetupCollisionMaskGenerator();
            
            Debug.Log("PM-Gravity Simulation setup complete!");
        }
        
        private void SetupSimulationManager()
        {
            if (simulationManager == null)
            {
                simulationManager = FindObjectOfType<SimulationManager>();
            }
            
            if (simulationManager == null)
            {
                GameObject simObj = new GameObject("SimulationManager");
                simulationManager = simObj.AddComponent<SimulationManager>();
            }
            
            // Assign references BEFORE initializing
            simulationManager.config = config;
            simulationManager.gravityCompute = gravityComputeShader;
            
            // Now initialize (this creates the textures)
            simulationManager.TryInitialize();
            
            Debug.Log($"SimulationManager initialized. Textures ready: {simulationManager.RockDensity != null}");
        }
        
        private void SetupFieldRenderer()
        {
            if (fieldRenderer == null)
            {
                fieldRenderer = FindObjectOfType<FieldRenderer>();
            }
            
            if (fieldRenderer == null)
            {
                GameObject rendererObj = new GameObject("FieldRenderer");
                fieldRenderer = rendererObj.AddComponent<FieldRenderer>();
            }
            
            fieldRenderer.simulationManager = simulationManager;
            Debug.Log("FieldRenderer created - it will auto-initialize on Start");
        }
        
        private void SetupWeaponController()
        {
            if (weaponController == null)
            {
                weaponController = FindObjectOfType<WeaponController>();
            }
            
            if (weaponController == null)
            {
                GameObject weaponObj = new GameObject("WeaponController");
                weaponController = weaponObj.AddComponent<WeaponController>();
            }
            
            weaponController.simulationManager = simulationManager;
        }
        
        private void SetupCamera()
        {
            Camera mainCam = Camera.main;
            
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                mainCam = camObj.AddComponent<Camera>();
                mainCam.orthographic = true;
            }
            
            cameraController = mainCam.GetComponent<CameraController>();
            if (cameraController == null)
            {
                cameraController = mainCam.gameObject.AddComponent<CameraController>();
            }
            
            cameraController.simulationManager = simulationManager;
            weaponController.mainCamera = mainCam;
            
            // Configure camera
            mainCam.orthographic = true;
            mainCam.nearClipPlane = 0.1f;
            mainCam.farClipPlane = 100f;
            mainCam.transform.position = new Vector3(
                config.WorldSize * 0.5f,
                config.WorldSize * 0.5f,
                -10f
            );
            mainCam.orthographicSize = config.WorldSize * 0.55f;
            mainCam.backgroundColor = new Color(0.02f, 0.02f, 0.05f);
        }
        
        private void SetupUI()
        {
            if (uiController == null)
            {
                uiController = FindObjectOfType<UIController>();
            }
            
            if (uiController == null)
            {
                GameObject uiObj = new GameObject("UIController");
                uiController = uiObj.AddComponent<UIController>();
            }
            
            uiController.simulationManager = simulationManager;
            uiController.fieldRenderer = fieldRenderer;
            uiController.weaponController = weaponController;
            uiController.cameraController = cameraController;
        }
        
        private void SetupCollisionMaskGenerator()
        {
            if (collisionMaskGenerator == null)
            {
                collisionMaskGenerator = FindObjectOfType<CollisionMaskGenerator>();
            }
            
            if (collisionMaskGenerator == null)
            {
                GameObject colObj = new GameObject("CollisionMaskGenerator");
                collisionMaskGenerator = colObj.AddComponent<CollisionMaskGenerator>();
            }
            
            collisionMaskGenerator.simulationManager = simulationManager;
        }
        
        [ContextMenu("Clear Setup")]
        public void ClearSetup()
        {
            void SafeDestroy(Object obj)
            {
                if (obj != null)
                {
                    if (Application.isPlaying)
                        Destroy(obj);
                    else
                        DestroyImmediate(obj);
                }
            }
            
            if (simulationManager != null) SafeDestroy(simulationManager.gameObject);
            if (fieldRenderer != null) SafeDestroy(fieldRenderer.gameObject);
            if (weaponController != null) SafeDestroy(weaponController.gameObject);
            if (uiController != null) SafeDestroy(uiController.gameObject);
            if (collisionMaskGenerator != null) SafeDestroy(collisionMaskGenerator.gameObject);
            
            simulationManager = null;
            fieldRenderer = null;
            weaponController = null;
            cameraController = null;
            uiController = null;
            collisionMaskGenerator = null;
            
            Debug.Log("PM-Gravity setup cleared.");
        }
    }
}


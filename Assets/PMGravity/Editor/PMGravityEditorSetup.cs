using UnityEngine;
using UnityEditor;

namespace PMGravity.Editor
{
    /// <summary>
    /// Editor utilities for PM-Gravity setup
    /// </summary>
    public static class PMGravityEditorSetup
    {
        [MenuItem("PMGravity/Create Simulation Setup")]
        public static void CreateSimulationSetup()
        {
            // Find or create setup object
            var existingSetup = Object.FindObjectOfType<SimulationSetup>();
            if (existingSetup != null)
            {
                Selection.activeGameObject = existingSetup.gameObject;
                Debug.Log("SimulationSetup already exists in scene");
                return;
            }
            
            GameObject setupObj = new GameObject("PM-Gravity Setup");
            var setup = setupObj.AddComponent<SimulationSetup>();
            
            // Try to find and assign the compute shader
            string[] computeGuids = AssetDatabase.FindAssets("PMGravity t:ComputeShader");
            if (computeGuids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(computeGuids[0]);
                setup.gravityComputeShader = AssetDatabase.LoadAssetAtPath<ComputeShader>(path);
                Debug.Log($"Assigned compute shader from: {path}");
            }
            
            // Try to find and assign the visualization shader
            string[] shaderGuids = AssetDatabase.FindAssets("FieldVisualization t:Shader");
            if (shaderGuids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(shaderGuids[0]);
                setup.fieldVisualizationShader = AssetDatabase.LoadAssetAtPath<Shader>(path);
                Debug.Log($"Assigned visualization shader from: {path}");
            }
            
            // Try to find config asset
            string[] configGuids = AssetDatabase.FindAssets("SimulationConfig t:SimulationConfig");
            if (configGuids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(configGuids[0]);
                setup.config = AssetDatabase.LoadAssetAtPath<SimulationConfig>(path);
                Debug.Log($"Assigned config from: {path}");
            }
            
            Selection.activeGameObject = setupObj;
            Debug.Log("Created PM-Gravity Setup. Press Play to start simulation.");
        }
        
        [MenuItem("PMGravity/Create Config Asset")]
        public static void CreateConfigAsset()
        {
            var config = ScriptableObject.CreateInstance<SimulationConfig>();
            
            string path = EditorUtility.SaveFilePanelInProject(
                "Save Simulation Config",
                "SimulationConfig",
                "asset",
                "Choose location for simulation config");
            
            if (!string.IsNullOrEmpty(path))
            {
                AssetDatabase.CreateAsset(config, path);
                AssetDatabase.SaveAssets();
                Selection.activeObject = config;
                Debug.Log($"Created config at: {path}");
            }
        }
        
        [MenuItem("PMGravity/Open Demo Scene")]
        public static void OpenDemoScene()
        {
            string[] sceneGuids = AssetDatabase.FindAssets("PMGravityDemo t:Scene");
            if (sceneGuids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(sceneGuids[0]);
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path);
            }
            else
            {
                Debug.LogWarning("Demo scene not found. Create it at Assets/PMGravity/Scenes/PMGravityDemo.unity");
            }
        }
        
        [MenuItem("PMGravity/Validate Setup")]
        public static void ValidateSetup()
        {
            bool allGood = true;
            
            // Check compute shader
            string[] computeGuids = AssetDatabase.FindAssets("PMGravity t:ComputeShader");
            if (computeGuids.Length == 0)
            {
                Debug.LogError("PMGravity.compute not found!");
                allGood = false;
            }
            else
            {
                Debug.Log("✓ PMGravity.compute found");
            }
            
            // Check visualization shader
            string[] shaderGuids = AssetDatabase.FindAssets("FieldVisualization t:Shader");
            if (shaderGuids.Length == 0)
            {
                Debug.LogError("FieldVisualization.shader not found!");
                allGood = false;
            }
            else
            {
                Debug.Log("✓ FieldVisualization.shader found");
            }
            
            // Check material
            string[] matGuids = AssetDatabase.FindAssets("FieldVisualization t:Material");
            if (matGuids.Length == 0)
            {
                Debug.LogWarning("FieldVisualization.mat not found - will be created at runtime");
            }
            else
            {
                Debug.Log("✓ FieldVisualization.mat found");
            }
            
            // Check scripts
            var simManagerType = System.Type.GetType("PMGravity.SimulationManager, PMGravity");
            if (simManagerType == null)
            {
                Debug.LogError("SimulationManager script not compiled!");
                allGood = false;
            }
            else
            {
                Debug.Log("✓ Scripts compiled successfully");
            }
            
            if (allGood)
            {
                Debug.Log("<color=green>PM-Gravity setup is valid!</color>");
            }
            else
            {
                Debug.LogError("PM-Gravity setup has issues. Check errors above.");
            }
        }
    }
}


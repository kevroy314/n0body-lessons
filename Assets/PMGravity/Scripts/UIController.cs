using UnityEngine;

namespace PMGravity
{
    /// <summary>
    /// UI controller for the PM-Gravity simulation.
    /// Provides controls for layer visibility, colors, and simulation state.
    /// </summary>
    public class UIController : MonoBehaviour
    {
        [Header("References")]
        public SimulationManager simulationManager;
        public FieldRenderer fieldRenderer;
        public WeaponController weaponController;
        public CameraController cameraController;
        
        [Header("UI Settings")]
        public bool showUI = true;
        public KeyCode toggleUIKey = KeyCode.Tab;
        public KeyCode pauseKey = KeyCode.Space;
        public KeyCode resetKey = KeyCode.R;
        
        [Header("Panel Settings")]
        public float panelWidth = 280f;
        public float panelMargin = 10f;
        
        // UI State
        private bool showLayerPanel = true;
        private bool showColorPanel = false;
        private bool showSimulationPanel = true;
        private bool showHelpPanel = false;
        
        private Vector2 layerScrollPos;
        private Vector2 colorScrollPos;
        
        // Color editing
        private LayerType selectedColorLayer = LayerType.Rock;
        private Color editingColor = Color.white;
        
        // Styles
        private GUIStyle headerStyle;
        private GUIStyle panelStyle;
        private GUIStyle buttonStyle;
        private GUIStyle sliderLabelStyle;
        private bool stylesInitialized = false;
        
        private void Start()
        {
            // Auto-find references if not set
            if (simulationManager == null)
                simulationManager = SimulationManager.Instance;
            if (fieldRenderer == null)
                fieldRenderer = FindObjectOfType<FieldRenderer>();
            if (weaponController == null)
                weaponController = FindObjectOfType<WeaponController>();
            if (cameraController == null)
                cameraController = FindObjectOfType<CameraController>();
        }
        
        private void Update()
        {
            // Toggle UI
            if (Input.GetKeyDown(toggleUIKey))
            {
                showUI = !showUI;
            }
            
            // Pause simulation
            if (Input.GetKeyDown(pauseKey) && simulationManager != null)
            {
                simulationManager.isPaused = !simulationManager.isPaused;
            }
            
            // Reset simulation
            if (Input.GetKeyDown(resetKey) && Input.GetKey(KeyCode.LeftControl) && simulationManager != null)
            {
                simulationManager.ResetSimulation();
            }
            
            // Toggle help
            if (Input.GetKeyDown(KeyCode.F1))
            {
                showHelpPanel = !showHelpPanel;
            }
            
            // Quick layer toggles
            if (Input.GetKeyDown(KeyCode.F2) && fieldRenderer != null)
                fieldRenderer.ToggleLayer(LayerType.Rock);
            if (Input.GetKeyDown(KeyCode.F3) && fieldRenderer != null)
                fieldRenderer.ToggleLayer(LayerType.Water);
            if (Input.GetKeyDown(KeyCode.F4) && fieldRenderer != null)
                fieldRenderer.ToggleLayer(LayerType.Gas);
            if (Input.GetKeyDown(KeyCode.F5) && fieldRenderer != null)
                fieldRenderer.ToggleLayer(LayerType.Gravity);
            if (Input.GetKeyDown(KeyCode.F6) && fieldRenderer != null)
                fieldRenderer.ToggleLayer(LayerType.Potential);
            if (Input.GetKeyDown(KeyCode.F7) && fieldRenderer != null)
                fieldRenderer.ToggleLayer(LayerType.Surface);
        }
        
        private void InitStyles()
        {
            if (stylesInitialized) return;
            
            headerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };
            headerStyle.normal.textColor = new Color(0.9f, 0.9f, 0.9f);
            
            panelStyle = new GUIStyle(GUI.skin.box);
            panelStyle.normal.background = MakeTex(2, 2, new Color(0.15f, 0.15f, 0.18f, 0.95f));
            
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 11
            };
            
            sliderLabelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                alignment = TextAnchor.MiddleLeft
            };
            
            stylesInitialized = true;
        }
        
        private Texture2D MakeTex(int width, int height, Color col)
        {
            Color[] pix = new Color[width * height];
            for (int i = 0; i < pix.Length; i++)
                pix[i] = col;
            Texture2D result = new Texture2D(width, height);
            result.SetPixels(pix);
            result.Apply();
            return result;
        }
        
        private void OnGUI()
        {
            if (!showUI) return;
            
            InitStyles();
            
            float y = panelMargin;
            
            // Simulation status bar
            DrawStatusBar();
            y += 30;
            
            // Left panels
            if (showSimulationPanel)
            {
                y = DrawSimulationPanel(panelMargin, y);
            }
            
            if (showLayerPanel)
            {
                y = DrawLayerPanel(panelMargin, y);
            }
            
            if (showColorPanel)
            {
                DrawColorPanel(panelMargin, y);
            }
            
            // Help panel (right side)
            if (showHelpPanel)
            {
                DrawHelpPanel();
            }
            
            // Presets panel (bottom right)
            DrawPresetsPanel();
        }
        
        private void DrawStatusBar()
        {
            float barHeight = 25f;
            GUI.Box(new Rect(0, 0, Screen.width, barHeight), "", panelStyle);
            
            string status = simulationManager != null ? 
                (simulationManager.isPaused ? "PAUSED" : "RUNNING") : "NO SIM";
            Color statusColor = simulationManager != null ? 
                (simulationManager.isPaused ? Color.yellow : Color.green) : Color.red;
            
            GUI.color = statusColor;
            GUI.Label(new Rect(10, 2, 100, 20), status, headerStyle);
            GUI.color = Color.white;
            
            // FPS
            float fps = 1f / Time.deltaTime;
            GUI.Label(new Rect(120, 2, 100, 20), $"FPS: {fps:F0}");
            
            // Grid info
            if (simulationManager != null)
            {
                GUI.Label(new Rect(220, 2, 150, 20), $"Grid: {simulationManager.GridSize}x{simulationManager.GridSize}");
            }
            
            // Controls hint
            GUI.Label(new Rect(Screen.width - 300, 2, 290, 20), "[Tab] Toggle UI | [Space] Pause | [F1] Help");
        }
        
        private float DrawSimulationPanel(float x, float y)
        {
            float panelHeight = 120f;
            GUI.Box(new Rect(x, y, panelWidth, panelHeight), "", panelStyle);
            
            float innerX = x + 10;
            float innerY = y + 10;
            
            GUI.Label(new Rect(innerX, innerY, panelWidth - 20, 20), "SIMULATION", headerStyle);
            innerY += 25;
            
            // Pause/Play button
            if (simulationManager != null)
            {
                string pauseText = simulationManager.isPaused ? "▶ Resume" : "⏸ Pause";
                if (GUI.Button(new Rect(innerX, innerY, 80, 25), pauseText, buttonStyle))
                {
                    simulationManager.isPaused = !simulationManager.isPaused;
                }
                
                // Reset button
                if (GUI.Button(new Rect(innerX + 90, innerY, 80, 25), "↺ Reset", buttonStyle))
                {
                    simulationManager.ResetSimulation();
                }
                
                // Step button (when paused)
                if (simulationManager.isPaused)
                {
                    if (GUI.Button(new Rect(innerX + 180, innerY, 60, 25), "Step", buttonStyle))
                    {
                        simulationManager.isPaused = false;
                        simulationManager.isPaused = true; // Single step
                    }
                }
                innerY += 30;
                
                // Simulation speed (substeps)
                GUI.Label(new Rect(innerX, innerY, 100, 20), $"Substeps: {simulationManager.config.substeps}", sliderLabelStyle);
                int substeps = Mathf.RoundToInt(GUI.HorizontalSlider(
                    new Rect(innerX + 100, innerY + 3, panelWidth - 130, 15),
                    simulationManager.config.substeps, 1, 10));
                simulationManager.config.substeps = substeps;
                innerY += 25;
                
                // Gravity strength
                GUI.Label(new Rect(innerX, innerY, 100, 20), $"Gravity: {simulationManager.config.gravityStrength:F1}", sliderLabelStyle);
                simulationManager.config.gravityStrength = GUI.HorizontalSlider(
                    new Rect(innerX + 100, innerY + 3, panelWidth - 130, 15),
                    simulationManager.config.gravityStrength, 0.1f, 50f);
            }
            
            return y + panelHeight + panelMargin;
        }
        
        private float DrawLayerPanel(float x, float y)
        {
            float panelHeight = 280f;
            GUI.Box(new Rect(x, y, panelWidth, panelHeight), "", panelStyle);
            
            float innerX = x + 10;
            float innerY = y + 10;
            
            // Header with toggle
            GUI.Label(new Rect(innerX, innerY, panelWidth - 100, 20), "LAYER CONTROLS", headerStyle);
            if (GUI.Button(new Rect(x + panelWidth - 80, innerY, 70, 20), showColorPanel ? "Hide Colors" : "Colors", buttonStyle))
            {
                showColorPanel = !showColorPanel;
            }
            innerY += 30;
            
            if (fieldRenderer == null)
            {
                GUI.Label(new Rect(innerX, innerY, panelWidth - 20, 20), "No FieldRenderer found");
                return y + panelHeight + panelMargin;
            }
            
            // Layer sliders
            innerY = DrawLayerSlider(innerX, innerY, "Rock (F2)", ref fieldRenderer.rockOpacity, fieldRenderer.rockColor);
            innerY = DrawLayerSlider(innerX, innerY, "Water (F3)", ref fieldRenderer.waterOpacity, fieldRenderer.waterColor);
            innerY = DrawLayerSlider(innerX, innerY, "Gas/Atmo (F4)", ref fieldRenderer.gasOpacity, fieldRenderer.gasColor);
            innerY = DrawLayerSlider(innerX, innerY, "Gravity (F5)", ref fieldRenderer.gravityOpacity, fieldRenderer.gravityColor);
            innerY = DrawLayerSlider(innerX, innerY, "Potential (F6)", ref fieldRenderer.potentialOpacity, fieldRenderer.potentialColorHigh);
            innerY = DrawLayerSlider(innerX, innerY, "Surface (F7)", ref fieldRenderer.surfaceOpacity, fieldRenderer.surfaceColor);
            
            innerY += 5;
            
            // Scale sliders
            GUI.Label(new Rect(innerX, innerY, panelWidth - 20, 20), "Display Scales", headerStyle);
            innerY += 22;
            
            GUI.Label(new Rect(innerX, innerY, 80, 18), $"Density: {fieldRenderer.densityScale:F1}", sliderLabelStyle);
            fieldRenderer.densityScale = GUI.HorizontalSlider(
                new Rect(innerX + 80, innerY + 3, panelWidth - 110, 15),
                fieldRenderer.densityScale, 0.1f, 10f);
            innerY += 20;
            
            GUI.Label(new Rect(innerX, innerY, 80, 18), $"Gravity: {fieldRenderer.gravityScale:F0}", sliderLabelStyle);
            fieldRenderer.gravityScale = GUI.HorizontalSlider(
                new Rect(innerX + 80, innerY + 3, panelWidth - 110, 15),
                fieldRenderer.gravityScale, 1f, 100f);
            
            return y + panelHeight + panelMargin;
        }
        
        private float DrawLayerSlider(float x, float y, string label, ref float value, Color previewColor)
        {
            // Color preview box
            GUI.color = previewColor;
            GUI.DrawTexture(new Rect(x, y + 2, 15, 15), Texture2D.whiteTexture);
            GUI.color = Color.white;
            
            // Label
            GUI.Label(new Rect(x + 20, y, 90, 18), label, sliderLabelStyle);
            
            // Slider
            value = GUI.HorizontalSlider(new Rect(x + 115, y + 3, panelWidth - 165, 15), value, 0f, 1f);
            
            // Value display
            GUI.Label(new Rect(x + panelWidth - 45, y, 35, 18), $"{value:F2}", sliderLabelStyle);
            
            return y + 22;
        }
        
        private void DrawColorPanel(float x, float y)
        {
            float panelHeight = 200f;
            GUI.Box(new Rect(x, y, panelWidth, panelHeight), "", panelStyle);
            
            float innerX = x + 10;
            float innerY = y + 10;
            
            GUI.Label(new Rect(innerX, innerY, panelWidth - 20, 20), "COLOR EDITOR", headerStyle);
            innerY += 30;
            
            if (fieldRenderer == null) return;
            
            // Layer selection
            string[] layerNames = { "Rock", "Water", "Gas", "Gravity", "Potential", "Surface", "Background" };
            int selected = (int)selectedColorLayer;
            
            for (int i = 0; i < layerNames.Length; i++)
            {
                bool isSelected = i == selected;
                GUI.color = isSelected ? Color.green : Color.white;
                if (GUI.Button(new Rect(innerX + (i % 4) * 65, innerY + (i / 4) * 25, 60, 22), layerNames[i], buttonStyle))
                {
                    selectedColorLayer = (LayerType)i;
                    editingColor = GetLayerColor(selectedColorLayer);
                }
            }
            GUI.color = Color.white;
            innerY += 55;
            
            // RGB sliders
            GUI.Label(new Rect(innerX, innerY, 30, 18), "R:", sliderLabelStyle);
            editingColor.r = GUI.HorizontalSlider(new Rect(innerX + 30, innerY + 3, panelWidth - 80, 15), editingColor.r, 0f, 1f);
            innerY += 22;
            
            GUI.Label(new Rect(innerX, innerY, 30, 18), "G:", sliderLabelStyle);
            editingColor.g = GUI.HorizontalSlider(new Rect(innerX + 30, innerY + 3, panelWidth - 80, 15), editingColor.g, 0f, 1f);
            innerY += 22;
            
            GUI.Label(new Rect(innerX, innerY, 30, 18), "B:", sliderLabelStyle);
            editingColor.b = GUI.HorizontalSlider(new Rect(innerX + 30, innerY + 3, panelWidth - 80, 15), editingColor.b, 0f, 1f);
            innerY += 25;
            
            // Preview and apply
            GUI.color = editingColor;
            GUI.DrawTexture(new Rect(innerX, innerY, 50, 25), Texture2D.whiteTexture);
            GUI.color = Color.white;
            
            if (GUI.Button(new Rect(innerX + 60, innerY, 80, 25), "Apply", buttonStyle))
            {
                SetLayerColor(selectedColorLayer, editingColor);
            }
        }
        
        private Color GetLayerColor(LayerType layer)
        {
            if (fieldRenderer == null) return Color.white;
            
            switch (layer)
            {
                case LayerType.Rock: return fieldRenderer.rockColor;
                case LayerType.Water: return fieldRenderer.waterColor;
                case LayerType.Gas: return fieldRenderer.gasColor;
                case LayerType.Gravity: return fieldRenderer.gravityColor;
                case LayerType.Potential: return fieldRenderer.potentialColorHigh;
                case LayerType.Surface: return fieldRenderer.surfaceColor;
                default: return fieldRenderer.backgroundColor;
            }
        }
        
        private void SetLayerColor(LayerType layer, Color color)
        {
            if (fieldRenderer == null) return;
            
            switch (layer)
            {
                case LayerType.Rock: fieldRenderer.rockColor = color; break;
                case LayerType.Water: fieldRenderer.waterColor = color; break;
                case LayerType.Gas: fieldRenderer.gasColor = color; break;
                case LayerType.Gravity: fieldRenderer.gravityColor = color; break;
                case LayerType.Potential: fieldRenderer.potentialColorHigh = color; break;
                case LayerType.Surface: fieldRenderer.surfaceColor = color; break;
                default: fieldRenderer.backgroundColor = color; break;
            }
        }
        
        private void DrawHelpPanel()
        {
            float panelX = Screen.width - panelWidth - panelMargin;
            float panelY = 40;
            float panelHeight = 350f;
            
            GUI.Box(new Rect(panelX, panelY, panelWidth, panelHeight), "", panelStyle);
            
            float innerX = panelX + 10;
            float innerY = panelY + 10;
            
            GUI.Label(new Rect(innerX, innerY, panelWidth - 20, 20), "CONTROLS", headerStyle);
            innerY += 30;
            
            string[] helpLines = {
                "Camera:",
                "  WASD/Arrows - Pan",
                "  Mouse Wheel - Zoom",
                "  Middle Mouse - Drag pan",
                "  Home - Reset view",
                "  F - Focus center",
                "",
                "Weapons:",
                "  1 - Explosion",
                "  2 - Laser (continuous)",
                "  3 - Gravity well",
                "  Left Click - Fire",
                "",
                "Layers:",
                "  F2-F7 - Toggle layers",
                "",
                "Simulation:",
                "  Space - Pause/Resume",
                "  Ctrl+R - Reset",
                "  Tab - Toggle UI"
            };
            
            foreach (string line in helpLines)
            {
                GUI.Label(new Rect(innerX, innerY, panelWidth - 20, 18), line, sliderLabelStyle);
                innerY += 16;
            }
        }
        
        private void DrawPresetsPanel()
        {
            float panelX = Screen.width - panelWidth - panelMargin;
            float panelY = Screen.height - 80 - panelMargin;
            float panelHeight = 80f;
            
            GUI.Box(new Rect(panelX, panelY, panelWidth, panelHeight), "", panelStyle);
            
            float innerX = panelX + 10;
            float innerY = panelY + 10;
            
            GUI.Label(new Rect(innerX, innerY, panelWidth - 20, 20), "COLOR PRESETS", headerStyle);
            innerY += 25;
            
            if (fieldRenderer == null) return;
            
            string[] presetNames = { "Earth", "Volcanic", "Ice", "Alien", "Scientific" };
            ColorPreset[] presets = { ColorPreset.Earthlike, ColorPreset.Volcanic, ColorPreset.Ice, ColorPreset.Alien, ColorPreset.Scientific };
            
            float buttonWidth = (panelWidth - 30) / presetNames.Length;
            
            for (int i = 0; i < presetNames.Length; i++)
            {
                if (GUI.Button(new Rect(innerX + i * (buttonWidth + 2), innerY, buttonWidth, 25), presetNames[i], buttonStyle))
                {
                    fieldRenderer.ApplyColorPreset(presets[i]);
                }
            }
        }
    }
}


using UnityEngine;

namespace PMGravity
{
    /// <summary>
    /// Handles weapon interactions with the simulation.
    /// Weapons act as field modifiers.
    /// </summary>
    public class WeaponController : MonoBehaviour
    {
        [Header("References")]
        public SimulationManager simulationManager;
        public Camera mainCamera;
        
        [Header("Current Weapon")]
        public WeaponType currentWeapon = WeaponType.Explosion;
        
        [Header("Explosion Settings")]
        [Range(0.5f, 10f)] public float explosionRadius = 2f;
        [Range(0.1f, 10f)] public float explosionStrength = 1f;
        
        [Header("Laser Settings")]
        [Range(0.1f, 5f)] public float laserRadius = 0.5f;
        [Range(0.1f, 5f)] public float laserStrength = 0.5f;
        public bool laserContinuous = true;
        
        [Header("Gravity Well Settings")]
        [Range(1f, 20f)] public float gravityWellRadius = 5f;
        [Range(0.1f, 5f)] public float gravityWellStrength = 1f;
        
        [Header("Input")]
        public KeyCode fireKey = KeyCode.Mouse0;
        public KeyCode weapon1Key = KeyCode.Alpha1;
        public KeyCode weapon2Key = KeyCode.Alpha2;
        public KeyCode weapon3Key = KeyCode.Alpha3;
        
        [Header("Cooldown")]
        [Range(0f, 2f)] public float explosionCooldown = 0.5f;
        private float lastExplosionTime;
        
        [Header("Visual Feedback")]
        public bool showCrosshair = true;
        public Color crosshairColor = Color.white;
        
        private bool isFiring;
        
        private void Start()
        {
            if (simulationManager == null)
            {
                simulationManager = SimulationManager.Instance;
            }
            
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }
        }
        
        private void Update()
        {
            HandleWeaponSwitch();
            HandleFiring();
        }
        
        private void HandleWeaponSwitch()
        {
            if (Input.GetKeyDown(weapon1Key))
            {
                currentWeapon = WeaponType.Explosion;
                Debug.Log("Weapon: Explosion");
            }
            else if (Input.GetKeyDown(weapon2Key))
            {
                currentWeapon = WeaponType.Laser;
                Debug.Log("Weapon: Laser");
            }
            else if (Input.GetKeyDown(weapon3Key))
            {
                currentWeapon = WeaponType.GravityWell;
                Debug.Log("Weapon: Gravity Well");
            }
        }
        
        private void HandleFiring()
        {
            if (simulationManager == null) return;
            
            switch (currentWeapon)
            {
                case WeaponType.Explosion:
                    if (Input.GetKeyDown(fireKey) && Time.time - lastExplosionTime > explosionCooldown)
                    {
                        FireExplosion();
                        lastExplosionTime = Time.time;
                    }
                    break;
                    
                case WeaponType.Laser:
                    if (laserContinuous ? Input.GetKey(fireKey) : Input.GetKeyDown(fireKey))
                    {
                        FireLaser();
                    }
                    break;
                    
                case WeaponType.GravityWell:
                    if (Input.GetKey(fireKey))
                    {
                        FireGravityWell();
                    }
                    break;
            }
            
            isFiring = Input.GetKey(fireKey);
        }
        
        private Vector2 GetWorldMousePosition()
        {
            if (mainCamera == null) return Vector2.zero;
            
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = -mainCamera.transform.position.z;
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(mousePos);
            return new Vector2(worldPos.x, worldPos.y);
        }
        
        private void FireExplosion()
        {
            Vector2 pos = GetWorldMousePosition();
            simulationManager.ApplyWeapon(pos, explosionRadius, explosionStrength, WeaponType.Explosion);
            
            // Optional: spawn visual effect
            Debug.Log($"Explosion at {pos} with radius {explosionRadius}");
        }
        
        private void FireLaser()
        {
            Vector2 pos = GetWorldMousePosition();
            simulationManager.ApplyWeapon(pos, laserRadius, laserStrength * Time.deltaTime * 60f, WeaponType.Laser);
        }
        
        private void FireGravityWell()
        {
            Vector2 pos = GetWorldMousePosition();
            simulationManager.ApplyWeapon(pos, gravityWellRadius, gravityWellStrength * Time.deltaTime * 60f, WeaponType.GravityWell);
        }
        
        /// <summary>
        /// Fire a weapon programmatically at a specific position
        /// </summary>
        public void FireWeaponAt(Vector2 worldPosition, WeaponType weapon, float radius, float strength)
        {
            if (simulationManager == null) return;
            simulationManager.ApplyWeapon(worldPosition, radius, strength, weapon);
        }
        
        private void OnGUI()
        {
            if (!showCrosshair) return;
            
            // Convert mouse position to GUI coordinates (Y is flipped in GUI)
            Vector2 mousePos = Input.mousePosition;
            float guiY = Screen.height - mousePos.y; // Flip Y for GUI
            Vector2 guiMousePos = new Vector2(mousePos.x, guiY);
            
            float size = GetCurrentWeaponRadius() * 20f;
            
            Color prevColor = GUI.color;
            GUI.color = crosshairColor;
            
            // Draw simple crosshair
            float crossSize = 15f;
            float thickness = 2f;
            
            // Horizontal line
            GUI.DrawTexture(new Rect(guiMousePos.x - crossSize, guiMousePos.y - thickness/2, crossSize * 2, thickness), Texture2D.whiteTexture);
            // Vertical line
            GUI.DrawTexture(new Rect(guiMousePos.x - thickness/2, guiMousePos.y - crossSize, thickness, crossSize * 2), Texture2D.whiteTexture);
            
            // Draw circle (simple approximation with 4 corner brackets)
            float cornerLen = 8f;
            // Top-left
            GUI.DrawTexture(new Rect(guiMousePos.x - size, guiMousePos.y - size, cornerLen, thickness), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(guiMousePos.x - size, guiMousePos.y - size, thickness, cornerLen), Texture2D.whiteTexture);
            // Top-right
            GUI.DrawTexture(new Rect(guiMousePos.x + size - cornerLen, guiMousePos.y - size, cornerLen, thickness), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(guiMousePos.x + size - thickness, guiMousePos.y - size, thickness, cornerLen), Texture2D.whiteTexture);
            // Bottom-left
            GUI.DrawTexture(new Rect(guiMousePos.x - size, guiMousePos.y + size - thickness, cornerLen, thickness), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(guiMousePos.x - size, guiMousePos.y + size - cornerLen, thickness, cornerLen), Texture2D.whiteTexture);
            // Bottom-right
            GUI.DrawTexture(new Rect(guiMousePos.x + size - cornerLen, guiMousePos.y + size - thickness, cornerLen, thickness), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(guiMousePos.x + size - thickness, guiMousePos.y + size - cornerLen, thickness, cornerLen), Texture2D.whiteTexture);
            
            GUI.color = prevColor;
        }
        
        private float GetCurrentWeaponRadius()
        {
            switch (currentWeapon)
            {
                case WeaponType.Explosion: return explosionRadius;
                case WeaponType.Laser: return laserRadius;
                case WeaponType.GravityWell: return gravityWellRadius;
                default: return 1f;
            }
        }
    }
}


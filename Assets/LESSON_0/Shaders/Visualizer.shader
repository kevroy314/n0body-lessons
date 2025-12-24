// =============================================================================
// LESSON 0: Visualization Shader
// =============================================================================
// This is a standard Unity surface/fragment shader that displays our compute
// shader output on screen. It's NOT a compute shader - it's a rendering shader.
//
// STRUCTURE OF A UNITY SHADER:
// 1. Shader name and path
// 2. Properties (exposed to Inspector)
// 3. SubShader(s) with Pass(es)
// 4. HLSL/CG code for vertex and fragment processing
// =============================================================================

Shader "Lesson0/Visualizer"
{
    // -------------------------------------------------------------------------
    // PROPERTIES
    // -------------------------------------------------------------------------
    // These appear in the Material Inspector and can be set from C#.
    // -------------------------------------------------------------------------
    Properties
    {
        // The texture we want to display (our compute shader output)
        _MainTex ("Texture", 2D) = "white" {}
        
        // Visualization mode: 0 = raw, 1 = grayscale, 2 = heatmap
        _Mode ("Visualization Mode", Float) = 0
    }
    
    SubShader
    {
        // No culling or depth for full-screen display
        Cull Off 
        ZWrite Off 
        ZTest Always

        Pass
        {
            CGPROGRAM
            // Tell Unity which functions are our vertex and fragment shaders
            #pragma vertex vert
            #pragma fragment frag
            
            #include "UnityCG.cginc"

            // ================================================================
            // DATA STRUCTURES
            // ================================================================
            
            // Input from the mesh (Unity provides this automatically)
            struct appdata
            {
                float4 vertex : POSITION;   // Vertex position in object space
                float2 uv : TEXCOORD0;      // Texture coordinates
            };

            // Output from vertex shader, input to fragment shader
            struct v2f
            {
                float2 uv : TEXCOORD0;      // Pass UVs to fragment shader
                float4 vertex : SV_POSITION; // Position in clip space
            };

            // ================================================================
            // SHADER VARIABLES
            // ================================================================
            
            // Automatically linked to Properties block above
            sampler2D _MainTex;
            float4 _MainTex_ST;  // Contains tiling and offset
            float _Mode;

            // ================================================================
            // VERTEX SHADER
            // ================================================================
            // Runs once per vertex. Transforms positions and passes data along.
            // ================================================================
            v2f vert (appdata v)
            {
                v2f o;
                
                // Transform vertex from object space to clip space
                o.vertex = UnityObjectToClipPos(v.vertex);
                
                // Transform UVs (applies tiling and offset from material)
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                
                return o;
            }

            // ================================================================
            // HELPER FUNCTIONS
            // ================================================================
            
            // Convert a value [0,1] to a heatmap color
            // This is useful for visualizing scalar fields
            float4 Heatmap(float value)
            {
                // Classic "jet" colormap approximation:
                // 0.0 = dark blue
                // 0.25 = cyan
                // 0.5 = green/yellow
                // 0.75 = orange
                // 1.0 = red/white
                
                float4 color;
                
                // TODO (Exercise 3): Implement a heatmap
                // HINT: Use lerp() to blend between colors based on value
                // 
                // Simple approach: use value to pick RGB directly
                //   R = increases as value increases
                //   G = peaks in the middle
                //   B = decreases as value increases
                //
                // Or use a series of lerps between color stops:
                //   if (value < 0.25) lerp(blue, cyan, value * 4)
                //   else if (value < 0.5) lerp(cyan, green, (value - 0.25) * 4)
                //   etc.
                //
                // YOUR CODE HERE:
                // For now, just return grayscale (delete this when you implement heatmap)
                color = float4(value, value, value, 1);
                
                return color;
            }

            // ================================================================
            // FRAGMENT SHADER
            // ================================================================
            // Runs once per pixel. Returns the final color for that pixel.
            // ================================================================
            fixed4 frag (v2f i) : SV_Target
            {
                // TODO (Exercise 3): Sample the texture
                // HINT: Use tex2D(samplerName, uvCoordinates)
                //
                // YOUR CODE HERE:
                float4 texColor = tex2D(_MainTex, i.uv);  // Replace this
                
                
                // Apply visualization mode
                float4 finalColor;
                
                if (_Mode < 0.5)
                {
                    // Mode 0: Raw - show texture as-is
                    finalColor = texColor;
                }
                else if (_Mode < 1.5)
                {
                    // Mode 1: Grayscale - convert to luminance
                    // Standard luminance formula (accounts for human eye sensitivity)
                    float luminance = dot(texColor.rgb, float3(0.299, 0.587, 0.114));
                    finalColor = float4(luminance, luminance, luminance, 1);
                }
                else
                {
                    // Mode 2: Heatmap - convert grayscale to color
                    float luminance = dot(texColor.rgb, float3(0.299, 0.587, 0.114));
                    finalColor = Heatmap(luminance);
                }
                
                return finalColor;
            }
            ENDCG
        }
    }
}

// =============================================================================
// SHADER CONCEPTS EXPLAINED
// =============================================================================
//
// VERTEX SHADER vs FRAGMENT SHADER:
// - Vertex shader runs once per vertex (corner of triangles)
// - Fragment shader runs once per pixel covered by the triangle
// - Data flows: Mesh → Vertex Shader → Rasterizer → Fragment Shader → Screen
//
// SEMANTICS (those : THINGS after variable names):
// - POSITION: vertex position
// - TEXCOORD0: first set of texture coordinates
// - SV_POSITION: clip-space position (required output from vertex shader)
// - SV_Target: final pixel color (required output from fragment shader)
//
// WHY "fixed4" vs "float4"?
// - fixed: low precision, faster on mobile
// - half: medium precision
// - float: high precision
// For colors, fixed4 is usually sufficient.
//
// =============================================================================


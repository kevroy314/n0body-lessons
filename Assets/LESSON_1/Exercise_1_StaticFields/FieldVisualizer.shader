// =============================================================================
// Field Visualizer Shader
// =============================================================================
// A simple shader for displaying field data. Works for all exercises.
// Supports multiple visualization modes for debugging.
// =============================================================================

Shader "Lesson1/FieldVisualizer"
{
    Properties
    {
        _MainTex ("Field Texture", 2D) = "white" {}
        _Mode ("Visualization Mode", Float) = 0
    }
    
    SubShader
    {
        Cull Off 
        ZWrite Off 
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Mode;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            // Heatmap: blue (cold) -> red (hot) -> yellow (very hot)
            float4 Heatmap(float value)
            {
                float4 cold = float4(0.0, 0.0, 0.5, 1.0);    // Dark blue
                float4 mid = float4(1.0, 0.0, 0.0, 1.0);     // Red
                float4 hot = float4(1.0, 1.0, 0.0, 1.0);     // Yellow
                
                if (value < 0.5)
                    return lerp(cold, mid, value * 2.0);
                else
                    return lerp(mid, hot, (value - 0.5) * 2.0);
            }

            // Binary: black/white for Game of Life
            float4 Binary(float value)
            {
                return value > 0.5 ? float4(1, 1, 1, 1) : float4(0, 0, 0, 1);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float4 texColor = tex2D(_MainTex, i.uv);
                float value = texColor.r; // Use red channel as the primary value
                
                if (_Mode < 0.5)
                {
                    // Mode 0: Grayscale (raw values)
                    return float4(value, value, value, 1);
                }
                else if (_Mode < 1.5)
                {
                    // Mode 1: Heatmap
                    return Heatmap(value);
                }
                else
                {
                    // Mode 2: Binary (for Game of Life)
                    return Binary(value);
                }
            }
            ENDCG
        }
    }
}


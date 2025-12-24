// Super simple debug shader - just shows a texture or solid color
Shader "PMGravity/DebugVisualization"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Mode ("Mode (0=Solid, 1=Texture, 2=UV)", Float) = 1
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        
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
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };
            
            sampler2D _MainTex;
            float4 _Color;
            float _Mode;
            
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
            fixed4 frag(v2f i) : SV_Target
            {
                if (_Mode < 0.5)
                {
                    // Mode 0: Solid color
                    return _Color;
                }
                else if (_Mode < 1.5)
                {
                    // Mode 1: Sample texture
                    float val = tex2D(_MainTex, i.uv).r;
                    return fixed4(val, val, val, 1) * _Color;
                }
                else
                {
                    // Mode 2: Show UV coordinates as color (debug)
                    return fixed4(i.uv.x, i.uv.y, 0, 1);
                }
            }
            ENDCG
        }
    }
}


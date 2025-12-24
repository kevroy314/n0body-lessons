Shader "PMGravity/FieldVisualization"
{
    Properties
    {
        _RockTex ("Rock Density", 2D) = "black" {}
        _WaterTex ("Water Density", 2D) = "black" {}
        _GasTex ("Gas Density", 2D) = "black" {}
        _GravityTex ("Gravity Field", 2D) = "black" {}
        _PotentialTex ("Potential Field", 2D) = "black" {}
        _SDFTex ("Planet SDF", 2D) = "black" {}
        
        _RockColor ("Rock Color", Color) = (0.6, 0.4, 0.2, 1)
        _WaterColor ("Water Color", Color) = (0.2, 0.5, 0.9, 1)
        _GasColor ("Gas Color", Color) = (0.8, 0.9, 1.0, 0.5)
        _GravityColor ("Gravity Color", Color) = (1, 0.3, 0.5, 1)
        _PotentialColorLow ("Potential Low", Color) = (0, 0, 0.5, 1)
        _PotentialColorHigh ("Potential High", Color) = (1, 1, 0, 1)
        _BackgroundColor ("Background", Color) = (0.02, 0.02, 0.05, 1)
        _SurfaceColor ("Surface Outline", Color) = (1, 1, 1, 1)
        
        _RockOpacity ("Rock Opacity", Range(0, 1)) = 1
        _WaterOpacity ("Water Opacity", Range(0, 1)) = 1
        _GasOpacity ("Gas Opacity", Range(0, 1)) = 1
        _GravityOpacity ("Gravity Opacity", Range(0, 1)) = 0
        _PotentialOpacity ("Potential Opacity", Range(0, 1)) = 0
        _SurfaceOpacity ("Surface Opacity", Range(0, 1)) = 1
        
        _DensityScale ("Density Scale", Float) = 1
        _GravityScale ("Gravity Scale", Float) = 10
        _PotentialScale ("Potential Scale", Float) = 0.1
        _SurfaceThickness ("Surface Thickness", Float) = 0.02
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
            
            sampler2D _RockTex;
            sampler2D _WaterTex;
            sampler2D _GasTex;
            sampler2D _GravityTex;
            sampler2D _PotentialTex;
            sampler2D _SDFTex;
            
            float4 _RockColor;
            float4 _WaterColor;
            float4 _GasColor;
            float4 _GravityColor;
            float4 _PotentialColorLow;
            float4 _PotentialColorHigh;
            float4 _BackgroundColor;
            float4 _SurfaceColor;
            
            float _RockOpacity;
            float _WaterOpacity;
            float _GasOpacity;
            float _GravityOpacity;
            float _PotentialOpacity;
            float _SurfaceOpacity;
            
            float _DensityScale;
            float _GravityScale;
            float _PotentialScale;
            float _SurfaceThickness;
            
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
            // Simple blend function
            float3 blend(float3 base, float3 layer, float alpha)
            {
                return lerp(base, layer, alpha);
            }
            
            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;
                
                // Sample all fields
                float rockDensity = tex2D(_RockTex, uv).r;
                float waterDensity = tex2D(_WaterTex, uv).r;
                float gasDensity = tex2D(_GasTex, uv).r;
                float2 gravity = tex2D(_GravityTex, uv).rg;
                float potential = tex2D(_PotentialTex, uv).r;
                float sdf = tex2D(_SDFTex, uv).r;
                
                // Start with background
                float3 result = _BackgroundColor.rgb;
                
                // Potential field layer
                if (_PotentialOpacity > 0.001)
                {
                    float potNorm = saturate(potential * _PotentialScale + 0.5);
                    float3 potColor = lerp(_PotentialColorLow.rgb, _PotentialColorHigh.rgb, potNorm);
                    result = blend(result, potColor, _PotentialOpacity * 0.5);
                }
                
                // Gravity field layer
                if (_GravityOpacity > 0.001)
                {
                    float gravMag = length(gravity) * _GravityScale;
                    float3 gravColor = lerp(float3(0,0,0.2), _GravityColor.rgb, saturate(gravMag));
                    result = blend(result, gravColor, _GravityOpacity * saturate(gravMag));
                }
                
                // Gas layer (atmosphere)
                if (_GasOpacity > 0.001)
                {
                    float gasNorm = saturate(gasDensity * _DensityScale);
                    result = blend(result, _GasColor.rgb, gasNorm * _GasOpacity * _GasColor.a);
                }
                
                // Water layer
                if (_WaterOpacity > 0.001)
                {
                    float waterNorm = saturate(waterDensity * _DensityScale);
                    float3 waterCol = lerp(_WaterColor.rgb * 0.5, _WaterColor.rgb, waterNorm);
                    result = blend(result, waterCol, waterNorm * _WaterOpacity);
                }
                
                // Rock layer
                if (_RockOpacity > 0.001)
                {
                    float rockNorm = saturate(rockDensity * _DensityScale);
                    float3 rockCol = lerp(_RockColor.rgb * 0.3, _RockColor.rgb, pow(rockNorm, 0.5));
                    result = blend(result, rockCol, rockNorm * _RockOpacity);
                }
                
                // Surface outline (SDF = 0 contour)
                if (_SurfaceOpacity > 0.001)
                {
                    float surfaceDist = abs(sdf);
                    float surfaceAlpha = 1.0 - smoothstep(0, _SurfaceThickness, surfaceDist);
                    result = blend(result, _SurfaceColor.rgb, surfaceAlpha * _SurfaceOpacity);
                }
                
                return fixed4(result, 1);
            }
            ENDCG
        }
    }
    
    // Fallback for older hardware
    Fallback "Unlit/Texture"
}

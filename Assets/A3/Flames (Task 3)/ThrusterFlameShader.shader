Shader "Custom/ThrusterFlameShader"
{
    Properties
    {
        _MainColor("Base Flame Color", Color) = (1,0.5,0,1)
        _SecondaryColor("Tip Color", Color) = (1,1,0,0.5)
        _Intensity("Intensity", Range(0,5)) = 1
        _FlickerSpeed("Flicker Speed", Range(0,20)) = 10
        _FlickerAmount("Flicker Amount", Range(0,1)) = 0.3
        _NoiseScale("Noise Scale", Range(0,5)) = 1
        _DiamondDensity("Diamond Density", Range(0,50)) = 10
        _DiamondSize("Diamond Size", Range(0,0.2)) = 0.05
        _Alpha("Overall Alpha", Range(0,1)) = 0.8
        _FlameHeight("Flame Height", Float) = 15
        _GradientStart("Gradient Start Offset", Range(0,1)) = 0.0
        _GradientEnd("Gradient End Offset", Range(0,1)) = 0.3
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 localPos : TEXCOORD0;
            };

            fixed4 _MainColor;
            fixed4 _SecondaryColor;
            float _Intensity;
            float _FlickerSpeed;
            float _FlickerAmount;
            float _NoiseScale;
            float _DiamondDensity;
            float _DiamondSize;
            float _Alpha;
            float _FlameHeight;
            float _GradientStart;
            float _GradientEnd;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.localPos = v.vertex.xyz;
                return o;
            }

            // random sparkles
            float rand(float2 co)
            {
                return frac(sin(dot(co.xy, float2(12.9898,78.233))) * 43758.5453);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // gradient based on start/end offsets
                float heightFactor = saturate((i.localPos.y / _FlameHeight - _GradientStart) / (_GradientEnd - _GradientStart));

                // flicker effect
                float flicker = 1.0 + sin(_Time.y * _FlickerSpeed + heightFactor * 10.0) * _FlickerAmount;

                // blend base and tip colors
                fixed4 flameColor = lerp(_MainColor, _SecondaryColor, heightFactor) * _Intensity * flicker;

                // add procedural sparkles
                float diamondEffect = 0;
                for (int d = 0; d < _DiamondDensity; d++)
                {
                    float2 seed = float2(d, d*7) + i.localPos.xz*10;
                    diamondEffect += step(1.0 - _DiamondSize, rand(seed));
                }
                diamondEffect = saturate(diamondEffect / _DiamondDensity);
                flameColor.rgb += diamondEffect;

                flameColor.a *= _Alpha;
                return flameColor;
            }
            ENDCG
        }
    }
}
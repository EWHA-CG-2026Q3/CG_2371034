Shader "CG/Final_FogParticle"
{
    // 안개 파티클: 노이즈로 연기 덩어리를 그리고, 초롱 근처는 초롱 빛으로 물듦
    Properties
    {
        _FogColor ("Fog Color", Color) = (0.28, 0.33, 0.4, 1)
        _Density ("Density", Range(0, 2)) = 0.6
        _NoiseScale ("Noise Scale", Range(0.1, 5)) = 1
        _FlowSpeed ("Flow Speed", Range(0, 2)) = 0.3
        // 초롱 관련 값은 Lantern_SetPosition 스크립트가 넣어 줌
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float4 _FogColor;
            float _Density;
            float _NoiseScale;
            float _FlowSpeed;
            float4 _LanternPos;
            float4 _LanternColor;
            float _LanternRange;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                float4 color      : COLOR;       // 파티클 색 (Color over Lifetime)
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 uv         : TEXCOORD1;
                float4 color      : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            // S25 Raymarch Cloud의 Hash, Noise
            float Hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p = p * 17;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float Noise(float3 x)
            {
                float3 i = floor(x);
                float3 f = frac(x);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(lerp(Hash(i + float3(0, 0, 0)), Hash(i + float3(1, 0, 0)), f.x),
                                 lerp(Hash(i + float3(0, 1, 0)), Hash(i + float3(1, 1, 0)), f.x),
                                 f.y),
                            lerp(lerp(Hash(i + float3(0, 0, 1)), Hash(i + float3(1, 0, 1)), f.x),
                                 lerp(Hash(i + float3(0, 1, 1)), Hash(i + float3(1, 1, 1)), f.x),
                                 f.y),
                            f.z);
            }

            float4 frag(Varyings input) : SV_Target
            {
                
                float d = distance(input.uv, float2(0.5, 0.5));
                float circle = saturate(1 - d * 2);
                circle = circle * circle;

                // 연기 얼룩: 시간에 따라 흘러감
                float3 q = input.positionWS * _NoiseScale + float3(_Time.y * _FlowSpeed, 0, 0);
                float n = Noise(q) * 0.6 + Noise(q * 2.5) * 0.4;

                float alpha = circle * n * input.color.a * _Density;

                // 초롱에서 가까울수록 초롱 빛이 더해짐
                float dl = distance(_LanternPos.xyz, input.positionWS);
                float atten = saturate(1 - dl / max(_LanternRange, 0.01));
                atten = atten * atten;

                float3 color = _FogColor.rgb * input.color.rgb
                             + _LanternColor.rgb * atten;
                return float4(color, saturate(alpha));
            }
            ENDHLSL
        }
    }
}

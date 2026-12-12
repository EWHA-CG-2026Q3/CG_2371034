Shader "CG/Final_Ripple"
{
    // 물 방패: Half Lambert + 림(가장자리 진하게) + 가운데서 퍼지는 물결 고리
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.55, 0.7, 0.85, 1)       // 빛 받는 면
        _ShadowColor ("Shadow Color", Color) = (0.15, 0.25, 0.4, 1)   // 빛 등진 면
        [HDR] _RimColor ("Rim Color", Color) = (0.6, 0.85, 1, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 2
        [HDR] _RippleColor ("Ripple Color", Color) = (0.7, 0.9, 1, 1)
        _RippleCount ("Ripple Count", Range(1, 10)) = 4                // 한 번에 보이는 고리 수
        _RippleSpeed ("Ripple Speed", Range(0, 5)) = 1                 // 퍼지는 속도
        _RippleSharp ("Ripple Sharp", Range(1, 20)) = 8                // 클수록 고리가 가늘어짐
        _Alpha ("Alpha", Range(0, 1)) = 0.1                            // 가운데 불투명도
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            float4 _BaseColor;
            float4 _ShadowColor;
            float4 _RimColor;
            float _RimPower;
            float4 _RippleColor;
            float _RippleCount;
            float _RippleSpeed;
            float _RippleSharp;
            float _Alpha;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float2 uv         : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                output.uv         = input.uv;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);
                Light mainLight = GetMainLight();
                float3 L = mainLight.direction;
                float3 V = normalize(GetCameraPositionWS() - input.positionWS);

                // Half Lambert 
                float diffuse = dot(N, L) * 0.5 + 0.5;
                float3 color = lerp(_ShadowColor.rgb, _BaseColor.rgb, diffuse);

                // 림
                float rim = pow(saturate(1 - dot(N, V)), _RimPower);
                color += _RimColor.rgb * rim;

                // 물결
                float d = input.uv.y;
                float ripple = sin((d * _RippleCount - _Time.y * _RippleSpeed) * 6.2832) * 0.5 + 0.5;
                ripple = pow(ripple, _RippleSharp);
                ripple *= 1 - d;   // 가장자리로 갈수록 물결이 약해짐
                color += _RippleColor.rgb * ripple;

                // 가운데는 비치고, 림과 물결 고리는 진하게
                float alpha = saturate(_Alpha + rim + ripple);
                return float4(color, alpha);
            }
            ENDHLSL
        }
    }
}

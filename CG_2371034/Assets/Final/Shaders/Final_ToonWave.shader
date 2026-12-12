Shader "CG/Final_ToonWave"
{

    Properties
    {
        _LightColor ("Light Color", Color) = (0.42, 0.61, 0.84, 1)   // 빛을 받는 면
        _DarkColor ("Dark Color", Color) = (0.12, 0.2, 0.38, 1)      // 빛을 등진 면
        _ToonSteps ("Toon Steps", Range(1, 8)) = 3
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            float4 _LightColor;
            float4 _DarkColor;
            float _ToonSteps;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);
                Light mainLight = GetMainLight();
                float3 L = mainLight.direction;

                // Half Lambert
                float diffuse = dot(N, L) * 0.5 + 0.5;

                // 툰
                diffuse = floor(diffuse * _ToonSteps) / _ToonSteps;

                // 단계값으로 어두운 색과 밝은 색을 섞음
                float3 color = lerp(_DarkColor.rgb, _LightColor.rgb, diffuse);
                return float4(color, 1);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/SHADOWCASTER"
    }
}

Shader "CG/Final_Lantern"
{
    // 초롱 종이: Half Lambert + 깜빡이는 불빛(Glow) + 림
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.95, 0.93, 0.55, 1)     // 켜졌을 때 종이 색
        _OffColor ("Off Color", Color) = (0.55, 0.53, 0.42, 1)       // 꺼졌을 때 종이 색
        _Ambient ("Ambient", Range(0, 1)) = 0.1
        [HDR] _GlowColor ("Glow Color", Color) = (1.5, 0.8, 0.3, 1)
        _CycleTime ("Cycle Time", Range(1, 10)) = 4                   // 깜빡임 한 묶음의 길이(초)
        _BlinkCount ("Blink Count", Range(1, 10)) = 5                 // 한 묶음 안의 깜빡임 횟수
        _FlickerMin ("Flicker Min", Range(0, 1)) = 0
        _FlickerSharp ("Flicker Sharp", Range(1, 10)) = 4             // 클수록 짧게 번쩍임
        _RimPower ("Rim Power", Range(0.5, 8)) = 2
        _LanternRange ("Lantern Range", Range(0.5, 20)) = 6           // 주변을 비추는 거리 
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

            float4 _BaseColor;
            float4 _OffColor;
            float _Ambient;
            float4 _GlowColor;
            float _CycleTime;
            float _BlinkCount;
            float _FlickerMin;
            float _FlickerSharp;
            float _RimPower;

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
                float3 V = normalize(GetCameraPositionWS() - input.positionWS);

                // Half Lambert
                float diffuse = dot(N, L) * 0.5 + 0.5;

                // 처음엔 빠르게, 뒤로 갈수록 느리게
                float t = frac(_Time.y / _CycleTime);
                float phase = t * (2 - t);
                float wave = cos(phase * _BlinkCount * 6.2832) * 0.5 + 0.5;
                wave = pow(wave, _FlickerSharp);
                float flicker = lerp(_FlickerMin, 1, wave);

                // 림
                float rim = pow(saturate(1 - dot(N, V)), _RimPower);

                float3 offColor = _OffColor.rgb * (_Ambient + diffuse * mainLight.color);
                float3 onColor = _BaseColor.rgb * (_Ambient + diffuse * mainLight.color)
                               + _GlowColor.rgb
                               + _GlowColor.rgb * rim;

                // 깜빡임 값으로 꺼진 모습과 켜진 모습을 섞음
                float3 color = lerp(offColor, onColor, flicker);
                return float4(color, 1);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/SHADOWCASTER"
    }
}

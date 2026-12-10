// [기말] ⑤ 조명 1: 햇빛 림 (찻잔, 접시)
// 바탕: S20_Rim_Finish
// 다른 점: 수업의 림은 빛과 상관없이 윤곽 전체가 빛남
//          → 림에 확산광과 빛의 색을 곱해, 해를 받는 쪽 윤곽만 빛나게 함
//          반사광도 Phong(R·V) 대신 Blinn-Phong(N·H)으로 계산함
Shader "CG/Final_SunRim"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.95, 0.93, 0.88, 1)
        _Ambient ("Ambient", Range(0, 1)) = 0.45
        _SpecularColor ("Specular Color", Color) = (1, 1, 1, 1)
        _Shininess ("Shininess", Range(1, 256)) = 64
        [HDR] _RimColor ("Rim Color", Color) = (1, 0.75, 0.45, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 2.5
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
            float _Ambient;
            float4 _SpecularColor;
            float _Shininess;
            float4 _RimColor;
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
                float3 L = mainLight.direction;                                  // 빛이 있는 쪽
                float3 V = normalize(GetCameraPositionWS() - input.positionWS);  // 카메라가 있는 쪽
                float3 H = normalize(L + V);                                     // 둘의 한가운데

                float diffuse  = max(0, dot(N, L));                         // 확산광
                float specular = pow(max(0, dot(N, H)), _Shininess);        // 반사광 (Blinn-Phong)

                float rim = pow(saturate(1 - dot(N, V)), _RimPower);        // 윤곽일수록 1 (수업과 같음)
                float sunRim = rim * diffuse;                               // 바꾼 줄: 해를 받는 쪽만 남김

                float3 color = _BaseColor.rgb * (_Ambient + diffuse * mainLight.color)
                             + _SpecularColor.rgb * specular * mainLight.color
                             + _RimColor.rgb * sunRim * mainLight.color;    // 바꾼 줄: 빛의 색도 곱함
                return float4(color, 1);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/SHADOWCASTER"    // 그림자 드리우기
        UsePass "Universal Render Pipeline/Lit/DEPTHONLY"       // 깊이 기록 (피사계 심도에 필요)
    }
}

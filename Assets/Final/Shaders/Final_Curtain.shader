// [기말] ⑤ 조명 2: 햇빛이 비치는 천 (커튼)
// 바탕: S19_Phong_Finish의 확산광
// 다른 점: 1) Half Lambert: 확산광을 0.5배 하고 0.5를 더해 어두운 면을 부드럽게 밝힘
//          2) 밝은 면과 어두운 면에 서로 다른 색을 줌
//          3) 천 뒤에서 오는 햇빛이 앞으로 비쳐 보임
Shader "CG/Final_Curtain"
{
    Properties
    {
        _BrightColor ("Light Side Color", Color) = (1, 0.97, 0.92, 1)      // 밝은 면의 색
        _ShadeColor ("Shade Side Color", Color) = (0.72, 0.68, 0.60, 1)   // 어두운 면의 색 (베이지)
        _ThroughColor ("Through Color", Color) = (1, 0.75, 0.6, 1)        // 비쳐 나오는 햇빛의 색
        _Through ("Through Amount", Range(0, 1)) = 0.35                   // 얼마나 비치는지
        [HideInInspector] _Cull ("Cull", Float) = 0                       // 그림자도 양면으로
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Cull Off                                     // 천은 앞뒤가 모두 보여야 함

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            float4 _BrightColor;
            float4 _ShadeColor;
            float4 _ThroughColor;
            float _Through;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            float4 frag(Varyings input, bool isFront : SV_IsFrontFace) : SV_Target
            {
                float3 N = normalize(input.normalWS);
                if (!isFront) N = -N;                    // 뒷면을 볼 때는 normal을 뒤집음

                Light mainLight = GetMainLight();
                float3 L = mainLight.direction;          // 빛이 있는 쪽

                // 1) Half Lambert: -1~1을 0~1로 바꿈 (빛을 등져도 새까매지지 않음)
                float lambert = dot(N, L) * 0.5 + 0.5;

                // 2) 0이면 어두운 면의 색, 1이면 밝은 면의 색
                float3 cloth = lerp(_ShadeColor.rgb, _BrightColor.rgb, lambert);

                // 3) 빛이 뒤에서 오면 dot(-N, L)이 양수 → 그만큼 비쳐 나옴
                float through = max(0, dot(-N, L)) * _Through;

                float3 color = (cloth + _ThroughColor.rgb * through) * mainLight.color;
                return float4(color, 1);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/SHADOWCASTER"    // 그림자 드리우기
        UsePass "Universal Render Pipeline/Lit/DEPTHONLY"       // 깊이 기록 (피사계 심도에 필요)
    }
}

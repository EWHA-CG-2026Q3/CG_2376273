// 휴양지 바다 (기말 장면용으로 새로 만든 셰이더)
// 1) 물결 그림을 서로 다른 방향으로 흐르는 두 겹으로 읽어, 둘 중 어두운 값만 남김 → 반복이 덜 보임
// 2) 그 값으로 깊은 물 색과 얕은 물 색을 섞음 (그림의 색은 쓰지 않음)
// 3) 비스듬히 볼수록 하늘색이 비침
Shader "CG/Final_Sea"
{
    Properties
    {
        _BaseMap ("Wave Map", 2D) = "white" {}
        _DeepColor ("Deep Color", Color) = (0.02, 0.42, 0.62, 1)
        _ShallowColor ("Shallow Color", Color) = (0.45, 0.95, 0.9, 1)
        _SkyColor ("Sky Color", Color) = (0.62, 0.85, 1, 1)
        _Scale ("Wave Scale", Range(0.01, 1)) = 0.1
        _Speed ("Wave Speed", Range(0, 0.2)) = 0.03
        _Ripple ("Ripple", Range(0, 1)) = 0.25
        _Shininess ("Shininess", Range(1, 256)) = 120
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

            sampler2D _BaseMap;
            float4 _DeepColor;
            float4 _ShallowColor;
            float4 _SkyColor;
            float _Scale;
            float _Speed;
            float _Ripple;
            float _Shininess;

            struct Attributes
            {
                float3 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                // 1) 월드 위치(x, z)를 텍스처 좌표로 씀 → 바다 크기를 바꿔도 물결 크기가 그대로
                float2 p = input.positionWS.xz * _Scale;
                float t = _Time.y * _Speed;
                float a = tex2D(_BaseMap, p + t * float2(1, 0.4)).g;
                float b = tex2D(_BaseMap, p * 1.7 - t * float2(0.4, 1)).g;
                float wave = min(a, b);

                // 2) 물결이 밝은 곳은 얕은 물 색, 어두운 곳은 깊은 물 색
                float3 water = lerp(_DeepColor.rgb, _ShallowColor.rgb, saturate(wave * 1.4));

                // 물결만큼 normal을 기울여 햇빛이 반짝이게 함
                float3 N = normalize(float3((a - 0.5) * _Ripple, 1, (b - 0.5) * _Ripple));
                Light mainLight = GetMainLight();
                float3 L = mainLight.direction;
                float3 V = normalize(GetCameraPositionWS() - input.positionWS);
                float3 H = normalize(L + V);
                float specular = pow(max(0, dot(N, H)), _Shininess);

                // 3) 위에서 보면 0, 비스듬히 보면 1
                float edge = pow(1 - saturate(V.y), 5);

                float3 color = lerp(water, _SkyColor.rgb, edge) + specular * mainLight.color;
                return float4(color, 1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/DEPTHONLY"
    }
}

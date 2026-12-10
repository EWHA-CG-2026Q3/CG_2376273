// 수박 조각: 정점의 위치(오브젝트 좌표)를 보고 껍질, 흰 속, 빨간 과육, 씨를 색으로 나눔
// 조각의 바깥쪽 변이 z = -0.1, 뾰족한 끝이 z = 0.15 (MakeBiscuit의 정점 좌표)
Shader "CG/Final_Watermelon"
{
    Properties
    {
        _FleshColor ("Flesh Color", Color) = (1, 0.16, 0.2, 1)
        _PaleColor ("Pale Color", Color) = (0.95, 0.98, 0.82, 1)
        _RindColor ("Rind Color", Color) = (0.1, 0.45, 0.15, 1)
        _SeedColor ("Seed Color", Color) = (0.12, 0.05, 0.04, 1)
        [HideInInspector] _Cull ("Cull", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Cull Front   // MakeBiscuit은 삼각형을 반대로 감아 안팎이 뒤집혀 있으므로, 뒷면을 그림

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            float4 _FleshColor;
            float4 _PaleColor;
            float4 _RindColor;
            float4 _SeedColor;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionOS = input.positionOS;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float3 p = input.positionOS;

                // 1) 껍질(초록) → 흰 속 → 과육(빨강)
                float3 fruit = lerp(_RindColor.rgb, _PaleColor.rgb, smoothstep(-0.083, -0.078, p.z));
                fruit = lerp(fruit, _FleshColor.rgb, smoothstep(-0.068, -0.055, p.z));

                // 2) 씨: 칸을 나누고, 칸 가운데에서 가까우면 씨. 한 줄 걸러 반 칸씩 밀어 놓음
                float2 g = p.xz / 0.05;
                g.x += 0.5 * floor(g.y);
                float2 cell = frac(g) - 0.5;
                float isSeed = step(length(cell * float2(1.8, 1)), 0.17);
                float inFlesh = step(-0.045, p.z) * step(p.z, 0.09);
                fruit = lerp(fruit, _SeedColor.rgb, isSeed * inFlesh);

                // 3) 빛: Half Lambert로 그늘에서도 먹음직스럽게 밝게
                Light mainLight = GetMainLight();
                float lambert = dot(normalize(-input.normalWS), mainLight.direction) * 0.5 + 0.5;
                float3 color = fruit * (0.65 + 0.35 * lambert * mainLight.color);
                return float4(color, 1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/SHADOWCASTER"
        UsePass "Universal Render Pipeline/Lit/DEPTHONLY"
    }
}

Shader "Cryotide/HoloTerrainURP"
{
    Properties
    {
        _HoloTint ("Holo Edge Tint", Color) = (0.14, 0.88, 1.0, 1.0)
        _ScanSpeed ("Scanline Speed", Float) = 1.6
        _ScanDensity ("Scanline Density", Float) = 55.0
        _FresnelPower ("Fresnel Power", Float) = 2.4
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite On
        Cull Back

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
#pragma fragment frag
# include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
{
    float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 color      : COLOR;
            };

struct Varyings
{
    float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float4 color      : COLOR;
            };

CBUFFER_START(UnityPerMaterial)
                float4 _HoloTint;
float _ScanSpeed;
float _ScanDensity;
float _FresnelPower;
CBUFFER_END

Varyings vert(Attributes IN)
            {
                Varyings OUT;
OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
OUT.positionCS = TransformWorldToHClip(OUT.positionWS);
OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
OUT.color = IN.color;
return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 viewDir = normalize(_WorldSpaceCameraPos - IN.positionWS);
float3 n = normalize(IN.normalWS);

// Эффект Френеля: подсвечиваем силуэты и острые гребни хребтов
float fresnel = pow(1.0 - saturate(abs(dot(n, viewDir))), _FresnelPower);

// Бегущие голографические сканлайны по высоте и глубине
float scan = sin((IN.positionWS.y * _ScanDensity) - (_Time.y * _ScanSpeed * 4.0)) * 0.5 + 0.5;
float fineGrid = sin(IN.positionWS.x * 48.0) * sin(IN.positionWS.z * 48.0);
float holoPulse = smoothstep(0.65, 1.0, scan) * 0.28 + max(0.0, fineGrid) * 0.12;

// Смешиваем вершинный цвет (снег/скалы) с ледяным неоновым контуром
float3 baseCol = IN.color.rgb;
float3 edgeGlow = _HoloTint.rgb * (fresnel * 1.15 + holoPulse);
float3 finalCol = baseCol + edgeGlow;

// Глубокие расщелины делаем слегка полупрозрачными, а снежные пики и края — плотными
float alpha = saturate(0.76 + fresnel * 0.24 + holoPulse * 0.25);
return half4(finalCol, alpha);
            }
            ENDHLSL
        }
    }
    Fallback "Sprites/Default"
}

Shader "Cryotide/TopoPulse"
{
    Properties
    {
        _Origin ("Pulse Origin", Vector) = (0,0,0,0)
        _WaveRadius ("Wave Radius", Float) = 0.0
        _MaxRadius ("Max Radius", Float) = 30.0
        _Fade ("Fade", Float) = 1.0
        _ClipAboveY ("Clip Above Y", Float) = 999.0
        _StairWindow ("Stair Opening (X, HalfWidth, 0, 0)", Vector) = (999,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+100" "RenderType"="Transparent" }
        Pass
        {
            ZWrite Off
            ZTest Always
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            struct Attributes { uint vertexID : SV_VertexID; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            CBUFFER_START(UnityPerMaterial)
                float4 _Origin;
                float _WaveRadius;
                float _MaxRadius;
                float _Fade;
                float _ClipAboveY;
                float4 _StairWindow;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = GetFullScreenTriangleVertexPosition(input.vertexID);
                output.uv = GetFullScreenTriangleTexCoord(input.vertexID);
                return output;
            }

            float TopoGrid(float3 worldPos)
            {
                float3 p = worldPos * 1.15;
                float3 g = abs(frac(p - 0.5) - 0.5) / max(fwidth(p), 0.002);
                float lineMin = min(min(g.x, g.y), g.z);
                float gridLine = 1.0 - saturate(lineMin * 0.85);

                float waveField = sin(worldPos.x * 1.6 + cos(worldPos.y * 1.4 + worldPos.z * 1.2) * 2.1);
                float contour = 1.0 - saturate(abs(waveField) / max(fwidth(waveField) * 1.8, 0.01));

                return max(gridLine * 0.75, contour * 0.95);
            }

            half4 frag(Varyings input) : SV_Target
            {
                if (_Fade <= 0.001 || _WaveRadius <= 0.05) return half4(0, 0, 0, 0);

                float rawDepth = SampleSceneDepth(input.uv);
                #if UNITY_REVERSED_Z
                    if (rawDepth <= 0.00001) return half4(0, 0, 0, 0);
                #else
                    if (rawDepth >= 0.99999) return half4(0, 0, 0, 0);
                #endif

                float3 worldPos = ComputeWorldSpacePosition(input.uv, rawDepth, UNITY_MATRIX_I_VP);
                float3 delta = worldPos - _Origin.xyz;
                float effectiveDist = length(delta);

                // Если точка выше перекрытия 1-го этажа, волна обязана пройти через пролёт лестницы (_StairWindow)
                if (worldPos.y > _ClipAboveY)
                {
                    if (_StairWindow.y <= 0.05) return half4(0, 0, 0, 0);

                    float portalMinX = _StairWindow.x - _StairWindow.y;
                    float portalMaxX = _StairWindow.x + _StairWindow.y;
                    float portalX = clamp(worldPos.x, portalMinX, portalMaxX);
                    float3 portalPt = float3(portalX, _ClipAboveY, worldPos.z);

                    // Суммарный путь: от героя до входа в пролёт + от пролёта до точки на 2-м этаже
                    effectiveDist = distance(_Origin.xyz, portalPt) + distance(portalPt, worldPos);
                }

                if (effectiveDist > _WaveRadius || effectiveDist > _MaxRadius) return half4(0, 0, 0, 0);

                float distBehindFront = _WaveRadius - effectiveDist;
                float frontEdge = exp(-pow(distBehindFront / 0.55, 2.0));
                float trailMask = saturate(1.0 - distBehindFront / 11.0);

                float grid = TopoGrid(worldPos);
                float holoFill = (0.10 + grid * 0.85) * trailMask;

                float3 cyanHolo = float3(0.16, 0.88, 1.0);
                float3 whiteFront = float3(0.88, 0.99, 1.0);
                float3 finalCol = lerp(cyanHolo, whiteFront, saturate(frontEdge + grid * 0.35));

                float alpha = saturate((holoFill * 0.68 + frontEdge * 0.85)) * _Fade;
                return half4(finalCol, alpha);
            }
            ENDHLSL
        }
    }
}

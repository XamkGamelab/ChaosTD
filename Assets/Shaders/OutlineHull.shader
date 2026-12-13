Shader "Custom/OutlineHullSmooth"
{
    Properties
    {
        _OutlineColor ("Color", Color) = (1, 0.9, 0.2, 1)
        _Width ("Width (pixels if Screen Width is on, else world units)", Float) = 3
        [Toggle(_SCREEN_SPACE)] _ScreenSpace ("Constant Screen Width", Float) = 1
        _DepthPush ("Push Away From Camera (world units)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+1" }
        Pass
        {
            Name "Outline"
            Cull Front      // only back faces are drawn, so only the rim shows
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _SCREEN_SPACE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _OutlineColor;
                float _Width;
                float _ScreenSpace;
                float _DepthPush;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS   : POSITION;
                float3 normalOS     : NORMAL;
                float3 smoothNormal : TEXCOORD3;   // baked by OutlineSmoothNormals (optional)
            };

            struct Varyings { float4 positionCS : SV_POSITION; };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                // Use the baked smooth normal if the mesh has one, else the regular normal.
                // Smooth normals keep the hull connected across hard edges (no gaps/cracks).
                float3 n = dot(IN.smoothNormal, IN.smoothNormal) > 1e-6 ? IN.smoothNormal : IN.normalOS;
                float3 nWS = normalize(TransformObjectToWorldNormal(n));

                float3 posWS = TransformObjectToWorld(IN.positionOS.xyz);

                #if !defined(_SCREEN_SPACE)
                    posWS += nWS * _Width;
                #endif

                // Optional nudge away from the camera to avoid the hull poking through thin parts
                float3 posVS = TransformWorldToView(posWS);
                posVS.z -= _DepthPush;
                float4 posCS = TransformWViewToHClip(posVS);

                #if defined(_SCREEN_SPACE)
                    // Offset in clip space so the outline has the same pixel width at any distance/scale
                    float3 nCS = mul((float3x3)UNITY_MATRIX_VP, nWS);
                    float2 dirPx = nCS.xy * _ScreenParams.xy;
                    dirPx /= max(length(dirPx), 1e-5);
                    posCS.xy += dirPx * (2.0 * _Width) / _ScreenParams.xy * posCS.w;
                #endif

                OUT.positionCS = posCS;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                return half4(_OutlineColor);
            }
            ENDHLSL
        }
    }
}

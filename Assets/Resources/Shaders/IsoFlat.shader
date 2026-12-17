// Flat, light-independent shading for the isometric look.
// Each face gets a fixed brightness by its world normal (top brightest, +Z mid, +X darker),
// and geometry fades into a fog colour toward the bottom of the world.
Shader "MyGift/IsoFlat"
{
    Properties
    {
        _BaseColor ("Color", Color) = (1, 1, 1, 1)
        _TopShade ("Top Shade", Float) = 1.0
        _ZShade ("+Z Face Shade", Float) = 0.86
        _XShade ("+X Face Shade", Float) = 0.70
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half _TopShade;
            half _ZShade;
            half _XShade;
        CBUFFER_END

        // Set globally per level from C# (Shader.SetGlobal*).
        float4 _IsoFogColor;   // rgb = colour, a = strength
        float _IsoFogTop;
        float _IsoFogBottom;
        ENDHLSL

        Pass
        {
            Name "IsoFlat"
            Cull Back
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings o;
                VertexPositionInputs p = GetVertexPositionInputs(input.positionOS.xyz);
                o.positionCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float3 n = normalize(i.normalWS);
                float3 w = n * n; // weights, sum to 1

                half sy = n.y > 0 ? _TopShade : _XShade * 0.75h;
                half sx = n.x > 0 ? _XShade : _ZShade * 0.9h;
                half sz = n.z > 0 ? _ZShade : _XShade * 0.9h;
                half shade = w.x * sx + w.y * sy + w.z * sz;

                half3 c = _BaseColor.rgb * shade;

                float range = max(0.001, _IsoFogTop - _IsoFogBottom);
                float f = saturate((_IsoFogTop - i.positionWS.y) / range);
                c = lerp(c, _IsoFogColor.rgb, f * _IsoFogColor.a);
                return half4(c, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            float4 vert(float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS.xyz);
            }

            half frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}

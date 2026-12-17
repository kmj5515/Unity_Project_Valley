// Low-poly sea: vertex waves + faceted shading from screen-space derivatives,
// fading into a horizon colour with distance from the level centre.
Shader "MyGift/Sea"
{
    Properties
    {
        _BaseColor ("Sea Color", Color) = (0.37, 0.7, 0.85, 1)
        _HorizonColor ("Horizon Color", Color) = (0.9, 0.96, 1, 1)
        _HorizonDistance ("Horizon Distance", Float) = 35
        _WaveHeight ("Wave Height", Float) = 0.08
        _WaveScale ("Wave Scale", Float) = 0.7
        _Center ("Center", Vector) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half4 _HorizonColor;
            float _HorizonDistance;
            float _WaveHeight;
            float _WaveScale;
            float4 _Center;
        CBUFFER_END

        float3 Wave(float3 wp)
        {
            float t = _Time.y;
            wp.y += (sin(wp.x * _WaveScale + t * 1.1) + sin(wp.z * _WaveScale * 1.37 - t * 0.83)
                   + 0.5 * sin((wp.x + wp.z) * _WaveScale * 2.1 + t * 1.7)) * _WaveHeight;
            return wp;
        }
        ENDHLSL

        Pass
        {
            Name "Sea"
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; };

            Varyings vert(Attributes input)
            {
                Varyings o;
                float3 wp = Wave(TransformObjectToWorld(input.positionOS.xyz));
                o.positionWS = wp;
                o.positionCS = TransformWorldToHClip(wp);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float3 n = normalize(cross(ddy(i.positionWS), ddx(i.positionWS)));
                if (n.y < 0) n = -n;
                half shade = saturate(0.93 + (n.x * 0.9 + n.z * 0.6) * 1.6);
                half crest = smoothstep(0.6, 1.0, (i.positionWS.y - (_Center.y)) / max(0.0001, _WaveHeight * 2.5));
                half3 c = _BaseColor.rgb * shade + crest * 0.12;
                float dist = length(i.positionWS.xz - _Center.xz);
                c = lerp(c, _HorizonColor.rgb, saturate(dist / _HorizonDistance));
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
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            float4 vert(float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformWorldToHClip(Wave(TransformObjectToWorld(positionOS.xyz)));
            }

            half frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}

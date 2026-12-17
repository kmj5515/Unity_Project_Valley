// Round, soft-edged particle (snow, petals, fireflies, mist, stars). Colour comes from the
// particle system's vertex colour; the disc shape is computed from UVs, so no texture is needed.
Shader "MyGift/SoftParticle"
{
    Properties
    {
        _BaseColor ("Color", Color) = (1, 1, 1, 1)
        _Softness ("Softness", Range(0.01, 1)) = 0.5
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "SoftParticle"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Softness;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                o.color = input.color;
                o.uv = input.uv;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float d = length(i.uv - 0.5) * 2.0;
                half a = 1.0 - smoothstep(1.0 - _Softness, 1.0, d);
                half4 c = i.color * _BaseColor;
                c.a *= a;
                return c;
            }
            ENDHLSL
        }
    }
}

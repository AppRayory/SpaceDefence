Shader "SpaceDefence/Aim Impact"
{
    Properties
    {
        [MainColor] _BaseColor("Glow Color", Color) = (0.1, 0.85, 1, 1)
        _CoreColor("Core Color", Color) = (1, 1, 1, 1)
        _GlowStrength("Glow Strength", Range(0, 1)) = 0.6
        _RingWidth("Ring Width", Range(0.01, 0.3)) = 0.07
        _RingSpeed("Ring Speed", Float) = 1.1
        _DotRadius("Dot Radius", Range(0, 0.5)) = 0.13
        [HideInInspector] _Alpha("Alpha", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent+1" }

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _CoreColor;
                float _GlowStrength;
                float _RingWidth;
                float _RingSpeed;
                float _DotRadius;
                float _Alpha;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv * 2.0 - 1.0;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float radius = length(input.uv);
                float edge = max(fwidth(radius), 0.02);

                float progress = frac(_Time.y * _RingSpeed);
                float ringRadius = lerp(_DotRadius, 1.0 - _RingWidth - edge, progress);
                float ring = 1.0 - smoothstep(_RingWidth - edge, _RingWidth + edge, abs(radius - ringRadius));
                ring *= 1.0 - progress * progress;

                float core = 1.0 - smoothstep(_DotRadius - edge, _DotRadius + edge, radius);
                float falloff = saturate(1.0 - radius);
                float glow = falloff * falloff * _GlowStrength;

                half3 color = lerp(_BaseColor.rgb, _CoreColor.rgb, core);
                float alpha = saturate(max(max(core, ring), glow)) * _Alpha;
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}

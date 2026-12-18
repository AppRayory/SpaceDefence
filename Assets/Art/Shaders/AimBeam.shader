Shader "SpaceDefence/Aim Beam"
{
    Properties
    {
        [MainColor] _BaseColor("Glow Color", Color) = (0.1, 0.85, 1, 1)
        _CoreColor("Core Color", Color) = (1, 1, 1, 1)
        _CoreWidth("Core Width", Range(0.01, 1)) = 0.12
        _GlowStrength("Glow Strength", Range(0, 1)) = 0.6
        _PulseSpacing("Pulse Spacing", Float) = 3
        _PulseLength("Pulse Length", Range(0.05, 0.5)) = 0.3
        _PulseSpeed("Pulse Speed", Float) = 7
        _StartFade("Start Fade", Float) = 0.6
        [HideInInspector] _EndFade("End Fade", Float) = 0.1
        [HideInInspector] _BeamLength("Beam Length", Float) = 10
        [HideInInspector] _Alpha("Alpha", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }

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
                float _CoreWidth;
                float _GlowStrength;
                float _PulseSpacing;
                float _PulseLength;
                float _PulseSpeed;
                float _StartFade;
                float _EndFade;
                float _BeamLength;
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
                output.uv = float2(input.uv.x * 2.0 - 1.0, input.uv.y * _BeamLength);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float side = abs(input.uv.x);
                float alongBeam = input.uv.y;

                float phase = frac(alongBeam / _PulseSpacing - _Time.y * _PulseSpeed / _PulseSpacing);
                float pulse = 1.0 - smoothstep(0.0, _PulseLength, abs(phase - 0.5));

                float edge = max(fwidth(side), 0.02);
                float core = 1.0 - smoothstep(_CoreWidth - edge, _CoreWidth + edge, side);
                float glow = (1.0 - side) * (1.0 - side) * lerp(_GlowStrength, 1.0, pulse);

                float fade = saturate(alongBeam / _StartFade) * saturate((_BeamLength - alongBeam) / _EndFade);
                half3 color = lerp(_BaseColor.rgb, _CoreColor.rgb, core * lerp(0.45, 1.0, pulse));
                float alpha = saturate(max(core, glow)) * fade * _Alpha;
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}

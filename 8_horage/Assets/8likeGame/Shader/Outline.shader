Shader "Custom/Outline"
{
    Properties
    {
        _OutlineColor("Outline Color", Color) = (1,1,0,1)
        _OutlineWidth("Outline Width", Range(0,0.1)) = 0.02
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }

        Pass
        {
            Cull Front
            ZWrite Off
            ZTest Less

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
            };

            float4 _OutlineColor;
            float _OutlineWidth;

            Varyings vert(Attributes input)
            {
                Varyings output;

                float3 pos =
                    input.positionOS.xyz +
                    input.normalOS * _OutlineWidth;

                output.positionHCS =
                    TransformObjectToHClip(pos);

                return output;
            }

            half4 frag() : SV_Target
            {
                return _OutlineColor;
            }

            ENDHLSL
        }
    }
}
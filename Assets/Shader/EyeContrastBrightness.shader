
Shader "Custom/EyeContrastBrightness"
{
    Properties
    {
        _Contrast ("Contrast", Range(0, 1)) = 1
        _Brightness ("Brightness", Range(0, 1)) = 1
        _BaseColor ("Object Color", Color) = (1,1,1,1)
        [Enum(Left,0,Right,1)] _TargetEye ("Target Eye", Float) = 0
        _CheckerSize ("Checkerboard Density", Range(2, 16)) = 8
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
        }

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor;
            float _TargetEye;
            float _Contrast;
            float _Brightness;
            float _CheckerSize;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;

                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionCS =
                    TransformObjectToHClip(input.positionOS.xyz);

                output.uv = input.uv;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float eyeIndex = unity_StereoEyeIndex;

                clip(0.5 - abs(eyeIndex - _TargetEye));

                float2 cell = floor(input.uv * round(_CheckerSize));
                float checker = fmod(cell.x + cell.y, 2.0);

                float3 color = float3(checker, checker, checker);
                color = color * _BaseColor.rgb;

                color = (color - 0.5) * _Contrast + 0.5;
    
                color = color * _Brightness;

                return half4(saturate(color), _BaseColor.a);
            }

            ENDHLSL
        }
    }
}

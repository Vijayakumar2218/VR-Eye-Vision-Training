
Shader "Custom/DichopticGameScreen"
{
    Properties
    {
        _BaseMap ("Game Texture", 2D) = "white" {}
        _FruitMap ("Fruit Texture", 2D) = "black" {}

        [Toggle] _SplitFruits ("Use Separate Fruit Texture", Float) = 0
        [Toggle] _SpatialSplit ("Spatial Eye Separation", Float) = 0
        [Toggle] _FullscreenVR ("Fullscreen VR", Float) = 0
        [Toggle] _AdjustBackground ("Adjust Background Too", Float) = 1

        _LeftContrast ("Left Eye Contrast", Range(0,1)) = 1
        _RightContrast ("Right Eye Contrast", Range(0,1)) = 1

        _LeftBrightness ("Left Eye Brightness", Range(0,1)) = 1
        _RightBrightness ("Right Eye Brightness", Range(0,1)) = 1

        _SeamWidth ("Seam Blend Width", Range(0,0.2)) = 0.08

        _NeutralBackground ("Neutral Background", Color) =
            (0.8314, 0.8039, 0.8039, 1)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Cull Off
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            TEXTURE2D(_FruitMap);
            SAMPLER(sampler_FruitMap);

            CBUFFER_START(UnityPerMaterial)

            float4 _BaseMap_ST;

            float _SplitFruits;
            float _SpatialSplit;
            float _FullscreenVR;
            float _AdjustBackground;

            float _LeftContrast;
            float _RightContrast;

            float _LeftBrightness;
            float _RightBrightness;

            float _SeamWidth;
            float4 _NeutralBackground;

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

                if (_FullscreenVR > 0.5)
                {
                    float2 position =
                        input.uv * 2.0 - 1.0;

                    output.positionCS = float4(
                        position.x,
                        position.y,
                        0.5,
                        1.0);
                }
                else
                {
                    output.positionCS =
                        TransformObjectToHClip(
                            input.positionOS.xyz);
                }

                output.uv =
                    TRANSFORM_TEX(input.uv, _BaseMap);

                return output;
            }

            float3 AdjustEyeColor(
                float3 color,
                float contrast,
                float brightness)
            {
                color =
                    (color - 0.5) * contrast + 0.5;

                color *= brightness;

                return saturate(color);
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half4 background = SAMPLE_TEXTURE2D(
                    _BaseMap,
                    sampler_BaseMap,
                    input.uv);

                float contrast = _LeftContrast;
                float brightness = _LeftBrightness;

                float eyeIndex = 0.0;

                #if defined(UNITY_STEREO_INSTANCING_ENABLED) || defined(UNITY_STEREO_MULTIVIEW_ENABLED) || defined(UNITY_SINGLE_PASS_STEREO)

                eyeIndex = unity_StereoEyeIndex;

                if (eyeIndex == 1.0)
                {
                    contrast = _RightContrast;
                    brightness = _RightBrightness;
                }

                #endif

                // Optional original spatial separation.
                if (_SpatialSplit > 0.5)
                {
                    #if defined(UNITY_STEREO_INSTANCING_ENABLED) || defined(UNITY_STEREO_MULTIVIEW_ENABLED) || defined(UNITY_SINGLE_PASS_STEREO)

                    float halfWidth =
                        max(_SeamWidth * 0.5, 0.00001);

                    float seamBlend = smoothstep(
                        0.5 - halfWidth,
                        0.5 + halfWidth,
                        input.uv.x);

                    float visibility =
                        eyeIndex == 1.0
                        ? seamBlend
                        : 1.0 - seamBlend;

                    clip(visibility - 0.0001);

                    #endif
                }

                // Main menu or single texture mode.
                if (_SplitFruits < 0.5)
                {
                    return half4(
                        AdjustEyeColor(
                            background.rgb,
                            contrast,
                            brightness),
                        1);
                }

                // Sample isolated fruit texture.
                half4 fruit = SAMPLE_TEXTURE2D(
                    _FruitMap,
                    sampler_FruitMap,
                    input.uv);

                float alpha = saturate(fruit.a);

                float3 finalColor;

                if (_AdjustBackground > 0.5)
                {
                    // Adjust the entire game.
                    finalColor = lerp(
                        background.rgb,
                        fruit.rgb,
                        alpha);

                    finalColor = AdjustEyeColor(
                        finalColor,
                        contrast,
                        brightness);
                }
                else
                {
                    // Adjust only the fruits.
                    float3 adjustedFruit =
                        AdjustEyeColor(
                            fruit.rgb,
                            contrast,
                            brightness);

                    finalColor = lerp(
                        background.rgb,
                        adjustedFruit,
                        alpha);
                }

                return half4(
                    saturate(finalColor),
                    1);
            }

            ENDHLSL
        }
    }
}

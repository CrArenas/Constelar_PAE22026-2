// Halo holográfico pulsante para guiar al jugador: borde (fresnel) aditivo que respira.
// Se dibuja sobre una copia de la malla inflada a lo largo de las normales.
Shader "TeatroCelestial/Resalte"
{
    Properties
    {
        [HDR] _Color ("Color", Color) = (0.31, 0.89, 0.96, 1)
        _Grosor ("Grosor", Float) = 0.006
        _Potencia ("Potencia del borde", Float) = 2.0
        _Velocidad ("Velocidad del pulso", Float) = 3.0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+10" "RenderType" = "Transparent" "IgnoreProjector" = "True" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Blend One One
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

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
                float3 viewDirWS : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Grosor;
                float _Potencia;
                float _Velocidad;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                float3 posWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 nWS = TransformObjectToWorldNormal(input.normalOS);
                posWS += nWS * _Grosor;
                output.positionCS = TransformWorldToHClip(posWS);
                output.normalWS = nWS;
                output.viewDirWS = GetWorldSpaceNormalizeViewDir(posWS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float rim = pow(1.0 - saturate(abs(dot(normalize(input.normalWS), input.viewDirWS))), _Potencia);
                float pulso = lerp(0.35, 1.0, 0.5 + 0.5 * sin(_Time.y * _Velocidad));
                return half4(_Color.rgb * (rim + 0.12) * pulso, 1);
            }
            ENDHLSL
        }
    }
}

// Upgrade NOTE: commented out 'float4 unity_LightmapST', a built-in variable
// Upgrade NOTE: commented out 'sampler2D unity_Lightmap', a built-in variable
// Upgrade NOTE: replaced tex2D unity_Lightmap with UNITY_SAMPLE_TEX2D

Shader "UP/01_Bg_base_Overlay"
{
        Properties
        {
                _TintColor ("Base Color", Color) = (0.5,0.5,0.5,1)
                _MainTex ("Main Texture", 2D) = "white" {}
                _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
                Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
                Pass
                {
                        Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }

                        CGPROGRAM
                        #pragma vertex vert
                        #pragma fragment frag

                        #include "UnityCG.cginc"

                        struct appdata
                        {
                                float4 in_POSITION0 : POSITION;
                                float2 in_TEXCOORD0 : TEXCOORD0;
                                float2 in_TEXCOORD1 : TEXCOORD1;
                        };

                        struct v2f
                        {
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float2 vs_TEXCOORD1 : TEXCOORD1;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        // float4 unity_LightmapST;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float4 _TintColor;
                        float _Dimmed;
                        sampler2D _MainTex;
                        // sampler2D unity_Lightmap;
                        float4 u_xlat16_0;
                        float4 u_xlat16_1;
                        float4 u_xlat10_1;
                        float4 u_xlat16_2;
                        float3 u_xlat16_3;
                        float u_xlatb3;

                        v2f vert(appdata i)
                        {
                                v2f o;
                                float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
                                float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
                                u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
                                u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
                                u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
                                u_xlat0 = u_xlat0 + unity_ObjectToWorld_t[3];
                                u_xlat1 = u_xlat0.yyyy * unity_MatrixVP_t[1];
                                u_xlat1 = unity_MatrixVP_t[0] * u_xlat0.xxxx + u_xlat1;
                                u_xlat1 = unity_MatrixVP_t[2] * u_xlat0.zzzz + u_xlat1;
                                o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat0.wwww + u_xlat1;
                                u_xlat0.xy = i.in_TEXCOORD1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                                o.vs_TEXCOORD1.xy = u_xlat0.xy;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat16_0 = (-_TintColor) + float4(1.0, 1.0, 1.0, 1.0);
                                u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
                                u_xlat16_2 = (-u_xlat10_1) + float4(1.0, 1.0, 1.0, 1.0);
                                u_xlat16_2 = u_xlat16_2 + u_xlat16_2;
                                u_xlat16_0 = (-u_xlat16_2) * u_xlat16_0 + float4(1.0, 1.0, 1.0, 1.0);
                                u_xlat16_2.x = dot(u_xlat10_1.xyz, float3(0.212599993, 0.715200007, 0.0722000003));
                                u_xlat16_1 = u_xlat10_1 + u_xlat10_1;
                                u_xlat16_1 = u_xlat16_1 * _TintColor;
                                u_xlatb3 = u_xlat16_2.x<0.5;
                                u_xlat16_0 = (bool(u_xlatb3)) ? u_xlat16_1 : u_xlat16_0;
                                u_xlat16_0.w = u_xlat16_0.w * _TintColor.w;
                                u_xlat16_3.xyz = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.vs_TEXCOORD1.xy).xyz;
                                u_xlat16_1.xyz = u_xlat16_3.xyz * unity_Lightmap_HDR.xxx;
                                u_xlat16_1.w = 1.0;
                                u_xlat16_0 = u_xlat16_0 * u_xlat16_1;
                                result = u_xlat16_0 * float4(_Dimmed.xxxx);
                                return result;
                        }

                        ENDCG
                }
        }
}
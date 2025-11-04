Shader "UP/01_Bg_Cutout"
{
        Properties
        {
                _TintColor ("Base Color", Color) = (1,1,1,1)
                _MainTex ("Base (RGB)", 2D) = "white" {}
                _AlphaTex ("Alpha (R)", 2D) = "white" {}
                _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
                Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
                Pass
                {
                        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry" "RenderType" = "Opaque" }

                        CGPROGRAM
                        #pragma vertex vert
                        #pragma fragment frag

                        #include "UnityCG.cginc"

                        struct appdata
                        {
                                float4 in_POSITION0 : POSITION;
                                float2 in_TEXCOORD0 : TEXCOORD0;
                        };

                        struct v2f
                        {
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 u_xlat0;
                        float4 u_xlat1;
                        float _Dimmed;
                        float4 _TintColor;
                        sampler2D _MainTex;
                        sampler2D _AlphaTex;
                        float4 u_xlat16_0;
                        float4 u_xlat10_0;
                        float u_xlatb0;
                        float u_xlat16_1;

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
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0.x = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
                                u_xlat16_1 = u_xlat10_0.x + -0.5;
                                u_xlatb0 = u_xlat16_1<0.0;
                                if(((int(u_xlatb0) * -1))!=0){discard;}
                                u_xlat10_0 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
                                u_xlat16_0 = u_xlat10_0 * _TintColor;
                                result = u_xlat16_0 * float4(_Dimmed.xxxx);
                                return result;
                        }

                        ENDCG
                }
        }
}
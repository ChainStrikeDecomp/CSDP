Shader "UP_Remain/Remain UI Transparent Colored"
{
        Properties
        {
                _MainTex ("Base (RGB), Alpha (A)", 2D) = "black" {}
        }
        SubShader
        {
                LOD 200
                Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" "PreviewType"="Plane" }
                Pass
                {
                        LOD 200
                        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                        Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
                        ZWrite Off
                        Offset -1, -1
                        Fog { Mode Off }

                        CGPROGRAM
                        #pragma vertex vert
                        #pragma fragment frag

                        #include "UnityCG.cginc"

                        struct appdata
                        {
                                float4 in_POSITION0 : POSITION;
                                float2 in_TEXCOORD0 : TEXCOORD0;
                                float4 in_COLOR0 : COLOR0;
                        };

                        struct v2f
                        {
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float4 vs_COLOR0 : COLOR0;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 u_xlat0;
                        float4 u_xlat1;
                        sampler2D _MainTex;
                        float4 u_xlat10_0;

                        v2f vert(appdata i)
                        {
                                v2f o;
                                u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld[1];
                                u_xlat0 = unity_ObjectToWorld[0] * i.in_POSITION0.xxxx + u_xlat0;
                                u_xlat0 = unity_ObjectToWorld[2] * i.in_POSITION0.zzzz + u_xlat0;
                                u_xlat0 = u_xlat0 + unity_ObjectToWorld[3];
                                u_xlat1 = u_xlat0.yyyy * unity_MatrixVP[1];
                                u_xlat1 = unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
                                u_xlat1 = unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
                                o.vs_POSITION = unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
                                o.vs_COLOR0 = i.in_COLOR0;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
                                u_xlat0 = u_xlat10_0 * i.vs_COLOR0;
                                result = u_xlat0;
                                return result;
                        }

                        ENDCG
                }
        }
        SubShader
        {
                LOD 100
                Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                Pass
                {
                        LOD 100
                        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                        Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
                        ZWrite Off
                        Offset -1, -1

                        CGPROGRAM
                        #pragma vertex vert
                        #pragma fragment frag

                        #include "UnityCG.cginc"

                        struct appdata
                        {
                                float3 in_POSITION0 : POSITION;
                                float4 in_COLOR0 : COLOR0;
                                float3 in_TEXCOORD0 : TEXCOORD0;
                        };

                        struct v2f
                        {
                                float4 vs_COLOR0 : COLOR0;
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 _MainTex_ST;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        sampler2D _MainTex;
                        float4 u_xlat10_0;

                        v2f vert(appdata i)
                        {
                                v2f o;
                                o.vs_COLOR0 = i.in_COLOR0;
                                o.vs_COLOR0 = clamp(o.vs_COLOR0, 0.0, 1.0);
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                                u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld[1];
                                u_xlat0 = unity_ObjectToWorld[0] * i.in_POSITION0.xxxx + u_xlat0;
                                u_xlat0 = unity_ObjectToWorld[2] * i.in_POSITION0.zzzz + u_xlat0;
                                u_xlat0 = u_xlat0 + unity_ObjectToWorld[3];
                                u_xlat1 = u_xlat0.yyyy * unity_MatrixVP[1];
                                u_xlat1 = unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
                                u_xlat1 = unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
                                o.vs_POSITION = unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
                                result = u_xlat10_0 * i.vs_COLOR0;
                                return result;
                        }

                        ENDCG
                }
        }
}
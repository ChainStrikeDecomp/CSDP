Shader "UP_FX/additive+10_2side"
{
        Properties
        {
                _TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
                _ColorStrength ("Tint Color Strength", Float) = 1
                _MainTex ("Base Texture (RGBA)", 2D) = "white" {}
                _AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
                _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
                Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent+10" "RenderType" = "Transparent" }
                Pass
                {
                        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent+10" "RenderType" = "Transparent" }
                        Blend SrcAlpha One, SrcAlpha One
                        ZWrite Off
                        Cull Off

                        CGPROGRAM
                        #pragma vertex vert
                        #pragma fragment frag

                        #include "UnityCG.cginc"

                        struct appdata
                        {
                                float4 in_POSITION0 : POSITION;
                                float4 in_COLOR0 : COLOR0;
                                float2 in_TEXCOORD0 : TEXCOORD0;
                        };

                        struct v2f
                        {
                                float4 vs_COLOR0 : COLOR0;
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 _TintColor;
                        float _ColorStrength;
                        float _Dimmed;
                        float4 _MainTex_ST;
                        float4 u_xlat0;
                        float4 u_xlat16_0;
                        float4 u_xlat1;
                        float4 u_xlat16_2;
                        sampler2D _MainTex;
                        sampler2D _AlphaTex;
                        float u_xlat10_0;
                        float4 u_xlat10_1;
                        float u_xlat16_3;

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
                                u_xlat16_0 = i.in_COLOR0 * _TintColor;
                                u_xlat16_0 = u_xlat16_0 * float4(_ColorStrength, _ColorStrength, _ColorStrength, _ColorStrength);
                                u_xlat16_2.x = _Dimmed;
                                u_xlat16_2.w = 1.0;
                                o.vs_COLOR0 = u_xlat16_0 * u_xlat16_2.xxxw;
                                u_xlat1.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                                o.vs_TEXCOORD0.xy = u_xlat1.xy;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0 = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
                                u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
                                u_xlat16_3 = u_xlat10_0 * u_xlat10_1.w;
                                u_xlat16_0.xyz = u_xlat10_1.xyz * i.vs_COLOR0.xyz;
                                u_xlat16_0.w = u_xlat16_2 * i.vs_COLOR0.w;
                                u_xlat0 = u_xlat16_0 + u_xlat16_0;
                                result = u_xlat0;
                                return result;
                        }

                        ENDCG
                }
        }
}
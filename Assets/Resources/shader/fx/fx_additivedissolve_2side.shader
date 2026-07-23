Shader "UP_FX/additiveDissolve_2side"
{
        Properties
        {
                _TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
                _ColorStrength ("Tint Color Strength", Float) = 1
                _MainTex ("Base Texture (RGBA)", 2D) = "white" {}
                _AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
                _DissolveMap ("Dissolve Texture", 2D) = "white" {}
                _DissolveVal ("Dissolve Value", Range(-0.2, 1.2)) = 1.2
                _LineWidth ("Line Width", Range(0, 0.2)) = 0.1
                _LineColor ("Line Color", Color) = (1,1,1,1)
                _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
                Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                Pass
                {
                        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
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
                                float2 in_TEXCOORD0 : TEXCOORD0;
                                float4 in_COLOR0 : COLOR0;
                        };

                        struct v2f
                        {
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float2 vs_TEXCOORD1 : TEXCOORD1;
                                float4 vs_COLOR0 : COLOR0;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 _MainTex_ST;
                        float4 _DissolveMap_ST;
                        float _ColorStrength;
                        float4 _TintColor;
                        float _Dimmed;
                        float4 u_xlat0;
                        float4 u_xlat16_0;
                        float4 u_xlat1;
                        float4 u_xlat16_2;
                        float _DissolveVal;
                        float _LineWidth;
                        float4 _LineColor;
                        sampler2D _MainTex;
                        sampler2D _DissolveMap;
                        sampler2D _AlphaTex;
                        float3 u_xlat16_0_1;
                        float3 u_xlat1_1;
                        float4 u_xlat10_1;
                        float u_xlatb1_x;
                        float u_xlatb1_y;
                        float u_xlatb1_z;
                        float3 u_xlat16_2_1;
                        float3 u_xlat16_3;
                        float u_xlat16_9;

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
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                                o.vs_TEXCOORD1.xy = i.in_TEXCOORD0.xy * _DissolveMap_ST.xy + _DissolveMap_ST.zw;
                                u_xlat16_0 = i.in_COLOR0 * _TintColor;
                                u_xlat16_0 = u_xlat16_0 * float4(_ColorStrength, _ColorStrength, _ColorStrength, _ColorStrength);
                                u_xlat16_2.x = _Dimmed;
                                u_xlat16_2.w = 1.0;
                                o.vs_COLOR0 = u_xlat16_0 * u_xlat16_2.xxxw;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat16_0_1.x = max(_DissolveVal, -1.0);
                                u_xlat16_0_1.x = min(u_xlat16_0_1.x, 1.0);
                                u_xlat16_0_1.x = u_xlat16_0_1.x + -1.0;
                                u_xlat10_1.xyz = tex2D(_DissolveMap, i.vs_TEXCOORD1.xy).xyz;
                                u_xlat16_3.xyz = (-u_xlat10_1.xyz) + float3(1.0, 1.0, 1.0);
                                u_xlat16_2_1.xyz = u_xlat16_0_1.xxx + u_xlat16_3.xyz;
                                u_xlat16_0_1.x = _LineWidth * (-u_xlat16_0_1.x) + (-u_xlat16_0_1.x);
                                u_xlat16_0_1.x = (-u_xlat16_0_1.x) + u_xlat16_3.x;
                                u_xlat16_0_1.x = u_xlat16_0_1.x + 0.99000001;
                                u_xlat16_0_1.x = trunc(u_xlat16_0_1.x);
                                u_xlat16_0_1.xyz = u_xlat16_0_1.xxx * (-_LineColor.xyz) + _LineColor.xyz;
                                //u_xlatb1.xyz = lessThan(u_xlat16_2_1.xyzx, float4(0.0, 0.0, 0.0, 0.0)).xyz;
                                u_xlatb1_x = u_xlat16_2_1.x < 0.0;
                                u_xlatb1_y = u_xlat16_2_1.y < 0.0;
                                u_xlatb1_z = u_xlat16_2_1.z < 0.0;
                                u_xlat16_9 = u_xlat16_2_1.x + 0.99000001;
                                u_xlat16_9 = trunc(u_xlat16_9);
                                u_xlatb1_x = u_xlatb1_y || u_xlatb1_x;
                                u_xlatb1_x = u_xlatb1_z || u_xlatb1_x;
                                if(((int(u_xlatb1_x) * -1))!=0){discard;}
                                u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
                                u_xlat16_2_1.xyz = u_xlat10_1.xyz * i.vs_COLOR0.xyz;
                                u_xlat1_1.xyz = u_xlat16_2_1.xyz + u_xlat16_2_1.xyz;
                                u_xlat0.xyz = u_xlat16_0_1.xyz * float3(u_xlat16_9, u_xlat16_9, u_xlat16_9) + u_xlat1_1.xyz;
                                u_xlat10_1.x = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
                                u_xlat1_1.x = u_xlat10_1.w * u_xlat10_1.x;
                                u_xlat0.w = dot(u_xlat1_1.xx, i.vs_COLOR0.ww);
                                result = u_xlat0;
                                return result;
                        }

                        ENDCG
                }
        }
}
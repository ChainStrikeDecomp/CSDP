Shader "UP_FX/additiveTwocolor"
{
        Properties
        {
                _TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
                _TintStrength ("Tint Color Strength", Float) = 1
                _SubColor ("Sub Color", Color) = (0.5,0.5,0.5,0.5)
                _SubStrength ("Sub Color Strength", Float) = 1
                _CutOutLightCore ("CutOut Light Core", Range(0, 1)) = 0
                _MainTex ("Base Texture (RGB)", 2D) = "white" {}
                _AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
                [MaterialToggle] _isToggled ("IS PNG?", Float) = 1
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

                        float _Dimmed;
                        float4 _MainTex_ST;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float4 u_xlat16_2;
                        float4 _TintColor;
                        float4 _SubColor;
                        float _CutOutLightCore;
                        float _TintStrength;
                        float _SubStrength;
                        float _isToggled;
                        sampler2D _MainTex;
                        sampler2D _AlphaTex;
                        float4 u_xlat16_0;
                        float2 u_xlat10_0;
                        float4 u_xlat16_1;
                        float u_xlat10_2;
                        float u_xlatb2;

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
                                u_xlat16_2.x = _Dimmed;
                                u_xlat16_2.w = 1.0;
                                o.vs_COLOR0 = u_xlat16_2.xxxw * i.in_COLOR0;
                                u_xlat0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                                o.vs_TEXCOORD0.xy = u_xlat0.xy;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0.xy = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xy;
                                u_xlat16_1 = u_xlat10_0.yyyy * _TintColor;
                                u_xlat16_0 = u_xlat10_0.xxxx * _SubColor;
                                u_xlat0 = u_xlat16_0 * float4(_SubStrength, _SubStrength, _SubStrength, _SubStrength);
                                u_xlat0 = u_xlat16_1 * float4(_TintStrength, _TintStrength, _TintStrength, _TintStrength) + u_xlat0;
                                u_xlat0 = u_xlat0 + (-float4(_CutOutLightCore.xxxx));
                                u_xlatb2 = _isToggled==1.0;
                                if(u_xlatb2){
                                    result = u_xlat0 * i.vs_COLOR0;
                                    return result;
                                } else {
                                    u_xlat10_2 = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
                                    u_xlat16_1.x = u_xlat0.w * u_xlat10_2;
                                    result.xyz = u_xlat0.xyz * i.vs_COLOR0.xyz;
                                    result.w = u_xlat16_1.x * i.vs_COLOR0.w;
                                    return result;
                                }
                                return result;
                        }

                        ENDCG
                }
        }
}
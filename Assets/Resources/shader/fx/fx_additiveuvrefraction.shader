Shader "UP_FX/additiveUVRefraction"
{
        Properties
        {
                _TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
                _ColorStrength ("Tint Color Strength", Float) = 1
                _MainTex ("Base Texture (RGBA)", 2D) = "white" {}
                _AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
                _XScrollSpeed ("X Scroll Speed", Float) = 0
                _YScrollSpeed ("Y Scroll Speed", Float) = 1
                _Refraction ("Refraction", 2D) = "bump" {}
                _RefractionIntensity ("Refraction Intensity", Float) = 0.1
                _DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
                _DispScrollSpeedY ("Map Scroll Speed Y", Float) = 1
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
                                float2 vs_TEXCOORD1 : TEXCOORD1;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 _TintColor;
                        float _ColorStrength;
                        float _XScrollSpeed;
                        float _YScrollSpeed;
                        float _DispScrollSpeedX;
                        float _DispScrollSpeedY;
                        float _Dimmed;
                        float4 _MainTex_ST;
                        float4 _Refraction_ST;
                        float4 phase0_Output0_2;
                        float4 u_xlat0;
                        float4 u_xlat16_0;
                        float4 u_xlat1;
                        float4 u_xlat16_2;
                        float2 u_xlat7;
                        float _RefractionIntensity;
                        sampler2D _Refraction;
                        sampler2D _MainTex;
                        sampler2D _AlphaTex;
                        float2 u_xlat10_0;
                        float2 u_xlat16_1;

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
                                u_xlat0 = unity_MatrixVP_t[3] * u_xlat0.wwww + u_xlat1;
                                o.vs_POSITION = u_xlat0;
                                u_xlat16_0 = i.in_COLOR0 * _TintColor;
                                u_xlat16_0 = u_xlat16_0 * float4(_ColorStrength, _ColorStrength, _ColorStrength, _ColorStrength);
                                u_xlat16_2.x = _Dimmed;
                                u_xlat16_2.w = 1.0;
                                o.vs_COLOR0 = u_xlat16_0 * u_xlat16_2.xxxw;
                                u_xlat1.xy = _Time.yy * float2(_XScrollSpeed, _YScrollSpeed);
                                bool u_xlatb7_x = u_xlat1.x >= -u_xlat1.x;
                                bool u_xlatb7_y = u_xlat1.y >= -u_xlat1.y;
                                u_xlat7.x = (u_xlatb7_x) ? float(1.0) : float(-1.0);
                                u_xlat7.y = (u_xlatb7_y) ? float(1.0) : float(-1.0);
                                u_xlat1.xy = u_xlat7.xy * u_xlat1.xy;
                                u_xlat1.xy = frac(u_xlat1.xy);
                                u_xlat16_2.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                                u_xlat0.xy = u_xlat7.xy * u_xlat1.xy + u_xlat16_2.xy;
                                u_xlat1.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
                                u_xlatb7_x = u_xlat1.x >= -u_xlat1.x;
                                u_xlatb7_y = u_xlat1.y >= -u_xlat1.y;
                                u_xlat7.x = (u_xlatb7_x) ? float(1.0) : float(-1.0);
                                u_xlat7.y = (u_xlatb7_y) ? float(1.0) : float(-1.0);
                                u_xlat1.xy = u_xlat7.xy * u_xlat1.xy;
                                u_xlat1.xy = frac(u_xlat1.xy);
                                u_xlat16_2.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
                                u_xlat0.zw = u_xlat7.xy * u_xlat1.xy + u_xlat16_2.xy;
                                phase0_Output0_2 = u_xlat0;
                                o.vs_TEXCOORD0 = phase0_Output0_2.xy;
                                o.vs_TEXCOORD1 = phase0_Output0_2.zw;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0.xy = tex2D(_Refraction, i.vs_TEXCOORD1.xy).xy;
                                u_xlat16_1.x = _RefractionIntensity * 0.200000003;
                                u_xlat16_1.xy = u_xlat10_0.xy * u_xlat16_1.xx + i.vs_TEXCOORD0.xy;
                                u_xlat0.xyz = tex2D(_MainTex, u_xlat16_1.xy).xyz;
                                u_xlat0.w = tex2D(_AlphaTex, u_xlat16_1.xy).x;
                                u_xlat16_0 = u_xlat0 * i.vs_COLOR0;
                                u_xlat0 = u_xlat16_0 + u_xlat16_0;
                                result = u_xlat0;
                                return result;
                        }

                        ENDCG
                }
        }
}
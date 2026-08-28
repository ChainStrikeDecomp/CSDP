Shader "UP/03_UI_Tower_background"
{
        Properties
        {
                _TintColor ("Base Color", Color) = (0.5,0.5,0.5,1)
                _MainTex ("Main Texture", 2D) = "white" {}
                _SubTex ("Sub Texture", 2D) = "white" {}
                _DissolveMap ("Dissolve Texture", 2D) = "white" {}
                _DissolveVal ("Dissolve Value", Range(-0.2, 1.2)) = 1.2
                _LineWidth ("Line Width", Range(0, 0.2)) = 0.1
                _Refraction ("Refraction", 2D) = "bump" {}
                _RefractionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
                _DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
                _DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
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
                        };

                        struct v2f
                        {
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float2 vs_TEXCOORD1 : TEXCOORD1;
                                float2 vs_TEXCOORD2 : TEXCOORD2;
                                float2 vs_TEXCOORD3 : TEXCOORD3;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 _MainTex_ST;
                        float4 _SubTex_ST;
                        float4 _DissolveMap_ST;
                        float _DispScrollSpeedX;
                        float _DispScrollSpeedY;
                        float4 _Refraction_ST;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float2 u_xlat16_2_2;
                        float2 u_xlat6;
                        bool u_xlatb6;
                        float4 _TintColor;
                        float _DissolveVal;
                        float _LineWidth;
                        float _RefractionIntensity;
                        float _ScrollPositionY;
                        float _Dimmed;
                        sampler2D _MainTex;
                        sampler2D _Refraction;
                        sampler2D _SubTex;
                        sampler2D _DissolveMap;
                        float3 u_xlat10_0;
                        float u_xlatb0;
                        float3 u_xlat16_1;
                        float3 u_xlat16_2;
                        float3 u_xlat16_3;
                        float3 u_xlat16_6;
                        float u_xlat16_13;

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
                                u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
                                bool2 u_xlatb6_xy = u_xlat0.xy >= -u_xlat0.xy;
                                u_xlat6.x = (u_xlatb6_xy.x) ? float(1.0) : float(-1.0);
                                u_xlat6.y = (u_xlatb6_xy.y) ? float(1.0) : float(-1.0);
                                u_xlat0.xy = u_xlat6.xy * u_xlat0.xy;
                                u_xlat0.xy = frac(u_xlat0.xy);
                                u_xlat16_2_2.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
                                u_xlat0.xy = u_xlat6.xy * u_xlat0.xy + u_xlat16_2_2.xy;
                                o.vs_TEXCOORD3.xy = u_xlat0.xy;
                                o.vs_TEXCOORD2.xy = i.in_TEXCOORD0.xy * _SubTex_ST.xy + _SubTex_ST.zw;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;

                                u_xlat10_0.xy = tex2D(_Refraction, i.vs_TEXCOORD3.xy).xy;
                                u_xlat16_1.x = _RefractionIntensity * 0.200000003;
                                u_xlat16_1.xy = u_xlat10_0.xy * u_xlat16_1.xx + i.vs_TEXCOORD2.xy;
                                u_xlat16_2.y = i.vs_TEXCOORD1.y + (-_ScrollPositionY);
                                u_xlat16_2.x = i.vs_TEXCOORD2.x;
                                u_xlat16_1.xy = u_xlat16_1.xy + u_xlat16_2.xy;
                                u_xlat10_0.xyz = tex2D(_SubTex, u_xlat16_1.xy).xyz;
                                u_xlat16_1.xyz = u_xlat10_0.xyz + (-_TintColor.xyz);
                                u_xlat16_2.y = (-_ScrollPositionY) * 0.5 + i.vs_TEXCOORD1.y;
                                u_xlat16_2.x = i.vs_TEXCOORD1.x;
                                u_xlat10_0.x = tex2D(_DissolveMap, u_xlat16_2.xy).x;
                                u_xlat16_13 = _LineWidth + _DissolveVal;
                                u_xlat16_13 = u_xlat10_0.x + (-u_xlat16_13);
                                u_xlat16_2.x = u_xlat10_0.x + (-_DissolveVal);
                                u_xlat16_2.x = u_xlat16_2.x + 0.99000001;
                                u_xlat16_2.x = trunc(u_xlat16_2.x);
                                u_xlat16_13 = u_xlat16_13 + 0.99000001;
                                u_xlat16_13 = trunc(u_xlat16_13);
                                u_xlat16_1.xyz = float3(u_xlat16_13, u_xlat16_13, u_xlat16_13) * u_xlat16_1.xyz + _TintColor.xyz;
                                u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
                                u_xlat16_1.xyz = (-u_xlat10_0.xyz) * float3(_Dimmed, _Dimmed, _Dimmed) + u_xlat16_1.xyz;
                                u_xlat16_6.xyz = u_xlat10_0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
                                u_xlat16_1.xyz = u_xlat16_2.xxx * u_xlat16_1.xyz + u_xlat16_6.xyz;
                                u_xlat16_2.xyz = (-u_xlat16_1.xyz) + float3(1.0, 1.0, 1.0);
                                u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
                                u_xlat16_3.xyz = (-_TintColor.xyz) + float3(1.0, 1.0, 1.0);
                                u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + float3(1.0, 1.0, 1.0);
                                u_xlat16_13 = dot(u_xlat16_1.xyz, float3(0.212599993, 0.715200007, 0.0722000003));
                                u_xlat16_1.xyz = u_xlat16_1.xyz * _TintColor.xyz;
                                u_xlat16_1.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
                                u_xlatb0 = u_xlat16_13<0.5;
                                result.xyz = (bool(u_xlatb0)) ? u_xlat16_1.xyz : u_xlat16_2.xyz;
                                result.w = 1.0;
                                return result;
                        }

                        ENDCG
                }
        }
}
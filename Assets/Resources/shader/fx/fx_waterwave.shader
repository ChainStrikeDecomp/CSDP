Shader "UP_FX/waterWave"
{
        Properties
        {
                _TintColor ("Color", Color) = (1,1,1,1)
                _MainTex ("Base (RGB)", 2D) = "white" {}
                _AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
                _PhaseOffset ("PhaseOffset", Range(0, 1)) = 0
                _Speed ("Speed", Range(0, 10)) = 1
                _Depth ("Depth", Range(0, 1)) = 0.2
                _XDrift ("X Drift", Range(0, 2)) = 0.05
                _ZDrift ("Z Drift", Range(0, 2)) = 0.12
                _Scale ("Scale", Range(0.1, 10)) = 1
                _Curve ("Curve", Range(0, 1)) = 1
                _Variation ("WaveVariation", Range(0, 1)) = 0.33
                _Size ("Size", Range(0, 1)) = 1
                _Limited ("Limited", Range(0, 10)) = 0
                _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
                Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                Pass
                {
                        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                        Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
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
                        float4 _MainTex_ST;
                        float4 _AlphaTex_ST;
                        float _PhaseOffset;
                        float _Speed;
                        float _Depth;
                        float _XDrift;
                        float _ZDrift;
                        float _Scale;
                        float _Dimmed;
                        float _Curve;
                        float _Size;
                        float _Limited;
                        float _Variation;
                        float4 u_xlat0;
                        float4 u_xlat16_0;
                        float4 u_xlat1;
                        float4 u_xlat2;
                        float4 u_xlat16_3;
                        float u_xlat4;
                        float u_xlat8;
                        float u_xlat12;
                        sampler2D _MainTex;
                        sampler2D _AlphaTex;
                        float u_xlat10_0;
                        float4 u_xlat10_1;
                        float u_xlat16_2;

                        v2f vert(appdata i)
                        {
                                v2f o;
                                float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
                                float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
                                float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
                                u_xlat0.xy = float2(_PhaseOffset, _PhaseOffset) * float2(6.28000021, 3.52622008);
                                u_xlat0.x = _Time.y * _Speed + u_xlat0.x;
                                u_xlat8 = i.in_POSITION0.y * _Size;
                                u_xlat1.xyz = float3(u_xlat8, u_xlat8, u_xlat8) * unity_ObjectToWorld_t[1].xyz;
                                u_xlat1.xyz = unity_ObjectToWorld_t[0].xyz * i.in_POSITION0.xxx + u_xlat1.xyz;
                                u_xlat1.xyz = unity_ObjectToWorld_t[2].xyz * i.in_POSITION0.zzz + u_xlat1.xyz;
                                u_xlat1.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat1.xyz;
                                u_xlat0.x = u_xlat1.x * _Scale + u_xlat0.x;
                                u_xlat0.x = sin(u_xlat0.x);
                                u_xlat8 = max(u_xlat1.y, _Limited);
                                u_xlat8 = u_xlat8 * _Depth;
                                u_xlat8 = u_xlat8 * _Curve;
                                u_xlat0.x = u_xlat0.x * u_xlat8 + u_xlat1.y;
                                u_xlat12 = _Speed * _Variation;
                                u_xlat4 = _Time.y * u_xlat12 + u_xlat0.y;
                                u_xlat12 = u_xlat1.z * _ZDrift;
                                u_xlat12 = u_xlat1.x * _XDrift + u_xlat12;
                                u_xlat4 = u_xlat12 * _Scale + u_xlat4;
                                u_xlat4 = sin(u_xlat4);
                                u_xlat0.x = u_xlat4 * u_xlat8 + u_xlat0.x;
                                u_xlat0 = u_xlat0.xxxx * unity_WorldToObject_t[1];
                                u_xlat0 = unity_WorldToObject_t[0] * u_xlat1.xxxx + u_xlat0;
                                u_xlat0 = unity_WorldToObject_t[2] * u_xlat1.zzzz + u_xlat0;
                                u_xlat0 = u_xlat0 + unity_WorldToObject_t[3];
                                u_xlat1 = unity_ObjectToWorld_t[1].yyyy * unity_MatrixVP_t[1];
                                u_xlat1 = unity_MatrixVP_t[0] * unity_ObjectToWorld_t[1].xxxx + u_xlat1;
                                u_xlat1 = unity_MatrixVP_t[2] * unity_ObjectToWorld_t[1].zzzz + u_xlat1;
                                u_xlat1 = unity_MatrixVP_t[3] * unity_ObjectToWorld_t[1].wwww + u_xlat1;
                                u_xlat1 = u_xlat0.yyyy * u_xlat1;
                                u_xlat2 = unity_ObjectToWorld_t[0].yyyy * unity_MatrixVP_t[1];
                                u_xlat2 = unity_MatrixVP_t[0] * unity_ObjectToWorld_t[0].xxxx + u_xlat2;
                                u_xlat2 = unity_MatrixVP_t[2] * unity_ObjectToWorld_t[0].zzzz + u_xlat2;
                                u_xlat2 = unity_MatrixVP_t[3] * unity_ObjectToWorld_t[0].wwww + u_xlat2;
                                u_xlat1 = u_xlat2 * u_xlat0.xxxx + u_xlat1;
                                u_xlat2 = unity_ObjectToWorld_t[2].yyyy * unity_MatrixVP_t[1];
                                u_xlat2 = unity_MatrixVP_t[0] * unity_ObjectToWorld_t[2].xxxx + u_xlat2;
                                u_xlat2 = unity_MatrixVP_t[2] * unity_ObjectToWorld_t[2].zzzz + u_xlat2;
                                u_xlat2 = unity_MatrixVP_t[3] * unity_ObjectToWorld_t[2].wwww + u_xlat2;
                                u_xlat1 = u_xlat2 * u_xlat0.zzzz + u_xlat1;
                                u_xlat2 = unity_ObjectToWorld_t[3].yyyy * unity_MatrixVP_t[1];
                                u_xlat2 = unity_MatrixVP_t[0] * unity_ObjectToWorld_t[3].xxxx + u_xlat2;
                                u_xlat2 = unity_MatrixVP_t[2] * unity_ObjectToWorld_t[3].zzzz + u_xlat2;
                                u_xlat2 = unity_MatrixVP_t[3] * unity_ObjectToWorld_t[3].wwww + u_xlat2;
                                o.vs_POSITION = u_xlat2 * u_xlat0.wwww + u_xlat1;
                                u_xlat16_0 = i.in_COLOR0 * _TintColor;
                                u_xlat16_3.x = _Dimmed;
                                u_xlat16_3.w = 1.0;
                                o.vs_COLOR0 = u_xlat16_0 * u_xlat16_3.xxxw;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                                o.vs_TEXCOORD1.xy = i.in_TEXCOORD0.xy * _AlphaTex_ST.xy + _AlphaTex_ST.zw;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0 = tex2D(_AlphaTex, i.vs_TEXCOORD1.xy).x;
                                u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
                                u_xlat1 = u_xlat10_1 * _TintColor;
                                u_xlat16_2 = u_xlat10_0 * u_xlat1.w;
                                result.xyz = u_xlat1.xyz * i.vs_COLOR0.xyz;
                                result.w = u_xlat16_2 * i.vs_COLOR0.w;
                                return result;
                        }

                        ENDCG
                }
        }
}
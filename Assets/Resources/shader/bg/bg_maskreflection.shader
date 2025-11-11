Shader "UP/01_Bg_maskReflection"
{
        Properties
        {
                _TintColor ("Tint Color", Color) = (1,1,1,1)
                _ReflectionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
                _DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
                _DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
                _MainTex ("Base (RGB)", 2D) = "white" {}
                _Reflection ("Reflection", 2D) = "bump" {}
                _AlphaTex ("Alpha (R)", 2D) = "white" {}
                _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
                Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent" "RenderType" = "Opaque" }
                Pass
                {
                        Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent" "RenderType" = "Opaque" }
                        Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
                        ZWrite Off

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
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 _MainTex_ST;
                        float4 _Reflection_ST;
                        float _DispScrollSpeedY;
                        float _DispScrollSpeedX;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float2 u_xlat4;
                        bool u_xlatb4;
                        float _ReflectionIntensity;
                        float _Dimmed;
                        float4 _TintColor;
                        sampler2D _Reflection;
                        sampler2D _MainTex;
                        sampler2D _AlphaTex;
                        float3 u_xlat10_0;
                        float3 u_xlat16_1;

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
                                u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
                                //u_xlatb4.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
                                bool u_xlatb4_x = u_xlat1.x >= -u_xlat1.x;
                                bool u_xlatb4_y = u_xlat1.y >= -u_xlat1.y;
                                u_xlat4.x = (u_xlatb4_x) ? float(1.0) : float(-1.0);
                                u_xlat4.y = (u_xlatb4_y) ? float(1.0) : float(-1.0);
                                u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
                                u_xlat0.xy = frac(u_xlat0.xy);
                                u_xlat1.xy = i.in_TEXCOORD0.xy * _Reflection_ST.xy + _Reflection_ST.zw;
                                o.vs_TEXCOORD1.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0.xy = tex2D(_Reflection, i.vs_TEXCOORD1.xy).xy;
                                u_xlat16_1.x = _ReflectionIntensity * 0.200000003;
                                u_xlat0.xy = u_xlat10_0.xy * u_xlat16_1.xx + i.vs_TEXCOORD0.xy;
                                u_xlat10_0.xyz = tex2D(_MainTex, u_xlat0.xy).xyz;
                                u_xlat16_1.xyz = u_xlat10_0.xyz * float3(float3(_Dimmed, _Dimmed, _Dimmed));
                                result.xyz = u_xlat16_1.xyz * _TintColor.xyz;
                                u_xlat10_0.x = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
                                result.w = u_xlat10_0.x * _TintColor.w;
                                return result;
                        }

                        ENDCG
                }
        }
}
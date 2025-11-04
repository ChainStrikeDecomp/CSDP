Shader "UP/01_Bg_waterReflection"
{
        Properties
        {
                _ReflectionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
                _ReflectionIntensity ("Refraction Intensity", Float) = 0.1
                _DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
                _DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
                _LightIntensity ("LightMap Intensity", Range(0, 1)) = 0.1
                _Color ("LightMap Color", Color) = (1,1,1,1)
                _MainTex ("Main Texture", 2D) = "white" {}
                _SubTex ("Reflection Texture (RGB)", 2D) = "white" {}
                _Reflection ("Reflection bump Texture", 2D) = "bump" {}
                _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
                Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
                Pass
                {
                        Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }
                        Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha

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
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float _DispScrollSpeedY;
                        float _DispScrollSpeedX;
                        float4 _SubTex_ST;
                        float4 _Reflection_ST;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float2 u_xlat16_2;
                        float2 u_xlat6;
                        bool2 u_xlatb6;
                        float _ReflectionIntensity;
                        float4 _Color;
                        float _LightIntensity;
                        float _Dimmed;
                        sampler2D _Reflection;
                        sampler2D _SubTex;
                        sampler2D _MainTex;
                        float4 u_xlat10_0;
                        float4 u_xlat10_1;
                        float u_xlat4;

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
                                //u_xlatb6 = greaterThanEqual(u_xlat0.xy, (-u_xlat0.xy)).xy;
                                bool u_xlatb6_00 = u_xlat0.x >= -u_xlat0.x;
                                bool u_xlatb6_01 = u_xlat0.y >= -u_xlat0.y;
                                u_xlat6.x = (u_xlatb6_00) ? float(1.0) : float(-1.0);
                                u_xlat6.y = (u_xlatb6_01) ? float(1.0) : float(-1.0);
                                u_xlat0.xy = u_xlat6.xy * u_xlat0.xy;
                                u_xlat0.xy = frac(u_xlat0.xy);
                                u_xlat16_2.xy = i.in_TEXCOORD0.xy * _Reflection_ST.xy + _Reflection_ST.zw;
                                u_xlat0.xy = u_xlat6.xy * u_xlat0.xy + u_xlat16_2.xy;
                                o.vs_TEXCOORD1.xy = u_xlat0.xy;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
                                o.vs_TEXCOORD2.xy = i.in_TEXCOORD0.xy * _SubTex_ST.xy + _SubTex_ST.zw;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0.xy = tex2D(_Reflection, i.vs_TEXCOORD1.xy).xy;
                                u_xlat4 = _ReflectionIntensity * 0.200000003;
                                u_xlat0.xy = u_xlat10_0.xy * float2(u_xlat4.xx) + i.vs_TEXCOORD2.xy;
                                u_xlat10_0 = tex2D(_SubTex, u_xlat0.xy);
                                u_xlat0 = u_xlat10_0 * float4(_LightIntensity.xxxx);
                                u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
                                u_xlat0 = u_xlat0 * _Color + u_xlat10_1;
                                result = u_xlat0 * float4(_Dimmed.xxxx);
                                return result;
                        }

                        ENDCG
                }
        }
}
Shader "UP/01_Bg_AlphaUvReflection"
{
        Properties
        {
                _TintColor ("Tint Color", Color) = (1,1,1,1)
                _UvTex ("UV (RGB)", 2D) = "white" {}
                _AlphaTex ("Alpha (R)", 2D) = "white" {}
                _XScrollSpeed ("X Scroll Speed", Float) = 1
                _YScrollSpeed ("Y Scroll Speed", Float) = 1
                _Reflection ("Reflection bump Texture", 2D) = "bump" {}
                _ReflectionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
                _DispScrollSpeedX ("Refraction X Scroll Speed", Float) = 0
                _DispScrollSpeedY ("Refraction Y Scroll Speed", Float) = 0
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

                        float4 _TintColor;
                        float _XScrollSpeed;
                        float _YScrollSpeed;
                        float _DispScrollSpeedX;
                        float _DispScrollSpeedY;
                        float _Dimmed;
                        float4 _UvTex_ST;
                        float4 _Reflection_ST;
                        float4 u_xlat0;
                        float4 u_xlat16_0;
                        float4 u_xlat1;
                        float4 u_xlat2;
                        bool u_xlatb2;
                        float _ReflectionIntensity;
                        sampler2D _Reflection;
                        sampler2D _UvTex;
                        sampler2D _AlphaTex;
                        float2 u_xlat10_0;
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
                                u_xlat0.xy = i.in_TEXCOORD0.xy * _UvTex_ST.xy + _UvTex_ST.zw;
                                u_xlat1 = _Time.yyyy * float4(_XScrollSpeed, _YScrollSpeed, _DispScrollSpeedX, _DispScrollSpeedY);
                                //u_xlatb2 = greaterThanEqual(u_xlat1, (-u_xlat1));
                                bool u_xlatb2_x = u_xlat1.x >= -u_xlat1.x;
                                bool u_xlatb2_y = u_xlat1.y >= -u_xlat1.y;
                                bool u_xlatb2_z = u_xlat1.z >= -u_xlat1.z;
                                bool u_xlatb2_w = u_xlat1.w >= -u_xlat1.w;
                                u_xlat2.x = (u_xlatb2_x) ? float(1.0) : float(-1.0);
                                u_xlat2.y = (u_xlatb2_y) ? float(1.0) : float(-1.0);
                                u_xlat2.z = (u_xlatb2_z) ? float(1.0) : float(-1.0);
                                u_xlat2.w = (u_xlatb2_w) ? float(1.0) : float(-1.0);
                                u_xlat1 = u_xlat1 * u_xlat2;
                                u_xlat1 = frac(u_xlat1);
                                o.vs_TEXCOORD0.xy = u_xlat2.xy * u_xlat1.xy + u_xlat0.xy;
                                u_xlat0.xy = i.in_TEXCOORD0.xy * _Reflection_ST.xy + _Reflection_ST.zw;
                                o.vs_TEXCOORD1.xy = u_xlat2.zw * u_xlat1.zw + u_xlat0.xy;
                                u_xlat16_0 = i.in_COLOR0 * _TintColor;
                                o.vs_COLOR0 = u_xlat16_0 * float4(float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed));
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0.xy = tex2D(_Reflection, i.vs_TEXCOORD1.xy).xy;
                                u_xlat16_1 = _ReflectionIntensity * 0.200000003;
                                u_xlat0.xy = u_xlat10_0.xy * float2(u_xlat16_1.xx) + i.vs_TEXCOORD0.xy;
                                u_xlat1.xyz = tex2D(_UvTex, u_xlat0.xy).xyz;
                                u_xlat1.w = tex2D(_AlphaTex, u_xlat0.xy).x;
                                result = u_xlat1 * i.vs_COLOR0;
                                return result;
                        }

                        ENDCG
                }
        }
}
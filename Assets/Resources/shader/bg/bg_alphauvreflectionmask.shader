Shader "UP/01_Bg_AlphaUvReflectionMask"
{
        Properties
        {
                _TintColor ("Tint Color", Color) = (1,1,1,1)
                _MainTex ("Diffuse Texture (RGBA)", 2D) = "white" {}
                _AlphaTex ("Alpha (R)", 2D) = "white" {}
                _AlphaMask ("Alpha mask (A)", 2D) = "white" {}
                _MaskIntensity ("Mask Intensity", Range(0, 1)) = 0
                _XScrollSpeed ("X Scroll Speed", Float) = 1
                _YScrollSpeed ("Y Scroll Speed", Float) = 1
                _Reflection ("Reflection bump Texture", 2D) = "bump" {}
                _ReflectionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
                _DispScrollSpeedX ("Refraction X Scroll Speed", Float) = 0
                _DispScrollSpeedY ("Refraction Y Scroll Speed", Float) = 0
        }
        SubShader
        {
                Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                Pass
                {
                        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                        Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha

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
                                float2 vs_TEXCOORD2 : TEXCOORD2;
                                float4 vs_COLOR0 : COLOR0;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 _TintColor;
                        float _XScrollSpeed;
                        float _YScrollSpeed;
                        float _DispScrollSpeedX;
                        float _DispScrollSpeedY;
                        float4 _MainTex_ST;
                        float4 _Reflection_ST;
                        float4 _AlphaMask_ST;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float3 u_xlat2;
                        bool u_xlatb2;
                        float u_xlat3;
                        float u_xlatb3;
                        float2 u_xlat6;
                        float _MaskIntensity;
                        float _ReflectionIntensity;
                        sampler2D _Reflection;
                        sampler2D _MainTex;
                        sampler2D _AlphaTex;
                        sampler2D _AlphaMask;
                        float2 u_xlat10_0;
                        float u_xlat16_1;
                        float4 u_xlat10_1;
                        float u_xlat16_2;
                        float u_xlat10_6;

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
                                u_xlat0.x = _Time.y * _DispScrollSpeedY;
                                u_xlatb3 = u_xlat0.x>=(-u_xlat0.x);
                                u_xlat3 = (u_xlatb3) ? 1.0 : -1.0;
                                u_xlat0.x = u_xlat3 * u_xlat0.x;
                                u_xlat0.x = frac(u_xlat0.x);
                                u_xlat6.y = u_xlat0.x * u_xlat3;
                                u_xlat1.xyz = _Time.yyy * float3(_XScrollSpeed, _YScrollSpeed, _DispScrollSpeedX);
                                //u_xlatb2.xyz = greaterThanEqual(u_xlat1.xyzx, (-u_xlat1.xyzx)).xyz;
                                bool u_xlatb2_x = u_xlat1.x >= -u_xlat1.x;
                                bool u_xlatb2_y = u_xlat1.y >= -u_xlat1.y;
                                bool u_xlatb2_z = u_xlat1.z >= -u_xlat1.z;
                                u_xlat2.x = (u_xlatb2_x) ? float(1.0) : float(-1.0);
                                u_xlat2.y = (u_xlatb2_y) ? float(1.0) : float(-1.0);
                                u_xlat2.z = (u_xlatb2_z) ? float(1.0) : float(-1.0);
                                u_xlat1.xyz = u_xlat1.xyz * u_xlat2.xyz;
                                u_xlat1.xyz = frac(u_xlat1.xyz);
                                u_xlat6.x = u_xlat1.z * u_xlat2.z;
                                u_xlat0.xy = i.in_TEXCOORD0.xy * _Reflection_ST.xy + _Reflection_ST.zw;
                                o.vs_TEXCOORD1.xy = u_xlat6.xy + u_xlat0.xy;
                                u_xlat0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                                o.vs_TEXCOORD0.xy = u_xlat2.xy * u_xlat1.xy + u_xlat0.xy;
                                o.vs_TEXCOORD2.xy = i.in_TEXCOORD0.xy * _AlphaMask_ST.xy + _AlphaMask_ST.zw;
                                o.vs_COLOR0 = i.in_COLOR0 * _TintColor;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0.xy = tex2D(_Reflection, i.vs_TEXCOORD1.xy).xy;
                                u_xlat16_1 = _ReflectionIntensity * 0.200000003;
                                u_xlat0.xy = u_xlat10_0.xy * float2(u_xlat16_1.xx) + i.vs_TEXCOORD0.xy;
                                u_xlat10_6 = tex2D(_AlphaTex, u_xlat0.xy).x;
                                u_xlat10_1 = tex2D(_MainTex, u_xlat0.xy);
                                u_xlat16_2 = u_xlat10_6 * u_xlat10_1.w;
                                result.xyz = u_xlat10_1.xyz * i.vs_COLOR0.xyz;
                                u_xlat10_0.x = tex2D(_AlphaMask, i.vs_TEXCOORD2.xy).x;
                                u_xlat0.x = u_xlat10_0.x + _MaskIntensity;
                                u_xlat16_2 = u_xlat0.x * u_xlat16_2;
                                result.w = u_xlat16_2 * i.vs_COLOR0.w;
                                return result;
                        }

                        ENDCG
                }
        }
}
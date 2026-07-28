// Upgrade NOTE: commented out 'float4 unity_LightmapST', a built-in variable
// Upgrade NOTE: commented out 'sampler2D unity_Lightmap', a built-in variable
// Upgrade NOTE: replaced tex2D unity_Lightmap with UNITY_SAMPLE_TEX2D

Shader "UP/01_Bg_tileAlphaWaterReflection"
{
        Properties
        {
                _ReflectionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
                _ReflectionIntensity ("Refraction Intensity", Float) = 1
                _DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
                _DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
                _LightIntensity ("LightMap Intensity", Range(0, 1)) = 0.1
                _Color ("LightMap Color", Color) = (1,1,1,1)
                _MainTex ("Main Texture", 2D) = "white" {}
                _AlphaTex ("Alpha Texture", 2D) = "white" {}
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

                        CGPROGRAM
                        #pragma vertex vert
                        #pragma fragment frag

                        #include "UnityCG.cginc"

                        struct appdata
                        {
                                float4 in_POSITION0 : POSITION;
                                float2 in_TEXCOORD0 : TEXCOORD0;
                                float2 in_TEXCOORD1 : TEXCOORD1;
                        };

                        struct v2f
                        {
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float2 vs_TEXCOORD1 : TEXCOORD1;
                                float2 vs_TEXCOORD2 : TEXCOORD2;
                                float2 vs_TEXCOORD3 : TEXCOORD3;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        // float4 unity_LightmapST;
                        float4 _Reflection_ST;
                        float _DispScrollSpeedY;
                        float _DispScrollSpeedX;
                        float4 _SubTex_ST;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float2 u_xlat4;
                        bool u_xlatb4;
                        float _ReflectionIntensity;
                        float4 _Color;
                        float _LightIntensity;
                        float _Dimmed;
                        sampler2D _Reflection;
                        sampler2D _SubTex;
                        sampler2D _MainTex;
                        // sampler2D unity_Lightmap;
                        float3 u_xlat0_3;
                        float3 u_xlat10_0;
                        float3 u_xlat16_1;
                        float3 u_xlat10_1;
                        float3 u_xlat16_2;
                        float u_xlat6;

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
                                u_xlat0.xy = i.in_TEXCOORD1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                                o.vs_TEXCOORD1.xy = u_xlat0.xy;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
                                u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
                                bool2 u_xlatb4 = u_xlat0.xy >= -u_xlat0.xy;
                                u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
                                u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
                                u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
                                u_xlat0.xy = frac(u_xlat0.xy);
                                u_xlat1.xy = i.in_TEXCOORD0.xy * _Reflection_ST.xy + _Reflection_ST.zw;
                                u_xlat0.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
                                o.vs_TEXCOORD2.xy = u_xlat0.xy;
                                o.vs_TEXCOORD3.xy = i.in_TEXCOORD0.xy * _SubTex_ST.xy + _SubTex_ST.zw;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0.xy = tex2D(_Reflection, i.vs_TEXCOORD2.xy).xy;
                                u_xlat6 = _ReflectionIntensity * 0.200000003;
                                u_xlat0_3.xy = u_xlat10_0.xy * float2(u_xlat6, u_xlat6) + i.vs_TEXCOORD3.xy;
                                u_xlat10_0.xyz = tex2D(_SubTex, u_xlat0_3.xy).xyz;
                                u_xlat0_3.xyz = u_xlat10_0.xyz * float3(_LightIntensity, _LightIntensity, _LightIntensity);
                                u_xlat10_1.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
                                u_xlat0_3.xyz = u_xlat0_3.xyz * _Color.xyz + u_xlat10_1.xyz;
                                u_xlat16_1.xyz = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.vs_TEXCOORD1.xy).xyz;
                                u_xlat16_2.xyz = u_xlat16_1.xyz * unity_Lightmap_HDR.xxx;
                                u_xlat16_2.xyz = u_xlat0_3.xyz * u_xlat16_2.xyz;
                                result.xyz = u_xlat16_2.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
                                result.w = 1.0;
                                return result;
                        }

                        ENDCG
                }
                Pass
                {
                        Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }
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
                                float2 in_TEXCOORD1 : TEXCOORD1;
                        };

                        struct v2f
                        {
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float2 vs_TEXCOORD1 : TEXCOORD1;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        // float4 unity_LightmapST;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float _Dimmed;
                        sampler2D _MainTex;
                        sampler2D _AlphaTex;
                        // sampler2D unity_Lightmap;
                        float3 u_xlat16_0;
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
                                u_xlat0.xy = i.in_TEXCOORD1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                                o.vs_TEXCOORD1.xy = u_xlat0.xy;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat16_0.xyz = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.vs_TEXCOORD1.xy).xyz;
                                u_xlat16_1.xyz = u_xlat16_0.xyz * unity_Lightmap_HDR.xxx;
                                u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
                                u_xlat16_1.xyz = u_xlat16_1.xyz * u_xlat10_0.xyz;
                                result.xyz = u_xlat16_1.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
                                u_xlat10_0.x = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
                                result.w = u_xlat10_0.x;
                                return result;
                        }

                        ENDCG
                }
        }
}
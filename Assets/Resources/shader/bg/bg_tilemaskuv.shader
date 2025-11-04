// Upgrade NOTE: commented out 'float4 unity_LightmapST', a built-in variable
// Upgrade NOTE: commented out 'sampler2D unity_Lightmap', a built-in variable
// Upgrade NOTE: replaced tex2D unity_Lightmap with UNITY_SAMPLE_TEX2D

Shader "UP/01_Bg_tileMaskUv"
{
        Properties
        {
                _MainTex ("Base (RGB)", 2D) = "white" {}
                _AlphaTex ("Alpha (R)", 2D) = "white" {}
                _UvTex ("UV (RGB)", 2D) = "white" {}
                _TintColor ("Tint Color", Color) = (1,1,1,1)
                _ColorStrength ("Color strength", Float) = 1
                _XScrollSpeed ("X Scroll Speed", Float) = 1
                _YScrollSpeed ("Y Scroll Speed", Float) = 1
                _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
                Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry-10" "RenderType" = "Opaque" }
                Pass
                {
                        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry-10" "RenderType" = "Opaque" }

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
                                float4 vs_COLOR0 : COLOR0;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 _TintColor;
                        float _XScrollSpeed;
                        float _YScrollSpeed;
                        float4 _UvTex_ST;
                        float _Dimmed;
                        float4 u_xlat0;
                        float4 u_xlat16_0;
                        float4 u_xlat1;
                        float2 u_xlat4;
                        bool u_xlatb4;
                        float _ColorStrength;
                        sampler2D _UvTex;
                        float3 u_xlat10_0;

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
                                u_xlat0.xy = _Time.yy * float2(_XScrollSpeed, _YScrollSpeed);
                                //u_xlatb4.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
                                bool u_xlatb4_x = u_xlat0.x >= -u_xlat0.x;
                                bool u_xlatb4_y = u_xlat0.y >= -u_xlat0.y;
                                u_xlat4.x = (u_xlatb4_x) ? float(1.0) : float(-1.0);
                                u_xlat4.y = (u_xlatb4_y) ? float(1.0) : float(-1.0);
                                u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
                                u_xlat0.xy = frac(u_xlat0.xy);
                                u_xlat1.xy = i.in_TEXCOORD0.xy * _UvTex_ST.xy + _UvTex_ST.zw;
                                u_xlat0.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
                                o.vs_TEXCOORD0.xy = u_xlat0.xy;
                                u_xlat16_0 = i.in_COLOR0 * _TintColor;
                                o.vs_COLOR0 = u_xlat16_0 * float4(float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed));
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0.xyz = tex2D(_UvTex, i.vs_TEXCOORD0.xy).xyz;
                                u_xlat1.xyz = i.vs_COLOR0.xyz + i.vs_COLOR0.xyz;
                                u_xlat0.xyz = u_xlat10_0.xyz * u_xlat1.xyz;
                                u_xlat0.xyz = u_xlat0.xyz * float3(_ColorStrength.xxx);
                                result.xyz = u_xlat0.xyz;
                                result.w = 1.0;
                                return result;
                        }

                        ENDCG
                }
                Pass
                {
                        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry-10" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }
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
                        float4 phase0_Output0_1;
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
                                u_xlat0.zw = i.in_TEXCOORD1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                                u_xlat0.xy = i.in_TEXCOORD0.xy;
                                phase0_Output0_1 = u_xlat0;
                                o.vs_TEXCOORD0 = phase0_Output0_1.xy;
                                o.vs_TEXCOORD1 = phase0_Output0_1.zw;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat16_0.xyz = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.vs_TEXCOORD1.xy).xyz;
                                u_xlat16_1.xyz = u_xlat16_0.xyz * unity_Lightmap_HDR.xxx;
                                u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
                                u_xlat16_1.xyz = u_xlat16_1.xyz * u_xlat10_0.xyz;
                                result.xyz = u_xlat16_1.xyz * float3(_Dimmed.xxx);
                                u_xlat10_0.x = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
                                result.w = u_xlat10_0.x;
                                return result;
                        }

                        ENDCG
                }
        }
}
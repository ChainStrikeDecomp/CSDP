Shader "UP/02_Char_Story_AlphaRefection"
{
        Properties
        {
                _MainTex ("Base Texture (RGBA)", 2D) = "white" {}
                _AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
                _AplhaBlend ("Alpha Blend", Range(0, 1)) = 1
                _Cutoff ("Cutoff", Range(0, 1)) = 0.7
                _Refraction ("Refraction", 2D) = "bump" {}
                _RefractionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
                _RefractionIntensity ("Refraction Intensity", Float) = 0.1
                _DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
                _DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
        }
        SubShader
        {
                LOD 1000
                Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                Pass
                {
                        LOD 1000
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
                        };

                        struct v2f
                        {
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float2 vs_TEXCOORD1 : TEXCOORD1;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float _DispScrollSpeedX;
                        float _DispScrollSpeedY;
                        float4 _MainTex_ST;
                        float4 _Refraction_ST;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float u_xlat2;
                        float u_xlatb2;
                        float2 u_xlat4;
                        float _Cutoff;
                        float _AplhaBlend;
                        float _RefractionIntensity;
                        sampler2D _Refraction;
                        sampler2D _MainTex;
                        sampler2D _AlphaTex;
                        float2 u_xlat10_0;
                        float u_xlatb0;
                        float u_xlat16_1;
                        float4 u_xlat10_1;
                        float u_xlat16_2;
                        float u_xlat16_5;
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
                                u_xlat0.x = _Time.y * _DispScrollSpeedX;
                                u_xlatb2 = u_xlat0.x>=(-u_xlat0.x);
                                u_xlat2 = (u_xlatb2) ? 1.0 : -1.0;
                                u_xlat0.x = u_xlat2 * u_xlat0.x;
                                u_xlat0.x = frac(u_xlat0.x);
                                u_xlat4.x = u_xlat0.x * u_xlat2;
                                u_xlat0.x = _Time.y * _DispScrollSpeedY;
                                u_xlatb2 = u_xlat0.x>=(-u_xlat0.x);
                                u_xlat2 = (u_xlatb2) ? 1.0 : -1.0;
                                u_xlat0.x = u_xlat2 * u_xlat0.x;
                                u_xlat0.x = frac(u_xlat0.x);
                                u_xlat4.y = u_xlat0.x * u_xlat2;
                                u_xlat0.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
                                o.vs_TEXCOORD1.xy = u_xlat4.xy + u_xlat0.xy;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0.xy = tex2D(_Refraction, i.vs_TEXCOORD1.xy).xy;
                                u_xlat16_1 = _RefractionIntensity * 0.200000003;
                                u_xlat0.xy = u_xlat10_0.xy * float2(u_xlat16_1.xx) + i.vs_TEXCOORD0.xy;
                                u_xlat10_6 = tex2D(_AlphaTex, u_xlat0.xy).x;
                                u_xlat10_1 = tex2D(_MainTex, u_xlat0.xy);
                                u_xlat16_2 = u_xlat10_1.w * u_xlat10_6 + (-_Cutoff);
                                u_xlat16_5 = u_xlat10_6 * u_xlat10_1.w;
                                result.xyz = u_xlat10_1.xyz;
                                result.w = u_xlat16_5 * _AplhaBlend;
                                u_xlatb0 = u_xlat16_2<0.0;
                                if(((int(u_xlatb0) * -1))!=0){discard;}
                                return result;
                        }

                        ENDCG
                }
        }
        SubShader
        {
                LOD 990
                Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                Pass
                {
                        LOD 990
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
                        };

                        struct v2f
                        {
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float2 vs_TEXCOORD1 : TEXCOORD1;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float _DispScrollSpeedX;
                        float _DispScrollSpeedY;
                        float4 _MainTex_ST;
                        float4 _Refraction_ST;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float u_xlat2;
                        float u_xlatb2;
                        float2 u_xlat4;
                        float _Cutoff;
                        float _AplhaBlend;
                        float _RefractionIntensity;
                        sampler2D _Refraction;
                        sampler2D _MainTex;
                        sampler2D _AlphaTex;
                        float2 u_xlat10_0;
                        float u_xlatb0;
                        float u_xlat16_1;
                        float4 u_xlat10_1;
                        float u_xlat16_2;
                        float u_xlat16_5;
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
                                u_xlat0.x = _Time.y * _DispScrollSpeedX;
                                u_xlatb2 = u_xlat0.x>=(-u_xlat0.x);
                                u_xlat2 = (u_xlatb2) ? 1.0 : -1.0;
                                u_xlat0.x = u_xlat2 * u_xlat0.x;
                                u_xlat0.x = frac(u_xlat0.x);
                                u_xlat4.x = u_xlat0.x * u_xlat2;
                                u_xlat0.x = _Time.y * _DispScrollSpeedY;
                                u_xlatb2 = u_xlat0.x>=(-u_xlat0.x);
                                u_xlat2 = (u_xlatb2) ? 1.0 : -1.0;
                                u_xlat0.x = u_xlat2 * u_xlat0.x;
                                u_xlat0.x = frac(u_xlat0.x);
                                u_xlat4.y = u_xlat0.x * u_xlat2;
                                u_xlat0.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
                                o.vs_TEXCOORD1.xy = u_xlat4.xy + u_xlat0.xy;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0.xy = tex2D(_Refraction, i.vs_TEXCOORD1.xy).xy;
                                u_xlat16_1 = _RefractionIntensity * 0.200000003;
                                u_xlat0.xy = u_xlat10_0.xy * float2(u_xlat16_1.xx) + i.vs_TEXCOORD0.xy;
                                u_xlat10_6 = tex2D(_AlphaTex, u_xlat0.xy).x;
                                u_xlat10_1 = tex2D(_MainTex, u_xlat0.xy);
                                u_xlat16_2 = u_xlat10_1.w * u_xlat10_6 + (-_Cutoff);
                                u_xlat16_5 = u_xlat10_6 * u_xlat10_1.w;
                                result.xyz = u_xlat10_1.xyz;
                                result.w = u_xlat16_5 * _AplhaBlend;
                                u_xlatb0 = u_xlat16_2<0.0;
                                if(((int(u_xlatb0) * -1))!=0){discard;}
                                return result;
                        }

                        ENDCG
                }
        }
}
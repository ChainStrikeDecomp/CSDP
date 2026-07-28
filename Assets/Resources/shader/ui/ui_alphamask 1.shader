Shader "UP/03_UI_AlphaMask 1"
{
        Properties
        {
                _MainTex ("Base (RGB), Alpha (A)", 2D) = "white" {}
                _MaskTex ("MaskTexture", 2D) = "white" {}
        }
        SubShader
        {
                LOD 200
                Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                Pass
                {
                        LOD 200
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
                                float2 in_TEXCOORD1 : TEXCOORD1;
                                float4 in_COLOR0 : COLOR0;
                        };

                        struct v2f
                        {
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float2 vs_TEXCOORD1 : TEXCOORD1;
                                float4 vs_COLOR0 : COLOR0;
                                float2 vs_TEXCOORD2 : TEXCOORD2;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 _MainTex_ST;
                        float4 _MaskTex_ST;
                        float4 _ClipRange0;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float2 _ClipArgs0;
                        sampler2D _MainTex;
                        sampler2D _MaskTex;
                        float2 u_xlat0_2;
                        float4 u_xlat16_1;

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
                                o.vs_TEXCOORD1.xy = i.in_TEXCOORD1.xy * _MaskTex_ST.xy + _MaskTex_ST.zw;
                                o.vs_COLOR0 = i.in_COLOR0;
                                o.vs_TEXCOORD2.xy = i.in_POSITION0.xy * _ClipRange0.zw + _ClipRange0.xy;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat0_2.xy = -abs(i.vs_TEXCOORD2.xy) + float2(1.0, 1.0);
                                u_xlat0_2.xy = u_xlat0_2.xy * _ClipArgs0.xy;
                                u_xlat0_2.x = min(u_xlat0_2.y, u_xlat0_2.x);
                                u_xlat0_2.x = clamp(u_xlat0_2.x, 0.0, 1.0);
                                u_xlat1.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
                                u_xlat1.w = tex2D(_MaskTex, i.vs_TEXCOORD1.xy).x;
                                u_xlat16_1 = u_xlat1 * i.vs_COLOR0;
                                u_xlat0_2.x = u_xlat0_2.x * u_xlat16_1.w;
                                result.xyz = u_xlat16_1.xyz;
                                result.w = u_xlat0_2.x;
                                return result;
                        }

                        ENDCG
                }
        }
}
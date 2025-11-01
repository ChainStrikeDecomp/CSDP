Shader "UP_FX/blur"
{
        Properties
        {
                _blurSizeXY ("BlurSizeXY", Range(0, 10)) = 0
                _RenderTex ("RendexTex", 2D) = "" {}
        }
        SubShader
        {
                Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                Pass
                {
                        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }

                        CGPROGRAM
                        #pragma vertex vert
                        #pragma fragment frag

                        #include "UnityCG.cginc"

                        struct appdata
                        {
                                float4 in_POSITION0 : POSITION;
                        };

                        struct v2f
                        {
                                float4 vs_TEXCOORD0 : TEXCOORD0;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 u_xlat0;
                        float4 u_xlat1;
                        float _blurSizeXY;
                        sampler2D _RenderTex;
                        float4 u_xlat10_0;
                        float4 u_xlat10_1;
                        float4 u_xlat2;
                        float4 u_xlat10_2;
                        float4 u_xlat10_3;
                        float4 u_xlat4;
                        float4 u_xlat10_4;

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
                                u_xlat0 = unity_MatrixVP_t[3] * u_xlat0.wwww + u_xlat1;
                                o.vs_POSITION = u_xlat0;
                                o.vs_TEXCOORD0 = u_xlat0;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat0.xy = i.vs_TEXCOORD0.xy / i.vs_TEXCOORD0.ww;
                                u_xlat0.xy = u_xlat0.xy + float2(1.0, 1.0);
                                u_xlat1 = float4(_blurSizeXY, _blurSizeXY, _blurSizeXY, _blurSizeXY) * float4(0.00150000001, 0.00150000001, 0.00250000018, 0.00250000018);
                                u_xlat2 = u_xlat0.xxyy * float4(0.5, 0.5, 0.5, 0.5) + (-u_xlat1.ywwy);
                                u_xlat1 = u_xlat0.yxxy * float4(0.5, 0.5, 0.5, 0.5) + u_xlat1;
                                u_xlat0.xy = u_xlat0.xy * float2(0.5, 0.5);
                                u_xlat10_0 = tex2D(_RenderTex, u_xlat0.xy);
                                u_xlat10_3 = tex2D(_RenderTex, u_xlat2.yz);
                                u_xlat2.yz = u_xlat1.xy;
                                u_xlat10_1 = tex2D(_RenderTex, u_xlat1.zw);
                                u_xlat10_4 = tex2D(_RenderTex, u_xlat2.zw);
                                u_xlat10_2 = tex2D(_RenderTex, u_xlat2.xy);
                                u_xlat4 = u_xlat10_4 * float4(0.0900000036, 0.0900000036, 0.0900000036, 0.0900000036);
                                u_xlat2 = u_xlat10_2 * float4(0.0900000036, 0.0900000036, 0.0900000036, 0.0900000036) + u_xlat4;
                                u_xlat2 = u_xlat10_3 * float4(0.0250000004, 0.0250000004, 0.0250000004, 0.0250000004) + u_xlat2;
                                u_xlat0 = u_xlat10_0 * float4(0.159999996, 0.159999996, 0.159999996, 0.159999996) + u_xlat2;
                                u_xlat0 = u_xlat10_1 * float4(0.150000006, 0.150000006, 0.150000006, 0.150000006) + u_xlat0;
                                result = u_xlat0 + u_xlat0;
                                return result;
                        }

                        ENDCG
                }
        }
}
Shader "UP/01_BG_StageMaskcolor"
{
        Properties
        {
                _TintColor ("Tint Color", Color) = (1,1,1,1)
                _OverlayColor ("Overlay Color", Color) = (0.5,0.5,0.5,1)
                _MainTex ("Diffuse Texture", 2D) = "white" {}
                _AlphaColor ("Mask Overlay Color", Color) = (0.5,0.5,0.5,1)
                _AlphaTex ("Mask Texture (Gray)", 2D) = "white" {}
                _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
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
                                float3 in_NORMAL0 : NORMAL0;
                                float2 in_TEXCOORD0 : TEXCOORD0;
                        };

                        struct v2f
                        {
                                float4 vs_TEXCOORD0 : TEXCOORD0;
                                float3 vs_TEXCOORD1 : TEXCOORD1;
                                float3 vs_TEXCOORD2 : TEXCOORD2;
                                float2 vs_TEXCOORD3 : TEXCOORD3;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 ImmCB_0_0_0[4];
                        float4 _TintColor;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float4 u_xlat2;
                        float3 u_xlat3;
                        float u_xlat16_4;
                        float3 u_xlat5;
                        float u_xlat19;
                        int u_xlati19;
                        float u_xlat20;
                        float u_xlatb20;
                        float u_xlat21;
                        float4 _LightColor0;
                        float4 _OverlayColor;
                        float4 _AlphaColor;
                        float _Dimmed;
                        sampler2D _AlphaTex;
                        sampler2D _MainTex;
                        float4 u_xlat10_1;
                        float u_xlatb2;
                        float3 u_xlat16_3;

                        float4 ImmCB_0_0_0DynamicIndex(int i){
					        #if UNITY_DYNAMIC_INDEX_ES2
					            return ImmCB_0_0_0[i];
					        #else
					        #define d_ar ImmCB_0_0_0
					            if (i <= 0) return d_ar[0]; 
                                else if (i == 1) return d_ar[1]; 
                                else if (i == 2) return d_ar[2]; 
                                else if (i == 3) return d_ar[3];
					            return d_ar[0];
					        #undef d_ar
					        #endif
					    }

                        v2f vert(appdata i)
                        {
                                v2f o;
                                float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
                                float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
                                float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
                                ImmCB_0_0_0[0] = float4(1.0, 0.0, 0.0, 0.0);
                                ImmCB_0_0_0[1] = float4(0.0, 1.0, 0.0, 0.0);
                                ImmCB_0_0_0[2] = float4(0.0, 0.0, 1.0, 0.0);
                                ImmCB_0_0_0[3] = float4(0.0, 0.0, 0.0, 1.0);
                                u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
                                u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
                                u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
                                u_xlat1 = u_xlat0 + unity_ObjectToWorld_t[3];
                                u_xlat2 = u_xlat1.yyyy * unity_MatrixVP_t[1];
                                u_xlat2 = unity_MatrixVP_t[0] * u_xlat1.xxxx + u_xlat2;
                                u_xlat2 = unity_MatrixVP_t[2] * u_xlat1.zzzz + u_xlat2;
                                o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat1.wwww + u_xlat2;
                                u_xlat0 = unity_ObjectToWorld_t[3] * i.in_POSITION0.wwww + u_xlat0;
                                u_xlat1.x = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[0].xyz);
                                u_xlat1.y = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[1].xyz);
                                u_xlat1.z = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[2].xyz);
                                u_xlat19 = dot(u_xlat1.xyz, u_xlat1.xyz);
                                u_xlat19 = rsqrt(u_xlat19);
                                u_xlat1.xyz = float3(u_xlat19.xxx) * u_xlat1.xyz;
                                u_xlat2.x = float(0.0);
                                u_xlat2.y = float(0.0);
                                u_xlat2.z = float(0.0);
                                for(int u_xlati_loop_1 = 0 ; u_xlati_loop_1<4 ; u_xlati_loop_1++)
                                {
                                    u_xlat3.x = dot(unity_4LightPosX0, ImmCB_0_0_0DynamicIndex(u_xlati_loop_1));
                                    u_xlat3.y = dot(unity_4LightPosY0, ImmCB_0_0_0DynamicIndex(u_xlati_loop_1));
                                    u_xlat3.z = dot(unity_4LightPosZ0, ImmCB_0_0_0DynamicIndex(u_xlati_loop_1));
                                    u_xlat3.xyz = (-u_xlat0.xyz) + u_xlat3.xyz;
                                    u_xlat20 = dot(u_xlat3.xyz, u_xlat3.xyz);
                                    u_xlat21 = rsqrt(u_xlat20);
                                    u_xlat3.xyz = float3(u_xlat21.xxx) * u_xlat3.xyz;
                                    u_xlat16_4 = dot(unity_4LightAtten0, ImmCB_0_0_0DynamicIndex(u_xlati_loop_1));
                                    u_xlat20 = u_xlat16_4 * u_xlat20 + 1.0;
                                    u_xlat20 = float(1.0) / u_xlat20;
                                    u_xlat5.xyz = float3(u_xlat20.xxx) * unity_LightColor[u_xlati_loop_1].xyz;
                                    u_xlat5.xyz = u_xlat5.xyz * _TintColor.xyz;
                                    u_xlat20 = dot(u_xlat1.xyz, u_xlat3.xyz);
                                    u_xlat20 = max(u_xlat20, 0.0);
                                    u_xlat2.xyz = u_xlat5.xyz * float3(u_xlat20.xxx) + u_xlat2.xyz;
                                }
                                o.vs_TEXCOORD2.xyz = u_xlat2.xyz;
                                o.vs_TEXCOORD0 = u_xlat0;
                                o.vs_TEXCOORD1.xyz = u_xlat1.xyz;
                                o.vs_TEXCOORD3.xy = i.in_TEXCOORD0.xy;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat0 = (-_OverlayColor) + float4(1.0, 1.0, 1.0, 1.0);
                                u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD3.xy);
                                u_xlat2 = (-u_xlat10_1) + float4(1.0, 1.0, 1.0, 1.0);
                                u_xlat2 = u_xlat2 + u_xlat2;
                                u_xlat0 = (-u_xlat2) * u_xlat0 + float4(1.0, 1.0, 1.0, 1.0);
                                u_xlat2.x = dot(u_xlat10_1.xyz, float3(0.212599993, 0.715200007, 0.0722000003));
                                u_xlat1 = u_xlat10_1 * _OverlayColor;
                                u_xlat1 = u_xlat1 + u_xlat1;
                                u_xlatb2 = u_xlat2.x<0.5;
                                u_xlat0 = (bool(u_xlatb2)) ? u_xlat1 : u_xlat0;
                                u_xlat10_1 = tex2D(_AlphaTex, i.vs_TEXCOORD3.xy);
                                u_xlat0 = u_xlat10_1 * _AlphaColor + u_xlat0;
                                u_xlat1.x = dot(i.vs_TEXCOORD1.xyz, i.vs_TEXCOORD1.xyz);
                                u_xlat1.x = rsqrt(u_xlat1.x);
                                u_xlat1.xyz = u_xlat1.xxx * i.vs_TEXCOORD1.xyz;
                                u_xlat16_3.x = dot(_WorldSpaceLightPos0.xyz, _WorldSpaceLightPos0.xyz);
                                u_xlat16_3.x = rsqrt(u_xlat16_3.x);
                                u_xlat16_3.xyz = u_xlat16_3.xxx * _WorldSpaceLightPos0.xyz;
                                u_xlat1.x = dot(u_xlat1.xyz, u_xlat16_3.xyz);
                                u_xlat1.x = max(u_xlat1.x, 0.0);
                                u_xlat16_3.xyz = glstate_lightmodel_ambient.xyz + glstate_lightmodel_ambient.xyz;
                                u_xlat5.xyz = u_xlat16_3.xyz * _TintColor.xyz + i.vs_TEXCOORD2.xyz;
                                u_xlat2.xyz = _LightColor0.xyz * _TintColor.xyz;
                                u_xlat1.xyz = u_xlat2.xyz * u_xlat1.xxx + u_xlat5.xyz;
                                u_xlat1.w = 1.0;
                                u_xlat0 = u_xlat0 * u_xlat1;
                                result = u_xlat0 * float4(_Dimmed.xxxx);
                                return result;
                        }

                        ENDCG
                }
        }
}
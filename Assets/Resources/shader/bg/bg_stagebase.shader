Shader "UP/01_BG_StageBase"
{
        Properties
        {
                _TintColor ("Tint Color", Color) = (1,1,1,1)
                _MainTex ("Diffuse Texture", 2D) = "white" {}
                _OverlayColor ("Overlay Color", Color) = (0.5,0.5,0.5,1)
                _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
                Pass
                {
                        Tags { "LIGHTMODE" = "FORWARDBASE" "SHADOWSUPPORT" = "true" }

                        CGPROGRAM
                        #pragma vertex vert
                        #pragma fragment frag
                        #pragma multi_compile_fwdbase

                        #include "UnityCG.cginc"
                        #include "Lighting.cginc"
                        #include "AutoLight.cginc"
                        #include "UnityShadowLibrary.cginc"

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
                                #if defined(SHADOWS_SCREEN)
                                    float4 vs_TEXCOORD5 : TEXCOORD5;
                                #endif
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 ImmCB_0_0_0[4];
                        float4 hlslcc_mtx4x4unity_WorldToObject[4];
                        float4 _TintColor;
                        float4 _MainTex_ST;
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
                        float4 _OverlayColor;
                        float _Dimmed;
                        sampler2D _MainTex;
                        float4 u_xlat16_0;
                        float4 u_xlat16_1;
                        float4 u_xlat16_2;
                        float4 u_xlat10_2;
                        float4 u_xlat16_3;
                        float u_xlatb4;
                        float3 u_xlat16_6;
                        float u_xlat4;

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
                                float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
                                float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
                                #if defined(SHADOWS_SCREEN)
                                    float4x4 unity_WorldToShadow_t = transpose(unity_WorldToShadow[0]);
                                #endif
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
                                o.vs_TEXCOORD3.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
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
                                    u_xlat3.x = dot(unity_4LightPosX0, ImmCB_0_0_0[u_xlati_loop_1]);
                                    u_xlat3.y = dot(unity_4LightPosY0, ImmCB_0_0_0[u_xlati_loop_1]);
                                    u_xlat3.z = dot(unity_4LightPosZ0, ImmCB_0_0_0[u_xlati_loop_1]);
                                    u_xlat3.xyz = (-u_xlat0.xyz) + u_xlat3.xyz;
                                    u_xlat20 = dot(u_xlat3.xyz, u_xlat3.xyz);
                                    u_xlat21 = rsqrt(u_xlat20);
                                    u_xlat3.xyz = float3(u_xlat21.xxx) * u_xlat3.xyz;
                                    u_xlat16_4 = dot(unity_4LightAtten0, ImmCB_0_0_0[u_xlati_loop_1]);
                                    u_xlat20 = u_xlat16_4 * u_xlat20 + 1.0;
                                    u_xlat20 = float(1.0) / u_xlat20;
                                    u_xlat5.xyz = float3(u_xlat20.xxx) * unity_LightColor[u_xlati_loop_1].xyz;
                                    u_xlat5.xyz = u_xlat5.xyz * _TintColor.xyz;
                                    u_xlat20 = dot(u_xlat1.xyz, u_xlat3.xyz);
                                    u_xlat20 = max(u_xlat20, 0.0);
                                    u_xlat2.xyz = u_xlat5.xyz * float3(u_xlat20.xxx) + u_xlat2.xyz;
                                }
                                o.vs_TEXCOORD2.xyz = u_xlat2.xyz;
                                #if defined(SHADOWS_SCREEN)
                                    u_xlat2 = u_xlat0.yyyy * unity_WorldToShadow_t[1];
					                u_xlat2 = unity_WorldToShadow_t[0] * u_xlat0.xxxx + u_xlat2;
					                u_xlat2 = unity_WorldToShadow_t[2] * u_xlat0.zzzz + u_xlat2;
					                o.vs_TEXCOORD5 = unity_WorldToShadow_t[3] * u_xlat0.wwww + u_xlat2;
                                #endif
                                o.vs_TEXCOORD0 = u_xlat0;
                                o.vs_TEXCOORD1.xyz = u_xlat1.xyz;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat0.x = dot(i.vs_TEXCOORD1.xyz, i.vs_TEXCOORD1.xyz);
                                u_xlat0.x = rsqrt(u_xlat0.x);
                                u_xlat0.xyz = u_xlat0.xxx * i.vs_TEXCOORD1.xyz;
                                u_xlat16_1.x = dot(_WorldSpaceLightPos0.xyz, _WorldSpaceLightPos0.xyz);
                                u_xlat16_1.x = rsqrt(u_xlat16_1.x);
                                u_xlat16_1.xyz = u_xlat16_1.xxx * _WorldSpaceLightPos0.xyz;
                                u_xlat16_1.x = dot(u_xlat0.xyz, u_xlat16_1.xyz);
                                u_xlat16_1.x = max(u_xlat16_1.x, 0.0);
                                u_xlat16_6.xyz = glstate_lightmodel_ambient.xyz + glstate_lightmodel_ambient.xyz;
                                u_xlat0.xyz = u_xlat16_6.xyz * _TintColor.xyz + i.vs_TEXCOORD2.xyz;
                                u_xlat2.xyz = _LightColor0.xyz * _TintColor.xyz;
                                u_xlat0.xyz = u_xlat2.xyz * u_xlat16_1.xxx + u_xlat0.xyz;
                                u_xlat1 = (-_OverlayColor) + float4(1.0, 1.0, 1.0, 1.0);
                                u_xlat10_2 = tex2D(_MainTex, i.vs_TEXCOORD3.xy);
                                u_xlat16_3 = (-u_xlat10_2) + float4(1.0, 1.0, 1.0, 1.0);
                                u_xlat16_3 = u_xlat16_3 + u_xlat16_3;
                                u_xlat1 = (-u_xlat16_3) * u_xlat1 + float4(1.0, 1.0, 1.0, 1.0);
                                u_xlat16_3.x = dot(u_xlat10_2.xyz, float3(0.212599993, 0.715200007, 0.0722000003));
                                u_xlat16_2 = u_xlat10_2 + u_xlat10_2;
                                u_xlat2 = u_xlat16_2 * _OverlayColor;
                                u_xlatb4 = u_xlat16_3.x<0.5;
                                u_xlat16_1 = (bool(u_xlatb4)) ? u_xlat2 : u_xlat1;
                                u_xlat0.w = 1.0;
                                u_xlat16_0 = u_xlat0 * u_xlat16_1;
                                #if defined(SHADOWS_SCREEN)
                                    float2 testUV = i.vs_TEXCOORD5.xy;
                                    u_xlat4 = tex2D(_ShadowMapTexture, testUV).x;
					                u_xlatb4 = i.vs_TEXCOORD5.z<u_xlat4;
					                u_xlat4 = u_xlatb4 ? 1.0 : float(0.0);
					                u_xlat4 = max(u_xlat4, _LightShadowData.x);
					                u_xlat16_0 = u_xlat16_0 * float4(u_xlat4, u_xlat4, u_xlat4, u_xlat4);
                                #endif
                                result = u_xlat16_0 * float4(_Dimmed.xxxx);
                                return result;
                        }

                        ENDCG
                }
        }
}
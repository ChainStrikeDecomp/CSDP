// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP/01_BG_StageRim"
{
        Properties
        {
                _TintColor ("Tint Color", Color) = (1,1,1,1)
                _MainTex ("Diffuse Texture", 2D) = "white" {}
                _OverlayColor ("Overlay Color", Color) = (0.5,0.5,0.5,1)
                _RimTex ("Rim Texture (Gray)", 2D) = "black" {}
                _RimColor ("Rim Color", Color) = (0.5,0.5,0.5,1)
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
                                float3 vs_NORMAL0 : NORMAL0;
                                float4 vs_TEXCOORD0 : TEXCOORD0;
                                float3 vs_TEXCOORD1 : TEXCOORD1;
                                float3 vs_TEXCOORD2 : TEXCOORD2;
                                float2 vs_TEXCOORD3 : TEXCOORD3;
                                float3 vs_TEXCOORD4 : TEXCOORD4;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 ImmCB_0_0_0[4];
                        // float3 _WorldSpaceCameraPos;
                        float4 _TintColor;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float4 u_xlat2;
                        float4 u_xlat3;
                        float u_xlat16_4;
                        float3 u_xlat5;
                        float u_xlat19;
                        int u_xlati19;
                        float u_xlat20;
                        float u_xlatb20;
                        float u_xlat21;
                        float4 _LightColor0;
                        float4 _OverlayColor;
                        float4 _RimColor;
                        float _Dimmed;
                        sampler2D _MainTex;
                        sampler2D _RimTex;
                        float3 u_xlat16_1;
                        float4 u_xlat10_2;
                        float u_xlatb3;
                        float3 u_xlat4;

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
                                u_xlat2.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
                                u_xlat2.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat2.xyz;
                                u_xlat2.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat2.xyz;
                                u_xlat2.xyz = u_xlat2.xyz + unity_WorldToObject_t[3].xyz;
                                u_xlat2.xyz = u_xlat2.xyz + (-i.in_POSITION0.xyz);
                                u_xlat19 = dot(u_xlat2.xyz, u_xlat2.xyz);
                                u_xlat19 = rsqrt(u_xlat19);
                                o.vs_TEXCOORD4.xyz = float3(u_xlat19.xxx) * u_xlat2.xyz;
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
                                o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
                                o.vs_TEXCOORD1.xyz = u_xlat1.xyz;
                                o.vs_TEXCOORD3.xy = i.in_TEXCOORD0.xy;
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
                                u_xlat0.x = dot(u_xlat0.xyz, u_xlat16_1.xyz);
                                u_xlat0.x = max(u_xlat0.x, 0.0);
                                u_xlat16_1.xyz = glstate_lightmodel_ambient.xyz + glstate_lightmodel_ambient.xyz;
                                u_xlat4.xyz = u_xlat16_1.xyz * _TintColor.xyz + i.vs_TEXCOORD2.xyz;
                                u_xlat2.xyz = _LightColor0.xyz * _TintColor.xyz;
                                u_xlat0.xyz = u_xlat2.xyz * u_xlat0.xxx + u_xlat4.xyz;
                                u_xlat1 = (-_OverlayColor) + float4(1.0, 1.0, 1.0, 1.0);
                                u_xlat10_2 = tex2D(_MainTex, i.vs_TEXCOORD3.xy);
                                u_xlat3 = (-u_xlat10_2) + float4(1.0, 1.0, 1.0, 1.0);
                                u_xlat3 = u_xlat3 + u_xlat3;
                                u_xlat1 = (-u_xlat3) * u_xlat1 + float4(1.0, 1.0, 1.0, 1.0);
                                u_xlat3.x = dot(u_xlat10_2.xyz, float3(0.212599993, 0.715200007, 0.0722000003));
                                u_xlat2 = u_xlat10_2 * _OverlayColor;
                                u_xlat2 = u_xlat2 + u_xlat2;
                                u_xlatb3 = u_xlat3.x<0.5;
                                u_xlat1 = (bool(u_xlatb3)) ? u_xlat2 : u_xlat1;
                                u_xlat2.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
                                u_xlat2.x = rsqrt(u_xlat2.x);
                                u_xlat2.xyz = u_xlat2.xxx * i.vs_NORMAL0.xyz;
                                u_xlat2.x = dot(u_xlat2.xyz, i.vs_TEXCOORD4.xyz);
                                u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
                                u_xlat10_2 = tex2D(_RimTex, u_xlat2.xx);
                                u_xlat2 = u_xlat10_2 * _RimColor;
                                u_xlat0.w = 1.0;
                                u_xlat0 = u_xlat1 * u_xlat0 + u_xlat2;
                                result = u_xlat0 * float4(_Dimmed.xxxx);
                                return result;
                        }

                        ENDCG
                }
        }
}
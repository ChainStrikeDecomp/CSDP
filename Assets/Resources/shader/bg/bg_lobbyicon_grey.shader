// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP/01_Bg_LobbyIcon_Grey"
{
        Properties
        {
                _TintColor ("Base Color", Color) = (1,1,1,1)
                _MainTex ("Main Texture (RGB Channel)", 2D) = "white" {}
                _Fresnel ("Fresnel Value", Float) = 1
                _SpecularColor ("Specular Color", Color) = (1,1,1,1)
                _RimTex ("Rim Texture (Gray)", 2D) = "black" {}
                _OutRimColor ("Rim Color", Color) = (0.5,0.5,0.5,1)
                _ShadowPower ("Shadow Power", Range(0, 1)) = 1
                _ShadowInput ("Don't Touch", Range(0, 1)) = 0.4
                _ShadowlengthX ("Shadow length(Left/Right)", Float) = 0
                _ShadowlengthXSize ("Shadow size(Left/Right)", Range(0, 2)) = 1
                _ShadowlengthXPos ("Shadow Position(Left/Right)", Float) = 0
                _ShadowlengthY ("Shadow length(Up/Down)", Float) = 0
                _ShadowlengthYSize ("Shadow size(Up/Down)", Range(0, 2)) = 1
                _ShadowlengthYPos ("Shadow Position(Up/Down)", Float) = 0
                _Shadowheight ("Shadow height", Float) = 0
                _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
                Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
                Pass
                {
                        Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }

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
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float vs_TEXCOORD3 : TEXCOORD3;
                                float3 vs_TEXCOORD1 : TEXCOORD1;
                                float3 vs_TEXCOORD2 : TEXCOORD2;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        // float3 _WorldSpaceCameraPos;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float3 u_xlat16_2;
                        float u_xlat16_5;
                        float u_xlat9;
                        float u_xlat16_11;
                        float4 _TintColor;
                        float4 _OutRimColor;
                        float4 _SpecularColor;
                        float _Fresnel;
                        float _Dimmed;
                        sampler2D _MainTex;
                        sampler2D _RimTex;
                        float4 u_xlat10_0;
                        float3 u_xlat1_3;
                        float3 u_xlat10_2;
                        float u_xlat3;

                        v2f vert(appdata i)
                        {
                                v2f o;
                                float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
                                float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
                                float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
                                u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
                                u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
                                u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
                                u_xlat0 = u_xlat0 + unity_ObjectToWorld_t[3];
                                u_xlat1 = u_xlat0.yyyy * unity_MatrixVP_t[1];
                                u_xlat1 = unity_MatrixVP_t[0] * u_xlat0.xxxx + u_xlat1;
                                u_xlat1 = unity_MatrixVP_t[2] * u_xlat0.zzzz + u_xlat1;
                                o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat0.wwww + u_xlat1;
                                o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
                                u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
                                u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
                                u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
                                u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
                                u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
                                u_xlat9 = dot(u_xlat0.xyz, u_xlat0.xyz);
                                u_xlat9 = rsqrt(u_xlat9);
                                u_xlat16_2.xyz = u_xlat0.xyz * float3(u_xlat9, u_xlat9, u_xlat9) + unity_WorldToObject_t[1].xyz;
                                u_xlat0.xyz = float3(u_xlat9, u_xlat9, u_xlat9) * u_xlat0.xyz;
                                u_xlat16_11 = dot(u_xlat16_2.xyz, u_xlat16_2.xyz);
                                u_xlat16_11 = rsqrt(u_xlat16_11);
                                u_xlat16_2.xyz = float3(u_xlat16_11, u_xlat16_11, u_xlat16_11) * u_xlat16_2.xyz;
                                u_xlat16_11 = dot(u_xlat0.xyz, u_xlat16_2.xyz);
                                o.vs_TEXCOORD2.xyz = u_xlat16_2.xyz;
                                o.vs_TEXCOORD1.xyz = u_xlat0.xyz;
                                u_xlat16_2.x = (-u_xlat16_11) + 1.0;
                                u_xlat16_5 = u_xlat16_2.x * u_xlat16_2.x;
                                u_xlat16_5 = u_xlat16_5 * u_xlat16_5;
                                o.vs_TEXCOORD3 = u_xlat16_5 * u_xlat16_2.x;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat0.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
                                u_xlat0.x = rsqrt(u_xlat0.x);
                                u_xlat0.xyz = u_xlat0.xxx * i.vs_NORMAL0.xyz;
                                u_xlat0.x = dot(u_xlat0.xyz, i.vs_TEXCOORD1.xyz);
                                u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
                                u_xlat3 = log2(u_xlat0.x);
                                u_xlat10_0.xzw = tex2D(_RimTex, u_xlat0.xx).xyz;
                                u_xlat0.xzw = u_xlat10_0.xzw * _OutRimColor.xyz;
                                u_xlat3 = u_xlat3 * 128.0;
                                u_xlat3 = exp2(u_xlat3);
                                u_xlat3 = u_xlat3 * _Fresnel;
                                u_xlat3 = clamp(u_xlat3, 0.0, 1.0);
                                u_xlat1_3.xyz = float3(u_xlat3, u_xlat3, u_xlat3) * _SpecularColor.xyz;
                                u_xlat10_2.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
                                u_xlat1_3.xyz = u_xlat1_3.xyz * _TintColor.xyz + u_xlat10_2.xyz;
                                u_xlat3 = dot(u_xlat1_3.xyz, float3(0.300000012, 0.589999974, 0.109999999));
                                result.xyz = float3(u_xlat3, u_xlat3, u_xlat3) * float3(_Dimmed, _Dimmed, _Dimmed) + u_xlat0.xzw;
                                result.w = 1.0;
                                return result;
                        }

                        ENDCG
                }
        }
}
// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP_FX/Obj_Dissolve2_side"
{
        Properties
        {
                _TintColor ("Base Color", Color) = (1,1,1,1)
                _MainTex ("Main Texture (RGB Channel)", 2D) = "white" {}
                _SpecTex ("Spec,Gloss,Aniso Texture (RGB Channel)", 2D) = "white" {}
                _Fresnel ("Fresnel Value", Float) = 1
                _SpecularColor ("Specular Color", Color) = (1,1,1,1)
                _RimTex ("Rim Texture (Gray)", 2D) = "black" {}
                _OutRimColor ("Rim Color", Color) = (0.5,0.5,0.5,1)
                _DissolveMap ("Dissolve Text1ure", 2D) = "white" {}
                _DissolveVal ("Dissolve Value", Range(0, 1)) = 0
                _LineWidth ("Line Width", Range(0, 1)) = 0.05
                _LineColor ("Line Color", Color) = (1,1,1,1)
                _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
                Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
                Pass
                {
                        Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
                        Cull Off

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
                                float vs_TEXCOORD2 : TEXCOORD2;
                                float3 vs_TEXCOORD1 : TEXCOORD1;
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
                        float4 _SpecularColor;
                        float4 _OutRimColor;
                        float4 _LineColor;
                        float _Fresnel;
                        float _Dimmed;
                        float _DissolveVal;
                        float _LineWidth;
                        sampler2D _MainTex;
                        sampler2D _SpecTex;
                        sampler2D _DissolveMap;
                        sampler2D _RimTex;
                        float3 u_xlat0_3;
                        float4 u_xlat10_0;
                        float3 u_xlat16_1;
                        float u_xlat2;
                        float u_xlat3;
                        bool u_xlatb3;
                        float3 u_xlat5;
                        float3 u_xlat10_5;
                        float u_xlat16_10;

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
                                u_xlat16_2.x = dot(u_xlat0.xyz, u_xlat16_2.xyz);
                                o.vs_TEXCOORD1.xyz = u_xlat0.xyz;
                                u_xlat16_2.x = (-u_xlat16_2.x) + 1.0;
                                u_xlat16_5 = u_xlat16_2.x * u_xlat16_2.x;
                                u_xlat16_5 = u_xlat16_5 * u_xlat16_5;
                                o.vs_TEXCOORD2 = u_xlat16_5 * u_xlat16_2.x;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;

                                u_xlat10_0.xyz = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy).xyz;
                                u_xlat16_1.xyz = u_xlat10_0.xyz + (-float3(_DissolveVal, _DissolveVal, _DissolveVal));
                                bool3 u_xlatb3 = u_xlat16_1.xyz < float3(0, 0, 0);
                                //u_xlatb3.xyz = lessThan(u_xlat16_1.xyzz, float4(0.0, 0.0, 0.0, 0.0)).xyz;
                                u_xlat16_1.x = u_xlat16_1.x + 1.0;
                                u_xlat2 = trunc(u_xlat16_1.x);
                                u_xlatb3.x = u_xlatb3.y || u_xlatb3.x;
                                u_xlatb3.x = u_xlatb3.z || u_xlatb3.x;
                                if(((int(u_xlatb3.x) * -1))!=0){discard;}
                                u_xlat16_1.x = _LineWidth * _DissolveVal + _DissolveVal;
                                u_xlat16_1.x = u_xlat10_0.x + (-u_xlat16_1.x);
                                u_xlat16_1.x = u_xlat16_1.x + 1.0;
                                u_xlat16_1.x = trunc(u_xlat16_1.x);
                                u_xlat16_1.xyz = u_xlat16_1.xxx * (-_LineColor.xyz) + _LineColor.xyz;
                                u_xlat0_3.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
                                u_xlat0_3.x = rsqrt(u_xlat0_3.x);
                                u_xlat0_3.xyz = u_xlat0_3.xxx * i.vs_NORMAL0.xyz;
                                u_xlat0_3.x = dot(u_xlat0_3.xyz, i.vs_TEXCOORD1.xyz);
                                u_xlat3 = u_xlat0_3.x;
                                u_xlat3 = clamp(u_xlat3, 0.0, 1.0);
                                u_xlat10_0.xzw = tex2D(_RimTex, u_xlat0_3.xx).xyz;
                                u_xlat3 = log2(u_xlat3);
                                u_xlat10_5.xy = tex2D(_SpecTex, i.vs_TEXCOORD0.xy).xy;
                                u_xlat16_10 = u_xlat10_5.y * 128.0;
                                u_xlat3 = u_xlat3 * u_xlat16_10;
                                u_xlat3 = exp2(u_xlat3);
                                u_xlat3 = u_xlat10_5.x * u_xlat3;
                                u_xlat3 = u_xlat3 * _Fresnel;
                                u_xlat10_5.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
                                u_xlat5.xyz = float3(u_xlat3, u_xlat3, u_xlat3) * _SpecularColor.xyz + u_xlat10_5.xyz;
                                u_xlat0_3.xyz = u_xlat10_0.xzw * _OutRimColor.xyz + u_xlat5.xyz;
                                u_xlat16_1.xyz = u_xlat16_1.xyz * float3(u_xlat2, u_xlat2, u_xlat2) + u_xlat0_3.xyz;
                                u_xlat16_1.xyz = u_xlat16_1.xyz * _TintColor.xyz;
                                result.xyz = u_xlat16_1.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
                                result.w = 1.0;
                                return result;
                        }

                        ENDCG
                }
        }
}
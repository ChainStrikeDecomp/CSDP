Shader "dddd/dddd"
{
        Properties
        {
                _MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
                _Color ("Main Color", Color) = (0,0,0,0)
                _MaskTex ("Mask Texture (RGB)", 2D) = "white" {}
                _CutOff ("_CutOff", Range(0, 5)) = 0.5
        }
        SubShader
        {
                Tags { "IGNOREPROJECTOR" = "False" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                Pass
                {
                        Tags { "IGNOREPROJECTOR" = "False" "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                        Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
                        ZWrite Off
                        ColorMask RGB
                        Name "FORWARD"
                        Lighting On

                        CGPROGRAM
                        #pragma vertex vert
                        #pragma fragment frag

                        #include "UnityCG.cginc"

                        struct appdata
                        {
                                float4 in_POSITION0 : POSITION;
                                float3 in_NORMAL0 : NORMAL0;
                                float4 in_TEXCOORD0 : TEXCOORD0;
                        };

                        struct v2f
                        {
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float3 vs_TEXCOORD1 : TEXCOORD1;
                                float4 vs_TEXCOORD2 : TEXCOORD2;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 _MainTex_ST;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float u_xlat6;
                        float4 _Color;
                        float _CutOff;
                        sampler2D _MainTex;
                        sampler2D _MaskTex;
                        float u_xlat10_0;
                        float4 u_xlat10_1;

                        v2f vert(appdata i)
                        {
                                v2f o;
                                float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
                                float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
                                float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
                                u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
                                u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
                                u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
                                u_xlat1 = u_xlat0 + unity_ObjectToWorld_t[3];
                                o.vs_TEXCOORD2.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat0.xyz;
                                u_xlat0 = u_xlat1.yyyy * unity_MatrixVP_t[1];
                                u_xlat0 = unity_MatrixVP_t[0] * u_xlat1.xxxx + u_xlat0;
                                u_xlat0 = unity_MatrixVP_t[2] * u_xlat1.zzzz + u_xlat0;
                                o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat1.wwww + u_xlat0;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                                u_xlat0.x = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[0].xyz);
                                u_xlat0.y = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[1].xyz);
                                u_xlat0.z = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[2].xyz);
                                u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
                                u_xlat6 = rsqrt(u_xlat6);
                                o.vs_TEXCOORD1.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
                                o.vs_TEXCOORD2.w = 0.0;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0 = tex2D(_MaskTex, i.vs_TEXCOORD0.xy).w;
                                u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
                                u_xlat1 = u_xlat10_1 * _Color;
                                u_xlat1.w = (-u_xlat10_0) * _CutOff + u_xlat1.w;
                                result = u_xlat1;
                                return result;
                        }

                        ENDCG
                }
                /*
                Pass
                {
                        Tags { "IGNOREPROJECTOR" = "False" "LIGHTMODE" = "FORWARDADD" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                        Blend SrcAlpha One, SrcAlpha One
                        ZWrite Off
                        ColorMask RGB
                        Name "FORWARD"
                        Lighting On

                        CGPROGRAM
                        #pragma vertex vert
                        #pragma fragment frag

                        #include "UnityCG.cginc"

                        struct appdata
                        {
                                float4 in_POSITION0 : POSITION;
                                float3 in_NORMAL0 : NORMAL0;
                                float4 in_TEXCOORD0 : TEXCOORD0;
                        };

                        struct v2f
                        {
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float3 vs_TEXCOORD1 : TEXCOORD1;
                                float3 vs_TEXCOORD2 : TEXCOORD2;
                                float3 vs_TEXCOORD3 : TEXCOORD3;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 hlslcc_mtx4x4unity_WorldToLight[4];
                        float4 _MainTex_ST;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float4 u_xlat2;
                        float u_xlat10;
                        float4 _Color;
                        float _CutOff;
                        sampler2D _MainTex;
                        sampler2D _MaskTex;
                        float u_xlat0_1;
                        float u_xlat10_0;
                        float u_xlat10_1;

                        v2f vert(appdata i)
                        {
                                v2f o;
                                float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
                                float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
                                float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
                                u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
                                u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
                                u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
                                u_xlat1 = u_xlat0 + unity_ObjectToWorld_t[3];
                                u_xlat2 = u_xlat1.yyyy * unity_MatrixVP_t[1];
                                u_xlat2 = unity_MatrixVP_t[0] * u_xlat1.xxxx + u_xlat2;
                                u_xlat2 = unity_MatrixVP_t[2] * u_xlat1.zzzz + u_xlat2;
                                o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat1.wwww + u_xlat2;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                                u_xlat1.x = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[0].xyz);
                                u_xlat1.y = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[1].xyz);
                                u_xlat1.z = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[2].xyz);
                                u_xlat10 = dot(u_xlat1.xyz, u_xlat1.xyz);
                                u_xlat10 = rsqrt(u_xlat10);
                                o.vs_TEXCOORD1.xyz = float3(u_xlat10, u_xlat10, u_xlat10) * u_xlat1.xyz;
                                o.vs_TEXCOORD2.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat0.xyz;
                                u_xlat0 = unity_ObjectToWorld_t[3] * i.in_POSITION0.wwww + u_xlat0;
                                u_xlat1.xyz = u_xlat0.yyy * unity_WorldToLight[1].xyz;
                                u_xlat1.xyz = unity_WorldToLight[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
                                u_xlat0.xyz = unity_WorldToLight[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
                                o.vs_TEXCOORD3.xyz = unity_WorldToLight[3].xyz * u_xlat0.www + u_xlat0.xyz;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0 = tex2D(_MaskTex, i.vs_TEXCOORD0.xy).w;
                                u_xlat0_1 = u_xlat10_0 * _CutOff;
                                u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy).w;
                                u_xlat0_1 = u_xlat10_1 * _Color.w + (-u_xlat0_1);
                                result.w = u_xlat0_1;
                                result.xyz = float3(0.0, 0.0, 0.0);
                                return result;
                        }

                        ENDCG
                }
                */
        }
}
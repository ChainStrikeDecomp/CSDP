Shader "UP/01_Bg_grassCutout"
{
        Properties
        {
                _TintColor ("Base Color", Color) = (1,1,1,1)
                _MainTex ("Base (RGB)", 2D) = "white" {}
                _AlphaTex ("Alpha (R)", 2D) = "white" {}
                _Speed ("Speed", Range(0, 10)) = 1
                _DepthX ("DepthX", Range(0, 1)) = 0.1
                _DepthY ("DepthY", Range(0, 1)) = 0
                _DepthZ ("DepthZ", Range(0, 1)) = 0.1
                _ZeroHeight ("Start Height", Float) = 0
                _Curve ("Cruve", Range(0, 2)) = 0
                _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
                LOD 1000
                Tags { "DisableBatching" = "true" "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
                Pass
                {
                        LOD 1000
                        Tags { "DisableBatching" = "true" "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry" "RenderType" = "Opaque" }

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
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float _Speed;
                        float _DepthX;
                        float _DepthY;
                        float _DepthZ;
                        float _Curve;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float4 u_xlat2;
                        float4 u_xlat3;
                        float u_xlat14;
                        float4 _TintColor;
                        float _Dimmed;
                        sampler2D _MainTex;
                        sampler2D _AlphaTex;
                        float u_xlat0_1;
                        float4 u_xlat16_0;
                        float4 u_xlat10_0;
                        float u_xlatb0;

                        v2f vert(appdata i)
                        {
                                v2f o;
                                float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
                                float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
                                float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
                                u_xlat0 = unity_ObjectToWorld_t[0].yyyy * unity_MatrixVP_t[1];
                                u_xlat0 = unity_MatrixVP_t[0] * unity_ObjectToWorld_t[0].xxxx + u_xlat0;
                                u_xlat0 = unity_MatrixVP_t[2] * unity_ObjectToWorld_t[0].zzzz + u_xlat0;
                                u_xlat0 = unity_MatrixVP_t[3] * unity_ObjectToWorld_t[0].wwww + u_xlat0;
                                u_xlat1 = unity_ObjectToWorld_t[1].yyyy * unity_MatrixVP_t[1];
                                u_xlat1 = unity_MatrixVP_t[0] * unity_ObjectToWorld_t[1].xxxx + u_xlat1;
                                u_xlat1 = unity_MatrixVP_t[2] * unity_ObjectToWorld_t[1].zzzz + u_xlat1;
                                u_xlat1 = unity_MatrixVP_t[3] * unity_ObjectToWorld_t[1].wwww + u_xlat1;
                                u_xlat2.xyz = i.in_POSITION0.yyy * unity_ObjectToWorld_t[1].xyz;
                                u_xlat2.xyz = unity_ObjectToWorld_t[0].xyz * i.in_POSITION0.xxx + u_xlat2.xyz;
                                u_xlat2.xyz = unity_ObjectToWorld_t[2].xyz * i.in_POSITION0.zzz + u_xlat2.xyz;
                                u_xlat2.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat2.xyz;
                                u_xlat14 = u_xlat2.y * _Curve;
                                u_xlat14 = _Time.y * _Speed + u_xlat14;
                                u_xlat14 = sin(u_xlat14);
                                u_xlat14 = u_xlat2.y * u_xlat14;
                                u_xlat2.xyz = float3(u_xlat14, u_xlat14, u_xlat14) * float3(_DepthX, _DepthY, _DepthZ) + u_xlat2.xyz;
                                u_xlat3 = u_xlat2.yyyy * unity_WorldToObject_t[1];
                                u_xlat3 = unity_WorldToObject_t[0] * u_xlat2.xxxx + u_xlat3;
                                u_xlat2 = unity_WorldToObject_t[2] * u_xlat2.zzzz + u_xlat3;
                                u_xlat2 = u_xlat2 + unity_WorldToObject_t[3];
                                u_xlat1 = u_xlat1 * u_xlat2.yyyy;
                                u_xlat0 = u_xlat0 * u_xlat2.xxxx + u_xlat1;
                                u_xlat1 = unity_ObjectToWorld_t[2].yyyy * unity_MatrixVP_t[1];
                                u_xlat1 = unity_MatrixVP_t[0] * unity_ObjectToWorld_t[2].xxxx + u_xlat1;
                                u_xlat1 = unity_MatrixVP_t[2] * unity_ObjectToWorld_t[2].zzzz + u_xlat1;
                                u_xlat1 = unity_MatrixVP_t[3] * unity_ObjectToWorld_t[2].wwww + u_xlat1;
                                u_xlat0 = u_xlat1 * u_xlat2.zzzz + u_xlat0;
                                u_xlat1 = unity_ObjectToWorld_t[3].yyyy * unity_MatrixVP_t[1];
                                u_xlat1 = unity_MatrixVP_t[0] * unity_ObjectToWorld_t[3].xxxx + u_xlat1;
                                u_xlat1 = unity_MatrixVP_t[2] * unity_ObjectToWorld_t[3].zzzz + u_xlat1;
                                u_xlat1 = unity_MatrixVP_t[3] * unity_ObjectToWorld_t[3].wwww + u_xlat1;
                                o.vs_POSITION = u_xlat1 * u_xlat2.wwww + u_xlat0;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat0_1 = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
                                u_xlatb0 = u_xlat0_1<0.5;
                                if(((int(u_xlatb0) * -1))!=0){discard;}
                                u_xlat10_0 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
                                u_xlat16_0 = u_xlat10_0 * _TintColor;
                                result = u_xlat16_0 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
                                return result;
                        }

                        ENDCG
                }
        }
        SubShader
        {
                LOD 999
                Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
                Pass
                {
                        LOD 999
                        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry" "RenderType" = "Opaque" }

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
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 u_xlat0;
                        float4 u_xlat1;
                        float4 _TintColor;
                        float _Dimmed;
                        sampler2D _MainTex;
                        sampler2D _AlphaTex;
                        float u_xlat0_1;
                        float4 u_xlat16_0;
                        float4 u_xlat10_0;
                        float u_xlatb0;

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
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat0_1 = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
                                u_xlatb0 = u_xlat0_1<0.5;
                                if(((int(u_xlatb0) * -1))!=0){discard;}
                                u_xlat10_0 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
                                u_xlat16_0 = u_xlat10_0 * _TintColor;
                                result = u_xlat16_0 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
                                return result;
                        }

                        ENDCG
                }
        }
}
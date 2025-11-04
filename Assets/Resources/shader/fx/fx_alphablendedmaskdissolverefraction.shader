Shader "UP_FX/alphaBlendedMaskDissolveRefraction"
{
        Properties
        {
                _TintColor ("Tint Color", Color) = (1,1,1,1)
                _ColorStrength ("Color strength", Float) = 1
                _MainTex ("Base Texture (RGBA)", 2D) = "white" {}
                _AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
                _AlphaMask ("Alpha mask (A)", 2D) = "white" {}
                _XScrollSpeed ("X Scroll Speed", Float) = 1
                _YScrollSpeed ("Y Scroll Speed", Float) = 1
                _DissolveMap ("Dissolve Texture", 2D) = "white" {}
                _DissolveVal ("Dissolve Value", Range(-0.2, 1.2)) = 1.2
                _LineWidth ("Line Width", Range(0, 0.2)) = 0.1
                _LineColor ("Line Color", Color) = (1,1,1,1)
                _Refraction ("Refraction", 2D) = "bump" {}
                _RefractionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
                _DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
                _DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
                _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
                Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
                Pass
                {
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
                                float4 in_COLOR0 : COLOR0;
                                float2 in_TEXCOORD0 : TEXCOORD0;
                        };

                        struct v2f
                        {
                                float4 vs_COLOR0 : COLOR0;
                                float2 vs_TEXCOORD0 : TEXCOORD0;
                                float2 vs_TEXCOORD1 : TEXCOORD1;
                                float2 vs_TEXCOORD2 : TEXCOORD2;
                                float2 vs_TEXCOORD3 : TEXCOORD3;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 _MainTex_ST;
                        float4 _DissolveMap_ST;
                        float4 _Refraction_ST;
                        float4 _AlphaMask_ST;
                        float _ColorStrength;
                        float _DispScrollSpeedX;
                        float _DispScrollSpeedY;
                        float _XScrollSpeed;
                        float _YScrollSpeed;
                        float4 _TintColor;
                        float _Dimmed;
                        float4 u_xlat0;
                        float4 u_xlat16_0;
                        float4 u_xlat1;
                        bool u_xlatb1;
                        float4 u_xlat16_2;
                        float _DissolveVal;
                        float _LineWidth;
                        float _RefractionIntensity;
                        float4 _LineColor;
                        sampler2D _Refraction;
                        sampler2D _MainTex;
                        sampler2D _DissolveMap;
                        sampler2D _AlphaTex;
                        sampler2D _AlphaMask;
                        float4 phase0_Input0_2;
                        float4 u_xlat16_1;
                        float4 u_xlat10_1;
                        float u_xlat2;
                        float3 u_xlat10_2;
                        bool u_xlatb2;
                        float3 u_xlat16_3;
                        float3 u_xlat16_4;
                        float u_xlat10_6;
                        float u_xlat16_12;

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
                                u_xlat16_0 = i.in_COLOR0 * _TintColor;
                                u_xlat16_0 = u_xlat16_0 * float4(_ColorStrength.xxxx);
                                u_xlat16_2.x = _Dimmed;
                                u_xlat16_2.w = 1.0;
                                o.vs_COLOR0 = u_xlat16_0 * u_xlat16_2.xxxw;
                                u_xlat16_2.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                                u_xlat0 = _Time.yyyy * float4(_XScrollSpeed, _YScrollSpeed, _DispScrollSpeedX, _DispScrollSpeedY);
                                //u_xlatb1 = greaterThanEqual(u_xlat0, (-u_xlat0));
                                bool u_xlatb1_x = u_xlat0.x >= -u_xlat0.x;
                                bool u_xlatb1_y = u_xlat0.y >= -u_xlat0.y;
                                bool u_xlatb1_z = u_xlat0.z >= -u_xlat0.z;
                                bool u_xlatb1_w = u_xlat0.w >= -u_xlat0.w;
                                u_xlat1.x = (u_xlatb1_x) ? float(1.0) : float(-1.0);
                                u_xlat1.y = (u_xlatb1_y) ? float(1.0) : float(-1.0);
                                u_xlat1.z = (u_xlatb1_z) ? float(1.0) : float(-1.0);
                                u_xlat1.w = (u_xlatb1_w) ? float(1.0) : float(-1.0);
                                u_xlat0 = u_xlat0 * u_xlat1;
                                u_xlat0 = frac(u_xlat0);
                                u_xlat1.xy = u_xlat1.xy * u_xlat0.xy + u_xlat16_2.xy;
                                o.vs_TEXCOORD0.xy = u_xlat1.xy;
                                o.vs_TEXCOORD1.xy = i.in_TEXCOORD0.xy * _DissolveMap_ST.xy + _DissolveMap_ST.zw;
                                u_xlat16_2.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
                                u_xlat1.xy = u_xlat1.zw * u_xlat0.zw + u_xlat16_2.xy;
                                o.vs_TEXCOORD2.xy = u_xlat1.xy;
                                o.vs_TEXCOORD3.xy = i.in_TEXCOORD0.xy * _AlphaMask_ST.xy + _AlphaMask_ST.zw;
                                return o;
                        }

                        //float2 trunc(float2 x) { return sign(x)*floor(abs(x)); }
                        //float3 trunc(float3 x) { return sign(x)*floor(abs(x)); }
                        //float4 trunc(float4 x) { return sign(x)*floor(abs(x)); }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                phase0_Input0_2 = float4(i.vs_TEXCOORD0, i.vs_TEXCOORD1);
                                u_xlat16_0.x = max(_DissolveVal, -1.0);
                                u_xlat16_0.x = min(u_xlat16_0.x, 1.0);
                                u_xlat16_0.x = u_xlat16_0.x + -1.0;
                                u_xlat10_1.xy = tex2D(_Refraction, i.vs_TEXCOORD2.xy).xy;
                                u_xlat16_4.x = _RefractionIntensity * 0.200000003;
                                u_xlat16_1 = u_xlat10_1.xyxy * u_xlat16_4.xxxx + phase0_Input0_2;
                                u_xlat10_2.xyz = tex2D(_DissolveMap, u_xlat16_1.zw).xyz;
                                u_xlat16_4.xyz = (-u_xlat10_2.xyz) + float3(1.0, 1.0, 1.0);
                                u_xlat16_3.xyz = u_xlat16_0.xxx + u_xlat16_4.xyz;
                                u_xlat16_0.x = _LineWidth * (-u_xlat16_0.x) + (-u_xlat16_0.x);
                                u_xlat16_0.x = (-u_xlat16_0.x) + u_xlat16_4.x;
                                u_xlat16_0.x = u_xlat16_0.x + 0.99000001;
                                u_xlat16_0.x = trunc(u_xlat16_0.x);
                                u_xlat16_0.xyz = u_xlat16_0.xxx * (-_LineColor.xyz) + _LineColor.xyz;
                                //u_xlatb2.xyz = lessThan(u_xlat16_3.xyzx, float4(0.0, 0.0, 0.0, 0.0)).xyz;
                                bool u_xlatb2_x = u_xlat16_3.x < 0;
                                bool u_xlatb2_y = u_xlat16_3.y < 0;
                                bool u_xlatb2_z = u_xlat16_3.z < 0;
                                u_xlat16_12 = u_xlat16_3.x + 0.99000001;
                                u_xlat16_12 = trunc(u_xlat16_12);
                                u_xlat16_0.xyz = float3(u_xlat16_12.xxx) * u_xlat16_0.xyz;
                                u_xlatb2_x = u_xlatb2_y || u_xlatb2_x;
                                u_xlatb2_x = u_xlatb2_z || u_xlatb2_x;
                                if(((int(u_xlatb2_x) * -1))!=0){discard;}
                                u_xlat10_2.x = tex2D(_AlphaTex, u_xlat16_1.xy).x;
                                u_xlat10_1 = tex2D(_MainTex, u_xlat16_1.xy);
                                u_xlat2 = u_xlat10_1.w * u_xlat10_2.x;
                                result.xyz = u_xlat10_1.xyz * i.vs_COLOR0.xyz + u_xlat16_0.xyz;
                                u_xlat10_6 = tex2D(_AlphaMask, i.vs_TEXCOORD3.xy).x;
                                u_xlat2 = u_xlat2 * u_xlat10_6;
                                result.w = u_xlat2 * i.vs_COLOR0.w;
                                return result;
                        }

                        ENDCG
                }
        }
}
// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP/02_Char_stoneAlpha_2side"
{
        Properties
        {
                [Header(Ambient)] _MainTex ("Ambient Texture (RGB Channel)", 2D) = "white" {}
		        [Header(Ice)] _StateTex ("State Texture (RGB Channel)", 2D) = "white" {}
		        _BumpMap ("Bumpmap", 2D) = "bump" {}
		        _AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
		        [Header(BRDF)] _BRDFTex ("BRDF (Gray)", 2D) = "black" {}
		        [Header(Rim)] _RimTex ("Rim Texture (Gray)", 2D) = "black" {}
		        _DamageRimColor ("Damage Color", Color) = (0,0,0,1)
		        [Header(Shadow)] _ShadowPower ("Shadow Power", Range(0, 1)) = 1
		        _ShadowInput ("Don't Touch", Range(0, 1)) = 0.4
		        _ShadowlengthX ("Shadow length(Left/Right)", Range(-1, 1)) = 0
		        _ShadowlengthY ("Shadow length(Up/Down)", Range(-1, 1)) = 0
		        _Shadowheight ("Shadow height", Float) = 0
		        [Header(Dont Touch)] _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
        }
        SubShader
        {
                LOD 1000
                Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
                Pass
                {
                        LOD 1000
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
                                float3 vs_TEXCOORD1 : TEXCOORD1;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        // float3 _WorldSpaceCameraPos;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float u_xlat6;
                        float4 _DamageRimColor;
                        float4 _RimColor;
                        float _Dimmed;
                        sampler2D _BumpMap;
                        sampler2D _MainTex;
                        sampler2D _AlphaTex;
                        sampler2D _StateTex;
                        sampler2D _RimTex;
                        float3 u_xlat0_3;
                        float u_xlat10_0;
                        float4 u_xlat16_1;
                        float4 u_xlat10_1;
                        float4 u_xlat16_2;
                        float3 u_xlat3;
                        float3 u_xlat10_3;
                        float3 u_xlat10_4;
                        float u_xlatb4;
                        float u_xlat16_6;
                        float u_xlat12;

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
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
                                u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
                                u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
                                u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
                                u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
                                u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
                                u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
                                u_xlat6 = rsqrt(u_xlat6);
                                u_xlat0.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
                                o.vs_TEXCOORD1.xyz = u_xlat0.xyz;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0 = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
                                u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
                                u_xlat16_2.x = u_xlat10_1.w * u_xlat10_0 + -0.5;
                                u_xlat16_6 = u_xlat10_0 * u_xlat10_1.w;
                                u_xlat0_3.x = dot(u_xlat10_1.xyz, float3(0.300000012, 0.589999974, 0.109999999));
                                u_xlat16_1.w = u_xlat16_6 * _Dimmed;
                                u_xlatb4 = u_xlat16_2.x<0.0;
                                if(((int(u_xlatb4) * -1))!=0){discard;}
                                u_xlat10_4.xy = tex2D(_BumpMap, i.vs_TEXCOORD0.xy).xy;
                                u_xlat16_2.xy = u_xlat10_4.xy * float2(2.0, 2.0) + float2(-1.0, -1.0);
                                u_xlat16_2.xy = u_xlat16_2.xy * float2(0.0700000003, 0.0700000003) + i.vs_TEXCOORD0.xy;
                                u_xlat10_4.xyz = tex2D(_StateTex, u_xlat16_2.xy).xyz;
                                u_xlat0_3.xyz = u_xlat0_3.xxx * float3(0.200000003, 0.200000003, 0.200000003) + u_xlat10_4.xyz;
                                u_xlat0_3.xyz = clamp(u_xlat0_3.xyz, 0.0, 1.0);
                                u_xlat12 = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
                                u_xlat12 = rsqrt(u_xlat12);
                                u_xlat3.xyz = float3(u_xlat12, u_xlat12, u_xlat12) * i.vs_NORMAL0.xyz;
                                u_xlat12 = dot(u_xlat3.xyz, i.vs_TEXCOORD1.xyz);
                                u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
                                u_xlat12 = u_xlat12 + -0.5;
                                u_xlat10_3.xyz = tex2D(_RimTex, float2(u_xlat12, u_xlat12)).xyz;
                                u_xlat0_3.xyz = u_xlat10_3.xyz * _DamageRimColor.xyz + u_xlat0_3.xyz;
                                u_xlat16_2.xyz = u_xlat10_3.xyz * _RimColor.xyz;
                                u_xlat16_1.xyz = u_xlat0_3.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
                                u_xlat16_2.w = 0.0;
                                result = u_xlat16_1 + u_xlat16_2;
                                return result;
                        }

                        ENDCG
                }
        }
        SubShader
        {
                LOD 990
                Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
                Pass
                {
                        LOD 990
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
                                float3 vs_TEXCOORD1 : TEXCOORD1;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        // float3 _WorldSpaceCameraPos;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float u_xlat6;
                        float4 _DamageRimColor;
                        float4 _RimColor;
                        float _Dimmed;
                        sampler2D _BumpMap;
                        sampler2D _MainTex;
                        sampler2D _AlphaTex;
                        sampler2D _StateTex;
                        sampler2D _RimTex;
                        float3 u_xlat0_3;
                        float u_xlat10_0;
                        float4 u_xlat16_1;
                        float4 u_xlat10_1;
                        float4 u_xlat16_2;
                        float3 u_xlat3;
                        float3 u_xlat10_3;
                        float3 u_xlat10_4;
                        float u_xlatb4;
                        float u_xlat16_6;
                        float u_xlat12;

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
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
                                u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
                                u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
                                u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
                                u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
                                u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
                                u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
                                u_xlat6 = rsqrt(u_xlat6);
                                u_xlat0.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
                                o.vs_TEXCOORD1.xyz = u_xlat0.xyz;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0 = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
                                u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
                                u_xlat16_2.x = u_xlat10_1.w * u_xlat10_0 + -0.5;
                                u_xlat16_6 = u_xlat10_0 * u_xlat10_1.w;
                                u_xlat0_3.x = dot(u_xlat10_1.xyz, float3(0.300000012, 0.589999974, 0.109999999));
                                u_xlat16_1.w = u_xlat16_6 * _Dimmed;
                                u_xlatb4 = u_xlat16_2.x<0.0;
                                if(((int(u_xlatb4) * -1))!=0){discard;}
                                u_xlat10_4.xy = tex2D(_BumpMap, i.vs_TEXCOORD0.xy).xy;
                                u_xlat16_2.xy = u_xlat10_4.xy * float2(2.0, 2.0) + float2(-1.0, -1.0);
                                u_xlat16_2.xy = u_xlat16_2.xy * float2(0.0700000003, 0.0700000003) + i.vs_TEXCOORD0.xy;
                                u_xlat10_4.xyz = tex2D(_StateTex, u_xlat16_2.xy).xyz;
                                u_xlat0_3.xyz = u_xlat0_3.xxx * float3(0.200000003, 0.200000003, 0.200000003) + u_xlat10_4.xyz;
                                u_xlat0_3.xyz = clamp(u_xlat0_3.xyz, 0.0, 1.0);
                                u_xlat12 = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
                                u_xlat12 = rsqrt(u_xlat12);
                                u_xlat3.xyz = float3(u_xlat12, u_xlat12, u_xlat12) * i.vs_NORMAL0.xyz;
                                u_xlat12 = dot(u_xlat3.xyz, i.vs_TEXCOORD1.xyz);
                                u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
                                u_xlat12 = u_xlat12 + -0.5;
                                u_xlat10_3.xyz = tex2D(_RimTex, float2(u_xlat12, u_xlat12)).xyz;
                                u_xlat0_3.xyz = u_xlat10_3.xyz * _DamageRimColor.xyz + u_xlat0_3.xyz;
                                u_xlat16_2.xyz = u_xlat10_3.xyz * _RimColor.xyz;
                                u_xlat16_1.xyz = u_xlat0_3.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
                                u_xlat16_2.w = 0.0;
                                result = u_xlat16_1 + u_xlat16_2;
                                return result;
                        }

                        ENDCG
                }
        }
}
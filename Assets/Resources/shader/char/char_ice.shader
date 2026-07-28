// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP/02_Char_ice"
{
        Properties
        {
                [Header(Ambient)] _MainTex ("Ambient Texture (RGB Channel)", 2D) = "white" {}
		        [Header(Ice)] _StateTex ("State Texture (RGB Channel)", 2D) = "white" {}
		        _BumpMap ("Bumpmap", 2D) = "bump" {}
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
                                float3 vs_TEXCOORD4 : TEXCOORD4;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        // float3 _WorldSpaceCameraPos;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float u_xlat2;
                        float u_xlat6;
                        float4 _DamageRimColor;
                        float4 _RimColor;
                        float _Dimmed;
                        sampler2D _BumpMap;
                        sampler2D _MainTex;
                        sampler2D _StateTex;
                        sampler2D _BRDFTex;
                        sampler2D _RimTex;
                        float3 u_xlat0_3;
                        float3 u_xlat16_1;
                        float3 u_xlat10_2;
                        float3 u_xlat10_3;
                        float3 u_xlat16_4;
                        float3 u_xlat5;
                        float3 u_xlat10_5;
                        float3 u_xlat16_6;
                        float u_xlat15;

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
                                o.vs_TEXCOORD4.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat0.xyz;
                                u_xlat0 = u_xlat1.yyyy * unity_MatrixVP_t[1];
                                u_xlat0 = unity_MatrixVP_t[0] * u_xlat1.xxxx + u_xlat0;
                                u_xlat0 = unity_MatrixVP_t[2] * u_xlat1.zzzz + u_xlat0;
                                o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat1.wwww + u_xlat0;
                                o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
                                u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
                                u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
                                u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
                                u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
                                u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
                                u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
                                u_xlat6 = rsqrt(u_xlat6);
                                u_xlat1.xyz = u_xlat0.xyz * float3(u_xlat6, u_xlat6, u_xlat6) + unity_WorldToObject_t[1].xyz;
                                u_xlat0.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
                                u_xlat6 = dot(u_xlat1.xyz, u_xlat1.xyz);
                                u_xlat6 = rsqrt(u_xlat6);
                                u_xlat1.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat1.xyz;
                                u_xlat6 = dot(u_xlat0.xyz, u_xlat1.xyz);
                                o.vs_TEXCOORD2.xyz = u_xlat1.xyz;
                                o.vs_TEXCOORD1.xyz = u_xlat0.xyz;
                                u_xlat0.x = (-u_xlat6) + 1.0;
                                u_xlat2 = u_xlat0.x * u_xlat0.x;
                                u_xlat2 = u_xlat2 * u_xlat2;
                                o.vs_TEXCOORD3 = u_xlat2 * u_xlat0.x;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat0_3.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
                                u_xlat0_3.x = rsqrt(u_xlat0_3.x);
                                u_xlat0_3.xyz = u_xlat0_3.xxx * i.vs_NORMAL0.xyz;
                                u_xlat15 = dot(u_xlat0_3.xyz, i.vs_TEXCOORD2.xyz);
                                u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
                                u_xlat0_3.x = dot(u_xlat0_3.xyz, i.vs_TEXCOORD1.xyz);
                                u_xlat0_3.x = clamp(u_xlat0_3.x, 0.0, 1.0);
                                u_xlat5.x = u_xlat15 * 2.03400016;
                                u_xlat5.x = sin(u_xlat5.x);
                                u_xlat16_1.x = log2(u_xlat5.x);
                                u_xlat10_5.xy = tex2D(_BumpMap, i.vs_TEXCOORD0.xy).xy;
                                u_xlat16_6.xy = u_xlat10_5.xy * float2(2.0, 2.0) + float2(-1.0, -1.0);
                                u_xlat5.xy = u_xlat16_6.xy * float2(0.200000003, 0.200000003) + i.vs_TEXCOORD4.xy;
                                u_xlat5.xy = u_xlat5.xy + float2(0.0, 0.5);
                                u_xlat10_5.xyz = tex2D(_StateTex, u_xlat5.xy).xyz;
                                u_xlat16_6.x = u_xlat10_5.y * 128.0;
                                u_xlat16_1.x = u_xlat16_1.x * u_xlat16_6.x;
                                u_xlat16_1.x = exp2(u_xlat16_1.x);
                                u_xlat16_1.x = u_xlat10_5.z * u_xlat16_1.x;
                                u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
                                u_xlat10_2.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
                                u_xlat16_6.xyz = u_xlat10_2.xyz * float3(0.142857149, 0.142857149, 0.142857149) + u_xlat10_5.xyz;
                                u_xlat5.x = u_xlat0_3.x * 0.5 + 0.49000001;
                                u_xlat10_5.xyz = tex2D(_BRDFTex, u_xlat5.xx).xyz;
                                u_xlat5.xyz = u_xlat10_5.xyz * float3(1.0, 0.25, 0.139999986) + float3(0.0, 0.75, 0.860000014);
                                u_xlat5.xyz = u_xlat5.xyz * u_xlat16_6.xyz;
                                u_xlat5.xyz = clamp(u_xlat5.xyz, 0.0, 1.0);
                                u_xlat5.xyz = u_xlat16_1.xxx * float3(0.109999999, 0.209999993, 0.180000007) + u_xlat5.xyz;
                                u_xlat10_2.xyz = tex2D(_RimTex, u_xlat0_3.xx).xyz;
                                u_xlat0_3.x = u_xlat0_3.x + -0.5;
                                u_xlat10_3.xyz = tex2D(_RimTex, u_xlat0_3.xx).xyz;
                                u_xlat16_1.xyz = u_xlat10_3.xyz * _DamageRimColor.xyz;
                                u_xlat16_4.xyz = u_xlat10_3.xyz * _RimColor.xyz;
                                u_xlat16_1.xyz = u_xlat10_2.xyz * float3(0.319999993, 0.569999993, 0.519999981) + u_xlat16_1.xyz;
                                u_xlat0_3.xyz = u_xlat5.xyz + u_xlat16_1.xyz;
                                result.xyz = u_xlat0_3.xyz * float3(_Dimmed, _Dimmed, _Dimmed) + u_xlat16_4.xyz;
                                result.w = 1.0;
                                return result;
                        }

                        ENDCG
                }
                Pass
                {
                        LOD 1000
                        Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
                        Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
                        Stencil {
                                Comp Equal
                                Pass IncrWrap
                                Fail Keep
                                ZFail Keep
                        }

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
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float _Shadowheight;
                        float _ShadowlengthX;
                        float _ShadowlengthY;
                        float4 u_xlat0;
                        float3 u_xlat16_0;
                        float3 u_xlat1;
                        float u_xlat3;
                        float u_xlat16_6;
                        float _ShadowPower;
                        float _ShadowInput;

                        v2f vert(appdata i)
                        {
                                v2f o;
                                float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
                                float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
                                float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
                                u_xlat16_0.x = (-_ShadowlengthX);
                                u_xlat16_0.y = 1.0;
                                u_xlat16_0.z = _ShadowlengthY;
                                u_xlat16_6 = dot(u_xlat16_0.xyyz, u_xlat16_0.xyyz);
                                u_xlat16_6 = rsqrt(u_xlat16_6);
                                u_xlat16_0.xyz = float3(u_xlat16_6, u_xlat16_6, u_xlat16_6) * u_xlat16_0.xyz;
                                u_xlat1.xyz = i.in_POSITION0.yyy * unity_ObjectToWorld_t[1].xyz;
                                u_xlat1.xyz = unity_ObjectToWorld_t[0].xyz * i.in_POSITION0.xxx + u_xlat1.xyz;
                                u_xlat1.xyz = unity_ObjectToWorld_t[2].xyz * i.in_POSITION0.zzz + u_xlat1.xyz;
                                u_xlat1.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat1.xyz;
                                u_xlat3 = u_xlat1.y + (-_Shadowheight);
                                u_xlat3 = u_xlat3 / u_xlat16_0.y;
                                u_xlat1.xy = (-u_xlat16_0.xz) * float2(u_xlat3, u_xlat3) + u_xlat1.xz;
                                u_xlat0 = unity_MatrixVP_t[1] * float4(_Shadowheight, _Shadowheight, _Shadowheight, _Shadowheight);
                                u_xlat0 = unity_MatrixVP_t[0] * u_xlat1.xxxx + u_xlat0;
                                u_xlat0 = unity_MatrixVP_t[2] * u_xlat1.yyyy + u_xlat0;
                                o.vs_POSITION = u_xlat0 + unity_MatrixVP_t[3];
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                result.w = _ShadowInput * _ShadowPower;
                                result.xyz = float3(0.0, 0.0, 0.0);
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
                                float3 vs_TEXCOORD2 : TEXCOORD2;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        // float3 _WorldSpaceCameraPos;
                        float4 u_xlat0_4;
                        float4 u_xlat1;
                        float u_xlat6;
                        float4 _DamageRimColor;
                        float4 _RimColor;
                        float _Dimmed;
                        sampler2D _BumpMap;
                        sampler2D _MainTex;
                        sampler2D _StateTex;
                        sampler2D _BRDFTex;
                        sampler2D _RimTex;
                        float3 u_xlat0;
                        float3 u_xlat10_0;
                        float3 u_xlat16_1;
                        float3 u_xlat10_2;
                        float3 u_xlat10_3;
                        float3 u_xlat16_4;
                        float3 u_xlat5;
                        float3 u_xlat10_5;

                        v2f vert(appdata i)
                        {
                                v2f o;
                                float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
                                float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
                                float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
                                u_xlat0_4 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
                                u_xlat0_4 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0_4;
                                u_xlat0_4 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0_4;
                                u_xlat1 = u_xlat0_4 + unity_ObjectToWorld_t[3];
                                o.vs_TEXCOORD2.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat0_4.xyz;
                                u_xlat0_4 = u_xlat1.yyyy * unity_MatrixVP_t[1];
                                u_xlat0_4 = unity_MatrixVP_t[0] * u_xlat1.xxxx + u_xlat0_4;
                                u_xlat0_4 = unity_MatrixVP_t[2] * u_xlat1.zzzz + u_xlat0_4;
                                o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat1.wwww + u_xlat0_4;
                                o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
                                o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
                                u_xlat0_4.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
                                u_xlat0_4.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0_4.xyz;
                                u_xlat0_4.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0_4.xyz;
                                u_xlat0_4.xyz = u_xlat0_4.xyz + unity_WorldToObject_t[3].xyz;
                                u_xlat0_4.xyz = u_xlat0_4.xyz + (-i.in_POSITION0.xyz);
                                u_xlat6 = dot(u_xlat0_4.xyz, u_xlat0_4.xyz);
                                u_xlat6 = rsqrt(u_xlat6);
                                o.vs_TEXCOORD1.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0_4.xyz;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                u_xlat10_0.xy = tex2D(_BumpMap, i.vs_TEXCOORD0.xy).xy;
                                u_xlat16_1.xy = u_xlat10_0.xy * float2(2.0, 2.0) + float2(-1.0, -1.0);
                                u_xlat0.xy = u_xlat16_1.xy * float2(0.200000003, 0.200000003) + i.vs_TEXCOORD2.xy;
                                u_xlat0.xy = u_xlat0.xy + float2(0.0, 0.5);
                                u_xlat10_0.xyz = tex2D(_StateTex, u_xlat0.xy).xyz;
                                u_xlat10_2.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
                                u_xlat16_1.xyz = u_xlat10_2.xyz * float3(0.142857149, 0.142857149, 0.142857149) + u_xlat10_0.xyz;
                                u_xlat0.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
                                u_xlat0.x = rsqrt(u_xlat0.x);
                                u_xlat0.xyz = u_xlat0.xxx * i.vs_NORMAL0.xyz;
                                u_xlat0.x = dot(u_xlat0.xyz, i.vs_TEXCOORD1.xyz);
                                u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
                                u_xlat5.x = u_xlat0.x * 0.5 + 0.49000001;
                                u_xlat10_5.xyz = tex2D(_BRDFTex, u_xlat5.xx).xyz;
                                u_xlat5.xyz = u_xlat10_5.xyz * float3(1.0, 0.25, 0.139999986) + float3(0.0, 0.75, 0.860000014);
                                u_xlat5.xyz = u_xlat5.xyz * u_xlat16_1.xyz;
                                u_xlat5.xyz = clamp(u_xlat5.xyz, 0.0, 1.0);
                                u_xlat10_2.xyz = tex2D(_RimTex, u_xlat0.xx).xyz;
                                u_xlat0.x = u_xlat0.x + -0.5;
                                u_xlat10_3.xyz = tex2D(_RimTex, u_xlat0.xx).xyz;
                                u_xlat16_1.xyz = u_xlat10_3.xyz * _DamageRimColor.xyz;
                                u_xlat16_4.xyz = u_xlat10_3.xyz * _RimColor.xyz;
                                u_xlat16_1.xyz = u_xlat10_2.xyz * float3(0.319999993, 0.569999993, 0.519999981) + u_xlat16_1.xyz;
                                u_xlat0.xyz = u_xlat5.xyz + u_xlat16_1.xyz;
                                result.xyz = u_xlat0.xyz * float3(_Dimmed, _Dimmed, _Dimmed) + u_xlat16_4.xyz;
                                result.w = 1.0;
                                return result;
                        }

                        ENDCG
                }
        }
}
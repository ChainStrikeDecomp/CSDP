// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP/02_Char_maskUVTransparent"
{
        Properties
        {
                [Header(Ambient)] _MainTex ("Ambient Texture (RGB Channel)", 2D) = "white" {}
		        _ColorStrength ("Ambient Intensity", Float) = 1
		        _TintColor ("Ambient Color", Color) = (1,1,1,1)
		        [Header(BRDF)] _ThidTex ("Body,Mask Texture (RG)", 2D) = "white" {}
		        _BRDFTex ("BRDF (Gray)", 2D) = "white" {}
		        _BRDFColor ("BRDF Color", Color) = (1,1,1,1)
		        _UVTex ("UV Texture (RGB)", 2D) = "white" {}
		        _UVAdditive ("UV Texture Adiitive", Float) = 1
		        _XScrollSpeed ("X Scroll Speed", Float) = 1
		        _YScrollSpeed ("Y Scroll Speed", Float) = 1
		        [Header(Rim)] _RimTex ("Rim Texture (Gray)", 2D) = "black" {}
		        _OutRimColor ("Rim Color", Color) = (0.5,0.5,0.5,1)
		        _RimColor ("State Color", Color) = (0,0,0,1)
		        _DamageRimColor ("Damage Color", Color) = (0,0,0,1)
		        _BgRimTex ("BG Rim Texture (Gray)", 2D) = "white" {}
		        _BgRimheight ("BG Rim height", Range(-1, 1)) = 0
		        [Header(Shadow)] _ShadowPower ("Shadow Power", Range(0, 1)) = 1
		        _ShadowInput ("Don't Touch", Range(0, 1)) = 0.4
		        _ShadowlengthX ("Shadow length(Left/Right)", Range(-1, 1)) = 0
		        _ShadowlengthY ("Shadow length(Up/Down)", Range(-1, 1)) = 0
		        _Shadowheight ("Shadow height", Float) = 0.03
		        [Header(Dissolve)] _DissolveMap ("Dissolve Texture", 2D) = "white" {}
		        _DissolveVal ("Dissolve Value", Range(0, 1)) = 0
		        _LineWidth ("Line Width", Range(0, 1)) = 0.05
		        _LineColor ("Line Color", Color) = (1,1,1,1)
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
                        ColorMask 0

                        CGPROGRAM
                        #pragma vertex vert
                        #pragma fragment frag

                        #include "UnityCG.cginc"

                        struct appdata
                        {
                                float3 in_POSITION0 : POSITION;
                                float4 in_COLOR0 : COLOR0;
                        };

                        struct v2f
                        {
                                float4 vs_COLOR0 : COLOR0;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 u_xlat0;
                        float4 u_xlat1;

                        v2f vert(appdata i)
                        {
                                v2f o;
                                float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
                                float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
                                float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
                                o.vs_COLOR0 = i.in_COLOR0;
                                o.vs_COLOR0 = clamp(o.vs_COLOR0, 0.0, 1.0);
                                u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
                                u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
                                u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
                                u_xlat0 = u_xlat0 + unity_ObjectToWorld_t[3];
                                u_xlat1 = u_xlat0.yyyy * unity_MatrixVP_t[1];
                                u_xlat1 = unity_MatrixVP_t[0] * u_xlat0.xxxx + u_xlat1;
                                u_xlat1 = unity_MatrixVP_t[2] * u_xlat0.zzzz + u_xlat1;
                                o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat0.wwww + u_xlat1;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                result = i.vs_COLOR0;
                                return result;
                        }

                        ENDCG
                }
                Pass
                {
                        LOD 1000
                        Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
                        Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha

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
                                float2 vs_TEXCOORD2 : TEXCOORD2;
                                float3 vs_TEXCOORD1 : TEXCOORD1;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        // float3 _WorldSpaceCameraPos;
                        float _XScrollSpeed;
                        float _YScrollSpeed;
                        float4 _UVTex_ST;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float2 u_xlat4;
                        bool u_xlatb4;
                        float u_xlat6;
                        float4 _TintColor;
                        float _ColorStrength;
                        float _UVAdditive;
                        float4 _DamageRimColor;
                        float _Dimmed;
                        sampler2D _MainTex;
                        sampler2D _ThidTex;
                        sampler2D _UVTex;
                        sampler2D _RimTex;
                        float3 u_xlat0_3;
                        float3 u_xlat10_0;
                        float3 u_xlat10_1;
                        float3 u_xlat16_2;
                        float3 u_xlat16_3;
                        float3 u_xlat10_4;
                        float u_xlat10_12;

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
                                u_xlat0.xy = _Time.yy * float2(_XScrollSpeed, _YScrollSpeed);
                                bool2 u_xlatb4 = u_xlat0.xy >= -u_xlat0.xy;
                                u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
                                u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
                                u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
                                u_xlat0.xy = frac(u_xlat0.xy);
                                u_xlat1.xy = i.in_TEXCOORD0.xy * _UVTex_ST.xy + _UVTex_ST.zw;
                                u_xlat0.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
                                o.vs_TEXCOORD2.xy = u_xlat0.xy;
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
                                u_xlat0_3.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
                                u_xlat0_3.x = rsqrt(u_xlat0_3.x);
                                u_xlat0_3.xyz = u_xlat0_3.xxx * i.vs_NORMAL0.xyz;
                                u_xlat0_3.x = dot(u_xlat0_3.xyz, i.vs_TEXCOORD1.xyz);
                                u_xlat0_3.x = clamp(u_xlat0_3.x, 0.0, 1.0);
                                u_xlat0_3.xy = u_xlat0_3.xx + float2(-0.200000003, -0.5);
                                u_xlat10_4.xyz = tex2D(_RimTex, u_xlat0_3.yy).xyz;
                                u_xlat10_1.xyz = tex2D(_RimTex, u_xlat0_3.xx).xyz;
                                u_xlat16_2.xyz = u_xlat10_4.xyz * _DamageRimColor.xyz;
                                u_xlat16_2.xyz = u_xlat10_1.xyz * float3(0.400000006, 0.400000006, 0.400000006) + u_xlat16_2.xyz;
                                u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
                                u_xlat16_3.xyz = _TintColor.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
                                u_xlat16_2.xyz = u_xlat10_0.xyz * u_xlat16_3.xyz + u_xlat16_2.xyz;
                                u_xlat10_0.xyz = tex2D(_UVTex, i.vs_TEXCOORD2.xy).xyz;
                                u_xlat0_3.xyz = u_xlat10_0.xyz * float3(_UVAdditive, _UVAdditive, _UVAdditive);
                                u_xlat10_12 = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).y;
                                u_xlat16_2.xyz = u_xlat0_3.xyz * float3(u_xlat10_12, u_xlat10_12, u_xlat10_12) + u_xlat16_2.xyz;
                                u_xlat16_2.xyz = u_xlat16_2.xyz * _TintColor.xyz;
                                result.xyz = u_xlat16_2.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
                                result.w = 0.5;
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
                        ColorMask 0

                        CGPROGRAM
                        #pragma vertex vert
                        #pragma fragment frag

                        #include "UnityCG.cginc"

                        struct appdata
                        {
                                float3 in_POSITION0 : POSITION;
                                float4 in_COLOR0 : COLOR0;
                        };

                        struct v2f
                        {
                                float4 vs_COLOR0 : COLOR0;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        float4 u_xlat0;
                        float4 u_xlat1;

                        v2f vert(appdata i)
                        {
                                v2f o;
                                float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
                                float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
                                float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
                                o.vs_COLOR0 = i.in_COLOR0;
                                o.vs_COLOR0 = clamp(o.vs_COLOR0, 0.0, 1.0);
                                u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
                                u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
                                u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
                                u_xlat0 = u_xlat0 + unity_ObjectToWorld_t[3];
                                u_xlat1 = u_xlat0.yyyy * unity_MatrixVP_t[1];
                                u_xlat1 = unity_MatrixVP_t[0] * u_xlat0.xxxx + u_xlat1;
                                u_xlat1 = unity_MatrixVP_t[2] * u_xlat0.zzzz + u_xlat1;
                                o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat0.wwww + u_xlat1;
                                return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                                fixed4 result;
                                result = i.vs_COLOR0;
                                return result;
                        }

                        ENDCG
                }
                Pass
                {
                        LOD 990
                        Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
                        Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha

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
                                float2 vs_TEXCOORD2 : TEXCOORD2;
                                float3 vs_TEXCOORD1 : TEXCOORD1;
                                float4 vs_POSITION : SV_POSITION;
                        };

                        // float3 _WorldSpaceCameraPos;
                        float _XScrollSpeed;
                        float _YScrollSpeed;
                        float4 _UVTex_ST;
                        float4 u_xlat0;
                        float4 u_xlat1;
                        float2 u_xlat4;
                        bool u_xlatb4;
                        float u_xlat6;
                        float4 _TintColor;
                        float _ColorStrength;
                        float _UVAdditive;
                        float4 _DamageRimColor;
                        float _Dimmed;
                        sampler2D _MainTex;
                        sampler2D _ThidTex;
                        sampler2D _UVTex;
                        sampler2D _RimTex;
                        float3 u_xlat0_3;
                        float3 u_xlat10_0;
                        float3 u_xlat10_1;
                        float3 u_xlat16_2;
                        float3 u_xlat16_3;
                        float3 u_xlat10_4;
                        float u_xlat10_12;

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
                                u_xlat0.xy = _Time.yy * float2(_XScrollSpeed, _YScrollSpeed);
                                bool2 u_xlatb4 = u_xlat0.xy >= -u_xlat0.xy;
                                u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
                                u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
                                u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
                                u_xlat0.xy = frac(u_xlat0.xy);
                                u_xlat1.xy = i.in_TEXCOORD0.xy * _UVTex_ST.xy + _UVTex_ST.zw;
                                u_xlat0.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
                                o.vs_TEXCOORD2.xy = u_xlat0.xy;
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
                                u_xlat0_3.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
                                u_xlat0_3.x = rsqrt(u_xlat0_3.x);
                                u_xlat0_3.xyz = u_xlat0_3.xxx * i.vs_NORMAL0.xyz;
                                u_xlat0_3.x = dot(u_xlat0_3.xyz, i.vs_TEXCOORD1.xyz);
                                u_xlat0_3.x = clamp(u_xlat0_3.x, 0.0, 1.0);
                                u_xlat0_3.xy = u_xlat0_3.xx + float2(-0.200000003, -0.5);
                                u_xlat10_4.xyz = tex2D(_RimTex, u_xlat0_3.yy).xyz;
                                u_xlat10_1.xyz = tex2D(_RimTex, u_xlat0_3.xx).xyz;
                                u_xlat16_2.xyz = u_xlat10_4.xyz * _DamageRimColor.xyz;
                                u_xlat16_2.xyz = u_xlat10_1.xyz * float3(0.400000006, 0.400000006, 0.400000006) + u_xlat16_2.xyz;
                                u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
                                u_xlat16_3.xyz = _TintColor.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
                                u_xlat16_2.xyz = u_xlat10_0.xyz * u_xlat16_3.xyz + u_xlat16_2.xyz;
                                u_xlat10_0.xyz = tex2D(_UVTex, i.vs_TEXCOORD2.xy).xyz;
                                u_xlat0_3.xyz = u_xlat10_0.xyz * float3(_UVAdditive, _UVAdditive, _UVAdditive);
                                u_xlat10_12 = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).y;
                                u_xlat16_2.xyz = u_xlat0_3.xyz * float3(u_xlat10_12, u_xlat10_12, u_xlat10_12) + u_xlat16_2.xyz;
                                u_xlat16_2.xyz = u_xlat16_2.xyz * _TintColor.xyz;
                                result.xyz = u_xlat16_2.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
                                result.w = 0.5;
                                return result;
                        }

                        ENDCG
                }
        }
}
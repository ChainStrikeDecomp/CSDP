// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP_Char/legend_2PassTransparent"
{
	Properties
	{
		[Header(Ambient)] _MainTex ("Ambient Texture (RGB Channel)", 2D) = "white" {}
		_ColorStrength ("Ambient Intensity", Float) = 1
		_TintColor ("Ambient Color", Color) = (1,1,1,1)
		[Header(Legend)] _MaskTex ("Mask Texture (RGB Channel)", 2D) = "white" {}
		_PattenTex ("Patten Texture (RGB Channel)", 2D) = "black" {}
		_LegendColor ("Legend Color", Color) = (1,1,1,1)
		_LegendColorStrength ("Color Intensity", Float) = 2
		_Refraction ("Refraction", 2D) = "bump" {}
		_RefractionIntensity ("Refraction Intensity", Range(0, 1)) = 0.2
		_DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
		_DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
		[Header(Legend_Plus)] _MaskTex_Plus ("Mask Texture (RGB Channel)", 2D) = "white" {}
		_PattenTex_Plus ("Patten Texture (RGB Channel)", 2D) = "black" {}
		_LegendColor_Plus ("Legend Color", Color) = (1,1,1,1)
		_LegendColor2_Plus ("Legend Color2", Color) = (1,1,1,1)
		_LegendColorStrength_Plus ("Color Intensity", Float) = 2
		_Refraction_Plus ("Refraction", 2D) = "bump" {}
		_RefractionIntensity_Plus ("Refraction Intensity", Range(0, 1)) = 0.2
		_DispScrollSpeedX_Plus ("Map Scroll Speed X", Float) = 0
		_DispScrollSpeedY_Plus ("Map Scroll Speed Y", Float) = 0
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
		_Shadowheight ("Shadow height", Float) = 0
		_Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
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
				float2 vs_TEXCOORD3 : TEXCOORD3;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float _DispScrollSpeedX;
			float _DispScrollSpeedY;
			float4 _PattenTex_ST;
			float4 _Refraction_ST;
			float4 u_xlat1;
			float2 u_xlat4;
			bool u_xlatb4;
			float u_xlat6;
			float4 _TintColor;
			float _ColorStrength;
			float4 _LegendColor;
			float _LegendColorStrength;
			float _RefractionIntensity;
			float4 _RimColor;
			float4 _DamageRimColor;
			float _Dimmed;
			sampler2D _MainTex;
			sampler2D _RimTex;
			sampler2D _Refraction;
			sampler2D _MaskTex;
			sampler2D _PattenTex;
			float4 u_xlat0;
			float4 u_xlat10_0;
			float3 u_xlat10_1;
			float3 u_xlat16_2;
			float3 u_xlat16_3;
			float3 u_xlat16_4;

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
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
				o.vs_TEXCOORD2.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				o.vs_TEXCOORD1.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
				o.vs_TEXCOORD3.xy = i.in_TEXCOORD0.xy * _PattenTex_ST.xy + _PattenTex_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_Refraction, i.vs_TEXCOORD2.xy).xy;
				u_xlat0.xy = u_xlat10_0.xy * float2(_RefractionIntensity, _RefractionIntensity) + i.vs_TEXCOORD3.xy;
				u_xlat10_0.xyz = tex2D(_PattenTex, u_xlat0.xy).xyz;
				u_xlat10_1.xyz = tex2D(_MaskTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_2.xyz = u_xlat10_0.xyz * u_xlat10_1.xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz * _LegendColor.xyz;
				u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz * float3(_LegendColorStrength, _LegendColorStrength, _LegendColorStrength) + u_xlat10_0.xyz;
				u_xlat0.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat0.x = rsqrt(u_xlat0.x);
				u_xlat0.xyz = u_xlat0.xxx * i.vs_NORMAL0.xyz;
				u_xlat0.x = dot(u_xlat0.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat0.xy = u_xlat0.xx + float2(-0.200000003, -0.5);
				u_xlat10_0.xzw = tex2D(_RimTex, u_xlat0.xx).xyz;
				u_xlat10_1.xyz = tex2D(_RimTex, u_xlat0.yy).xyz;
				u_xlat16_3.xyz = u_xlat10_1.xyz * _DamageRimColor.xyz;
				u_xlat16_4.xyz = u_xlat10_1.xyz * _RimColor.xyz;
				u_xlat16_3.xyz = u_xlat10_0.xzw * float3(0.400000006, 0.400000006, 0.400000006) + u_xlat16_3.xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz * _TintColor.xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				result.xyz = u_xlat16_2.xyz * float3(_Dimmed, _Dimmed, _Dimmed) + u_xlat16_4.xyz;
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
				float2 vs_TEXCOORD3 : TEXCOORD3;
				float3 vs_TEXCOORD1 : TEXCOORD1;
				float3 vs_TEXCOORD2 : TEXCOORD2;
				float2 vs_TEXCOORD4 : TEXCOORD4;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float _DispScrollSpeedX_Plus;
			float _DispScrollSpeedY_Plus;
			float4 _PattenTex_Plus_ST;
			float4 _Refraction_Plus_ST;
			float4 u_xlat1;
			float2 u_xlat4;
			bool u_xlatb4;
			float u_xlat6;
			float4 _LegendColor_Plus;
			float4 _LegendColor2_Plus;
			float _LegendColorStrength_Plus;
			float _RefractionIntensity_Plus;
			float4 _DamageRimColor;
			float4 _OutRimColor;
			float _Dimmed;
			sampler2D _RimTex;
			sampler2D _Refraction_Plus;
			sampler2D _MaskTex_Plus;
			sampler2D _PattenTex_Plus;
			float4 u_xlat0;
			float4 u_xlat16_0;
			float3 u_xlat10_0;
			float4 u_xlat16_1;
			float3 u_xlat10_1;
			float3 u_xlat16_2;
			float3 u_xlat10_3;
			float3 u_xlat16_4;
			float3 u_xlat10_5;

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
				o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX_Plus, _DispScrollSpeedY_Plus);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Refraction_Plus_ST.xy + _Refraction_Plus_ST.zw;
				o.vs_TEXCOORD3.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				o.vs_TEXCOORD1.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
				o.vs_TEXCOORD4.xy = i.in_TEXCOORD0.xy * _PattenTex_Plus_ST.xy + _PattenTex_Plus_ST.zw;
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
				u_xlat10_5.xyz = tex2D(_RimTex, u_xlat0.xx).xyz;
				u_xlat0.x = u_xlat0.x + -0.5;
				u_xlat10_1.xyz = tex2D(_RimTex, u_xlat0.xx).xyz;
				u_xlat16_1.xyz = u_xlat10_1.xyz * _DamageRimColor.xyz;
				u_xlat16_2.xyz = u_xlat10_5.xyz * _OutRimColor.xyz + u_xlat16_1.xyz;
				u_xlat10_0.xy = tex2D(_Refraction_Plus, i.vs_TEXCOORD3.xy).xy;
				u_xlat0.xy = u_xlat10_0.xy * float2(_RefractionIntensity_Plus, _RefractionIntensity_Plus) + i.vs_TEXCOORD4.xy;
				u_xlat10_0.xyz = tex2D(_PattenTex_Plus, u_xlat0.xy).xyz;
				u_xlat10_3.xyz = tex2D(_MaskTex_Plus, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_4.xyz = u_xlat10_0.xyz * u_xlat10_3.xyz;
				u_xlat16_0.w = u_xlat10_3.x * _Dimmed;
				u_xlat16_4.xyz = u_xlat16_4.xyz * _LegendColor_Plus.xyz;
				u_xlat16_2.xyz = u_xlat16_4.xyz * float3(_LegendColorStrength_Plus, _LegendColorStrength_Plus, _LegendColorStrength_Plus) + u_xlat16_2.xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz + _LegendColor2_Plus.xyz;
				u_xlat16_0.xyz = u_xlat16_2.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				u_xlat16_1.w = 0.0;
				result = u_xlat16_0 + u_xlat16_1;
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
				float2 vs_TEXCOORD3 : TEXCOORD3;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float _DispScrollSpeedX;
			float _DispScrollSpeedY;
			float4 _PattenTex_ST;
			float4 _Refraction_ST;
			float4 u_xlat1;
			float2 u_xlat4;
			bool u_xlatb4;
			float u_xlat6;
			float4 _TintColor;
			float _ColorStrength;
			float4 _LegendColor;
			float _LegendColorStrength;
			float _RefractionIntensity;
			float4 _RimColor;
			float4 _DamageRimColor;
			float _Dimmed;
			sampler2D _MainTex;
			sampler2D _RimTex;
			sampler2D _Refraction;
			sampler2D _MaskTex;
			sampler2D _PattenTex;
			float4 u_xlat0;
			float4 u_xlat10_0;
			float3 u_xlat10_1;
			float3 u_xlat16_2;
			float3 u_xlat16_3;
			float3 u_xlat16_4;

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
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
				o.vs_TEXCOORD2.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				o.vs_TEXCOORD1.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
				o.vs_TEXCOORD3.xy = i.in_TEXCOORD0.xy * _PattenTex_ST.xy + _PattenTex_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_Refraction, i.vs_TEXCOORD2.xy).xy;
				u_xlat0.xy = u_xlat10_0.xy * float2(_RefractionIntensity, _RefractionIntensity) + i.vs_TEXCOORD3.xy;
				u_xlat10_0.xyz = tex2D(_PattenTex, u_xlat0.xy).xyz;
				u_xlat10_1.xyz = tex2D(_MaskTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_2.xyz = u_xlat10_0.xyz * u_xlat10_1.xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz * _LegendColor.xyz;
				u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz * float3(_LegendColorStrength, _LegendColorStrength, _LegendColorStrength) + u_xlat10_0.xyz;
				u_xlat0.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat0.x = rsqrt(u_xlat0.x);
				u_xlat0.xyz = u_xlat0.xxx * i.vs_NORMAL0.xyz;
				u_xlat0.x = dot(u_xlat0.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat0.xy = u_xlat0.xx + float2(-0.200000003, -0.5);
				u_xlat10_0.xzw = tex2D(_RimTex, u_xlat0.xx).xyz;
				u_xlat10_1.xyz = tex2D(_RimTex, u_xlat0.yy).xyz;
				u_xlat16_3.xyz = u_xlat10_1.xyz * _DamageRimColor.xyz;
				u_xlat16_4.xyz = u_xlat10_1.xyz * _RimColor.xyz;
				u_xlat16_3.xyz = u_xlat10_0.xzw * float3(0.400000006, 0.400000006, 0.400000006) + u_xlat16_3.xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz * _TintColor.xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				result.xyz = u_xlat16_2.xyz * float3(_Dimmed, _Dimmed, _Dimmed) + u_xlat16_4.xyz;
				result.w = 0.5;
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
				float2 vs_TEXCOORD3 : TEXCOORD3;
				float3 vs_TEXCOORD1 : TEXCOORD1;
				float3 vs_TEXCOORD2 : TEXCOORD2;
				float2 vs_TEXCOORD4 : TEXCOORD4;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float _DispScrollSpeedX_Plus;
			float _DispScrollSpeedY_Plus;
			float4 _PattenTex_Plus_ST;
			float4 _Refraction_Plus_ST;
			float4 u_xlat1;
			float2 u_xlat4;
			bool u_xlatb4;
			float u_xlat6;
			float4 _LegendColor_Plus;
			float4 _LegendColor2_Plus;
			float _LegendColorStrength_Plus;
			float _RefractionIntensity_Plus;
			float4 _DamageRimColor;
			float4 _OutRimColor;
			float _Dimmed;
			sampler2D _RimTex;
			sampler2D _Refraction_Plus;
			sampler2D _MaskTex_Plus;
			sampler2D _PattenTex_Plus;
			float4 u_xlat0;
			float4 u_xlat16_0;
			float3 u_xlat10_0;
			float4 u_xlat16_1;
			float3 u_xlat10_1;
			float3 u_xlat16_2;
			float3 u_xlat10_3;
			float3 u_xlat16_4;
			float3 u_xlat10_5;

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
				o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX_Plus, _DispScrollSpeedY_Plus);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Refraction_Plus_ST.xy + _Refraction_Plus_ST.zw;
				o.vs_TEXCOORD3.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				o.vs_TEXCOORD1.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
				o.vs_TEXCOORD4.xy = i.in_TEXCOORD0.xy * _PattenTex_Plus_ST.xy + _PattenTex_Plus_ST.zw;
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
				u_xlat10_5.xyz = tex2D(_RimTex, u_xlat0.xx).xyz;
				u_xlat0.x = u_xlat0.x + -0.5;
				u_xlat10_1.xyz = tex2D(_RimTex, u_xlat0.xx).xyz;
				u_xlat16_1.xyz = u_xlat10_1.xyz * _DamageRimColor.xyz;
				u_xlat16_2.xyz = u_xlat10_5.xyz * _OutRimColor.xyz + u_xlat16_1.xyz;
				u_xlat10_0.xy = tex2D(_Refraction_Plus, i.vs_TEXCOORD3.xy).xy;
				u_xlat0.xy = u_xlat10_0.xy * float2(_RefractionIntensity_Plus, _RefractionIntensity_Plus) + i.vs_TEXCOORD4.xy;
				u_xlat10_0.xyz = tex2D(_PattenTex_Plus, u_xlat0.xy).xyz;
				u_xlat10_3.xyz = tex2D(_MaskTex_Plus, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_4.xyz = u_xlat10_0.xyz * u_xlat10_3.xyz;
				u_xlat16_0.w = u_xlat10_3.x * _Dimmed;
				u_xlat16_4.xyz = u_xlat16_4.xyz * _LegendColor_Plus.xyz;
				u_xlat16_2.xyz = u_xlat16_4.xyz * float3(_LegendColorStrength_Plus, _LegendColorStrength_Plus, _LegendColorStrength_Plus) + u_xlat16_2.xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz + _LegendColor2_Plus.xyz;
				u_xlat16_0.xyz = u_xlat16_2.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				u_xlat16_1.w = 0.0;
				result = u_xlat16_0 + u_xlat16_1;
				return result;
			}

			ENDCG
		}
	}
}

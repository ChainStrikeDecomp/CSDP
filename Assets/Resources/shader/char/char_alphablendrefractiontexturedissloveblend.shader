// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP/02_Char_AlphablendRefractionTextureDissolveBlend"
{
	Properties
	{
		[Header(Ambient)] _MainTex ("Ambient Texture (RGB)", 2D) = "white" {}
		_ColorStrength ("Ambient Intensity", Float) = 1
		_TintColor ("Ambient Color", Color) = (1,1,1,1)
		[Header(Blend)] _SubTex ("Base Texture (RGB)", 2D) = "white" {}
		_Blend ("Blend", Range(0, 1)) = 1
		[Header(Rim)] _RimTex ("Rim Texture (Gray)", 2D) = "black" {}
		_OutRimColor ("Rim Color", Color) = (0.5,0.5,0.5,1)
		[Header(Refraction)] _Refraction ("Refraction", 2D) = "bump" {}
		_RefractionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
		_DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
		_DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
		[Header(Dissolve)] _DissolveMap ("Dissolve Texture", 2D) = "white" {}
	}
	SubShader
	{
		LOD 1000
		Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }
		Pass
		{
			LOD 1000
			Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }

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
				float4 vs_POSITION : SV_POSITION;
			};

			float _DispScrollSpeedX;
			float _DispScrollSpeedY;
			float4 _MainTex_ST;
			float4 _Refraction_ST;
			float4 u_xlat1;
			float2 u_xlat4;
			bool u_xlatb4;
			float _ColorStrength;
			float _RefractionIntensity;
			sampler2D _Refraction;
			sampler2D _MainTex;
			float4 u_xlat0;
			float4 u_xlat10_0;
			float u_xlat16_1;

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
				o.vs_COLOR0 = i.in_COLOR0 + i.in_COLOR0;
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
				o.vs_TEXCOORD1.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_Refraction, i.vs_TEXCOORD1.xy).xy;
				u_xlat16_1 = _RefractionIntensity * 0.200000003;
				u_xlat0.xy = u_xlat10_0.xy * float2(u_xlat16_1, u_xlat16_1) + i.vs_TEXCOORD0.xy;
				u_xlat10_0 = tex2D(_MainTex, u_xlat0.xy);
				u_xlat0 = u_xlat10_0 * i.vs_COLOR0;
				u_xlat0 = u_xlat0 * float4(_ColorStrength, _ColorStrength, _ColorStrength, _ColorStrength);
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
		Pass
		{
			LOD 1000
			Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 in_POSITION0 : POSITION;
				float4 in_COLOR0 : COLOR0;
				float3 in_NORMAL0 : NORMAL0;
				float2 in_TEXCOORD0 : TEXCOORD0;
			};

			struct v2f
			{
				float4 vs_COLOR0 : COLOR0;
				float3 vs_NORMAL0 : NORMAL0;
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float3 vs_TEXCOORD1 : TEXCOORD1;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float u_xlat6;
			float _ColorStrength;
			float _Blend;
			float4 _OutRimColor;
			sampler2D _SubTex;
			sampler2D _DissolveMap;
			sampler2D _RimTex;
			float4 u_xlat0;
			float4 u_xlat16_0;
			float4 u_xlat10_0;
			bool u_xlatb0;
			float4 u_xlat1;
			float4 u_xlat10_1;
			float3 u_xlatb1;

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
				o.vs_COLOR0 = i.in_COLOR0;
				o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				o.vs_TEXCOORD1.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0 = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy);
				u_xlat16_0 = u_xlat10_0 + (-float4(_Blend, _Blend, _Blend, _Blend));
				bool4 u_xlatb0 = u_xlat16_0 <  float4(0.0, 0.0, 0.0, 0.0);
				u_xlatb1.x = u_xlatb0.z || u_xlatb0.x;
				u_xlatb1.y = u_xlatb0.w || u_xlatb0.y;
				u_xlatb1.x = u_xlatb1.y || u_xlatb1.x;
				if(((int(u_xlatb1.x) * -1))!=0){discard;}
				u_xlat1.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat1.x = rsqrt(u_xlat1.x);
				u_xlat1.xyz = u_xlat1.xxx * i.vs_NORMAL0.xyz;
				u_xlat1.x = dot(u_xlat1.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat10_0 = tex2D(_RimTex, u_xlat1.xx);
				u_xlat0 = u_xlat10_0 * _OutRimColor;
				u_xlat0 = u_xlat0 * i.vs_COLOR0;
				u_xlat10_1 = tex2D(_SubTex, i.vs_TEXCOORD0.xy);
				u_xlat0 = u_xlat0 * float4(_ColorStrength, _ColorStrength, _ColorStrength, _ColorStrength) + u_xlat10_1;
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
	}
	SubShader
	{
		LOD 990
		Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }
		Pass
		{
			LOD 990
			Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }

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
				float4 vs_POSITION : SV_POSITION;
			};

			float _DispScrollSpeedX;
			float _DispScrollSpeedY;
			float4 _MainTex_ST;
			float4 _Refraction_ST;
			float4 u_xlat1;
			float2 u_xlat4;
			bool u_xlatb4;
			float _ColorStrength;
			float _RefractionIntensity;
			sampler2D _Refraction;
			sampler2D _MainTex;
			float4 u_xlat0;
			float4 u_xlat10_0;
			float u_xlat16_1;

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
				o.vs_COLOR0 = i.in_COLOR0 + i.in_COLOR0;
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
				o.vs_TEXCOORD1.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_Refraction, i.vs_TEXCOORD1.xy).xy;
				u_xlat16_1 = _RefractionIntensity * 0.200000003;
				u_xlat0.xy = u_xlat10_0.xy * float2(u_xlat16_1, u_xlat16_1) + i.vs_TEXCOORD0.xy;
				u_xlat10_0 = tex2D(_MainTex, u_xlat0.xy);
				u_xlat0 = u_xlat10_0 * i.vs_COLOR0;
				u_xlat0 = u_xlat0 * float4(_ColorStrength, _ColorStrength, _ColorStrength, _ColorStrength);
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
		Pass
		{
			LOD 990
			Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 in_POSITION0 : POSITION;
				float4 in_COLOR0 : COLOR0;
				float3 in_NORMAL0 : NORMAL0;
				float2 in_TEXCOORD0 : TEXCOORD0;
			};

			struct v2f
			{
				float4 vs_COLOR0 : COLOR0;
				float3 vs_NORMAL0 : NORMAL0;
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float3 vs_TEXCOORD1 : TEXCOORD1;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float u_xlat6;
			float _ColorStrength;
			float _Blend;
			float4 _OutRimColor;
			sampler2D _SubTex;
			sampler2D _DissolveMap;
			sampler2D _RimTex;
			float4 u_xlat0;
			float4 u_xlat16_0;
			float4 u_xlat10_0;
			bool u_xlatb0;
			float4 u_xlat1;
			float4 u_xlat10_1;
			float3 u_xlatb1;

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
				o.vs_COLOR0 = i.in_COLOR0;
				o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				o.vs_TEXCOORD1.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0 = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy);
				u_xlat16_0 = u_xlat10_0 + (-float4(_Blend, _Blend, _Blend, _Blend));
				bool4 u_xlatb0 = u_xlat16_0 <  float4(0.0, 0.0, 0.0, 0.0);
				u_xlatb1.x = u_xlatb0.z || u_xlatb0.x;
				u_xlatb1.y = u_xlatb0.w || u_xlatb0.y;
				u_xlatb1.x = u_xlatb1.y || u_xlatb1.x;
				if(((int(u_xlatb1.x) * -1))!=0){discard;}
				u_xlat1.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat1.x = rsqrt(u_xlat1.x);
				u_xlat1.xyz = u_xlat1.xxx * i.vs_NORMAL0.xyz;
				u_xlat1.x = dot(u_xlat1.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat10_0 = tex2D(_RimTex, u_xlat1.xx);
				u_xlat0 = u_xlat10_0 * _OutRimColor;
				u_xlat0 = u_xlat0 * i.vs_COLOR0;
				u_xlat10_1 = tex2D(_SubTex, i.vs_TEXCOORD0.xy);
				u_xlat0 = u_xlat0 * float4(_ColorStrength, _ColorStrength, _ColorStrength, _ColorStrength) + u_xlat10_1;
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
	}
}

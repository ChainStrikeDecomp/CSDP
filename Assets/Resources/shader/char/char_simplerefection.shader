Shader "UP/02_Char_SimpleRefection"
{
	Properties
	{
		[Header(Ambient)] _MainTex ("Ambient Texture (RGB Channel)", 2D) = "white" {}
		_ColorStrength ("Ambient Intensity", Float) = 1
		_TintColor ("Ambient Color", Color) = (1,1,1,1)
		[Header(Reflection)] _Reflection ("Reflection", 2D) = "bump" {}
		_ReflectionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
		_DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
		_DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
		[Header(Dissolve)] _DissolveMap ("Dissolve Texture", 2D) = "white" {}
		_DissolveVal ("Dissolve Value", Range(0, 1)) = 0
		_LineWidth ("Line Width", Range(0, 1)) = 0.05
		_LineColor ("Line Color", Color) = (1,1,1,1)
		[Header(Dont Touch)] _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		LOD 1000
		Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry+1100" "RenderType" = "Opaque" }
		Pass
		{
			LOD 1000
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry+1100" "RenderType" = "Opaque" }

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
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float4 vs_POSITION : SV_POSITION;
			};

			float4 _Reflection_ST;
			float _DispScrollSpeedY;
			float _DispScrollSpeedX;
			float4 u_xlat0;
			float4 u_xlat1;
			float2 u_xlat4;
			bool u_xlatb4;
			float _ReflectionIntensity;
			float _Dimmed;
			float _ColorStrength;
			float4 _TintColor;
			sampler2D _Reflection;
			sampler2D _MainTex;
			float2 u_xlat0_2;
			float4 u_xlat10_0;
			float3 u_xlat16_1;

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
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Reflection_ST.xy + _Reflection_ST.zw;
				o.vs_TEXCOORD1.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_Reflection, i.vs_TEXCOORD1.xy).xy;
				u_xlat16_1.x = _ReflectionIntensity * 0.200000003;
				u_xlat0_2.xy = u_xlat10_0.xy * u_xlat16_1.xx + i.vs_TEXCOORD0.xy;
				u_xlat10_0 = tex2D(_MainTex, u_xlat0_2.xy);
				u_xlat16_1.xyz = float3(_ColorStrength, _ColorStrength, _ColorStrength) * _TintColor.xyz;
				u_xlat16_1.xyz = u_xlat10_0.xyz * u_xlat16_1.xyz;
				result.w = u_xlat10_0.w * _Dimmed;
				result.xyz = u_xlat16_1.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				return result;
			}

			ENDCG
		}
	}
	SubShader
	{
		LOD 990
		Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry+1100" "RenderType" = "Opaque" }
		Pass
		{
			LOD 990
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry+1100" "RenderType" = "Opaque" }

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
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float4 vs_POSITION : SV_POSITION;
			};

			float4 _Reflection_ST;
			float _DispScrollSpeedY;
			float _DispScrollSpeedX;
			float4 u_xlat0;
			float4 u_xlat1;
			float2 u_xlat4;
			bool u_xlatb4;
			float _ReflectionIntensity;
			float _Dimmed;
			float _ColorStrength;
			float4 _TintColor;
			sampler2D _Reflection;
			sampler2D _MainTex;
			float2 u_xlat0_2;
			float4 u_xlat10_0;
			float3 u_xlat16_1;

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
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Reflection_ST.xy + _Reflection_ST.zw;
				o.vs_TEXCOORD1.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_Reflection, i.vs_TEXCOORD1.xy).xy;
				u_xlat16_1.x = _ReflectionIntensity * 0.200000003;
				u_xlat0_2.xy = u_xlat10_0.xy * u_xlat16_1.xx + i.vs_TEXCOORD0.xy;
				u_xlat10_0 = tex2D(_MainTex, u_xlat0_2.xy);
				u_xlat16_1.xyz = float3(_ColorStrength, _ColorStrength, _ColorStrength) * _TintColor.xyz;
				u_xlat16_1.xyz = u_xlat10_0.xyz * u_xlat16_1.xyz;
				result.w = u_xlat10_0.w * _Dimmed;
				result.xyz = u_xlat16_1.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				return result;
			}

			ENDCG
		}
	}
	SubShader
	{
		LOD 900
		Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry+1100" "RenderType" = "Opaque" }
		Pass
		{
			LOD 900
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry+1100" "RenderType" = "Opaque" }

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
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float4 vs_POSITION : SV_POSITION;
			};

			float4 _Reflection_ST;
			float _DispScrollSpeedY;
			float _DispScrollSpeedX;
			float4 u_xlat0;
			float4 u_xlat1;
			float2 u_xlat4;
			bool u_xlatb4;
			float _ReflectionIntensity;
			float _Dimmed;
			float _ColorStrength;
			float4 _TintColor;
			sampler2D _Reflection;
			sampler2D _MainTex;
			float2 u_xlat0_2;
			float4 u_xlat10_0;
			float3 u_xlat16_1;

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
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Reflection_ST.xy + _Reflection_ST.zw;
				o.vs_TEXCOORD1.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_Reflection, i.vs_TEXCOORD1.xy).xy;
				u_xlat16_1.x = _ReflectionIntensity * 0.200000003;
				u_xlat0_2.xy = u_xlat10_0.xy * u_xlat16_1.xx + i.vs_TEXCOORD0.xy;
				u_xlat10_0 = tex2D(_MainTex, u_xlat0_2.xy);
				u_xlat16_1.xyz = float3(_ColorStrength, _ColorStrength, _ColorStrength) * _TintColor.xyz;
				u_xlat16_1.xyz = u_xlat10_0.xyz * u_xlat16_1.xyz;
				result.w = u_xlat10_0.w * _Dimmed;
				result.xyz = u_xlat16_1.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				return result;
			}

			ENDCG
		}
		Pass
		{
			LOD 900
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry+1100" "RenderType" = "Opaque" }
			Cull Front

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
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float4 vs_POSITION : SV_POSITION;
			};

			float4 _Reflection_ST;
			float _DispScrollSpeedY;
			float _DispScrollSpeedX;
			float4 phase0_Output0_1;
			float4 u_xlat0;
			float4 u_xlat1;
			float2 u_xlat4;
			bool u_xlatb4;
			float _ReflectionIntensity;
			float _Dimmed;
			float4 _TintColor;
			sampler2D _Reflection;
			sampler2D _MainTex;
			float4 u_xlat16_0;
			float4 u_xlat10_0;
			float2 u_xlat16_1;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				u_xlat0.xyz = i.in_POSITION0.yyy * unity_ObjectToWorld_t[1].xyz;
				u_xlat0.xyz = unity_ObjectToWorld_t[0].xyz * i.in_POSITION0.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_ObjectToWorld_t[2].xyz * i.in_POSITION0.zzz + u_xlat0.xyz;
				u_xlat0.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat0.xyz;
				u_xlat1 = (-u_xlat0.yyyy) * unity_MatrixVP_t[1];
				u_xlat1 = unity_MatrixVP_t[0] * u_xlat0.xxxx + u_xlat1;
				u_xlat0 = unity_MatrixVP_t[2] * u_xlat0.zzzz + u_xlat1;
				o.vs_POSITION = u_xlat0 + unity_MatrixVP_t[3];
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Reflection_ST.xy + _Reflection_ST.zw;
				u_xlat0.zw = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				u_xlat0.xy = i.in_TEXCOORD0.xy;
				phase0_Output0_1 = u_xlat0;
				o.vs_TEXCOORD0 = phase0_Output0_1.xy;
				o.vs_TEXCOORD1 = phase0_Output0_1.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_Reflection, i.vs_TEXCOORD1.xy).xy;
				u_xlat16_1.x = _ReflectionIntensity * 0.200000003;
				u_xlat16_1.xy = u_xlat10_0.xy * u_xlat16_1.xx + i.vs_TEXCOORD0.xy;
				u_xlat10_0 = tex2D(_MainTex, u_xlat16_1.xy);
				u_xlat16_0 = u_xlat10_0 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
				u_xlat16_0 = u_xlat16_0 * _TintColor;
				result = u_xlat16_0 * float4(0.5, 0.800000012, 0.699999988, 1.0);
				return result;
			}

			ENDCG
		}
	}
}

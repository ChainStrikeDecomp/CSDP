Shader "UP_Remain/Remain UI Alphamask"
{
    Properties
    {
        _MainTex ("Base (RGB), Alpha (A)", 2D) = "white" {}
		_MaskTex ("MaskTexture", 2D) = "white" {}
		_Color ("Color", Vector) = (0.5,0.5,0.5,0.5)
    }
    SubShader
    {
        LOD 200
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" "PreviewType"="Plane" }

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
                float4 vertex : POSITION;
                float2 in_TEXCOORD0 : TEXCOORD0;
                float2 in_TEXCOORD1 : TEXCOORD1;
                float4 in_COLOR0 : COLOR0;
            };

            struct v2f
            {
                float2 vs_TEXCOORD0 : TEXCOORD0;
                float2 vs_TEXCOORD1 : TEXCOORD1;
                float4 vs_COLOR0 : COLOR0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            sampler2D _MaskTex;
            float4 _MainTex_ST;
            float4 _MaskTex_ST;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.vs_TEXCOORD0 = TRANSFORM_TEX(v.in_TEXCOORD0, _MainTex);
                o.vs_TEXCOORD1 = TRANSFORM_TEX(v.in_TEXCOORD1, _MainTex);
                o.vs_COLOR0 = v.in_COLOR0;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // sample the texture
                fixed4 result = tex2D(_MainTex, i.vs_TEXCOORD0);
                result.xyz = result.xyz * i.vs_COLOR0.xyz;

                fixed4 maskSample = tex2D(_MaskTex, i.vs_TEXCOORD1);
                result.w = maskSample.x * i.vs_COLOR0.w;

                return result;
            }
            ENDCG

        }
    }
}

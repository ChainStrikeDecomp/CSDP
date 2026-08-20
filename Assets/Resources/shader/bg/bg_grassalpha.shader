
Shader "UP/01_Bg_grassAlpha"
{
    Properties
    {
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_MainTex("_MainTex", 2D) = "" {}
		_AlphaTex("_AlphaTex", 2D) = "" {}
		_Speed("_Speed", Range(0, 10)) = 0
		_DepthX("_DepthX", Range(0, 1)) = 0
		_DepthY("_DepthY", Range(0, 1)) = 0
		_DepthZ("_DepthZ", Range(0, 1)) = 0
		_ZeroHeight("_ZeroHeight", Float) = 1.0
		_Curve("_Curve", Range(0, 1000)) = 0
		_Dimmed("_Dimmed", Range(0, 1)) = 0
    }
    SubShader
    {
        Pass
        {
            CGPROGRAM

            #pragma vertex vert 
            #pragma fragment frag

            float4 vert(float4 vertexPos : POSITION) : SV_POSITION 
            {
                return UnityObjectToClipPos(vertexPos);
            }

            float4 frag(void) : COLOR
            {
                return float4(1.0, 0.0, 0.0, 1.0); 
            }

            ENDCG
        }
    }
}
    
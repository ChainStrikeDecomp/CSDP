
Shader "UP_FX/alphablend_valueUV"
{
    Properties
    {
		_MainTex("_MainTex", 2D) = "" {}
		_ColorStrength("_ColorStrength", Float) = 1.0
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_XScrollSpeed("_XScrollSpeed", Float) = 1.0
		_YScrollSpeed("_YScrollSpeed", Float) = 1.0
		_AlphaTex("_AlphaTex", 2D) = "" {}
		_AlphaXScrollSpeed("_AlphaXScrollSpeed", Float) = 1.0
		_AlphaYScrollSpeed("_AlphaYScrollSpeed", Float) = 1.0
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
    
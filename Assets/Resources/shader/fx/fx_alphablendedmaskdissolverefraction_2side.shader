
Shader "UP_FX/alphaBlendedMaskDissolveRefraction 2side"
{
    Properties
    {
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_ColorStrength("_ColorStrength", Float) = 1.0
		_MainTex("_MainTex", 2D) = "" {}
		_AlphaTex("_AlphaTex", 2D) = "" {}
		_AlphaMask("_AlphaMask", 2D) = "" {}
		_XScrollSpeed("_XScrollSpeed", Float) = 1.0
		_YScrollSpeed("_YScrollSpeed", Float) = 1.0
		_DissolveMap("_DissolveMap", 2D) = "" {}
		_DissolveVal("_DissolveVal", Range(-0.2, 1.2)) = -0.2
		_LineWidth("_LineWidth", Range(0, 0.2)) = 0
		_LineColor("_LineColor", Color) = (1, 1, 1, 1)
		_Refraction("_Refraction", 2D) = "" {}
		_RefractionIntensity("_RefractionIntensity", Range(0, 1)) = 0
		_DispScrollSpeedX("_DispScrollSpeedX", Float) = 1.0
		_DispScrollSpeedY("_DispScrollSpeedY", Float) = 1.0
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
    
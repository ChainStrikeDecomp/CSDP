
Shader "UP/02_Char_AlphablendRefractionTextureDissolveBlend_awake"
{
    Properties
    {
		_MainTex("_MainTex", 2D) = "" {}
		_ColorStrength("_ColorStrength", Float) = 1.0
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_RimTex("_RimTex", 2D) = "" {}
		_OutRimColor("_OutRimColor", Color) = (1, 1, 1, 1)
		_Refraction("_Refraction", 2D) = "" {}
		_RefractionIntensity("_RefractionIntensity", Range(0, 1)) = 0
		_DispScrollSpeedX("_DispScrollSpeedX", Float) = 1.0
		_DispScrollSpeedY("_DispScrollSpeedY", Float) = 1.0
		_DissolveMap("_DissolveMap", 2D) = "" {}
		_DissolveVal("_DissolveVal", Range(0, 1)) = 0
		_LineWidth("_LineWidth", Range(0, 1)) = 0
		_LineColor("_LineColor", Color) = (1, 1, 1, 1)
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
    
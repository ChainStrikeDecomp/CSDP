
Shader "UP_FX/add_blur+110"
{
    Properties
    {
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_ColorStrength("_ColorStrength", Float) = 1.0
		_MainTex("_MainTex", 2D) = "" {}
		_DistortionTex("_DistortionTex", 2D) = "" {}
		_BlurFactor("_BlurFactor", Float) = 1.0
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
    
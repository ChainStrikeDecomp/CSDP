
Shader "UP/01_Bg_selfIllumination"
{
    Properties
    {
		_Intensity("_Intensity", Float) = 1.0
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_MainTex("_MainTex", 2D) = "" {}
		_outRimColor("_outRimColor", Color) = (1, 1, 1, 1)
		_outRimPower("_outRimPower", Float) = 1.0
		_outRimPowerCurve("_outRimPowerCurve", Float) = 1.0
		_RimColor("_RimColor", Color) = (1, 1, 1, 1)
		_RimPower("_RimPower", Float) = 1.0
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
    
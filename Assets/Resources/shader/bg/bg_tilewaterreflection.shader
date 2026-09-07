
Shader "UP/01_Bg_tileWaterReflection"
{
    Properties
    {
		_ReflectionIntensity("_ReflectionIntensity", Float) = 1.0
		_DispScrollSpeedX("_DispScrollSpeedX", Float) = 1.0
		_DispScrollSpeedY("_DispScrollSpeedY", Float) = 1.0
		_LightIntensity("_LightIntensity", Range(0, 1)) = 0
		_Color("_Color", Color) = (1, 1, 1, 1)
		_MainTex("_MainTex", 2D) = "" {}
		_SubTex("_SubTex", 2D) = "" {}
		_Reflection("_Reflection", 2D) = "" {}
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
    
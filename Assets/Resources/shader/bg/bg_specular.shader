
Shader "UP/01_Bg_Specular"
{
    Properties
    {
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_MainTex("_MainTex", 2D) = "" {}
		_SpecTex("_SpecTex", 2D) = "" {}
		_Fresnel("_Fresnel", Float) = 1.0
		_AnisoOffset("_AnisoOffset", Range(-1, 1)) = -1
		_AnisoTick("_AnisoTick", Range(0.008, 0.03)) = 0.008
		_HairSpecularColor("_HairSpecularColor", Color) = (1, 1, 1, 1)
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
    
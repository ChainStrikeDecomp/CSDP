
Shader "UP_FX/Obj_Dissolve2_side_ColorStrength"
{
    Properties
    {
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_ColorStrength("_ColorStrength", Float) = 1.0
		_MainTex("_MainTex", 2D) = "" {}
		_SpecTex("_SpecTex", 2D) = "" {}
		_Fresnel("_Fresnel", Float) = 1.0
		_SpecularColor("_SpecularColor", Color) = (1, 1, 1, 1)
		_RimTex("_RimTex", 2D) = "" {}
		_OutRimColor("_OutRimColor", Color) = (1, 1, 1, 1)
		_DissolveMap("_DissolveMap", 2D) = "" {}
		_DissolveVal("_DissolveVal", Range(0, 1)) = 0
		_LineWidth("_LineWidth", Range(0, 1)) = 0
		_LineColor("_LineColor", Color) = (1, 1, 1, 1)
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
    
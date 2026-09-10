
Shader "UP/04_ETC_Gem"
{
    Properties
    {
		_Color("_Color", Color) = (1, 1, 1, 1)
		_Shininess("_Shininess", Range(0, 10)) = 0
		_ReflectTex("_ReflectTex", Cube) = "" {}
		_RefractTex("_RefractTex", Cube) = "" {}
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
    
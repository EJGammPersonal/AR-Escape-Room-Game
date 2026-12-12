// Draws only the shadows that fall on it, so virtual objects can cast shadows onto the real floor
// seen through the camera. Everywhere else it is fully transparent.
Shader "Physics Playground/Shadow Only"
{
    Properties
    {
        _ShadowStrength ("Shadow strength", Range(0, 1)) = 0.5
    }
    SubShader
    {
        // Drawn with the opaque queue so the directional light's shadows reach it.
        Tags { "Queue" = "AlphaTest+49" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #include "UnityCG.cginc"
            #include "AutoLight.cginc"

            float _ShadowStrength;

            struct v2f
            {
                float4 pos : SV_POSITION;
                SHADOW_COORDS(0)
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                TRANSFER_SHADOW(o);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return fixed4(0, 0, 0, (1 - SHADOW_ATTENUATION(i)) * _ShadowStrength);
            }
            ENDCG
        }
    }
    // The fallback's shadow caster pass puts the floor in the depth texture that screen-space shadows read.
    Fallback "VertexLit"
}

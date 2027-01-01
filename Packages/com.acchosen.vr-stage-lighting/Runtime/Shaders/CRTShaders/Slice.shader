Shader "VRSL/Slice"
{
    Properties
    {
        [NoScaleOffset]_MainTex("Input Texture", 2D) = "white" {}
        _RectOffset("Rect Offset", Vector) = (0,512,0,0)
        _RectSize("Rect Size", Vector) = (1920,568,0,0)
        
        _SourceSize("Source Size", Vector) = (1920,1080,0,0)
        _Rotation("Rotation", Float) = 0
    }
    SubShader
    {
        // Skybox is used to reliably display the material preview correctly
        Tags { "RenderType"="Opaque" "PreviewType"="Skybox" }

        Blend One Zero
        //Optional
        Lighting Off
        ZTest Always
        ZWrite Off

        Pass
        {
            Name "Slice Pass"

            CGPROGRAM
            #include "UnityCG.cginc"
            #include "Packages/com.acchosen.vr-stage-lighting/Runtime/Shaders/Shared/CRTStandard2D.cginc"

            #pragma vertex crt_vert
            #pragma fragment frag

            // todo: gpu instancing? (tho does it really matter here at all?)
            sampler2D _MainTex;
            float2 _RectOffset;
            float2 _RectSize;
            float2 _SourceSize;
            float _Rotation;
            
            // source: https://stackoverflow.com/questions/28074977/rotating-a-texture-on-a-fragment-shader-in-glsl-es
            float2 rotate(float2 coord, float2 pivot, float angle)
            {
                float sin_factor = sin(angle);
                float cos_factor = cos(angle);
                
                float2x2 mat = float2x2(
                    cos_factor, sin_factor, 
                    -sin_factor, cos_factor);
                
                coord = mul(coord - pivot, mat);

                return coord + pivot;
            }

            float4 frag(crt_v2f i) : SV_Target
            {
                const float2 local = float2(i.crt_uv.x, 1.0 - i.crt_uv.y) * _RectSize; // flip Y
                float2 srcPx = _RectOffset + local + 0.5;
                const float2 pivot = _RectOffset + _RectSize * 0.5;
                
                srcPx = rotate(srcPx, pivot, radians(_Rotation));
                
                float2 srcUV = srcPx / _SourceSize;
                srcUV.y = 1.0 - srcUV.y; // Flip Y
                
                return tex2D(_MainTex, srcUV);
            }
            ENDCG
        }
    }
}
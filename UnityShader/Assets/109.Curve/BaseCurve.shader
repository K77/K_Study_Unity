Shader "Unlit/BaseCurve"
{
    Properties
    {
        _MainTex0 ("Texture0", 2D) = "clear" {}
        _MainTex1 ("Texture1", 2D) = "clear" {}
        _Blend ("blend", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent"
        "RenderType"="Transparent" }
        LOD 100
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        //ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
 //           #pragma multi_compile_fog

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex0;
            sampler2D _MainTex1;
            fixed _Blend;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;//TRANSFORM_TEX(, _MainTex);
                
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                //i.uv = fixed2(i.uv.x,1-i.uv.y);
                fixed4 col0 = tex2D(_MainTex0, i.uv);

                if(i.uv.y < (sin(i.uv.x*2.0f*3.1415926f + _Time.y)+1)/2)
                    return fixed4(0,0,0,1);
                else
                    return fixed4(1,1,1,1);
            }
            ENDCG
        }
    }
}

Shader "Unlit/UI_Melt"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255

        _ColorMask ("Color Mask", Float) = 15

        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType" = "Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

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
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
        CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma multi_compile __ UNITY_UI_CLIP_RECT
            #pragma multi_compile __ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord  : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                float3 pos0:TEXCOORD2;
                float3 pos1:TEXCOORD3;
                float3 pos2:TEXCOORD4;
                float3 pos3:TEXCOORD5;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float4 _BallTransforms[20];
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            float4 _MainTex_ST;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);

                OUT.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);

                OUT.color = v.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
            half4 color = half4(0,0,0,0);
            //for(int i=0;i<20;i++)
            {
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[0].x - _BallTransforms[0].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[1].x - _BallTransforms[1].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[2].x - _BallTransforms[2].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[3].x - _BallTransforms[3].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[4].x - _BallTransforms[4].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[5].x - _BallTransforms[5].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[6].x - _BallTransforms[6].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[7].x - _BallTransforms[7].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[8].x - _BallTransforms[8].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[9].x - _BallTransforms[9].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[10].x - _BallTransforms[10].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[11].x - _BallTransforms[11].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[12].x - _BallTransforms[12].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[13].x - _BallTransforms[13].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[14].x - _BallTransforms[14].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[15].x - _BallTransforms[15].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[16].x - _BallTransforms[16].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[17].x - _BallTransforms[17].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[18].x - _BallTransforms[18].yz - 1.5));
                color+= (tex2D(_MainTex, IN.texcoord*_BallTransforms[19].x - _BallTransforms[19].yz - 1.5));
                

            }
//                half4 color = (tex2D(_MainTex, IN.texcoord*4 - 0.5) + _TextureSampleAdd) * IN.color;

                

                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip (color.a - 0.001);
                #endif

                
                color.a = smoothstep(0.23, 0.3, color.a);
                
                //if(color2.a>0.2) color2.a =1;
                //else color2.a =0;
                
                return color;
            }
        ENDCG
        }
    }
}
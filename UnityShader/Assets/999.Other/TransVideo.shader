Shader "Corprus/Video/TransVideo"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
//		_LiuguangTex("Texture", 2D) = "white" {}
//		_ScrollXSpeed("xScrollValue",Range(-10,10)) = 2
//		_AddParam("addParam",Range(0.005,0.1)) = 0.03
	}
	SubShader
	{
		Tags { "RenderType"="Transparent" }

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			// make fog work
			//#pragma multi_compile_fog
			
			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct v2f
			{
				float2 uv : TEXCOORD0;
				UNITY_FOG_COORDS(1)
				float4 vertex : SV_POSITION;
			};

			sampler2D _MainTex;
			//float4 _MainTex_ST;
			//fixed _ScrollXSpeed;
			//uniform sampler2D _LiuguangTex;
			//float _AddParam;
			
			v2f vert (appdata v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				//o.uv = TRANSFORM_TEX(-v.uv, _MainTex);
				o.uv = float2(1,1) - v.uv ;
				//o.uv = v.uv;
				//UNITY_TRANSFER_FOG(o,o.vertex);
				return o;
			}
			
			fixed4 frag (v2f i) : SV_Target
			{
				// sample the texture
				fixed4 col = tex2D(_MainTex, float2(i.uv.x/2,i.uv.y));
				fixed4 col1 = tex2D(_MainTex, float2(i.uv.x / 2+0.5, i.uv.y));
				if (col1.r<0.5 && col1.g<0.5 && col1.b<0.5) {
					col.a = 0;
				}
				return col;
			}
			ENDCG

			ZWrite Off
			Blend SrcAlpha OneMinusSrcAlpha
		}
	}
}

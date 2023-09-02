Shader "Corprus/Video/OpacityBackSlide"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
		_LiuguangTex("Texture", 2D) = "white" {}
		_ScrollXSpeed("xScrollValue",Range(-10,10)) = 2
			_AddParam("addParam",Range(0,1)) = 1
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
			float4 _MainTex_ST;
			fixed _ScrollXSpeed;
			uniform sampler2D _LiuguangTex;
			int _AddParam;
			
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
				fixed4 col = tex2D(_MainTex, i.uv);
				fixed xScrollValue = _ScrollXSpeed * _Time.y;
				float2 scrolledUV = i.uv + fixed2(xScrollValue, 0.0f);
				float4 liuguangCol = tex2D(_LiuguangTex, scrolledUV);
				fixed4 finalRGBA = fixed4(col + _AddParam*liuguangCol);
				// apply fog
				//UNITY_APPLY_FOG(i.fogCoord, col);
				return finalRGBA;
			}
			ENDCG

			ZWrite Off
			Blend SrcAlpha OneMinusSrcAlpha
		}
	}
}

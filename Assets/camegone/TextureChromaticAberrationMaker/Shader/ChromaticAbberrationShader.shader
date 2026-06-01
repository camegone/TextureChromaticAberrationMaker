Shader "camegone/Unlit/ChromaticAbberrationShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _ShiftAmountX ("ShiftAmountX", Range(-1.0, 1.0)) = 0.01
        _ShiftAmountY ("ShiftAmountY", Range(-1.0, 1.0)) = 0.01
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog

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
            float _ShiftAmountX;
            float _ShiftAmountY;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // sample the texture
                fixed4 col_r = tex2D(_MainTex, fixed2(i.uv.x + _ShiftAmountX, i.uv.y + _ShiftAmountY));
                fixed4 col_g = tex2D(_MainTex, i.uv);
                fixed4 col_b = tex2D(_MainTex, fixed2(i.uv.x - _ShiftAmountX, i.uv.y - _ShiftAmountY));
                fixed4 col = fixed4(col_r.r, col_g.g, col_b.b, 1.0);
                // apply fog
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
}

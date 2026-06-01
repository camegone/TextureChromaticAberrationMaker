using UnityEngine;
using UnityEditor;

namespace camegone.ChromaticAberrationMaker {
    public class TextureChromaticAberrationMaker
    {
        private static readonly string SHADER_ABERRATION = "camegone/Unlit/ChromaticAbberrationShader";
        private static readonly string PROPERTY_MAINTEX = "_MainTex";
        private static readonly string PROPERTY_SHIFTX = "_ShiftAmountX";
        private static readonly string PROPERTY_SHIFTY = "_ShiftAmountY";

        /// <summary>
        /// Applies chromatic aberration to the given texture by offsetting the pixel colors.
        /// </summary>
        /// <param name="originalTexture">The original texture to apply chromatic aberration to.</param>
        /// <param name="aberrationAmountX">The amount of horizontal chromatic aberration. A positive value will shift the red color to the right, and a negative value will shift it to the left.</param>
        /// <param name="aberrationAmountY">The amount of vertical chromatic aberration. A positive value will shift the red color down, and a negative value will shift it up.</param>
        /// <returns>A new texture with chromatic aberration applied.</returns>
        public static Texture2D ApplyChromaticAberrationBlit(Texture2D originalTexture, float aberrationAmountX, float aberrationAmountY)
        {
            int width = originalTexture.width;
            int height = originalTexture.height;

            // initialize material
            Material mat = new Material(Shader.Find(SHADER_ABERRATION));
            mat.SetTexture(PROPERTY_MAINTEX, originalTexture);
            mat.SetFloat(PROPERTY_SHIFTX, aberrationAmountX);
            mat.SetFloat(PROPERTY_SHIFTY, aberrationAmountY);

            // create render texture
            RenderTexture renderTexture = new RenderTexture(width, height, 16);
            
            RenderTexture.active = renderTexture;
            Graphics.Blit(originalTexture, renderTexture, mat);

            // initialize new texture and copy data into it
            Texture2D dstTexture = new Texture2D(width, height);
            dstTexture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            dstTexture.Apply();

            RenderTexture.active = null;

            return dstTexture;
        }
    }
}
using UnityEngine;
using UnityEditor;

namespace camegone.ChromaticAberrationMaker {
    public class TextureChromaticAberrationMaker : MonoBehaviour
    {
        /// <summary>
        /// Applies chromatic aberration to the given texture by offsetting the pixel colors.
        /// </summary>
        /// <param name="originalTexture">The original texture to apply chromatic aberration to.</param>
        /// <param name="aberrationAmountX">The amount of horizontal chromatic aberration. A positive value will shift the red color to the right, and a negative value will shift it to the left.</param>
        /// <param name="aberrationAmountY">The amount of vertical chromatic aberration. A positive value will shift the red color down, and a negative value will shift it up.</param>
        /// <returns>A new texture with chromatic aberration applied.</returns>
        public static Texture2D ApplyChromaticAberration(Texture2D originalTexture, float aberrationAmountX, float aberrationAmountY)
        {
            int width = originalTexture.width;
            int height = originalTexture.height;
            int offsetX = Mathf.RoundToInt(aberrationAmountX * width);
            int offsetY = Mathf.RoundToInt(aberrationAmountY * height);

            // Get array of original texture pixels to faster access
            Color[] originalPixels = originalTexture.GetPixels();

            // Create a new texture and an array to store the new pixels
            Texture2D newTexture = new Texture2D(width, height);
            Color[] newPixels = new Color[originalPixels.Length];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // Apply chromatic aberration by offsetting the pixel colors
                    Color rPixel = GetPixelWithWrap(originalPixels, originalTexture, x + offsetX, y + offsetY);
                    Color gPixel = GetPixelWithWrap(originalPixels, originalTexture, x, y);
                    Color bPixel = GetPixelWithWrap(originalPixels, originalTexture, x - offsetX, y - offsetY);

                    newPixels[y * width + x] = new Color(rPixel.r, gPixel.g, bPixel.b, gPixel.a);
                }
            }

            // Apply the new pixels to the new texture
            newTexture.SetPixels(newPixels);
            newTexture.Apply();

            return newTexture;
        }


        /// <summary>
        /// Retrieves a pixel color from the given texture, wrapping around if the coordinates are outside the texture's bounds.
        /// </summary>
        /// <param name="pixels">The pixel array of the original texture.</param>
        /// <param name="originalTexture">The original texture.</param>
        /// <param name="x">The x-coordinate of the pixel to retrieve.</param>
        /// <param name="y">The y-coordinate of the pixel to retrieve.</param>
        /// <returns>The color of the pixel at the given coordinates, or the pixel at the wrapped coordinates if the original coordinates are outside the texture's bounds.</returns>
        private static Color GetPixelWithWrap(Color[] pixels, Texture2D originalTexture, int x, int y)
        {
            int width = originalTexture.width;
            int height = originalTexture.height;

            if ((0 <= x && x < width) && (0 <= y && y < height))
            {
                // Coordinates within the texture bounds, so return the pixel from the array (fast)
                return pixels[y * width + x];
            } else {
                // Coordinates outside the texture bounds, so use method to wrap around (slow)
                return originalTexture.GetPixel(x, y);
            }
        }
    }
}
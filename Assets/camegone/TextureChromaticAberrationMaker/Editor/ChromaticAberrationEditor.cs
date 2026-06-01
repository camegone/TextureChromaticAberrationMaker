using UnityEngine;
using UnityEditor;
using System.IO;

namespace camegone.ChromaticAberrationMaker {
    public class ChromaticAberrationEditor : Editor
    {
        /// <summary>
        /// Shows a window for applying chromatic aberration to a selected texture.
        /// </summary>
        [MenuItem("Assets/Texture/Apply Chromatic Aberration", true)]
        private static bool ValidateShowChromaticAberrationWindow()
        {
            return Selection.activeObject is Texture2D;
        }
        [MenuItem("Assets/Texture/Apply Chromatic Aberration", false)]
        public static void ShowChromaticAberrationWindow()
        {
            // Create an instance of the ChromaticAberrationWindow
            ChromaticAberrationWindow window = ScriptableObject.CreateInstance<ChromaticAberrationWindow>();

            // Set the window title
            window.titleContent = new GUIContent("Chromatic Aberration");

            // Set the window position
            window.position = new Rect(Screen.width / 2, Screen.height / 2, 400, 200);

            // Show the draggable window
            window.ShowUtility();
        }
    }

    public class ChromaticAberrationWindow : EditorWindow
    {
        /// <summary>
        /// This method is responsible for drawing the GUI elements in the Chromatic Aberration Window.
        /// It includes sliders for adjusting the aberration amount in the X and Y directions,
        /// and a button to apply the chromatic aberration effect to the selected texture.
        /// </summary>
        void OnGUI()
        {
            // Display a bold label for the chromatic aberration settings section
            GUILayout.Label("Chromatic Aberration Settings", EditorStyles.boldLabel);

            // Initialize variables for storing the aberration amount in the X and Y directions
            float aberrationAmountX = 1f;
            float aberrationAmountY = 1f;

            // Draw a slider for adjusting the aberration amount in the X and Y directions
            aberrationAmountX = EditorGUILayout.Slider("Aberration Amount % X", aberrationAmountX, -100f, 100f);
            aberrationAmountY = EditorGUILayout.Slider("Aberration Amount % Y", aberrationAmountY, -100f, 100f);

            // Draw a button labeled "Apply"
            // When the button is clicked, the ApplyChromaticAberration method is called with the adjusted aberration amounts
            if (GUILayout.Button("Apply"))
            {
                ApplyChromaticAberration(aberrationAmountX / 100f, aberrationAmountY / 100f);
                this.Close();
            }
        }

        /// <summary>
        /// Applies chromatic aberration to the selected texture and saves the modified texture as a new asset.
        /// </summary>
        /// <param name="amountX">The percentage of chromatic aberration in the X direction. A positive value will shift colors to the right, and a negative value will shift them to the left.</param>
        /// <param name="amountY">The percentage of chromatic aberration in the Y direction. A positive value will shift colors upwards, and a negative value will shift them downwards.</param>
        private void ApplyChromaticAberration(float amountX, float amountY)
        {
            Texture2D texture = Selection.activeObject as Texture2D;

            if (texture == null)
            {
                Debug.LogWarning("Please select a texture.");
                return;
            }

            Texture2D newTexture = TextureChromaticAberrationMaker.ApplyChromaticAberration(texture, amountX, amountY);
            if (newTexture != null)
            {
                string path = AssetDatabase.GetAssetPath(texture);
                string extension = Path.GetExtension(path);
                string newPath = AssetDatabase.GenerateUniqueAssetPath(path.Replace(extension, "_CA" + extension));

                byte[] imageData = null;
                if (extension == ".png")
                {
                    imageData = newTexture.EncodeToPNG();
                }
                else if (extension == ".jpg" || extension == ".jpeg")
                {
                    imageData = newTexture.EncodeToJPG();
                }
                else if (extension == ".exr")
                {
                    imageData = newTexture.EncodeToEXR();
                }
                else
                {
                    Debug.LogError("Unsupported texture format: " + extension);
                    return;
                }

                if (imageData != null)
                {
                    File.WriteAllBytes(newPath, imageData);
                    AssetDatabase.ImportAsset(newPath);
                    AssetDatabase.SaveAssets();
                    EditorUtility.FocusProjectWindow();
                    Selection.activeObject = AssetDatabase.LoadAssetAtPath<Texture2D>(newPath);
                    Debug.Log("Chromatic aberration applied and saved as: " + newPath);
                }
                else
                {
                    Debug.LogError("Failed to encode texture.");
                }
            }
            else
            {
                Debug.LogError("Failed to apply chromatic aberration.");
            }
        }
    }
}
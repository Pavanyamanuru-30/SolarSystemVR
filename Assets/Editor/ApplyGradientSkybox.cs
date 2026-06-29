using UnityEngine;
using UnityEditor;

public class ApplyGradientSkybox
{
    [MenuItem("Tools/Apply Perfect Mars Sky")]
    public static void ApplySkybox()
    {
        Material skybox = AssetDatabase.LoadAssetAtPath<Material>("Assets/Atmosphere/Mars Skybox.mat");
        if (skybox != null)
        {
            // Swap out the built-in Procedural physics shader for our custom Gradient shader
            Shader customShader = Shader.Find("Skybox/Mars Gradient");
            if (customShader != null)
            {
                skybox.shader = customShader;
                
                // These colors perfectly match the NASA reference image
                skybox.SetColor("_TopColor", new Color(0.75f, 0.68f, 0.54f));
                skybox.SetColor("_HorizonColor", new Color(0.85f, 0.70f, 0.50f));
                skybox.SetColor("_BottomColor", new Color(0.50f, 0.25f, 0.15f));
                
                skybox.SetFloat("_Intensity", 1.2f);
                skybox.SetFloat("_Exponent", 1.0f);
                
                EditorUtility.SetDirty(skybox);
                AssetDatabase.SaveAssets();
                DynamicGI.UpdateEnvironment(); 
                
                Debug.Log("Perfect Mars Gradient Sky applied!");
            }
            else
            {
                Debug.LogError("Could not find the 'Skybox/Mars Gradient' shader. Let Unity recompile first!");
            }
        }
    }
}

using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class SetMarsSkybox
{
    [MenuItem("Tools/Restore Mars Skybox")]
    public static void RestoreSkybox()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Terrain Demo Scene.unity");

        Material skybox = AssetDatabase.LoadAssetAtPath<Material>("Assets/Atmosphere/Mars Skybox.mat");
        if (skybox != null)
        {
            // Switch from the broken custom shader to Unity's native Procedural Skybox
            skybox.shader = Shader.Find("Skybox/Procedural");
            
            // Re-apply the old Mars atmospheric colors
            skybox.SetColor("_SkyTint", new Color(0.7f, 0.45f, 0.25f)); // Mars dusty orange
            skybox.SetColor("_GroundColor", new Color(0.4f, 0.2f, 0.1f)); // Mars dark red ground reflection
            skybox.SetFloat("_AtmosphereThickness", 1.2f); // Thicker for dust
            skybox.SetFloat("_Exposure", 1.2f);
            skybox.SetFloat("_SunSize", 0.04f);

            // Assign to the environment
            RenderSettings.skybox = skybox;
            
            EditorUtility.SetDirty(skybox);
            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene);
            
            Debug.Log("Mars Skybox Restored!");
        }
        else
        {
            Debug.LogError("Could not find Mars Skybox.mat");
        }
    }
}

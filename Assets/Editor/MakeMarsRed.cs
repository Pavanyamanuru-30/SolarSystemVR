using UnityEngine;
using UnityEditor;

public class MakeMarsRed
{
    [MenuItem("Tools/Make Mars Red")]
    public static void MakeRed()
    {
        Material skybox = AssetDatabase.LoadAssetAtPath<Material>("Assets/Atmosphere/Mars Skybox.mat");
        if (skybox != null)
        {
            // Push a deep, moody red/orange tint
            skybox.SetColor("_SkyTint", new Color(0.85f, 0.25f, 0.1f)); 
            
            // Darker crimson ground reflection
            skybox.SetColor("_GroundColor", new Color(0.5f, 0.1f, 0.05f)); 
            
            // Thicken the atmosphere to spread the red dust
            skybox.SetFloat("_AtmosphereThickness", 1.5f); 
            
            // Drop the exposure so the sky doesn't get "washed out" or blown out to white
            skybox.SetFloat("_Exposure", 0.85f); 
            
            EditorUtility.SetDirty(skybox);
            AssetDatabase.SaveAssets();
            
            // Re-bake the environmental lighting so the Cybertrucks reflect the new red sky
            DynamicGI.UpdateEnvironment(); 
            
            Debug.Log("Mars Skybox is now RED!");
        }
    }
}

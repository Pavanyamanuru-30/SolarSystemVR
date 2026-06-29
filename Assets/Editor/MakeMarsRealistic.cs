using UnityEngine;
using UnityEditor;

public class MakeMarsRealistic
{
    [MenuItem("Tools/Make Mars Realistic")]
    public static void MakeRealistic()
    {
        Material skybox = AssetDatabase.LoadAssetAtPath<Material>("Assets/Atmosphere/Mars Skybox.mat");
        if (skybox != null)
        {
            // Pale, dusty butterscotch/tan to match real NASA rover imagery
            skybox.SetColor("_SkyTint", new Color(0.75f, 0.68f, 0.54f)); 
            
            // Dusty ground reflection
            skybox.SetColor("_GroundColor", new Color(0.60f, 0.50f, 0.40f)); 
            
            // Moderate thickness to let some sunlight scatter but keep the hazy look
            skybox.SetFloat("_AtmosphereThickness", 1.2f); 
            
            // Restore normal exposure so it feels like daytime
            skybox.SetFloat("_Exposure", 1.0f); 
            
            EditorUtility.SetDirty(skybox);
            AssetDatabase.SaveAssets();
            
            // Re-bake the environmental lighting
            DynamicGI.UpdateEnvironment(); 
            
            Debug.Log("Mars Skybox is now NASA-accurate!");
        }
    }
}

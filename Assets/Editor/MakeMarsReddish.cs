using UnityEngine;
using UnityEditor;

public class MakeMarsReddish
{
    [MenuItem("Tools/Make Mars Reddish")]
    public static void MakeReddish()
    {
        Material skybox = AssetDatabase.LoadAssetAtPath<Material>("Assets/Atmosphere/Mars Skybox.mat");
        if (skybox != null)
        {
            // The default procedural skybox forces a blue "Earth" atmosphere unless we make it extremely thick
            // Setting thickness to 2.0+ forces the light scattering to turn red/orange (like a permanent sunset/dust storm)
            skybox.SetFloat("_AtmosphereThickness", 2.2f); 
            
            // Force a heavy red/orange tint over the entire sky
            skybox.SetColor("_SkyTint", new Color(1.0f, 0.35f, 0.1f)); 
            
            // Reddish ground reflection
            skybox.SetColor("_GroundColor", new Color(0.6f, 0.2f, 0.1f)); 
            
            // Boost exposure so it stays bright despite the thick dust
            skybox.SetFloat("_Exposure", 1.3f); 
            
            EditorUtility.SetDirty(skybox);
            AssetDatabase.SaveAssets();
            DynamicGI.UpdateEnvironment(); 
            
            Debug.Log("Mars Skybox is now REDDISH (Blue removed)!");
        }
    }
}

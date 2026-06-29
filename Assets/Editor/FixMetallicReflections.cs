using UnityEditor;
using UnityEngine;

public class FixMetallicReflections
{
    [MenuItem("Tools/Fix Metallic Reflections")]
    public static void FixReflections()
    {
        // Tell Unity to update the global environmental lighting map
        // This will fix the black Cybertrucks by reflecting the Mars skybox!
        DynamicGI.UpdateEnvironment();
        Lightmapping.Bake();
        Debug.Log("Reflections fixed and lighting baked!");
    }
}

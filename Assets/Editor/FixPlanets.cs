using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class FixPlanets
{
    [MenuItem("Tools/Fix Missing Planets and Scripts")]
    public static void FixAll()
    {
        // 1. Recreate materials and assign to planets
        Dictionary<string, string> planetMap = new Dictionary<string, string>
        {
            { "earthmap1k", "Earth" },
            { "jupitermap", "Jupiter" },
            { "mars_1k_color", "Mars" },
            { "mercurymap", "Mercury" },
            { "moonmap1k", "Moon" },
            { "neptunemap", "Neptune" },
            { "saturnmap", "Saturn" },
            { "uranusmap", "Uranus" },
            { "venusmap", "Venus" },
            { "sunmap", "Sun" }
        };

        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder("Assets/Materials/Planets")) AssetDatabase.CreateFolder("Assets/Materials", "Planets");

        foreach (var kvp in planetMap)
        {
            string texName = kvp.Key;
            string objName = kvp.Value;
            
            string texPath = "Assets/Textures/PlanetImages/" + texName + ".jpg";
            if (texName == "sunmap") texPath = "Assets/Textures/" + texName + ".jpg";

            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null)
            {
                Material mat = new Material(Shader.Find("Standard"));
                mat.mainTexture = tex;
                if (objName == "Sun")
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", Color.white * 2f);
                    mat.SetTexture("_EmissionMap", tex);
                }
                
                string matPath = "Assets/Materials/Planets/" + objName + "_Mat.mat";
                AssetDatabase.CreateAsset(mat, matPath);

                GameObject planetObj = GameObject.Find(objName);
                if (planetObj != null)
                {
                    MeshRenderer mr = planetObj.GetComponent<MeshRenderer>();
                    if (mr != null) mr.material = mat;
                }
            }
        }

        // 2. Clean up missing scripts (the yellow warning)
        int missingCount = 0;
        GameObject[] allObjects = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        foreach (GameObject go in allObjects)
        {
            int removed = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
            missingCount += removed;
        }
        
        Debug.Log("Successfully recreated planet materials and cleaned up " + missingCount + " missing scripts!");
    }
}

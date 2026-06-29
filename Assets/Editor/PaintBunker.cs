using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;

public class PaintBunker : MonoBehaviour
{
    [MenuItem("Tools/6. Paint Bunker (Fix Materials)")]
    public static void Paint()
    {
        // 1. Create the Materials Directory if it doesn't exist
        if (!AssetDatabase.IsValidFolder("Assets/Materials/Bunker"))
        {
            AssetDatabase.CreateFolder("Assets/Materials", "Bunker");
        }

        // 2. Create the URP Materials
        Material bodyMat = CreateURPMaterial("BunkerBody", new Color(0.7f, 0.75f, 0.8f), 0.6f, 0.3f); // Sleek light metallic gray/blue
        Material doorMat = CreateURPMaterial("BunkerDoor", new Color(0.2f, 0.2f, 0.25f), 0.8f, 0.5f); // Dark heavy metal
        
        // Create glowing cyan emissive material
        Material glowMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        glowMat.color = Color.white;
        glowMat.EnableKeyword("_EMISSION");
        glowMat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        glowMat.SetColor("_EmissionColor", new Color(0f, 0.8f, 1f) * 3f); // Bright Cyan
        AssetDatabase.CreateAsset(glowMat, "Assets/Materials/Bunker/BunkerGlow.mat");

        // 3. Find the Bunker
        AirlockLogic[] logics = Resources.FindObjectsOfTypeAll<AirlockLogic>();
        if (logics.Length == 0)
        {
            Debug.LogError("Could not find the Bunker to paint!");
            return;
        }

        GameObject bunker = logics[0].transform.root.gameObject;
        if (bunker.name == "City") bunker = logics[0].transform.parent.gameObject;

        // 4. Apply the materials
        int painted = 0;
        Renderer[] renderers = bunker.GetComponentsInChildren<Renderer>();
        foreach(Renderer rend in renderers)
        {
            Material[] mats = rend.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i] == null || mats[i].name.Contains("Error") || mats[i].shader.name.Contains("Error"))
                {
                    // The pink broken material becomes the glowing sci-fi light!
                    mats[i] = glowMat;
                }
                else if (rend.gameObject.name.ToLower().Contains("door"))
                {
                    // Door pieces get the dark metal
                    mats[i] = doorMat;
                }
                else
                {
                    // Everything else gets the main hull metal
                    mats[i] = bodyMat;
                }
            }
            rend.sharedMaterials = mats;
            painted++;
        }

        Debug.Log("SUCCESS! Painted " + painted + " pieces of the bunker. It now has URP Metallic and Emissive Glowing materials!");
    }

    private static Material CreateURPMaterial(string name, Color albedo, float metallic, float smoothness)
    {
        string path = "Assets/Materials/Bunker/" + name + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        
        mat.color = albedo;
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Smoothness", smoothness);
        return mat;
    }
}

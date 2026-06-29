using UnityEngine;
using UnityEditor;

public class RestoreMarsGround
{
    [MenuItem("Tools/Restore Mars Ground")]
    public static void Restore()
    {
        // Load the newly generated texture
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texture/pebbles_loose_tiled_contrast.jpg");
        if (tex == null) 
        {
            Debug.LogError("Could not find the new Mars dirt texture in Assets/Texture!");
            return;
        }

        // Create a new Standard material and assign the texture
        Material mat = new Material(Shader.Find("Standard"));
        mat.mainTexture = tex;
        // Add a slight reddish-orange tint for that authentic Mars look
        mat.color = new Color(0.9f, 0.6f, 0.5f); 
        
        // Save the material
        System.IO.Directory.CreateDirectory("Assets/Materials");
        AssetDatabase.CreateAsset(mat, "Assets/Materials/M_Mars_Dirt_Restored.mat");

        // Try to automatically find the ground object in the scene
        GameObject ground = GameObject.Find("Ground");
        if (ground == null) ground = GameObject.Find("Mars");
        if (ground == null) ground = GameObject.Find("Terrain");
        if (ground == null) ground = GameObject.Find("Mars Ground");

        if (ground != null)
        {
            MeshRenderer mr = ground.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.material = mat;
                Debug.Log("Successfully restored ground material on: " + ground.name);
            }
            else
            {
                Debug.Log("Found " + ground.name + " but it doesn't have a MeshRenderer. You will need to manually apply Assets/Materials/M_Mars_Dirt_Restored.mat");
            }
        }
        else
        {
            Debug.Log("Created M_Mars_Dirt_Restored.mat in the Materials folder! Drag and drop it onto your ground.");
        }
    }
}

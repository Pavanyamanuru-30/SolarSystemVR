using UnityEngine;
using UnityEditor;

public class VisualizeColliders : MonoBehaviour
{
    [MenuItem("Tools/1. HIGHLIGHT Invisible Walls (Red)")]
    public static void Highlight()
    {
        // Clean up any old ones
        GameObject[] oldVisuals = GameObject.FindGameObjectsWithTag("EditorOnly");
        foreach (GameObject g in oldVisuals) { if (g.name == "ColliderVisualizer") DestroyImmediate(g); }

        Collider[] colliders = Resources.FindObjectsOfTypeAll<Collider>();
        int count = 0;
        foreach (Collider col in colliders)
        {
            if (EditorUtility.IsPersistent(col.gameObject)) continue; // skip prefabs
            if (col.isTrigger) continue; // triggers don't block you
            if (col.bounds.size.magnitude < 1f) continue; // ignore tiny rocks
            if (col.gameObject.name.ToLower().Contains("terrain")) continue; // ignore the ground
            if (col.gameObject.name.ToLower().Contains("player")) continue; // ignore the player

            // Create a visible red cube matching the invisible collider
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "ColliderVisualizer";
            cube.tag = "EditorOnly";
            DestroyImmediate(cube.GetComponent<Collider>()); // Strip collision from the visualizer!
            
            cube.transform.position = col.bounds.center;
            
            // Adjust scale to match collider bounds exactly
            cube.transform.localScale = col.bounds.size;
            
            // Assign a bright red material
            Renderer rend = cube.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Hidden/InternalErrorShader")); // This is the standard bright pink/red error shader, perfect for high visibility!
            rend.sharedMaterial = mat;

            // Make sure it doesn't cast shadows
            rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            
            count++;
        }
        Debug.Log("Created " + count + " neon pink boxes to reveal all invisible walls! Look at the bunker doorway to see what is blocking you.");
    }

    [MenuItem("Tools/2. HIDE Invisible Walls")]
    public static void Hide()
    {
        GameObject[] oldVisuals = GameObject.FindGameObjectsWithTag("EditorOnly");
        int count = 0;
        foreach (GameObject g in oldVisuals)
        {
            if (g.name == "ColliderVisualizer") 
            {
                DestroyImmediate(g);
                count++;
            }
        }
        Debug.Log("Removed " + count + " visualizers.");
    }
}

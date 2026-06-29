using UnityEngine;
using UnityEditor;

public class SurgicalBunkerStrike : MonoBehaviour
{
    [MenuItem("Tools/3. DELETE Giant Blocking Wall")]
    public static void Strike()
    {
        // First, clean up the visualizers
        GameObject[] oldVisuals = GameObject.FindGameObjectsWithTag("EditorOnly");
        foreach (GameObject g in oldVisuals)
        {
            if (g.name == "ColliderVisualizer") DestroyImmediate(g);
        }

        int deletedCount = 0;
        Collider[] colliders = Resources.FindObjectsOfTypeAll<Collider>();
        
        foreach (Collider col in colliders)
        {
            if (EditorUtility.IsPersistent(col.gameObject)) continue;
            if (col.isTrigger) continue;
            if (col is TerrainCollider) continue; // Don't delete the ground!

            // Look for that giant 28x7x20 block from the screenshot!
            Vector3 size = col.bounds.size;
            if (size.x > 20f && size.y > 5f && size.z > 15f)
            {
                Debug.Log("TARGET ACQUIRED: Found the giant invisible wall on object '" + col.gameObject.name + "'!");
                
                // If it's a mesh collider, maybe the mesh itself is just a solid block.
                // We will outright destroy the component so it can't block anything.
                DestroyImmediate(col);
                deletedCount++;
            }
        }

        if (deletedCount > 0)
        {
            Debug.Log("SUCCESS! Destroyed " + deletedCount + " giant invisible walls. You should now be able to walk completely through the bunker!");
        }
        else
        {
            Debug.LogWarning("Could not find the giant wall. Make sure you are in the Terrain Demo Scene.");
        }
    }
}

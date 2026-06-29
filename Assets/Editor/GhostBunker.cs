using UnityEngine;
using UnityEditor;

public class GhostBunker : MonoBehaviour
{
    [MenuItem("Tools/4. NUKE All Bunker Walls (Keep Floor)")]
    public static void Nuke()
    {
        // Clean up visualizers
        GameObject[] oldVisuals = GameObject.FindGameObjectsWithTag("EditorOnly");
        foreach (GameObject g in oldVisuals)
        {
            if (g.name == "ColliderVisualizer") DestroyImmediate(g);
        }

        // Find the new cloned bunker
        GameObject bunker = GameObject.Find("Airlock5x3x10 (From VirtualColony)");
        if (bunker == null) bunker = GameObject.Find("Modular 6m 4");
        if (bunker == null) bunker = GameObject.Find("City"); // Fallback

        if (bunker != null)
        {
            int nuked = 0;
            Collider[] colliders = bunker.GetComponentsInChildren<Collider>();
            
            // Get the lowest point of the bunker to figure out where the floor is
            float floorY = bunker.transform.position.y; 

            foreach(Collider col in colliders)
            {
                if (col.isTrigger) continue; // Keep triggers for the doors to open
                if (col is TerrainCollider) continue; // Keep the planet

                // If the center of the collider is more than 1 meter above the base of the bunker, it's a wall/door/ceiling. Destroy it.
                if (col.bounds.center.y > floorY + 1.0f)
                {
                    Debug.Log("Nuking wall collider: " + col.gameObject.name);
                    DestroyImmediate(col);
                    nuked++;
                }
            }

            Debug.Log("SUCCESS! Nuked " + nuked + " wall/door colliders on the new bunker. The floor remains intact. You can now walk straight through the doorway.");
        }
        else
        {
            Debug.LogError("Could not find the bunker.");
        }
    }
}

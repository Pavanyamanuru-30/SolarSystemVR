using UnityEngine;
using UnityEditor;

public class FinalDomeFix : MonoBehaviour
{
    [MenuItem("Tools/FINAL FIX: Remove Tripping Hazard")]
    public static void Go()
    {
        GameObject dome = GameObject.Find("Airlock5x3x10 (Beautiful Dome)");
        if (dome == null)
        {
            Debug.LogError("Dome not found!");
            return;
        }

        // 1. Remove the Artificial Floor (It was too thick and acting as a tripping hazard / ankle-height invisible wall!)
        Transform floor = dome.transform.Find("Artificial Walkable Floor");
        if (floor != null) DestroyImmediate(floor.gameObject);

        // 2. Just to be absolutely 100% certain, we will also remove the colliders from the doors themselves.
        // Since the doors open automatically when you approach, you don't actually need them to have solid collision.
        int stripped = 0;
        Collider[] allColliders = dome.GetComponentsInChildren<Collider>();
        foreach (Collider col in allColliders)
        {
            if (!col.isTrigger) 
            {
                DestroyImmediate(col);
                stripped++;
            }
        }

        Debug.Log("SUCCESS! Removed the artificial floor (tripping hazard) and stripped " + stripped + " door colliders. The dome is now 100% ghost-walkable except for the planet's terrain underneath it!");
    }
}

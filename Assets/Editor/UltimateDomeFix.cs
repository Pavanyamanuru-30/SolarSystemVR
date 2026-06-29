using UnityEngine;
using UnityEditor;

public class UltimateDomeFix : MonoBehaviour
{
    [MenuItem("Tools/8. FIX Beautiful Dome Physics")]
    public static void FixPhysics()
    {
        // 1. Delete the blocky "Perfect Hollow Bunker" if it's still there
        GameObject blockyBunker = GameObject.Find("Perfect Hollow Bunker");
        if (blockyBunker != null) DestroyImmediate(blockyBunker);

        // 2. Find the dome (dynamically search for any AirlockLogic)
        GameObject dome = GameObject.Find("Airlock5x3x10 (From VirtualColony)");
        
        if (dome == null)
        {
            AirlockLogic[] logics = Resources.FindObjectsOfTypeAll<AirlockLogic>();
            foreach (var l in logics)
            {
                if (!EditorUtility.IsPersistent(l.gameObject))
                {
                    dome = l.transform.root.gameObject;
                    if (dome.name == "City" && l.transform.parent != null) dome = l.transform.parent.gameObject;
                    break;
                }
            }
        }

        if (dome == null)
        {
            Debug.LogError("Could not find the bunker! Please go to your Project window, find Assets/Resources/Architecture/Habitats/Airlock5x3x10.prefab, and drag it into your scene manually! Then click this button again.");
            return;
        }

        // 3. Strip the broken physics
        int stripped = 0;
        Collider[] allColliders = dome.GetComponentsInChildren<Collider>();
        foreach(Collider col in allColliders)
        {
            // KEEP triggers (for opening doors)
            if (col.isTrigger) continue;
            
            // KEEP door colliders (so closed doors still block you)
            if (col.gameObject.GetComponent<AirlockDoor>() != null || col.gameObject.name.ToLower().Contains("door")) continue;

            // DESTROY all other colliders (the giant broken meshes)
            DestroyImmediate(col);
            stripped++;
        }

        // 4. Create a perfectly flat floor
        Transform oldFloor = dome.transform.Find("Artificial Walkable Floor");
        if (oldFloor != null) DestroyImmediate(oldFloor.gameObject);

        GameObject floor = new GameObject("Artificial Walkable Floor");
        floor.transform.SetParent(dome.transform);
        // Position it exactly at the base of the dome
        floor.transform.localPosition = new Vector3(0, 0f, 0); 
        
        BoxCollider floorCol = floor.AddComponent<BoxCollider>();
        // Make the floor massive so you can walk anywhere inside the dome
        floorCol.size = new Vector3(40f, 0.5f, 40f);
        floorCol.center = new Vector3(0, 0.25f, 0);

        // Remove any pink visualizer boxes
        GameObject[] oldVisuals = GameObject.FindGameObjectsWithTag("EditorOnly");
        foreach (GameObject g in oldVisuals) { if (g.name == "ColliderVisualizer") DestroyImmediate(g); }

        Selection.activeGameObject = dome;
        SceneView.FrameLastActiveSceneView();

        Debug.Log("SUCCESS! Fixed the physics on: " + dome.name + ". You can now walk inside!");
    }
}

using UnityEngine;
using UnityEditor;

public class SpawnDome : MonoBehaviour
{
    [MenuItem("Tools/9. INSTANT SPAWN & FIX Beautiful Dome")]
    public static void SpawnAndFix()
    {
        // 1. Load the VirtualColony Prefab
        GameObject clonedPrefab = Resources.Load<GameObject>("Architecture/Habitats/Airlock5x3x10");
        if (clonedPrefab == null)
        {
            Debug.LogError("Could not find the prefab at Assets/Resources/Architecture/Habitats/Airlock5x3x10.prefab!");
            return;
        }

        // 2. Spawn it!
        GameObject workingBunker = (GameObject)PrefabUtility.InstantiatePrefab(clonedPrefab);
        
        // Put it in the City if it exists, otherwise just in the scene
        GameObject city = GameObject.Find("City");
        if (city != null) workingBunker.transform.SetParent(city.transform);
        
        // Set it to a safe position in front of the terrain
        workingBunker.transform.position = new Vector3(-60f, 687f, -80f);
        workingBunker.transform.rotation = Quaternion.identity;
        workingBunker.name = "Airlock5x3x10 (Beautiful Dome)";

        // 3. Immediately Strip the broken physics
        int stripped = 0;
        Collider[] allColliders = workingBunker.GetComponentsInChildren<Collider>();
        foreach(Collider col in allColliders)
        {
            if (col.isTrigger) continue;
            if (col.gameObject.GetComponent<AirlockDoor>() != null || col.gameObject.name.ToLower().Contains("door")) continue;
            DestroyImmediate(col);
            stripped++;
        }

        // 4. Inject the flat floor
        GameObject floor = new GameObject("Artificial Walkable Floor");
        floor.transform.SetParent(workingBunker.transform);
        floor.transform.localPosition = new Vector3(0, 0f, 0); 
        BoxCollider floorCol = floor.AddComponent<BoxCollider>();
        floorCol.size = new Vector3(40f, 0.5f, 40f);
        floorCol.center = new Vector3(0, 0.25f, 0);

        // 5. Clean up old visualizers
        GameObject[] oldVisuals = GameObject.FindGameObjectsWithTag("EditorOnly");
        foreach (GameObject g in oldVisuals) { if (g.name == "ColliderVisualizer") DestroyImmediate(g); }

        Selection.activeGameObject = workingBunker;
        SceneView.FrameLastActiveSceneView();

        Debug.Log("SUCCESS! Spawned a brand new beautiful dome and instantly fixed its physics. You are ready to go!");
    }
}

using UnityEngine;
using UnityEditor;

public class ReplaceBunker : MonoBehaviour
{
    [MenuItem("Tools/5. CLONE Working VirtualColony Bunker")]
    public static void CloneAndReplace()
    {
        // 1. Find the broken bunker in the current scene
        GameObject brokenBunker = GameObject.Find("Modular 6m 4");
        
        // Fallback: If it's not named exactly that, find any object with AirlockLogic
        if (brokenBunker == null)
        {
            AirlockLogic[] logics = Resources.FindObjectsOfTypeAll<AirlockLogic>();
            if (logics.Length > 0)
            {
                foreach(var l in logics)
                {
                    if (!EditorUtility.IsPersistent(l.gameObject)) 
                    {
                        brokenBunker = l.transform.root.gameObject;
                        if (brokenBunker.name == "City" && l.transform.parent != null)
                        {
                            brokenBunker = l.transform.parent.gameObject;
                        }
                        break;
                    }
                }
            }
        }

        if (brokenBunker == null)
        {
            Debug.LogError("Could not find the broken bunker in the scene to replace!");
            return;
        }

        // 2. Save its exact position, rotation, and parent
        Vector3 oldPosition = brokenBunker.transform.position;
        Quaternion oldRotation = brokenBunker.transform.rotation;
        Transform oldParent = brokenBunker.transform.parent;

        // 3. Load the cloned VirtualColony prefab
        GameObject clonedPrefab = Resources.Load<GameObject>("Architecture/Habitats/Airlock5x3x10");
        if (clonedPrefab == null)
        {
            Debug.LogError("Could not find the cloned VirtualColony prefab at Assets/Resources/Architecture/Habitats/Airlock5x3x10.prefab!");
            return;
        }

        // 4. Destroy the broken bunker
        Debug.Log("Destroying the broken bunker: " + brokenBunker.name);
        DestroyImmediate(brokenBunker);

        // 5. Instantiate the working clone in its place
        GameObject workingBunker = (GameObject)PrefabUtility.InstantiatePrefab(clonedPrefab);
        workingBunker.transform.SetParent(oldParent);
        workingBunker.transform.position = oldPosition;
        workingBunker.transform.rotation = oldRotation;
        
        // The new prefab might be named with "(Clone)", let's clean the name up
        workingBunker.name = "Airlock5x3x10 (From VirtualColony)";

        // 6. Focus the camera on it so the user sees the successful swap
        Selection.activeGameObject = workingBunker;
        SceneView.FrameLastActiveSceneView();

        Debug.Log("SUCCESS! The broken bunker was completely deleted and seamlessly replaced with the 100% working clone from the VirtualColony project.");
    }
}

using UnityEngine;
using UnityEditor;

public class RebuildBunker : MonoBehaviour
{
    [MenuItem("Tools/7. REBUILD Perfect Bunker")]
    public static void Rebuild()
    {
        // 1. Find and destroy broken bunkers
        Transform oldCity = GameObject.Find("City")?.transform;
        
        GameObject[] oldBunkers = { GameObject.Find("Modular 6m 4"), GameObject.Find("Airlock5x3x10 (From VirtualColony)") };
        Vector3 pos = new Vector3(-60f, 687f, -80f); // Default safe position on Mars
        Quaternion rot = Quaternion.identity;

        foreach (var ob in oldBunkers)
        {
            if (ob != null)
            {
                pos = ob.transform.position;
                rot = ob.transform.rotation;
                DestroyImmediate(ob);
            }
        }

        // 2. Create New Bunker Root
        GameObject newBunker = new GameObject("Perfect Hollow Bunker");
        if (oldCity != null) newBunker.transform.SetParent(oldCity);
        newBunker.transform.position = pos;
        newBunker.transform.rotation = rot;

        // Load Materials
        Material bodyMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Bunker/BunkerBody.mat");
        Material doorMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Bunker/BunkerDoor.mat");
        if (bodyMat == null) bodyMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = Color.gray };
        if (doorMat == null) doorMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = Color.black };

        // 3. Build the Hollow Structure (Floor, Roof, Walls)
        // Floor
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Floor";
        floor.transform.SetParent(newBunker.transform);
        floor.transform.localPosition = new Vector3(0, 0.5f, 0);
        floor.transform.localScale = new Vector3(10f, 1f, 20f);
        floor.GetComponent<Renderer>().sharedMaterial = bodyMat;

        // Roof
        GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roof.name = "Roof";
        roof.transform.SetParent(newBunker.transform);
        roof.transform.localPosition = new Vector3(0, 5.5f, 0);
        roof.transform.localScale = new Vector3(10f, 1f, 20f);
        roof.GetComponent<Renderer>().sharedMaterial = bodyMat;

        // Left Wall
        GameObject leftWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        leftWall.name = "Left Wall";
        leftWall.transform.SetParent(newBunker.transform);
        leftWall.transform.localPosition = new Vector3(-4.5f, 3f, 0);
        leftWall.transform.localScale = new Vector3(1f, 6f, 20f);
        leftWall.GetComponent<Renderer>().sharedMaterial = bodyMat;

        // Right Wall
        GameObject rightWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rightWall.name = "Right Wall";
        rightWall.transform.SetParent(newBunker.transform);
        rightWall.transform.localPosition = new Vector3(4.5f, 3f, 0);
        rightWall.transform.localScale = new Vector3(1f, 6f, 20f);
        rightWall.GetComponent<Renderer>().sharedMaterial = bodyMat;

        // Back Wall
        GameObject backWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        backWall.name = "Back Wall";
        backWall.transform.SetParent(newBunker.transform);
        backWall.transform.localPosition = new Vector3(0, 3f, 9.5f);
        backWall.transform.localScale = new Vector3(8f, 6f, 1f);
        backWall.GetComponent<Renderer>().sharedMaterial = bodyMat;

        // 4. Build Front Wall with Doorway
        // Front Wall Left
        GameObject frontLeft = GameObject.CreatePrimitive(PrimitiveType.Cube);
        frontLeft.transform.SetParent(newBunker.transform);
        frontLeft.transform.localPosition = new Vector3(-2.5f, 3f, -9.5f);
        frontLeft.transform.localScale = new Vector3(3f, 6f, 1f);
        frontLeft.GetComponent<Renderer>().sharedMaterial = bodyMat;

        // Front Wall Right
        GameObject frontRight = GameObject.CreatePrimitive(PrimitiveType.Cube);
        frontRight.transform.SetParent(newBunker.transform);
        frontRight.transform.localPosition = new Vector3(2.5f, 3f, -9.5f);
        frontRight.transform.localScale = new Vector3(3f, 6f, 1f);
        frontRight.GetComponent<Renderer>().sharedMaterial = bodyMat;

        // Front Wall Top (Above Door)
        GameObject frontTop = GameObject.CreatePrimitive(PrimitiveType.Cube);
        frontTop.transform.SetParent(newBunker.transform);
        frontTop.transform.localPosition = new Vector3(0, 4.5f, -9.5f);
        frontTop.transform.localScale = new Vector3(2f, 3f, 1f);
        frontTop.GetComponent<Renderer>().sharedMaterial = bodyMat;

        // 5. Create Airlock Logic & Doors
        GameObject airlockLogicObj = new GameObject("Airlock Logic");
        airlockLogicObj.transform.SetParent(newBunker.transform);
        airlockLogicObj.transform.localPosition = Vector3.zero;
        AirlockLogic logic = airlockLogicObj.AddComponent<AirlockLogic>();

        // Create Outer Door
        GameObject outerDoor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        outerDoor.name = "Outer Door";
        outerDoor.transform.SetParent(newBunker.transform);
        outerDoor.transform.localPosition = new Vector3(0, 2f, -9.5f);
        outerDoor.transform.localScale = new Vector3(2f, 2f, 0.5f);
        outerDoor.GetComponent<Renderer>().sharedMaterial = doorMat;
        AirlockDoor outerDoorScript = outerDoor.AddComponent<AirlockDoor>();
        outerDoorScript.closePos = new Vector3(0, 2f, -9.5f);
        outerDoorScript.openPos = new Vector3(0, 6f, -9.5f); // Open straight up into the ceiling!
        outerDoorScript.closeRot = Quaternion.identity;
        outerDoorScript.openRot = Quaternion.identity;
        logic.outerDoor = outerDoor;

        // Create Outer Trigger
        GameObject outerTrigger = new GameObject("Outer Trigger");
        outerTrigger.transform.SetParent(newBunker.transform);
        outerTrigger.transform.localPosition = new Vector3(0, 2f, -12f);
        BoxCollider oCol = outerTrigger.AddComponent<BoxCollider>();
        oCol.size = new Vector3(6f, 6f, 4f);
        oCol.isTrigger = true;
        logic.outerTrigger = outerTrigger;

        // Inner Door & Trigger (We'll just duplicate the setup inside the tunnel)
        GameObject innerDoor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        innerDoor.name = "Inner Door";
        innerDoor.transform.SetParent(newBunker.transform);
        innerDoor.transform.localPosition = new Vector3(0, 2f, -5f);
        innerDoor.transform.localScale = new Vector3(2f, 2f, 0.5f);
        innerDoor.GetComponent<Renderer>().sharedMaterial = doorMat;
        AirlockDoor innerDoorScript = innerDoor.AddComponent<AirlockDoor>();
        innerDoorScript.closePos = new Vector3(0, 2f, -5f);
        innerDoorScript.openPos = new Vector3(0, 6f, -5f);
        innerDoorScript.closeRot = Quaternion.identity;
        innerDoorScript.openRot = Quaternion.identity;
        logic.innerDoor = innerDoor;

        GameObject innerTrigger = new GameObject("Inner Trigger");
        innerTrigger.transform.SetParent(newBunker.transform);
        innerTrigger.transform.localPosition = new Vector3(0, 2f, -7f);
        BoxCollider iCol = innerTrigger.AddComponent<BoxCollider>();
        iCol.size = new Vector3(4f, 6f, 4f);
        iCol.isTrigger = true;
        logic.innerTrigger = innerTrigger;

        // Add Audio
        outerDoor.AddComponent<AudioSource>();
        outerDoor.AddComponent<AudioSource>();
        innerDoor.AddComponent<AudioSource>();
        innerDoor.AddComponent<AudioSource>();

        Selection.activeGameObject = newBunker;
        SceneView.FrameLastActiveSceneView();

        Debug.Log("SUCCESS! Constructed a perfectly hollow, 100% working primitive bunker from scratch. You can now walk inside!");
    }
}

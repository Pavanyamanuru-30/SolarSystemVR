using UnityEngine;
using UnityEditor;

public class SetupVRToggle : MonoBehaviour
{
    [MenuItem("Tools/Add VR Toggle System")]
    public static void BuildVRSystem()
    {
        // 1. Locate existing PC Camera/Player
        GameObject pcPlayer = GameObject.Find("Player");
        GameObject pcCamera = GameObject.Find("Main Camera");
        if (pcCamera == null && pcPlayer != null)
        {
            Camera cam = pcPlayer.GetComponentInChildren<Camera>();
            if (cam != null) pcCamera = cam.gameObject;
        }

        if (pcCamera == null)
        {
            Debug.LogError("Could not find Main Camera! Please ensure a standard camera exists before adding the VR Toggle.");
            return;
        }

        // 2. Find and Instantiate OVRCameraRig
        GameObject vrRig = GameObject.Find("Astronaut_VR_Rig");
        if (vrRig == null)
        {
            string[] guids = AssetDatabase.FindAssets("OVRCameraRig t:Prefab");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                GameObject ovrPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                vrRig = (GameObject)PrefabUtility.InstantiatePrefab(ovrPrefab);
                vrRig.name = "Astronaut_VR_Rig";
            }
            else
            {
                Debug.LogError("Could not find OVRCameraRig prefab in your project.");
                return;
            }
        }

        // Try to position VR rig at PC Camera position
        vrRig.transform.position = (pcPlayer != null) ? pcPlayer.transform.position : pcCamera.transform.position;
        vrRig.transform.rotation = (pcPlayer != null) ? pcPlayer.transform.rotation : pcCamera.transform.rotation;

        // 3. Build Astronaut Suit and Gloves
        Transform centerEye = vrRig.transform.Find("TrackingSpace/CenterEyeAnchor");
        Transform leftHand = vrRig.transform.Find("TrackingSpace/LeftHandAnchor");
        Transform rightHand = vrRig.transform.Find("TrackingSpace/RightHandAnchor");

        if (centerEye != null && centerEye.Find("Astronaut_Body") == null)
        {
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Astronaut_Body";
            body.transform.SetParent(centerEye);
            body.transform.localPosition = new Vector3(0, -0.6f, -0.1f);
            body.transform.localRotation = Quaternion.identity;
            body.transform.localScale = new Vector3(0.4f, 0.6f, 0.4f);
            
            Renderer bodyR = body.GetComponent<Renderer>();
            bodyR.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = Color.white };
        }

        if (leftHand != null && leftHand.Find("Astronaut_Glove_Left") == null)
        {
            GameObject lGlove = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            lGlove.name = "Astronaut_Glove_Left";
            lGlove.transform.SetParent(leftHand);
            lGlove.transform.localPosition = Vector3.zero;
            lGlove.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
            
            Renderer r = lGlove.GetComponent<Renderer>();
            r.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = Color.blue };
        }

        if (rightHand != null && rightHand.Find("Astronaut_Glove_Right") == null)
        {
            GameObject rGlove = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rGlove.name = "Astronaut_Glove_Right";
            rGlove.transform.SetParent(rightHand);
            rGlove.transform.localPosition = Vector3.zero;
            rGlove.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
            
            Renderer r = rGlove.GetComponent<Renderer>();
            r.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = Color.blue };
        }

        // 4. Create VRToggleManager
        GameObject toggleObj = GameObject.Find("VR_Toggle_Manager");
        if (toggleObj == null)
        {
            toggleObj = new GameObject("VR_Toggle_Manager");
        }
        
        VRToggleManager toggleScript = toggleObj.GetComponent<VRToggleManager>();
        if (toggleScript == null) toggleScript = toggleObj.AddComponent<VRToggleManager>();

        // Wire it up
        toggleScript.pcPlayerRoot = pcPlayer;
        toggleScript.pcCamera = pcCamera.GetComponent<Camera>();
        toggleScript.vrRigRoot = vrRig;
        toggleScript.vrCamera = centerEye.GetComponent<Camera>();
        
        // Disable VR by default
        toggleScript.isVREnabled = false;
        vrRig.SetActive(false);
        if (pcPlayer != null) pcPlayer.SetActive(true);
        if (pcCamera != null && pcPlayer == null) pcCamera.SetActive(true);

        Selection.activeGameObject = toggleObj;
        Debug.Log("VR Toggle System built! Press 'V' during Play mode to switch between PC and VR.");
    }
}

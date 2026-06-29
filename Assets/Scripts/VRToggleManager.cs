using UnityEngine;

public class VRToggleManager : MonoBehaviour
{
    [Header("PC Setup")]
    public GameObject pcPlayerRoot;
    public Camera pcCamera;

    [Header("VR Setup")]
    public GameObject vrRigRoot;
    public Camera vrCamera;

    [Header("State")]
    public bool isVREnabled = false;

    void Start()
    {
        // Enforce default state on start
        ApplyState();
    }

    void Update()
    {
        // Toggle when the 'V' key is pressed
        if (Input.GetKeyDown(KeyCode.V))
        {
            isVREnabled = !isVREnabled;
            ApplyState();
            Debug.Log("VR Mode Toggled: " + (isVREnabled ? "ON" : "OFF"));
        }
    }

    void ApplyState()
    {
        // Toggle PC Elements
        if (pcPlayerRoot != null) pcPlayerRoot.SetActive(!isVREnabled);
        if (pcCamera != null && pcPlayerRoot == null) pcCamera.gameObject.SetActive(!isVREnabled); // Fallback if no root

        // Toggle VR Elements
        if (vrRigRoot != null) vrRigRoot.SetActive(isVREnabled);

        // Get the active camera
        Camera activeCam = isVREnabled ? vrCamera : pcCamera;
        
        if (activeCam != null)
        {
            // Tag the active one as MainCamera so legacy scripts work
            activeCam.tag = "MainCamera";

            // Find all Planet scripts and update their mainCamera reference dynamically
            MonoBehaviour[] allScripts = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
            foreach (MonoBehaviour mb in allScripts)
            {
                string scriptName = mb.GetType().Name;
                if (scriptName == "PlanetFocus" || scriptName == "PlanetSelector" || scriptName == "PlanetHover")
                {
                    // Use reflection to set the "mainCamera" field if it exists
                    var field = mb.GetType().GetField("mainCamera");
                    if (field != null)
                    {
                        field.SetValue(mb, activeCam);
                    }
                }
            }
        }
    }
}

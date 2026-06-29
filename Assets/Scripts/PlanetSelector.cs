using UnityEngine;

public class PlanetSelector : MonoBehaviour
{
    public Transform[] planets;
    public Camera mainCamera;

    public float moveSpeed = 3f;
    public float zoomDistance = 6f;

    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private Transform targetPlanet = null;
    private bool isZoomed = false;

    void Start()
    {
        // Save starting camera position
        originalPosition = mainCamera.transform.position;
        originalRotation = mainCamera.transform.rotation;
    }

    void Update()
    {
        // ❗ Only allow before simulation starts
        if (SimulationController.isRunning) return;

        // 🚀 Teleport to Mars with seamless transition!
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (isZoomed && targetPlanet != null && targetPlanet.name == "Mars")
            {
                SeamlessTransition.StartTransition(targetPlanet, "Terrain Demo Scene");
            }
        }

        // 🎯 Input (works for numpad + top row)
        if (Input.anyKeyDown)
        {
            if (Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.Keypad0)) FocusOnSun();
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) ToggleZoom(0);
            if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) ToggleZoom(1);
            if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) ToggleZoom(2);
            if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4)) ToggleZoom(3);
            if (Input.GetKeyDown(KeyCode.Alpha5) || Input.GetKeyDown(KeyCode.Keypad5)) ToggleZoom(4);
            if (Input.GetKeyDown(KeyCode.Alpha6) || Input.GetKeyDown(KeyCode.Keypad6)) ToggleZoom(5);
            if (Input.GetKeyDown(KeyCode.Alpha7) || Input.GetKeyDown(KeyCode.Keypad7)) ToggleZoom(6);
            if (Input.GetKeyDown(KeyCode.Alpha8) || Input.GetKeyDown(KeyCode.Keypad8)) ToggleZoom(7);
        }

        // 🎥 Smooth movement
        if (targetPlanet != null)
        {
            float planetSize = targetPlanet.localScale.x;

            float dynamicDistance = zoomDistance + planetSize * 5f;

            Vector3 offset = new Vector3(0, planetSize * 0.5f, -dynamicDistance);

            Vector3 targetPos = targetPlanet.position + offset;

            mainCamera.transform.position = Vector3.Lerp(
                mainCamera.transform.position,
                targetPos,
                moveSpeed * Time.deltaTime
            );

            mainCamera.transform.LookAt(targetPlanet);
        }
        else if (!isZoomed)
        {
            // Return to original
            mainCamera.transform.position = Vector3.Lerp(
                mainCamera.transform.position,
                originalPosition,
                moveSpeed * Time.deltaTime
            );

            mainCamera.transform.rotation = Quaternion.Lerp(
                mainCamera.transform.rotation,
                originalRotation,
                moveSpeed * Time.deltaTime
            );
        }
    }

    void FocusOnSun()
    {
        Transform sunTransform = GameObject.Find("Sun")?.transform;
        if (sunTransform == null) return;

        // Same logic as ToggleZoom but strictly for the Sun
        if (!isZoomed)
        {
            targetPlanet = sunTransform;
            isZoomed = true;
            PlanetInfoPanel.Show(targetPlanet);
        }
        else if (targetPlanet == sunTransform)
        {
            targetPlanet = null;
            isZoomed = false;
            PlanetInfoPanel.Hide();
        }
        else
        {
            targetPlanet = sunTransform;
            PlanetInfoPanel.Show(targetPlanet);
        }
    }

    void ToggleZoom(int index)
    {
        if (index >= planets.Length) return;

        Transform selected = planets[index];

        // Case 1: Not zoomed → zoom in
        if (!isZoomed)
        {
            targetPlanet = selected;
            isZoomed = true;

            // 🔥 Show holographic UI
            PlanetInfoPanel.Show(targetPlanet);
        }
        // Case 2: Same planet → zoom out
        else if (targetPlanet == selected)
        {
            targetPlanet = null;
            isZoomed = false;

            // 🔥 Hide holographic UI
            PlanetInfoPanel.Hide();
        }
        // Case 3: Different planet → switch
        else
        {
            targetPlanet = selected;
            // 🔥 Update holographic UI
            PlanetInfoPanel.Show(targetPlanet);
        }
    }
}
using UnityEngine;

public class PlanetFocus : MonoBehaviour
{
    public Transform focusPoint;
    public Camera mainCamera;
    public float zoomDistance = 5f;

    private float lastClickTime = 0f;
    private float doubleClickDelay = 0.3f;

    void Update()
    {
        // Detect right mouse click
        if (Input.GetMouseButtonDown(1))
        {
            // Raycast from camera to mouse position
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                // Check if we clicked THIS planet
                if (hit.transform == transform)
                {
                    if (Time.time - lastClickTime < doubleClickDelay)
                    {
                        FocusOnPlanet();
                    }

                    lastClickTime = Time.time;
                }
            }
        }
    }

    void FocusOnPlanet()
    {
        Vector3 direction = (mainCamera.transform.position - focusPoint.position).normalized;
        Vector3 targetPosition = focusPoint.position + direction * zoomDistance;

        mainCamera.transform.position = targetPosition;
        mainCamera.transform.LookAt(focusPoint);
    }
}
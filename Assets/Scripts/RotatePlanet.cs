using UnityEngine;

public class RotatePlanet : MonoBehaviour
{
    public float rotationSpeed = 20f;
    private Quaternion startRotation;

    void Start()
    {
        startRotation = transform.rotation;
    }

    void Update()
    {
        if (SimulationController.isRunning)

        {
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        }
    }
    
    public void ResetRotation()
    {
        transform.rotation = startRotation;
    }
}
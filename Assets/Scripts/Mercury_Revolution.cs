/*using UnityEngine;


public class Revolve : MonoBehaviour
{
    public float speed = 10f;
    public Transform sun;
    private Vector3 initialLocalPosition;
    private Quaternion initialLocalRotation;

    void Start()
    {
        initialLocalPosition = transform.localPosition;
        initialLocalRotation = transform.localRotation;
    }

    void Update()
    {
        // RESET
        if (SimulationController.resetRequested)
        {
            transform.localPosition = initialLocalPosition;
            transform.localRotation = initialLocalRotation;
        }

        // 🛑 ABSOLUTE BLOCK
        if (SimulationController.isRunning == false)
        {
            return;
        }

        // ✅ ONLY runs after pressing R
        transform.RotateAround(
            sun.position,
            Vector3.up,
            speed * SimulationController.speedMultiplier * Time.deltaTime
        );
    }
}*/
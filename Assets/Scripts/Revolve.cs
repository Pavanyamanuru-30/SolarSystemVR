using UnityEngine;

public class Revolve : MonoBehaviour
{
    public float speed = 10f;
    public Transform sun;
    
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (SimulationController.isRunning)
        {
            transform.RotateAround(
                sun.position,
                Vector3.up,
                speed * Time.deltaTime
            );
        }
    }
    
    public void ResetOrbit()
    {
        transform.position = startPosition;
    }
}
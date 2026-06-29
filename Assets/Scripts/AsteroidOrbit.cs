using UnityEngine;

public class AsteroidOrbit : MonoBehaviour
{
    public float orbitSpeed;
    public float spinSpeed;

    private Transform sun;

    void Start()
    {
        sun = GameObject.Find("Sun").transform;

        orbitSpeed = Random.Range(5f, 15f);
        spinSpeed = Random.Range(20f, 100f);
    }

    void Update()
    {
        if (SimulationController.isRunning)
        {
            transform.RotateAround(sun.position, Vector3.up, orbitSpeed * Time.deltaTime);
            transform.Rotate(Vector3.up * spinSpeed * Time.deltaTime);
        }
    }
}
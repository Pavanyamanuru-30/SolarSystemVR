using UnityEngine;

public class SimulationController : MonoBehaviour
{
    public static bool isRunning = false;
    public static float globalTimeScale = 1.0f; // Global speed multiplier for demonstrations

    void Update()
    {
        // Start simulation on 'R'
        if (Input.GetKeyDown(KeyCode.R))
        {
            isRunning = true;
            Debug.Log("Simulation STARTED");
        }

        // Pause simulation on 'B'
        if (Input.GetKeyDown(KeyCode.B))
        {
            isRunning = false;
            Debug.Log("Simulation PAUSED");
        }
        
        // Reset simulation on 'Space'
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isRunning = false; // Usually we want to pause when we reset, or maybe keep it running? Let's pause it for safety.
            
            // Find all Kepler orbits and reset them
            KeplerOrbit[] allOrbits = FindObjectsByType<KeplerOrbit>(FindObjectsSortMode.None);
            foreach (var orbit in allOrbits)
            {
                orbit.ResetOrbit();
            }
            
            // Find all Simple orbits and reset them
            Revolve[] revolves = FindObjectsByType<Revolve>(FindObjectsSortMode.None);
            foreach (var rev in revolves) rev.ResetOrbit();
            
            RotatePlanet[] rotates = FindObjectsByType<RotatePlanet>(FindObjectsSortMode.None);
            foreach (var rot in rotates) rot.ResetRotation();
            
            Debug.Log("Simulation RESET to initial positions.");
        }
        
        // Let the user control the overall simulation speed during a demonstration
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            globalTimeScale *= 2f;
            Debug.Log("Simulation Speed: " + globalTimeScale + "x");
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            globalTimeScale *= 0.5f;
            Debug.Log("Simulation Speed: " + globalTimeScale + "x");
        }
    }
}
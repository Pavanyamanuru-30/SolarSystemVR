using UnityEngine;

public class KeplerOrbit : MonoBehaviour
{
    [Header("Orbital Parameters (Keplerian)")]
    public Transform focalPoint; // The Sun
    public float semiMajorAxis = 100f; // Distance from sun
    [Range(0f, 0.99f)]
    public float eccentricity = 0.0f; // 0 = circle, >0 = ellipse
    public float inclination = 0.0f; // Tilt of the orbit plane (degrees)
    public float longitudeOfAscendingNode = 0.0f; // Orientation of orbit in space (degrees)
    public float argumentOfPeriapsis = 0.0f; // Where the closest point to the sun is (degrees)
    
    [Header("Time & Motion")]
    public float meanAnomalyAtEpoch = 0.0f; // Starting position on the orbit
    public float orbitalPeriodDays = 365.25f; // How long it takes to orbit
    public float timeScale = 1f; // Base speed, reduced from 10 to 1 for demonstration
    
    [Header("Planetary Rotation")]
    public float axialTilt = 0.0f; // Tilt of the planet's North Pole (e.g., Earth 23.5)
    public float rotationPeriodDays = 1f; // How long a day is
    public float rotationSpeedMultiplier = 15f; // Boosts the visual spin speed so it's noticeable!
    
    private float currentTime = 0f;

    void Start()
    {
        if (focalPoint == null)
        {
            GameObject sun = GameObject.Find("Sun");
            if (sun != null) focalPoint = sun.transform;
        }

        // Apply constant axial tilt at startup
        transform.localRotation = Quaternion.Euler(0, 0, axialTilt);
        
        // Detach moons from their spinning planets so they don't inherit the violent rotation!
        if (focalPoint != null && focalPoint.name != "Sun" && transform.parent != null)
        {
            transform.parent = null;
        }
    }

    void Update()
    {
        if (!SimulationController.isRunning) return;

        float effectiveTimeScale = timeScale * SimulationController.globalTimeScale;
        currentTime += Time.deltaTime * effectiveTimeScale;

        // --- 1. ORBITAL POSITION (Kepler's Equation) ---
        if (focalPoint != null && orbitalPeriodDays > 0)
        {
            // Mean motion (n)
            float n = (2f * Mathf.PI) / orbitalPeriodDays;
            
            // Mean Anomaly (M)
            float M = n * currentTime + meanAnomalyAtEpoch;
            
            // Solve for Eccentric Anomaly (E) using Newton-Raphson approximation
            float E = SolveKepler(M, eccentricity);
            
            // Calculate True Anomaly (v)
            float v = 2f * Mathf.Atan(Mathf.Sqrt((1f + eccentricity) / (1f - eccentricity)) * Mathf.Tan(E / 2f));
            
            // Distance from focal point (r)
            float r = semiMajorAxis * (1f - eccentricity * Mathf.Cos(E));

            // Position in 2D orbital plane
            float xOrbit = r * Mathf.Cos(v);
            float zOrbit = r * Mathf.Sin(v);

            // --- Apply 3D Rotations (Inclination, Longitude of Node, Argument of Periapsis) ---
            
            // Convert to radians for math
            float inc = inclination * Mathf.Deg2Rad;
            float omega = argumentOfPeriapsis * Mathf.Deg2Rad;
            float Omega = longitudeOfAscendingNode * Mathf.Deg2Rad;

            // X-axis rotation for inclination
            // Y-axis rotation for Longitude of Ascending Node and Argument of Periapsis
            
            float x1 = xOrbit * (Mathf.Cos(omega) * Mathf.Cos(Omega) - Mathf.Sin(omega) * Mathf.Cos(inc) * Mathf.Sin(Omega)) - 
                       zOrbit * (Mathf.Sin(omega) * Mathf.Cos(Omega) + Mathf.Cos(omega) * Mathf.Cos(inc) * Mathf.Sin(Omega));
                       
            float y1 = xOrbit * (Mathf.Sin(omega) * Mathf.Sin(inc)) + 
                       zOrbit * (Mathf.Cos(omega) * Mathf.Sin(inc));
                       
            float z1 = xOrbit * (Mathf.Cos(omega) * Mathf.Sin(Omega) + Mathf.Sin(omega) * Mathf.Cos(inc) * Mathf.Cos(Omega)) - 
                       zOrbit * (Mathf.Sin(omega) * Mathf.Sin(Omega) - Mathf.Cos(omega) * Mathf.Cos(inc) * Mathf.Cos(Omega));

            transform.position = focalPoint.position + new Vector3(x1, y1, z1);
        }

        // --- 2. PLANETARY ROTATION ---
        if (rotationPeriodDays != 0)
        {
            float baseRotationSpeed = 360f / rotationPeriodDays;
            float finalRotationSpeed = baseRotationSpeed * rotationSpeedMultiplier;
            // Rotate around its local UP axis (which is already tilted by axialTilt in Start)
            transform.Rotate(Vector3.up * finalRotationSpeed * Time.deltaTime * effectiveTimeScale, Space.Self);
        }
    }

    public void ResetOrbit()
    {
        currentTime = 0f;
        Update(); 
    }

    // Newton-Raphson Method to solve M = E - e*sin(E)
    private float SolveKepler(float M, float e)
    {
        float E = M; // Initial guess
        for (int i = 0; i < 5; i++) // 5 iterations is plenty for small eccentricities
        {
            E = E - (E - e * Mathf.Sin(E) - M) / (1f - e * Mathf.Cos(E));
        }
        return E;
    }
}

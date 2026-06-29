using UnityEngine;
using UnityEditor;

public class UpgradeOrbits
{
    [MenuItem("Tools/Upgrade Orbits to Kepler Physics")]
    public static void Upgrade()
    {
        // Define NASA realistic parameters
        // Data: [Eccentricity, Inclination, AxialTilt, OrbitalPeriod, RotationPeriod]
        // ADJUSTED FOR DEMONSTRATION: Rotation periods increased (spins slower), orbital periods of outer planets reduced (orbits faster)
        var planetData = new System.Collections.Generic.Dictionary<string, float[]>()
        {
            { "Mercury", new float[] { 0.205f, 7.00f, 0.03f, 88f, 25f } },
            { "Venus", new float[] { 0.007f, 3.40f, 177.3f, 225f, -50f } },
            { "Earth", new float[] { 0.017f, 0.00f, 23.4f, 365f, 15f } }, // Slowed down Earth spin
            { "Mars", new float[] { 0.094f, 1.85f, 25.2f, 687f, 15f } },
            { "Jupiter", new float[] { 0.049f, 1.30f, 3.1f, 1200f, 10f } }, // Drastically sped up orbit, slowed down spin
            { "Saturn ", new float[] { 0.057f, 2.48f, 26.7f, 2000f, 10f } }, // Includes trailing space from hierarchy
            { "Saturn", new float[] { 0.057f, 2.48f, 26.7f, 2000f, 10f } },
            { "Uranus", new float[] { 0.046f, 0.80f, 97.8f, 3000f, -12f } },
            { "Neptune", new float[] { 0.011f, 1.80f, 28.3f, 4000f, 12f } },
            { "Moon", new float[] { 0.055f, 5.14f, 1.5f, 27.3f, 27.3f } },
            { "Phobos", new float[] { 0.015f, 1.09f, 0f, 10f, 10f } },
            { "Europa", new float[] { 0.009f, 0.47f, 0f, 15f, 15f } },
            { "Titan", new float[] { 0.028f, 0.34f, 0f, 25f, 25f } },
            { "Titania", new float[] { 0.001f, 0.34f, 0f, 20f, 20f } }
        };

        Transform sun = GameObject.Find("Sun")?.transform;
        if (sun == null)
        {
            Debug.LogError("Sun not found!");
            return;
        }

        int count = 0;
        foreach (var pd in planetData)
        {
            GameObject planet = GameObject.Find(pd.Key);
            if (planet != null)
            {
                // Remove old scripts
                var oldRevolve = planet.GetComponent<Revolve>();
                if (oldRevolve != null) GameObject.DestroyImmediate(oldRevolve);
                
                var oldRotate = planet.GetComponent<RotatePlanet>();
                if (oldRotate != null) GameObject.DestroyImmediate(oldRotate);

                // Add new Kepler Orbit
                var kepler = planet.GetComponent<KeplerOrbit>();
                if (kepler == null) kepler = planet.AddComponent<KeplerOrbit>();

                // Assign focal point
                if (pd.Key == "Moon") kepler.focalPoint = GameObject.Find("Earth")?.transform;
                else if (pd.Key == "Phobos") kepler.focalPoint = GameObject.Find("Mars")?.transform;
                else if (pd.Key == "Europa") kepler.focalPoint = GameObject.Find("Jupiter")?.transform;
                else if (pd.Key == "Titan") kepler.focalPoint = GameObject.Find("Saturn")?.transform ?? GameObject.Find("Saturn ")?.transform;
                else if (pd.Key == "Titania") kepler.focalPoint = GameObject.Find("Uranus")?.transform;
                else kepler.focalPoint = sun;

                // Scale distances roughly to visual representation
                // Calculate Distance from sun/planet based on current transform in the scene!
                kepler.semiMajorAxis = Vector3.Distance(planet.transform.position, kepler.focalPoint.position);

                // Pull Phobos much closer to Mars for visual aesthetics
                if (pd.Key == "Phobos")
                {
                    kepler.semiMajorAxis = 1.5f; 
                }

                // Assign NASA data
                kepler.eccentricity = pd.Value[0];
                kepler.inclination = pd.Value[1];
                kepler.axialTilt = pd.Value[2];
                kepler.orbitalPeriodDays = pd.Value[3];
                kepler.rotationPeriodDays = pd.Value[4];
                
                // Randomize starting positions so they aren't in a straight line
                kepler.meanAnomalyAtEpoch = Random.Range(0f, 360f);
                kepler.argumentOfPeriapsis = Random.Range(0f, 360f);
                kepler.longitudeOfAscendingNode = Random.Range(0f, 360f);

                EditorUtility.SetDirty(planet);
                count++;
            }
        }

        Debug.Log("Upgraded " + count + " celestial bodies to hyper-realistic Kepler orbits!");
    }

    [MenuItem("Tools/Restore Simple Orbits")]
    public static void RestoreSimple()
    {
        int count = 0;
        Transform sun = GameObject.Find("Sun")?.transform;
        
        KeplerOrbit[] allKepler = GameObject.FindObjectsByType<KeplerOrbit>(FindObjectsSortMode.None);
        foreach (KeplerOrbit k in allKepler)
        {
            GameObject planet = k.gameObject;
            
            // Re-add simple rotate
            if (planet.GetComponent<RotatePlanet>() == null)
                planet.AddComponent<RotatePlanet>();
                
            // Re-add simple revolve
            var revolve = planet.GetComponent<Revolve>();
            if (revolve == null) revolve = planet.AddComponent<Revolve>();
            
            // Re-assign focal point
            if (k.focalPoint != null)
                revolve.sun = k.focalPoint;
            else
                revolve.sun = sun;
                
            // Give them some arbitrary visible speeds
            revolve.speed = Random.Range(5f, 25f);
            planet.GetComponent<RotatePlanet>().rotationSpeed = 20f;
            
            GameObject.DestroyImmediate(k);
            EditorUtility.SetDirty(planet);
            count++;
        }
        
        Debug.Log("Restored " + count + " celestial bodies back to simple rotation and revolution.");
    }
}

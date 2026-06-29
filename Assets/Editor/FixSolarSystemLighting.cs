using UnityEngine;
using UnityEditor;

public class FixSolarSystemLighting
{
    [MenuItem("Tools/Fix Solar System Lighting")]
    public static void FixLighting()
    {
        // 1. Disable the Directional Light
        GameObject dirLight = GameObject.Find("Directional Light");
        if (dirLight != null)
        {
            dirLight.SetActive(false); // We disable instead of delete just in case you want it back later
            EditorUtility.SetDirty(dirLight);
        }

        // 2. Add/Configure a Point Light on the Sun
        GameObject sun = GameObject.Find("Sun");
        if (sun != null)
        {
            Light sunLight = sun.GetComponent<Light>();
            if (sunLight == null)
            {
                sunLight = sun.AddComponent<Light>();
            }

            sunLight.type = LightType.Point;
            
            // Make the light reach the furthest planets (Neptune)
            sunLight.range = 500000f; 
            
            // Adjust intensity for URP 
            sunLight.intensity = 50f; // High intensity needed for massive distances in URP
            
            // Nice warm color
            sunLight.color = new Color(1f, 0.95f, 0.9f);
            
            // Enable shadows so planets cast shadows on their moons and rings!
            sunLight.shadows = LightShadows.Soft;
            
            EditorUtility.SetDirty(sun);
            Debug.Log("Solar System lighting fixed! The Sun is now the true center of light.");
        }
        else
        {
            Debug.LogError("Could not find a GameObject named 'Sun' in the scene.");
        }
    }
}

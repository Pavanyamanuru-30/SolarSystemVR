using UnityEngine;
using UnityEngine.SceneManagement;

public class MartianDayNightCycle : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoStart()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        
        // Also check the currently loaded scene in case we started directly in it!
        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.name == "Terrain Demo Scene")
        {
            AttachToSun();
        }
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Terrain Demo Scene")
        {
            AttachToSun();
        }
    }

    static void AttachToSun()
    {
        GameObject sunObj = GameObject.Find("Sunlight") ?? GameObject.Find("Directional Light");
        if (sunObj != null)
        {
            if (sunObj.GetComponent<MartianDayNightCycle>() == null)
            {
                sunObj.AddComponent<MartianDayNightCycle>();
                Debug.Log("MartianDayNightCycle attached to: " + sunObj.name);
            }
        }
        else
        {
            Debug.LogWarning("MartianDayNightCycle: Sunlight object not found in Terrain Demo Scene!");
        }
    }

    private Light directionalLight;
    private Material skyboxMaterial;
    
    private float targetAngle = 90f; // Start at Noon
    private float currentAngle = 90f;
    public float transitionSpeed = 150f; // How fast the sun swings to the new time

    // Martian Colors
    private Color dayTint = new Color(0.75f, 0.68f, 0.54f);
    private Color sunsetTint = new Color(0.2f, 0.35f, 0.8f); // The famous blue sunset!
    private Color nightTint = new Color(0.01f, 0.01f, 0.02f);

    private float dayAtmosphere = 1.2f;
    private float sunsetAtmosphere = 0.8f;
    private float nightAtmosphere = 0.0f; // exceptionally clear

    private float dayExposure = 1.0f;
    private float nightExposure = 0.2f;

    private GameObject moon;

    void Start()
    {
        directionalLight = GetComponent<Light>();
        
        if (directionalLight != null)
        {
            // FORCE the light to Realtime mode, otherwise rotating it at runtime does absolutely nothing if it was baked!
            directionalLight.lightmapBakeType = LightmapBakeType.Realtime;
        }

        // IMPORTANT: Duplicate the material so we don't permanently alter the saved asset!
        if (RenderSettings.skybox != null)
        {
            skyboxMaterial = Instantiate(RenderSettings.skybox);
            RenderSettings.skybox = skyboxMaterial;
        }

        // Start the sun at Noon
        transform.eulerAngles = new Vector3(currentAngle, transform.eulerAngles.y, transform.eulerAngles.z);
        SpawnMoon();
    }

    void SpawnMoon()
    {
        moon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        moon.name = "Phobos_NightSky";
        
        // Attach to the sun's pivot but opposite direction
        moon.transform.SetParent(transform, false);
        moon.transform.localPosition = new Vector3(0, 0, -800f); // Far away opposite to light direction
        moon.transform.localScale = new Vector3(80f, 80f, 80f);

        // Make it glow slightly and ignore lighting
        Material moonMat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        moonMat.color = new Color(0.8f, 0.8f, 0.9f);
        moon.GetComponent<Renderer>().material = moonMat;
        
        // Remove collider
        Destroy(moon.GetComponent<Collider>());
    }

    void Update()
    {
        // Handle Input
        if (Input.GetKeyDown(KeyCode.M)) targetAngle = 10f;  // Morning (Sunrise)
        if (Input.GetKeyDown(KeyCode.N)) targetAngle = 90f;  // Noon
        if (Input.GetKeyDown(KeyCode.K)) targetAngle = -90f; // Night

        // Smoothly rotate the sun toward the target time of day
        currentAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, transitionSpeed * Time.deltaTime);
        transform.eulerAngles = new Vector3(currentAngle, transform.eulerAngles.y, transform.eulerAngles.z);

        // Calculate visual properties based on current angle
        float sunAngle = currentAngle;
        if (sunAngle > 180f) sunAngle -= 360f; // Normalize

        // sunAngle: 
        // 90 = High Noon
        // 0 = Horizon (Sunrise/Sunset)
        // -90 = Midnight

        Color currentTint;
        float currentAtmosphere;
        float currentExposure;
        float lightIntensity;

        if (sunAngle > 15f) // Full Day
        {
            // Transition from sunset to day (15 to 30 degrees)
            float t = Mathf.Clamp01((sunAngle - 15f) / 15f);
            currentTint = Color.Lerp(sunsetTint, dayTint, t);
            currentAtmosphere = Mathf.Lerp(sunsetAtmosphere, dayAtmosphere, t);
            currentExposure = Mathf.Lerp(0.8f, dayExposure, t);
            lightIntensity = Mathf.Lerp(0.2f, 1.5f, t);
        }
        else if (sunAngle > -5f) // Sunrise / Sunset
        {
            // The blue glow!
            // Transition from night to sunset (-5 to 15 degrees)
            float t = Mathf.Clamp01((sunAngle + 5f) / 20f);
            currentTint = Color.Lerp(nightTint, sunsetTint, t);
            currentAtmosphere = Mathf.Lerp(nightAtmosphere, sunsetAtmosphere, t);
            currentExposure = Mathf.Lerp(nightExposure, 0.8f, t);
            lightIntensity = Mathf.Lerp(0.0f, 0.2f, t);
        }
        else // Night
        {
            currentTint = nightTint;
            currentAtmosphere = nightAtmosphere;
            currentExposure = nightExposure;
            lightIntensity = 0f;
        }

        // Apply to skybox
        if (skyboxMaterial != null)
        {
            skyboxMaterial.SetColor("_SkyTint", currentTint);
            skyboxMaterial.SetFloat("_AtmosphereThickness", currentAtmosphere);
            skyboxMaterial.SetFloat("_Exposure", currentExposure);
            
            // Force the render settings to recognize the material update
            RenderSettings.skybox = skyboxMaterial;
        }

        // Apply to directional light
        if (directionalLight != null)
        {
            directionalLight.intensity = lightIntensity;
            
            // Tint the sun light color to match the atmosphere
            if (sunAngle > 15f) directionalLight.color = new Color(1f, 0.95f, 0.9f);
            else if (sunAngle > -5f) directionalLight.color = new Color(0.5f, 0.7f, 1.0f); // Blueish sunlight at sunset!
        }
        
        // Force Unity to update the ambient lighting generated by the skybox!
        DynamicGI.UpdateEnvironment();
    }

    void OnDestroy()
    {
        // Clean up duplicated material
        if (skyboxMaterial != null)
        {
            Destroy(skyboxMaterial);
        }
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}

using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class URPUpgradeScript
{
    [MenuItem("Tools/Upgrade VirtualColony to URP")]
    public static void UpgradeScene()
    {
        var scenePath = "Assets/Scenes/Terrain Demo Scene.unity";
        var scene = EditorSceneManager.OpenScene(scenePath);

        // 1. Create Volume Profile
        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        profile.name = "Mars URP VolumeProfile";
        
        Bloom bloom;
        if (!profile.TryGet(out bloom))
        {
            bloom = profile.Add<Bloom>(false);
        }
        bloom.intensity.Override(2.0f);
        bloom.threshold.Override(1.0f);
        
        AssetDatabase.CreateAsset(profile, "Assets/Atmosphere/Mars URP VolumeProfile.asset");
        AssetDatabase.SaveAssets();

        // 2. Fix Post-Process Volume Object
        GameObject ppVolume = GameObject.Find("Post-process Volume");
        if (ppVolume != null)
        {
            // Remove old post process volume components
            var components = ppVolume.GetComponents<Component>();
            foreach(var c in components)
            {
                if (c != null && c.GetType().Name == "PostProcessVolume")
                {
                    GameObject.DestroyImmediate(c);
                }
            }
            
            Volume vol = ppVolume.GetComponent<Volume>();
            if (vol == null) vol = ppVolume.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.profile = profile;
        }

        // 3. Fix Camera
        GameObject mainCamera = GameObject.Find("Main Camera");
        if (mainCamera != null)
        {
            Camera cam = mainCamera.GetComponent<Camera>();
            if (cam != null)
            {
                var camData = cam.GetComponent<UniversalAdditionalCameraData>();
                if (camData == null) camData = mainCamera.AddComponent<UniversalAdditionalCameraData>();
                camData.renderPostProcessing = true;
            }
        }

        // 4. Fix Sunlight
        GameObject sunlight = GameObject.Find("Sunlight");
        if (sunlight != null)
        {
            Light light = sunlight.GetComponent<Light>();
            if (light != null)
            {
                light.intensity = 2.5f;
                RenderSettings.sun = light;
            }
        }

        EditorSceneManager.SaveScene(scene);
        Debug.Log("URP Upgrade Script Complete! The scene is fully ported to URP.");
    }
}

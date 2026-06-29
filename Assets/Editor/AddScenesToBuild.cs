using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class AddScenesToBuild
{
    [MenuItem("Tools/Link Demonstration Scenes")]
    public static void LinkScenes()
    {
        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        
        bool solarSystemFound = false;
        bool marsSceneFound = false;

        foreach (var scene in buildScenes)
        {
            if (scene.path.Contains("SolarSystem.unity")) solarSystemFound = true;
            if (scene.path.Contains("Terrain Demo Scene.unity")) marsSceneFound = true;
        }

        if (!solarSystemFound)
        {
            buildScenes.Add(new EditorBuildSettingsScene("Assets/Scenes/SolarSystem.unity", true));
        }
        
        if (!marsSceneFound)
        {
            buildScenes.Add(new EditorBuildSettingsScene("Assets/Scenes/Terrain Demo Scene.unity", true));
        }

        EditorBuildSettings.scenes = buildScenes.ToArray();
        Debug.Log("Scenes successfully linked in Build Settings!");
    }
}

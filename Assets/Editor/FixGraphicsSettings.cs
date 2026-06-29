using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering.Universal;

public class FixGraphicsSettings
{
    [MenuItem("Tools/Fix Graphics Quality")]
    public static void FixGraphics()
    {
        UniversalRenderPipelineAsset asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
        if (asset != null)
        {
            // Turn on 4x Multi-Sample Anti-Aliasing (fixes jagged geometry edges)
            asset.msaaSampleCount = 4;
            
            // Turn on Shadow Cascades (fixes the massive blocky shadows)
            // 4 cascades concentrates high-res shadows right next to the camera
            asset.shadowCascadeCount = 4; 
            
            // Bring the shadow distance in closer so the map isn't stretched over 2 kilometers
            asset.shadowDistance = 150f;
            
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
        }
        
        // Enable cinematic SMAA on the Main Camera
        GameObject camObj = GameObject.Find("Main Camera");
        if (camObj != null)
        {
            var camData = camObj.GetComponent<UniversalAdditionalCameraData>();
            if (camData != null)
            {
                camData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                camData.antialiasingQuality = AntialiasingQuality.High;
                EditorUtility.SetDirty(camObj);
            }
        }
        
        Debug.Log("Graphics Quality Restored!");
    }
}

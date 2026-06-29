using UnityEngine;
using UnityEditor;

public class FixCommandBufferWarning
{
    [MenuItem("Tools/Fix Command Buffer Warning")]
    public static void FixWarning()
    {
        Camera[] cameras = GameObject.FindObjectsByType<Camera>(FindObjectsSortMode.None);
        int cleanedHooks = 0;

        foreach (Camera cam in cameras)
        {
            // 1. Destroy any lingering Built-In Pipeline PostProcessLayer scripts on the Camera
            Component[] components = cam.GetComponents<Component>();
            foreach (Component c in components)
            {
                if (c != null && c.GetType().Name == "PostProcessLayer")
                {
                    GameObject.DestroyImmediate(c);
                    cleanedHooks++;
                }
            }

            // 2. Remove any legacy Command Buffers that are trying to hijack the rendering process
            if (cam.commandBufferCount > 0)
            {
                cam.RemoveAllCommandBuffers();
                cleanedHooks++;
            }
            
            EditorUtility.SetDirty(cam.gameObject);
        }

        Debug.Log("Successfully cleaned up " + cleanedHooks + " legacy pipeline hooks! The warning should be gone.");
    }
}

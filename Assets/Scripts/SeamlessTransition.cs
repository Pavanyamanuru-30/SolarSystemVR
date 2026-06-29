using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SeamlessTransition : MonoBehaviour
{
    private static SeamlessTransition instance;

    private Canvas canvas;
    private Image dustImage;
    private Color dustColor = new Color(0.7f, 0.25f, 0.1f, 1f); // Rusty Mars Orange

    public static void StartTransition(Transform targetPlanet, string targetScene)
    {
        if (instance != null) return;

        GameObject go = new GameObject("SeamlessTransition");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<SeamlessTransition>();

        instance.StartCoroutine(instance.TransitionRoutine(targetPlanet, targetScene));
    }

    private IEnumerator TransitionRoutine(Transform targetPlanet, string targetScene)
    {
        // 1. SETUP FULLSCREEN CANVAS
        canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999; // Render on top of everything

        GameObject imageGo = new GameObject("DustCloud");
        imageGo.transform.SetParent(canvas.transform, false);
        
        dustImage = imageGo.AddComponent<Image>();
        dustImage.color = new Color(dustColor.r, dustColor.g, dustColor.b, 0f); // Start transparent
        
        RectTransform rect = dustImage.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        // 2. ZOOM IN & FADE TO DUST
        Camera mainCam = Camera.main;
        float zoomDuration = 1.5f;
        float time = 0;

        Vector3 startPos = mainCam != null ? mainCam.transform.position : Vector3.zero;
        
        while (time < zoomDuration)
        {
            time += Time.deltaTime;
            float t = time / zoomDuration;

            // Fade to solid dust
            dustImage.color = new Color(dustColor.r, dustColor.g, dustColor.b, t);

            // Aggressively pull camera towards the planet
            if (mainCam != null && targetPlanet != null)
            {
                // Move very close to the center to simulate entering atmosphere
                mainCam.transform.position = Vector3.Lerp(startPos, targetPlanet.position, t * 0.9f); 
            }

            yield return null;
        }

        dustImage.color = dustColor; // Ensure fully opaque

        // 3. LOAD SCENE IN THE BACKGROUND
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(targetScene);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Wait a tiny bit for new scene to stabilize (lighting, scripts)
        yield return new WaitForSeconds(0.2f);

        // 4. TOUCHDOWN! CAMERA SHAKE
        mainCam = Camera.main;
        float shakeDuration = 1.0f;
        time = 0;

        Vector3 originalCamPos = mainCam != null ? mainCam.transform.localPosition : Vector3.zero;

        while (time < shakeDuration)
        {
            time += Time.deltaTime;
            
            // Violent shake that slows down
            if (mainCam != null)
            {
                float intensity = 0.5f * (1f - (time / shakeDuration));
                mainCam.transform.localPosition = originalCamPos + new Vector3(
                    Random.Range(-intensity, intensity),
                    Random.Range(-intensity, intensity),
                    0
                );
            }
            yield return null;
        }

        if (mainCam != null) mainCam.transform.localPosition = originalCamPos;

        // 5. THE DUST CLEARS (4 seconds)
        float clearDuration = 4.0f;
        time = 0;

        while (time < clearDuration)
        {
            time += Time.deltaTime;
            float t = time / clearDuration;

            // Fade out
            dustImage.color = new Color(dustColor.r, dustColor.g, dustColor.b, 1f - t);
            yield return null;
        }

        // 6. DONE
        Destroy(gameObject);
    }
}

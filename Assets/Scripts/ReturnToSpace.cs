using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToSpace : MonoBehaviour
{
    // This attribute makes Unity automatically spawn this script when the game starts
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoStart()
    {
        GameObject go = new GameObject("ReturnToSpaceListener");
        go.AddComponent<ReturnToSpace>();
        DontDestroyOnLoad(go);
    }

    void Update()
    {
        // Only trigger if we are currently in the Mars scene
        if (SceneManager.GetActiveScene().name == "Terrain Demo Scene")
        {
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace))
            {
                // Go back to the Solar System
                SceneManager.LoadScene("SolarSystem");
            }
        }
    }
}

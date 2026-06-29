using UnityEngine;
using UnityEditor;

public class GhostBunkerLayer : MonoBehaviour
{
    [MenuItem("Tools/FINAL FIX: Ultimate Ghost Walk")]
    public static void ApplyGhostWalk()
    {
        // 1. Create or ensure layers exist (we will just hijack layer 30 and 31 for safety)
        int playerLayer = 30;
        int bunkerLayer = 31;

        // 2. Find the Player
        GameObject player = GameObject.Find("Player");
        if (player == null) player = GameObject.FindObjectOfType<CharacterController>()?.gameObject;
        if (player == null)
        {
            Debug.LogError("Could not find the Player in the scene!");
            return;
        }

        // 3. Find the Bunker
        GameObject bunker = GameObject.Find("Modular 6m 4");
        if (bunker == null) bunker = GameObject.Find("Airlock5x3x10 (From VirtualColony)");
        if (bunker == null) bunker = GameObject.Find("City"); // Fallback

        if (bunker == null)
        {
            Debug.LogError("Could not find the Bunker (Modular 6m 4 or City)!");
            return;
        }

        // 4. Set Layers (recursively)
        SetLayerRecursively(player, playerLayer);
        SetLayerRecursively(bunker, bunkerLayer);

        // 5. Ensure the planet Terrain stays on Default (Layer 0) so the player doesn't fall through the world!
        GameObject terrain = GameObject.Find("HRSC CTX Terrain");
        if (terrain != null)
        {
            SetLayerRecursively(terrain, 0);
        }
        Terrain actualTerrain = GameObject.FindObjectOfType<Terrain>();
        if (actualTerrain != null)
        {
            SetLayerRecursively(actualTerrain.gameObject, 0);
        }

        // 6. Disable physical collisions between the Player and the Bunker
        Physics.IgnoreLayerCollision(playerLayer, bunkerLayer, true);

        Debug.Log("SUCCESS! The Player is now physically immune to all Bunker walls and doors! You will glide straight through the doorway without getting stuck on anything. Terrain collision is preserved so you will not fall.");
    }

    private static void SetLayerRecursively(GameObject obj, int newLayer)
    {
        if (obj == null) return;
        
        // Don't change layers of triggers, they still need to detect the player!
        Collider col = obj.GetComponent<Collider>();
        if (col != null && col.isTrigger) return;

        obj.layer = newLayer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, newLayer);
        }
    }
}

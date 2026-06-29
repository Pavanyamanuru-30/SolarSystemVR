using UnityEngine;
using TMPro;

public class RockSpawner : MonoBehaviour
{
    [Header("Rock Settings")]
    [Tooltip("Drag your Rock Prefab here (it should have the RockInteract script on it).")]
    public GameObject rockPrefab;
    
    [Tooltip("Drag a brownish Mars material here to ensure they all look like Mars rocks.")]
    public Material marsRockMaterial;

    [Header("Player References (Required for spawned rocks)")]
    public Transform playerHoldPoint;
    public TextMeshProUGUI playerPickupText;

    [Header("Spawning Settings")]
    public int numberOfRocks = 30;
    public float spawnRadius = 25f;

    void Start()
    {
        if (rockPrefab == null)
        {
            Debug.LogError("RockSpawner: Please assign a Rock Prefab in the Inspector!");
            return;
        }

        for (int i = 0; i < numberOfRocks; i++)
        {
            SpawnIrregularRock();
        }
    }

    void SpawnIrregularRock()
    {
        // Try up to 10 times to find a valid spot on the ground
        for (int attempts = 0; attempts < 10; attempts++)
        {
            Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
            
            // Start the raycast high up to find the ground
            Vector3 rayStart = transform.position + new Vector3(randomCircle.x, 50f, randomCircle.y);

            // Raycast down (ignoring triggers) to place the rock exactly on the terrain
            if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, 100f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                // PREVENT SPAWNING ON VEHICLES OR ROOFS:
                // 1. If it hits an object with a Rigidbody (like the Cybertruck), skip this spot.
                if (hit.collider.attachedRigidbody != null) continue;
                
                // 2. If it hits something that isn't mostly flat (like the side of a bunker or a steep cliff), skip.
                if (Vector3.Angle(hit.normal, Vector3.up) > 25f) continue;

                // 3. Just to be safe, if the object name implies it's a vehicle or building, skip it.
                string hitName = hit.collider.gameObject.name.ToLower();
                if (hitName.Contains("cyber") || hitName.Contains("tesla") || hitName.Contains("bunker") || hitName.Contains("building") || hitName.Contains("roof"))
                {
                    continue;
                }

                float baseScale = Random.Range(0.2f, 0.6f);
                
                // Adjust height based strictly on the rock's scale so it doesn't float in the air
                Vector3 spawnPos = hit.point + (Vector3.up * (baseScale / 2f));
                
                GameObject newRock = Instantiate(rockPrefab, spawnPos, Random.rotation);

                // Pass the crucial player references so the rock can be picked up!
                RockInteract ri = newRock.GetComponent<RockInteract>();
                if (ri != null)
                {
                    if (playerHoldPoint != null) ri.holdPoint = playerHoldPoint;
                    if (playerPickupText != null) ri.pickupText = playerPickupText;
                }

                // Randomize overall scale
                newRock.transform.localScale = new Vector3(
                    baseScale * Random.Range(0.6f, 1.4f),
                    baseScale * Random.Range(0.6f, 1.0f), // Less vertical stretch
                    baseScale * Random.Range(0.6f, 1.4f)
                );

                // Add the procedural deformer to warp the smooth mesh into a bumpy, jagged rock!
                newRock.AddComponent<ProceduralRockDeformer>();

                Rigidbody rb = newRock.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.mass = Mathf.Pow(baseScale, 3) * 10f; 
                    // Ensure gravity applies so it falls to the ground if slightly offset
                    rb.isKinematic = false;
                    rb.useGravity = true;
                }

                if (marsRockMaterial != null)
                {
                    Renderer rend = newRock.GetComponent<Renderer>();
                    if (rend != null)
                    {
                        rend.material = marsRockMaterial;
                    }
                }

                // Successfully spawned! Break out of the retry loop.
                return;
            }
        }
    }
}

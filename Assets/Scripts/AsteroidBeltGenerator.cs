using UnityEngine;

public class AsteroidBeltGenerator : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public int count = 250;

    public float innerRadius = 8f;
    public float outerRadius = 11f;

    void Start()
    {
        for (int i = 0; i < count; i++)
        {
            // Angle around Sun
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

            // Radius with natural clustering
            float radius = Random.Range(innerRadius, outerRadius);
            radius += Mathf.PerlinNoise(i * 0.1f, 0f) * 1.5f;

            // Position
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            // Thin belt
            float y = Random.Range(-0.1f, 0.1f);

            Vector3 pos = new Vector3(x, y, z);

            // Create asteroid
            GameObject obj = Instantiate(asteroidPrefab, pos, Quaternion.identity, transform);
            obj.AddComponent<AsteroidOrbit>();


            // Random base size
            float baseScale = Random.Range(0.01f, 0.03f);
            
            // 🔥 Make them irregular "potato" shapes instead of perfect spheres!
            float scaleX = baseScale * Random.Range(0.6f, 1.5f);
            float scaleY = baseScale * Random.Range(0.6f, 1.5f);
            float scaleZ = baseScale * Random.Range(0.6f, 1.5f);
            
            obj.transform.localScale = new Vector3(scaleX, scaleY, scaleZ);

            // Random rotation
            obj.transform.rotation = Random.rotation;

            // 🔥 REALISTIC GREY COLOR (IMPORTANT)
            Renderer r = obj.GetComponent<Renderer>();
            if (r != null)
            {
                float grey = Random.Range(0.2f, 0.6f); // darker realistic tones
                r.material.color = new Color(grey, grey, grey);

                // Remove shine (matte look)
                r.material.SetFloat("_Metallic", 0f);
                r.material.SetFloat("_Smoothness", Random.Range(0f, 0.1f));
            }
        }
    }
}
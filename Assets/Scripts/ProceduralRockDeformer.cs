using UnityEngine;

public class ProceduralRockDeformer : MonoBehaviour
{
    public float bumpiness = 0.3f; // How extreme the jagged edges are
    public float noiseScale = 2.5f; // How large the bumps are

    void Start()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();
        if (meshFilter == null || meshFilter.sharedMesh == null) return;

        // Clone the mesh so we don't accidentally deform the global sphere asset
        Mesh originalMesh = meshFilter.sharedMesh;
        Mesh deformedMesh = new Mesh();
        deformedMesh.name = "ProceduralRockMesh";
        deformedMesh.vertices = originalMesh.vertices;
        deformedMesh.triangles = originalMesh.triangles;
        deformedMesh.normals = originalMesh.normals;
        deformedMesh.uv = originalMesh.uv;

        Vector3[] vertices = deformedMesh.vertices;
        Vector3[] normals = deformedMesh.normals;

        // Give each rock a unique random seed for the noise
        float randomOffset = Random.Range(0f, 1000f);

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 worldPt = transform.TransformPoint(vertices[i]);
            
            // Calculate 3D Perlin noise based on vertex position
            float noiseX = Mathf.PerlinNoise(worldPt.x * noiseScale + randomOffset, worldPt.y * noiseScale);
            float noiseY = Mathf.PerlinNoise(worldPt.y * noiseScale + randomOffset, worldPt.z * noiseScale);
            float noiseZ = Mathf.PerlinNoise(worldPt.z * noiseScale + randomOffset, worldPt.x * noiseScale);
            
            // Combine noise and map to a range of -1 to 1
            float noiseTotal = (noiseX + noiseY + noiseZ) / 3f;
            float displacement = (noiseTotal * 2f - 1f) * bumpiness;

            // Push the vertex in or out along its normal to create craters and spikes
            vertices[i] += normals[i] * displacement;
        }

        deformedMesh.vertices = vertices;
        deformedMesh.RecalculateNormals(); // Fix lighting for the new bumpy surface
        deformedMesh.RecalculateBounds();

        meshFilter.mesh = deformedMesh;

        // Update the MeshCollider so physics match the new jagged shape
        MeshCollider collider = GetComponent<MeshCollider>();
        if (collider != null)
        {
            collider.sharedMesh = deformedMesh;
            // Convex must be true if we want it to be a rigidbody that bounces around
            collider.convex = true; 
        }
    }
}

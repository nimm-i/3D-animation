using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class AsteroidMaker : MonoBehaviour
{
    public float minRadius = 1.3f; // minimum asteroid size
    public float maxRadius = 1.5f; // maximum asteroid size
    public float jaggedness = 0.05f; // how much vertices are randomly offset
    public float minSpawnDistance = 3f; // minimum distance from spaceship
    public float maxSpawnDistance = 6f; // maximum distance from spaceship
    public Material asteroidMaterial; // texture

    void Start()
    {
        float radius = Random.Range(minRadius, maxRadius);
        float distance = Random.Range(minSpawnDistance, maxSpawnDistance);
        transform.localPosition += Random.onUnitSphere * distance;

        MeshFilter mf = GetComponent<MeshFilter>();
        MeshRenderer mr = GetComponent<MeshRenderer>();

        if (asteroidMaterial != null)
            mr.material = asteroidMaterial;
        else
            mr.material = new Material(Shader.Find("Standard")) { color = Color.gray };

        Mesh mesh = GenerateAsteroid(radius);
        mf.mesh = mesh;

        // collider and rigidbody (written with the help of AI)
        MeshCollider meshCol = GetComponent<MeshCollider>();
        if (meshCol == null)
        {
            meshCol = gameObject.AddComponent<MeshCollider>();
            meshCol.convex = true;
        }
        else
        {
            meshCol.sharedMesh = mesh;
            meshCol.convex = true;
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = false;
            rb.mass = Mathf.Clamp(radius * 2f, 0.5f, 5f);
            rb.linearDamping = 0.5f;
        }
    }

    Mesh GenerateAsteroid(float radius)
    {
        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();
        CreateIcosahedron(verts, tris);

        // make vertices jagged
        for (int i = 0; i < verts.Count; i++)
        {
            Vector3 offset = Random.insideUnitSphere * jaggedness;
            verts[i] = verts[i].normalized * radius + offset;
        }

        // spherical mapping
        Vector2[] uvs = new Vector2[verts.Count];
        for (int i = 0; i < verts.Count; i++)
        {
            Vector3 v = verts[i].normalized;
            float u = 0.5f + Mathf.Atan2(v.z, v.x) / (2f * Mathf.PI);
            float vCoord = 0.5f - Mathf.Asin(v.y) / Mathf.PI;
            uvs[i] = new Vector2(u, vCoord);
        }

        Mesh mesh = new Mesh();
        mesh.name = "Asteroid";
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.SetUVs(0, uvs);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }

    void CreateIcosahedron(List<Vector3> verts, List<int> tris)
    {
        float t = (1f + Mathf.Sqrt(5f)) / 2f;

        verts.AddRange(new Vector3[]
        {
            new Vector3(-1,  t, 0), new Vector3( 1,  t, 0),
            new Vector3(-1, -t, 0), new Vector3( 1, -t, 0),
            new Vector3(0, -1,  t), new Vector3(0,  1,  t),
            new Vector3(0, -1, -t), new Vector3(0,  1, -t),
            new Vector3( t, 0, -1), new Vector3( t, 0,  1),
            new Vector3(-t, 0, -1), new Vector3(-t, 0,  1)
        });

        for (int i = 0; i < verts.Count; i++)
            verts[i] = verts[i].normalized;

        int[] faces = new int[]
        {
            0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11,
            1,5,9, 5,11,4,11,10,2,10,7,6,7,1,8,
            3,9,4,3,4,2,3,2,6,3,6,8,3,8,9,
            4,9,5,2,4,11,6,2,10,8,6,7,9,8,1
        };
        tris.AddRange(faces);
    }
}
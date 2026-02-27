using UnityEngine;

[RequireComponent(typeof(Transform))]
public class LaunchPlatform : MonoBehaviour
{
    // platform
    public float platformRadius = 5.0f;
    public float platformHeight = 0.05f;
    public Color platformColor = Color.gray;

    // curved ground
    public float groundSize = 30f;
    public float groundHeight = 0f;
    public Color groundColor = new Color(0.1f, 0.3f, 0.1f);

    void Start()
    {
        CreatePlatform();
        CreateGround();
    }

    void CreatePlatform()
    {
        GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        platform.name = "LaunchPad";
        platform.transform.parent = this.transform;

        platform.transform.localScale = new Vector3(platformRadius * 2f, platformHeight / 2f, platformRadius * 2f);
        platform.transform.localPosition = new Vector3(0f, groundHeight + platformHeight / 2f, 0f);

        var renderer = platform.GetComponent<MeshRenderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = platformColor;
    }

    void CreateGround()
    {
        GameObject ground = new GameObject("Ground");
        ground.transform.parent = this.transform;
        ground.transform.localPosition = new Vector3(0f, groundHeight, 0f);

        MeshFilter mf = ground.AddComponent<MeshFilter>();
        MeshRenderer mr = ground.AddComponent<MeshRenderer>();
        mr.material = new Material(Shader.Find("Standard"));
        mr.material.color = groundColor;
        Mesh mesh = new Mesh();

        int segments = 50;
        float size = groundSize;
        float curveStrength = 0.005f;

        Vector3[] verts = new Vector3[(segments + 1) * (segments + 1)];
        Vector2[] uvs = new Vector2[verts.Length];
        int[] tris = new int[segments * segments * 6];

        for (int z = 0; z <= segments; z++)
        {
            for (int x = 0; x <= segments; x++)
            {
                float u = (float)x / segments;
                float v = (float)z / segments;

                float px = (u - 0.5f) * size;
                float pz = (v - 0.5f) * size;

                float dist = Mathf.Sqrt(px * px + pz * pz);
                float py = -dist * dist * curveStrength;

                verts[z * (segments + 1) + x] = new Vector3(px, py, pz);
                uvs[z * (segments + 1) + x] = new Vector2(u, v);
            }
        }

        int ti = 0;
        for (int z = 0; z < segments; z++)
        {
            for (int x = 0; x < segments; x++)
            {
                int i0 = z * (segments + 1) + x;
                int i1 = i0 + 1;
                int i2 = i0 + (segments + 1);
                int i3 = i2 + 1;

                tris[ti++] = i0; tris[ti++] = i2; tris[ti++] = i1;
                tris[ti++] = i1; tris[ti++] = i2; tris[ti++] = i3;
            }
        }

        mesh.vertices = verts;
        mesh.triangles = tris;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mf.mesh = mesh;
    }
}
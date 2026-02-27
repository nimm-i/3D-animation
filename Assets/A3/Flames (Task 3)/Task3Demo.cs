using UnityEngine;

public class Task3Demo : MonoBehaviour
{
    public Material flameMaterial;
    public int segments = 20;
    public float bottomRadius = 0.2f;
    public float topRadius = 0.05f;
    public float height = 1.0f;

    void Start()
    {
        GameObject flame = new GameObject("Flame");
        flame.transform.parent = this.transform;
        flame.transform.localPosition = Vector3.zero;
        MeshFilter mf = flame.AddComponent<MeshFilter>();
        MeshRenderer mr = flame.AddComponent<MeshRenderer>();
        mr.material = flameMaterial;
        mf.mesh = CreateFlame(topRadius, bottomRadius, height, segments);
    }

    Mesh CreateFlame(float topRadius, float bottomRadius, float height, int segments)
    {
        Mesh mesh = new Mesh();
        Vector3[] vertices = new Vector3[(segments + 1) * 2];
        int[] triangles = new int[segments * 6];
        float angleStep = 2 * Mathf.PI / segments;

        for (int i = 0; i <= segments; i++)
        {
            float angle = i * angleStep;
            float xBottom = Mathf.Cos(angle) * bottomRadius;
            float zBottom = Mathf.Sin(angle) * bottomRadius;
            float xTop = Mathf.Cos(angle) * topRadius;
            float zTop = Mathf.Sin(angle) * topRadius;

            vertices[i] = new Vector3(xBottom, 0, zBottom);
            vertices[i + segments + 1] = new Vector3(xTop, height, zTop);

            if (i < segments)
            {
                int bottom0 = i;
                int bottom1 = i + 1;
                int top0 = i + segments + 1;
                int top1 = i + segments + 2;

                triangles[i * 6 + 0] = bottom0;
                triangles[i * 6 + 1] = top0;
                triangles[i * 6 + 2] = top1;

                triangles[i * 6 + 3] = bottom0;
                triangles[i * 6 + 4] = top1;
                triangles[i * 6 + 5] = bottom1;
            }
        }
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        return mesh;
    }
}
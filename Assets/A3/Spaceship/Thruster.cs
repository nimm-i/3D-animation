using UnityEngine;
using System.Linq;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Thruster : MonoBehaviour
{
    public int profileDetail = 32; // number of vertices around the circular profile
    public int pathDetail = 50; // number of steps along the thruster length
    public float baseRadius = 0.10f; // radius of the small end of the thruster
    public float flareRadius = 0.18f; // radius of the wide end of the thruster
    public float length = 0.4f; // total length of the thruster
    public int ridgeCount = 6; // number of ridges
    public float ridgeDepth = 0.05f; // how much each ridge sticks out
    public float ridgeWidth = 0.04f; // thickness of each ridge

    void Start()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        MeshRenderer mr = GetComponent<MeshRenderer>();

        var bodyMat = new Material(Shader.Find("Standard"));
        bodyMat.color = new Color(0.2f, 0.2f, 0.2f); // black
        var ridgeMat = new Material(Shader.Find("Standard"));
        ridgeMat.color = new Color(1f, 0.6f, 0.4f); // orange
        mr.materials = new Material[] { bodyMat, ridgeMat };

        Vector3[] profile = CreateCircleProfile();
        Matrix4x4[] path = CreateFrustum(out bool[] isRidge);

        Mesh baseMesh = MeshUtilities.Sweep(profile, path, true);
        baseMesh.triangles = baseMesh.triangles.Reverse().ToArray();

        // separate triangles into body and ridges
        int[] tris = baseMesh.triangles;
        Vector3[] verts = baseMesh.vertices;
        int vertsPerRing = profileDetail;
        int ringCount = pathDetail;
        var bodyTris = new System.Collections.Generic.List<int>();
        var ridgeTris = new System.Collections.Generic.List<int>();

        for (int t = 0; t < tris.Length; t += 3)
        {
            int v0 = tris[t];
            int ring = v0 / vertsPerRing;
            ring = Mathf.Clamp(ring, 0, ringCount - 1);

            if (isRidge[ring])
                ridgeTris.AddRange(new int[] { tris[t], tris[t + 1], tris[t + 2] });
            else
                bodyTris.AddRange(new int[] { tris[t], tris[t + 1], tris[t + 2] });
        }

        baseMesh.subMeshCount = 2;
        baseMesh.SetTriangles(bodyTris, 0);
        baseMesh.SetTriangles(ridgeTris, 1);

        mf.mesh = baseMesh;
    }

    Vector3[] CreateCircleProfile()
    {
        Vector3[] profile = new Vector3[profileDetail];
        for (int i = 0; i < profileDetail; i++)
        {
            float angle = 2 * Mathf.PI * i / profileDetail;
            profile[i] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);
        }
        return profile;
    }

    Matrix4x4[] CreateFrustum(out bool[] isRidge)
    {
        Matrix4x4[] path = new Matrix4x4[pathDetail];
        isRidge = new bool[pathDetail];

        for (int i = 0; i < pathDetail; i++)
        {
            float t = (float)i / (pathDetail - 1);
            float z = -t * length;
            float scale = Mathf.Lerp(baseRadius, flareRadius, t);
            float bulgeFactor = 1f + 0.10f * Mathf.Sin(t * Mathf.PI); // wider at mid-length
            scale *= bulgeFactor;
            float pos = t * ridgeCount;
            float distToNearest = Mathf.Abs(pos - Mathf.Round(pos));

            bool ridge = distToNearest < (ridgeWidth * ridgeCount);
            if (ridge)
                scale *= 1f + ridgeDepth * (1f - distToNearest / (ridgeWidth * ridgeCount));

            isRidge[i] = ridge;
            path[i] = Matrix4x4.TRS(new Vector3(0, 0, z), Quaternion.identity, Vector3.one * scale);
        }
        return path;
    }
}
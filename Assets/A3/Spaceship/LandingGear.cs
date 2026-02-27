using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class LandingGear : MonoBehaviour
{
    public float tireRadius = 0.09f;
    public float tireThickness = 0.04f;
    public int tireSides = 15;
    public float rodLength = 0.25f;
    public float rodRadius = 0.02f;
    public Vector3 wheelOffset = Vector3.zero;

    // animation
    public Vector3 retractedPos;
    public Vector3 extendedPos;
    public float deploySpeed = 0.5f;
    private float deployProgress; // 0 = retracted, 1 = extended
    private bool deploying;

    void Start()
    {
        Generate();
    }

    public void Deploy()
    {
        deploying = true;
    }

    void Update()
    {
        if (!deploying) return;

        deployProgress += Time.deltaTime * deploySpeed;
        float t = Mathf.Clamp01(deployProgress);
        transform.localPosition = Vector3.Lerp(retractedPos, extendedPos, t);

        if (t >= 1f)
            deploying = false;
    }

    void Generate()
    {
        var mf = GetComponent<MeshFilter>();
        var mr = GetComponent<MeshRenderer>();
        if (mr.sharedMaterial == null)
        {
            Shader shader = Shader.Find("Standard");
            if (shader != null)
                mr.sharedMaterial = new Material(shader) { color = Color.gray };
        }
        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();

        float wheelSpacing = tireRadius * 0.9f; // space between wheels
        float wheelRotation = 90f;
        Quaternion wheelRot = Quaternion.Euler(0f, 0f, wheelRotation);

        // two tires
        Vector3[] wheelCenters = new Vector3[2] {
            new Vector3(-wheelSpacing * 0.5f, 0, 0),
            new Vector3(wheelSpacing * 0.5f, 0, 0)
        };

        for (int w = 0; w < 2; w++)
        {
            int tireStart = verts.Count;
            Vector3 wheelCenter = wheelCenters[w];

            // tire vertices
            for (int i = 0; i < tireSides; i++)
            {
                float angle = 2 * Mathf.PI * i / tireSides;
                Vector3 localPos = new Vector3(Mathf.Cos(angle) * tireRadius, -tireThickness * 0.5f, Mathf.Sin(angle) * tireRadius);
                Vector3 rotatedPos = wheelRot * localPos;
                verts.Add(wheelCenter + rotatedPos);
                localPos.y = tireThickness * 0.5f;
                rotatedPos = wheelRot * localPos;
                verts.Add(wheelCenter + rotatedPos);
            }

            // tire side faces
            for (int i = 0; i < tireSides; i++)
            {
                int next = (i + 1) % tireSides;
                int b0 = tireStart + i * 2;
                int t0 = tireStart + i * 2 + 1;
                int b1 = tireStart + next * 2;
                int t1 = tireStart + next * 2 + 1;

                tris.Add(b0); tris.Add(t0); tris.Add(t1);
                tris.Add(b0); tris.Add(t1); tris.Add(b1);
            }

            // tire caps
            int bottomCenter = verts.Count;
            verts.Add(wheelCenter + wheelRot * new Vector3(0, -tireThickness * 0.5f, 0));
            int topCenter = verts.Count;
            verts.Add(wheelCenter + wheelRot * new Vector3(0, tireThickness * 0.5f, 0));

            for (int i = 0; i < tireSides; i++)
            {
                int next = (i + 1) % tireSides;
                int b0 = tireStart + i * 2;
                int b1 = tireStart + next * 2;
                int t0 = tireStart + i * 2 + 1;
                int t1 = tireStart + next * 2 + 1;

                tris.Add(bottomCenter); tris.Add(b0); tris.Add(b1);
                tris.Add(topCenter); tris.Add(t1); tris.Add(t0);
            }
        }

        // rod between wheels
        int rodSegments = 12;
        int rodStart = verts.Count;

        Vector3 rodBaseCenter = new Vector3(0, 0, 0);
        Vector3 rodUp = Vector3.forward;
        Vector3 rodRight = Vector3.Cross(Vector3.up, rodUp).normalized;
        Vector3 rodForward = Vector3.Cross(rodUp, rodRight);

        for (int i = 0; i <= rodSegments; i++)
        {
            float a = 2 * Mathf.PI * i / rodSegments;
            float cx = Mathf.Cos(a) * rodRadius;
            float cz = Mathf.Sin(a) * rodRadius;

            Vector3 offset = rodRight * cx + rodForward * cz;
            verts.Add(rodBaseCenter + offset);
            verts.Add(rodBaseCenter + offset + rodUp * rodLength);
        }

        // rod side faces
        for (int i = 0; i < rodSegments; i++)
        {
            int next = i + 1;
            int b0 = rodStart + i * 2;
            int t0 = rodStart + i * 2 + 1;
            int b1 = rodStart + next * 2;
            int t1 = rodStart + next * 2 + 1;

            tris.Add(b0); tris.Add(t0); tris.Add(b1);
            tris.Add(b1); tris.Add(t0); tris.Add(t1);
        }

        // rod caps
        int rodBottomCenter = verts.Count;
        verts.Add(rodBaseCenter);
        int rodTopCenter = verts.Count;
        verts.Add(rodBaseCenter + rodUp * rodLength);

        for (int i = 0; i < rodSegments; i++)
        {
            int next = i + 1;
            int b = rodStart + i * 2;
            int t = rodStart + i * 2 + 1;
            int bn = rodStart + next * 2;
            int tn = rodStart + next * 2 + 1;

            tris.Add(rodBottomCenter); tris.Add(b); tris.Add(bn);
            tris.Add(rodTopCenter); tris.Add(tn); tris.Add(t);
        }

        for (int i = 0; i < verts.Count; i++)
            verts[i] += wheelOffset;

        Mesh mesh = new Mesh();
        mesh.name = "LandingGear_Mesh";
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        mf.mesh = mesh;
    }
}
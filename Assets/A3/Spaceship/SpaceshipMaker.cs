using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SpaceshipMaker : MonoBehaviour
{
    // cylinder parameters
    public float radius = 0.37f;
    public float cylinderHeight = 2.0f;
    public int radialSegments = 32;

    // cone parameters
    public float coneHeight = 1.0f;
    public int coneSegments = 4;

    // wing parameters
    public float wingLength = 1.2f; // how far the wing extends from the body

    // flame parameters
    public float flameHeight = 15f;
    public float flameBaseRadius = 0.10f;
    public float flameTipRadius = 0.2f;

    void Start()
    {
        Generate();
    }

    void Generate()
    {
        var mf = GetComponent<MeshFilter>();
        var mr = GetComponent<MeshRenderer>();

        Shader shader = Shader.Find("Standard");
        if (shader != null)
        {
            Material bodyMat = new Material(shader) { color = new Color(1f, 0.89f, 0.89f) }; // white
            Material coneDarkMat = new Material(shader) { color = new Color(0.2f, 0.2f, 0.2f) }; // black
            mr.sharedMaterials = new Material[] { bodyMat, coneDarkMat };
        }
        List<Vector3> verts = new List<Vector3>();
        List<int> submesh0Tris = new List<int>(); // white
        List<int> submesh1Tris = new List<int>(); // black

        float zTop = cylinderHeight * 0.5f;
        float zBottom = -cylinderHeight * 0.5f;

        // ---- CYLINDER ----
        // bottom circle vertices
        int[] bottomIndices = new int[radialSegments];
        for (int i = 0; i < radialSegments; i++)
        {
            float ang = 2f * Mathf.PI * i / radialSegments;
            float x = Mathf.Cos(ang) * radius;
            float y = Mathf.Sin(ang) * radius;
            bottomIndices[i] = verts.Count;
            verts.Add(new Vector3(x, y, zBottom));
        }

        // top circle vertices
        int[] topIndices = new int[radialSegments];
        for (int i = 0; i < radialSegments; i++)
        {
            float ang = 2f * Mathf.PI * i / radialSegments;
            float x = Mathf.Cos(ang) * radius;
            float y = Mathf.Sin(ang) * radius;
            topIndices[i] = verts.Count;
            verts.Add(new Vector3(x, y, zTop));
        }

        // side faces (half bottom is dark)
        for (int i = 0; i < radialSegments; i++)
        {
            int next = (i + 1) % radialSegments;
            bool isBottom = verts[bottomIndices[i]].y <= 0 && verts[bottomIndices[next]].y <= 0;
            if (isBottom)
            {
                submesh1Tris.Add(topIndices[i]); submesh1Tris.Add(bottomIndices[i]); submesh1Tris.Add(topIndices[next]);
                submesh1Tris.Add(topIndices[next]); submesh1Tris.Add(bottomIndices[i]); submesh1Tris.Add(bottomIndices[next]);
            }
            else
            {
                submesh0Tris.Add(topIndices[i]); submesh0Tris.Add(bottomIndices[i]); submesh0Tris.Add(topIndices[next]);
                submesh0Tris.Add(topIndices[next]); submesh0Tris.Add(bottomIndices[i]); submesh0Tris.Add(bottomIndices[next]);
            }
        }

        // bottom cap
        int bottomCenterIndex = verts.Count;
        verts.Add(new Vector3(0f, 0f, zBottom));
        for (int i = 0; i < radialSegments; i++)
        {
            int next = (i + 1) % radialSegments;
            submesh0Tris.Add(bottomCenterIndex); submesh0Tris.Add(bottomIndices[next]); submesh0Tris.Add(bottomIndices[i]);
        }

        // ---- CONE ----
        List<int[]> coneRings = new List<int[]>();
        for (int k = 1; k <= coneSegments - 1; k++)
        {
            float frac = (float)k / coneSegments;
            float ringR = radius * (1f - frac * 0.9f);
            float z = zTop + frac * coneHeight;

            int[] ring = new int[radialSegments];
            for (int i = 0; i < radialSegments; i++)
            {
                float ang = 2f * Mathf.PI * i / radialSegments;
                float x = Mathf.Cos(ang) * ringR;
                float y = Mathf.Sin(ang) * ringR;

                // dip on the front
                if (y > 0) y -= 0.07f * (y / radius);

                ring[i] = verts.Count;
                verts.Add(new Vector3(x, y, z));
            }
            coneRings.Add(ring);
        }

        // tip
        int tipIndex = verts.Count;
        verts.Add(new Vector3(0f, 0f, zTop + coneHeight * 0.9f));

        // connects cylinder to first cone ring
        if (coneRings.Count == 0)
        {
            for (int i = 0; i < radialSegments; i++)
            {
                int next = (i + 1) % radialSegments;
                submesh1Tris.Add(topIndices[i]); submesh1Tris.Add(topIndices[next]); submesh1Tris.Add(tipIndex);
            }
        }
        else
        {
            int[] first = coneRings[0];
            for (int i = 0; i < radialSegments; i++)
            {
                int next = (i + 1) % radialSegments;

                // bottom half is black
                if (verts[first[i]].y <= 0 && verts[first[next]].y <= 0)
                {
                    submesh1Tris.Add(topIndices[i]); submesh1Tris.Add(topIndices[next]); submesh1Tris.Add(first[i]);
                    submesh1Tris.Add(first[i]); submesh1Tris.Add(topIndices[next]); submesh1Tris.Add(first[next]);
                }
                else // rest is white
                {
                    submesh0Tris.Add(topIndices[i]); submesh0Tris.Add(topIndices[next]); submesh0Tris.Add(first[i]);
                    submesh0Tris.Add(first[i]); submesh0Tris.Add(topIndices[next]); submesh0Tris.Add(first[next]);
                }
            }

            for (int r = 0; r < coneRings.Count - 1; r++)
            {
                int[] outer = coneRings[r];
                int[] inner = coneRings[r + 1];
                for (int i = 0; i < radialSegments; i++)
                {
                    int next = (i + 1) % radialSegments;

                    if (verts[outer[i]].y <= 0 && verts[outer[next]].y <= 0)
                    {
                        submesh1Tris.Add(outer[i]); submesh1Tris.Add(outer[next]); submesh1Tris.Add(inner[i]);
                        submesh1Tris.Add(inner[i]); submesh1Tris.Add(outer[next]); submesh1Tris.Add(inner[next]);
                    }
                    else
                    {
                        submesh0Tris.Add(outer[i]); submesh0Tris.Add(outer[next]); submesh0Tris.Add(inner[i]);
                        submesh0Tris.Add(inner[i]); submesh0Tris.Add(outer[next]); submesh0Tris.Add(inner[next]);
                    }
                }
            }

            int[] last = coneRings[coneRings.Count - 1];
            for (int i = 0; i < radialSegments; i++)
            {
                int next = (i + 1) % radialSegments;
                submesh1Tris.Add(last[i]); submesh1Tris.Add(last[next]); submesh1Tris.Add(tipIndex);
            }
        }

        // ---- WINGS ----
        float wingRootX = radius;
        GenerateWing(verts, submesh0Tris, submesh1Tris, wingRootX, 1f); // right wing
        GenerateWing(verts, submesh0Tris, submesh1Tris, wingRootX, -1f); // left wing

        Mesh mesh = new Mesh();
        mesh.name = "SpaceshipBody_Mesh";
        mesh.SetVertices(verts);
        mesh.subMeshCount = 2;
        mesh.SetTriangles(submesh0Tris, 0);
        mesh.SetTriangles(submesh1Tris, 1);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        mf.mesh = mesh;
        AddThrusters();
        AddLandingGears();
        AddRudder();
    }

    // ---- WING GENERATOR FUNCTION ----
    void GenerateWing(List<Vector3> verts, List<int> greyTris, List<int> darkTris, float wingRootX, float direction)
    {
        float wingThickness = 0.05f;
        int wingSegmentsVertical = 12;
        int wingSegmentsHorizontal = 4;

        float zTop = cylinderHeight * 0.5f;
        float zBottom = -cylinderHeight * 0.5f;

        float startingCurve = 0.35f; // long narrow start
        float minTilt = 0.2f; // slight initial tilt
        float maxCurve = wingLength; // maximum curve
        float straightTip = 0.10f; // tip of the wing

        int wingStartIndex = verts.Count;
        bool flip = direction < 0f;

        // create vertices
        for (int i = 0; i <= wingSegmentsVertical; i++)
        {
            float tV = (float)i / wingSegmentsVertical;
            float z = Mathf.Lerp(zTop, zBottom, tV);

            float curve;
            if (tV < startingCurve)
            {
                curve = minTilt * (tV / startingCurve);
            }
            else if (tV > 1f - straightTip)
            {
                curve = maxCurve;
            }
            else
            {
                float tCurve = (tV - startingCurve) / (1f - startingCurve - straightTip);
                tCurve = Mathf.Clamp01(tCurve);
                curve = minTilt + (maxCurve - minTilt) * Mathf.Pow(Mathf.Sin(tCurve * Mathf.PI * 0.5f), 1.5f);
            }

            for (int j = 0; j <= wingSegmentsHorizontal; j++)
            {
                float tH = (float)j / wingSegmentsHorizontal;
                float x = direction * (wingRootX + curve * (1 - tH));

                // top surface
                verts.Add(new Vector3(x, wingThickness, z));
                // bottom surface
                verts.Add(new Vector3(x, -wingThickness, z));
            }
        }

        // triangles for wing
        for (int i = 0; i < wingSegmentsVertical; i++)
        {
            for (int j = 0; j < wingSegmentsHorizontal; j++)
            {
                int idx = wingStartIndex + i * (wingSegmentsHorizontal + 1) * 2 + j * 2;

                int a = idx;
                int b = idx + 2;
                int c = idx + (wingSegmentsHorizontal + 1) * 2;
                int d = idx + (wingSegmentsHorizontal + 1) * 2 + 2;

                int a2 = idx + 1;
                int b2 = idx + 3;
                int c2 = idx + (wingSegmentsHorizontal + 1) * 2 + 1;
                int d2 = idx + (wingSegmentsHorizontal + 1) * 2 + 3;

                // top surface
                if (!flip) { greyTris.Add(a); greyTris.Add(c); greyTris.Add(b); greyTris.Add(b); greyTris.Add(c); greyTris.Add(d); }
                else { greyTris.Add(a); greyTris.Add(b); greyTris.Add(c); greyTris.Add(b); greyTris.Add(d); greyTris.Add(c); }

                // bottom surface
                if (!flip) { greyTris.Add(a2); greyTris.Add(b2); greyTris.Add(c2); greyTris.Add(b2); greyTris.Add(d2); greyTris.Add(c2); }
                else { greyTris.Add(a2); greyTris.Add(c2); greyTris.Add(b2); greyTris.Add(b2); greyTris.Add(c2); greyTris.Add(d2); }

                // side faces connecting top and bottom
                if (!flip)
                {
                    darkTris.Add(a); darkTris.Add(b); darkTris.Add(a2);
                    darkTris.Add(b); darkTris.Add(b2); darkTris.Add(a2);

                    darkTris.Add(b); darkTris.Add(d); darkTris.Add(b2);
                    darkTris.Add(d); darkTris.Add(d2); darkTris.Add(b2);

                    darkTris.Add(a); darkTris.Add(a2); darkTris.Add(c);
                    darkTris.Add(c); darkTris.Add(a2); darkTris.Add(c2);

                    darkTris.Add(b); darkTris.Add(d); darkTris.Add(b2);
                    darkTris.Add(d); darkTris.Add(d2); darkTris.Add(b2);
                }
                else
                {
                    darkTris.Add(a); darkTris.Add(a2); darkTris.Add(b);
                    darkTris.Add(b); darkTris.Add(a2); darkTris.Add(b2);

                    darkTris.Add(b); darkTris.Add(b2); darkTris.Add(d);
                    darkTris.Add(d); darkTris.Add(b2); darkTris.Add(d2);

                    darkTris.Add(a); darkTris.Add(c); darkTris.Add(a2);
                    darkTris.Add(a2); darkTris.Add(c); darkTris.Add(c2);

                    darkTris.Add(b); darkTris.Add(b2); darkTris.Add(d);
                    darkTris.Add(d); darkTris.Add(b2); darkTris.Add(d2);
                }
            }
        }

        // close tip of the wing
        int lastRowStart = wingStartIndex + wingSegmentsVertical * (wingSegmentsHorizontal + 1) * 2;
        for (int j = 0; j < wingSegmentsHorizontal; j++)
        {
            int topLeft = lastRowStart + j * 2;
            int topRight = lastRowStart + (j + 1) * 2;
            int bottomLeft = topLeft + 1;
            int bottomRight = topRight + 1;

            if (!flip)
            {
                greyTris.Add(topLeft); greyTris.Add(bottomLeft); greyTris.Add(topRight);
                greyTris.Add(topRight); greyTris.Add(bottomLeft); greyTris.Add(bottomRight);
            }
            else
            {
                greyTris.Add(topLeft); greyTris.Add(topRight); greyTris.Add(bottomLeft);
                greyTris.Add(topRight); greyTris.Add(bottomRight); greyTris.Add(bottomLeft);
            }
        }

        // close the wing root
        for (int i = 0; i < wingSegmentsVertical; i++)
        {
            int idx = wingStartIndex + i * (wingSegmentsHorizontal + 1) * 2;

            int topRootCurrent = idx;
            int bottomRootCurrent = idx + 1;
            int topRootNext = idx + (wingSegmentsHorizontal + 1) * 2;
            int bottomRootNext = topRootNext + 1;

            if (!flip)
            {
                greyTris.Add(topRootCurrent); greyTris.Add(bottomRootNext); greyTris.Add(bottomRootCurrent);
                greyTris.Add(topRootCurrent); greyTris.Add(topRootNext); greyTris.Add(bottomRootNext);
            }
            else
            {
                greyTris.Add(topRootCurrent); greyTris.Add(bottomRootCurrent); greyTris.Add(bottomRootNext);
                greyTris.Add(topRootCurrent); greyTris.Add(bottomRootNext); greyTris.Add(topRootNext);
            }
        }
    }

    // ---- RUDDER ----
    void AddRudder()
    {
        float zBottom = -cylinderHeight * 0.5f;
        float yOffset = radius;
        float zOffset = 0.454f;
        Vector3 basePos = new Vector3(0f, yOffset, zBottom + zOffset);
        CreateRudder(basePos, Quaternion.Euler(0f, 90f, 0f));
    }

    void CreateRudder(Vector3 localPos, Quaternion localRot)
    {
        GameObject rudderGO = new GameObject("Rudder");
        rudderGO.transform.parent = this.transform;
        rudderGO.transform.localPosition = localPos;
        rudderGO.transform.localRotation = localRot;
        MeshFilter mf = rudderGO.AddComponent<MeshFilter>();
        MeshRenderer mr = rudderGO.AddComponent<MeshRenderer>();

        Shader shader = Shader.Find("Standard");
        if (shader != null)
        {
            Material rudderMat = new Material(shader) { color = new Color(1f, 0.89f, 0.89f) };
            mr.material = rudderMat;
        }

        float baseWidth = 0.9f;
        float tipWidth = 0.2f;
        float height = 0.45f;
        float thickness = 0.05f;
        float topShift = 0.3f;
        Mesh mesh = new Mesh();

        Vector3[] vertices = new Vector3[]
        {
        // front face
        new Vector3(-baseWidth/2, 0f, 0f),
        new Vector3(baseWidth/2, 0f, 0f),
        new Vector3(tipWidth/2 + topShift, height, 0f),
        new Vector3(-tipWidth/2 + topShift, height, 0f),

        // back face
        new Vector3(-baseWidth/2, 0f, -thickness),
        new Vector3(baseWidth/2, 0f, -thickness),
        new Vector3(tipWidth/2 + topShift, height, -thickness),
        new Vector3(-tipWidth/2 + topShift, height, -thickness)
        };

        int[] triangles = new int[]
        {
        0, 2, 3, 0, 1, 2,
        4, 7, 6, 4, 6, 5,
        0, 3, 7, 0, 7, 4,
        1, 5, 6, 1, 6, 2,
        3, 2, 6, 3, 6, 7,
        0, 4, 5, 0, 5, 1
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        mf.mesh = mesh;
    }

    // ---- THRUSTERS ----
    void AddThrusters()
    {
        // bottom of the cylinder
        float zBottom = -cylinderHeight * 0.5f;
        // spacing for lower two thrusters
        float sideOffset = radius * 0.5f;

        // top thruster
        CreateThruster(new Vector3(0, radius * 0.6f, zBottom));
        // bottom left thruster
        CreateThruster(new Vector3(-sideOffset, -radius * 0.3f, zBottom));
        // bottom right thruster
        CreateThruster(new Vector3(sideOffset, -radius * 0.3f, zBottom));
    }

    void CreateThruster(Vector3 localPos)
    {
        GameObject thruster = new GameObject("Thruster");
        thruster.transform.parent = this.transform;
        thruster.transform.localPosition = localPos;
        thruster.transform.localRotation = Quaternion.identity;

        thruster.AddComponent<MeshFilter>();
        thruster.AddComponent<MeshRenderer>();
        thruster.AddComponent<Thruster>();

        // vibration animation
        ThrusterAnimator animator = thruster.AddComponent<ThrusterAnimator>();
        animator.shipAnim = this.GetComponent<SpaceshipAnimator>();

        // frustam shaped flame
        GameObject flame = new GameObject("Flame");
        flame.transform.parent = thruster.transform;

        // positioning
        flame.transform.localPosition = Vector3.zero;
        flame.transform.localRotation = Quaternion.Euler(-90, 0, 0);

        // material and animation
        MeshFilter mf = flame.AddComponent<MeshFilter>();
        MeshRenderer mr = flame.AddComponent<MeshRenderer>();
        mr.material = Resources.Load<Material>("ThrusterFlameMat");
        mf.mesh = CreateFlame(flameTipRadius, flameBaseRadius, flameHeight, 16);
        FlameAnimator flameAnim = flame.AddComponent<FlameAnimator>();
        flameAnim.shipAnim = GetComponent<SpaceshipAnimator>();
        flameAnim.flameHeight = flameHeight;
        flameAnim.flameRadius = flameBaseRadius;
    }

    // creates a frustam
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

    // ---- LANDING GEAR ----
    void AddLandingGears()
    {
        // bottom of the cylinder
        float zBottom = -cylinderHeight * 0.5f;
        float zTop = cylinderHeight * 0.5f;

        // spacing from center for bottom gears
        float sideOffset = radius * 0.45f;
        float forwardOffset = radius * 0.3f;

        // vertical and horizontal offsets
        float bottomY = -radius - 0.2f;
        float topY = -radius * 0.8f - 0.3f;
        float zAdjust = 0.20f;

        // extended positions
        Vector3 leftPos = new Vector3(-sideOffset, bottomY, zBottom + forwardOffset + zAdjust);
        Vector3 rightPos = new Vector3(sideOffset, bottomY, zBottom + forwardOffset + zAdjust);
        Vector3 topPos = new Vector3(0f, topY, zTop - coneHeight * 0.3f + zAdjust);

        // retracted positions
        Vector3 leftIn = leftPos + Vector3.up * 0.5f + Vector3.back * 0.2f;
        Vector3 rightIn = rightPos + Vector3.up * 0.5f + Vector3.back * 0.2f;
        Vector3 topIn = topPos + Vector3.up * 0.4f + Vector3.back * 0.2f;

        CreateLandingGear(leftIn, leftPos);
        CreateLandingGear(rightIn, rightPos);
        CreateLandingGear(topIn, topPos);
    }

    void CreateLandingGear(Vector3 retractedPos, Vector3 extendedPos)
    {
        GameObject gear = new GameObject("LandingGear");
        gear.transform.parent = transform;
        gear.transform.localPosition = retractedPos;
        gear.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);

        var lg = gear.AddComponent<LandingGear>();
        lg.retractedPos = retractedPos;
        lg.extendedPos = extendedPos;
    }
}
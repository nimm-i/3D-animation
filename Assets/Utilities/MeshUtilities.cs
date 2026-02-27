using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class MeshUtilities
{
    // AI was used to help organise my code
    public static Mesh Key(
        int divisions,
        float headRadius,
        float holeRadius,
        Vector2 holeOffset,
        float thickness,
        float segmentLength,
        float segmentWidth,
        float[] keyCode
        )
    {
        divisions = Mathf.Max(3, divisions);
        headRadius = Mathf.Max(0.001f, headRadius);
        holeRadius = Mathf.Max(0.001f, Mathf.Min(holeRadius, headRadius - 0.001f));
        thickness = Mathf.Max(0.001f, thickness);
        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();
        List<Vector2> uvs = new List<Vector2>();
        float half = thickness * 0.5f;

        // creates key head vertices
        for (int i = 0; i < divisions; i++)
        {
            float angle = (float)i / divisions * Mathf.PI * 2f;
            float x = Mathf.Cos(angle) * headRadius;
            float z = Mathf.Sin(angle) * headRadius;

            verts.Add(new Vector3(x, +half, z));
            uvs.Add(new Vector2((x / headRadius + 1f) * 0.5f, (z / headRadius + 1f) * 0.5f));
            verts.Add(new Vector3(x, -half, z));
            uvs.Add(new Vector2((x / headRadius + 1f) * 0.5f, (z / headRadius + 1f) * 0.5f));
        }

        // creates hole vertices
        for (int i = 0; i < divisions; i++)
        {
            float angle = (float)i / divisions * Mathf.PI * 2f;
            float x = holeOffset.x + Mathf.Cos(angle) * holeRadius;
            float z = holeOffset.y + Mathf.Sin(angle) * holeRadius;

            verts.Add(new Vector3(x, +half, z));
            uvs.Add(new Vector2((x / headRadius + 1f) * 0.5f, (z / headRadius + 1f) * 0.5f));
            verts.Add(new Vector3(x, -half, z));
            uvs.Add(new Vector2((x / headRadius + 1f) * 0.5f, (z / headRadius + 1f) * 0.5f));
        }

        int outerStart = 0;
        int innerStart = divisions * 2;

        // builds side faces for key head and hole
        for (int i = 0; i < divisions; i++)
        {
            int next = (i + 1) % divisions;

            tris.Add(outerStart + i * 2);
            tris.Add(outerStart + next * 2);
            tris.Add(innerStart + next * 2);
            tris.Add(outerStart + i * 2);
            tris.Add(innerStart + next * 2);
            tris.Add(innerStart + i * 2);

            tris.Add(outerStart + next * 2 + 1);
            tris.Add(outerStart + i * 2 + 1);
            tris.Add(innerStart + i * 2 + 1);
            tris.Add(outerStart + next * 2 + 1);
            tris.Add(innerStart + i * 2 + 1);
            tris.Add(innerStart + next * 2 + 1);

            tris.Add(innerStart + i * 2);
            tris.Add(innerStart + next * 2);
            tris.Add(innerStart + next * 2 + 1);
            tris.Add(innerStart + i * 2);
            tris.Add(innerStart + next * 2 + 1);
            tris.Add(innerStart + i * 2 + 1);

            tris.Add(outerStart + next * 2);
            tris.Add(outerStart + i * 2);
            tris.Add(outerStart + i * 2 + 1);
            tris.Add(outerStart + next * 2);
            tris.Add(outerStart + i * 2 + 1);
            tris.Add(outerStart + next * 2 + 1);
        }

        int headBackRingStart = verts.Count;
        for (int i = 0; i < divisions; i++)
        {
            verts.Add(verts[outerStart + i * 2 + 1]);
            uvs.Add(new Vector2(0.5f, 0.5f));
        }
        for (int i = 0; i < divisions; i++)
        {
            verts.Add(verts[innerStart + i * 2 + 1]);
            uvs.Add(new Vector2(0.5f, 0.5f));
        }

        int backOuterStart = headBackRingStart;
        int backInnerStart = headBackRingStart + divisions;

        for (int i = 0; i < divisions; i++)
        {
            int next = (i + 1) % divisions;
            tris.Add(backOuterStart + i);
            tris.Add(backOuterStart + next);
            tris.Add(backInnerStart + next);

            tris.Add(backOuterStart + i);
            tris.Add(backInnerStart + next);
            tris.Add(backInnerStart + i);
        }

        // segments
        float stemX = headRadius;
        float halfY = thickness * 0.5f;
        float zAligned = segmentWidth / 2f;
        int straightSegments = 2;
        float zCurrent = -segmentWidth;
        for (int seg = 0; seg < keyCode.Length; seg++)
        {
            float nextX = stemX + segmentLength;
            float zNext = (seg < 2) ? -segmentWidth : -segmentWidth * keyCode[seg];

            Vector3 tl = new Vector3(stemX, +halfY, zAligned);
            Vector3 bl = new Vector3(stemX, -halfY, zAligned);
            Vector3 tr = new Vector3(stemX, +halfY, zCurrent);
            Vector3 br = new Vector3(stemX, -halfY, zCurrent);

            Vector3 tlNext = new Vector3(nextX, +halfY, zAligned);
            Vector3 blNext = new Vector3(nextX, -halfY, zAligned);
            Vector3 trNext = new Vector3(nextX, +halfY, zNext);
            Vector3 brNext = new Vector3(nextX, -halfY, zNext);

            int ringStart = verts.Count;
            verts.AddRange(new Vector3[] { tl, tr, bl, br, tlNext, trNext, blNext, brNext });
            uvs.AddRange(new Vector2[8]);

            tris.Add(ringStart + 0); tris.Add(ringStart + 4); tris.Add(ringStart + 1);
            tris.Add(ringStart + 4); tris.Add(ringStart + 5); tris.Add(ringStart + 1);

            tris.Add(ringStart + 2); tris.Add(ringStart + 6); tris.Add(ringStart + 3);
            tris.Add(ringStart + 6); tris.Add(ringStart + 7); tris.Add(ringStart + 3);

            tris.Add(ringStart + 0); tris.Add(ringStart + 2); tris.Add(ringStart + 4);
            tris.Add(ringStart + 2); tris.Add(ringStart + 6); tris.Add(ringStart + 4);

            tris.Add(ringStart + 1); tris.Add(ringStart + 5); tris.Add(ringStart + 3);
            tris.Add(ringStart + 5); tris.Add(ringStart + 7); tris.Add(ringStart + 3);

            stemX = nextX;
            zCurrent = zNext;
        }

        Mesh mesh = new Mesh();
        mesh.name = "Key";
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.SetUVs(0, uvs);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }

    public static Mesh YeOldeKey(
        int divisions,
        float headRadius,
        float holesRadius,
        Vector2 holesOffset,
        float thickness,
        float stemLength,
        float stemRadius,
        float[] keyCode
    )
    {
        divisions = Mathf.Max(3, divisions);
        headRadius = Mathf.Max(0.01f, headRadius);
        thickness = Mathf.Max(0.01f, thickness);

        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();
        List<Vector2> uvs = new List<Vector2>();

        float half = thickness * 0.5f;
        // key head
        int outerStart = verts.Count;
        for (int i = 0; i < divisions; i++)
        {
            float angle = i / (float)divisions * Mathf.PI * 2f;
            float x = Mathf.Cos(angle) * headRadius;
            float z = Mathf.Sin(angle) * headRadius;

            verts.Add(new Vector3(x, +half, z));
            verts.Add(new Vector3(x, -half, z));
            uvs.Add(Vector2.zero);
            uvs.Add(Vector2.zero);
        }

        Vector3 centerTop = new Vector3(0, +half, 0);
        int centerTopIndex = verts.Count;
        verts.Add(centerTop);
        uvs.Add(Vector2.zero);

        for (int i = 0; i < divisions; i++)
        {
            int next = (i + 1) % divisions;
            tris.Add(centerTopIndex);
            tris.Add(outerStart + next * 2);
            tris.Add(outerStart + i * 2);
        }

        Vector3 centerBottom = new Vector3(0, -half, 0);
        int centerBottomIndex = verts.Count;
        verts.Add(centerBottom);
        uvs.Add(Vector2.zero);

        for (int i = 0; i < divisions; i++)
        {
            int next = (i + 1) % divisions;
            tris.Add(centerBottomIndex);
            tris.Add(outerStart + i * 2 + 1);
            tris.Add(outerStart + next * 2 + 1);
        }

        for (int i = 0; i < divisions; i++)
        {
            int next = (i + 1) % divisions;
            int topA = outerStart + i * 2;
            int topB = outerStart + next * 2;
            int botA = outerStart + i * 2 + 1;
            int botB = outerStart + next * 2 + 1;

            tris.Add(topA); tris.Add(botB); tris.Add(botA);
            tris.Add(topA); tris.Add(topB); tris.Add(botB);
        }

        // stem
        int stemStart = verts.Count;
        float stemStartX = headRadius;
        float stemEndX = headRadius + stemLength * 1.6f;

        float startRadius = stemRadius;
        float endRadius = stemRadius * 1.6f;
        for (int i = 0; i < divisions; i++)
        {
            float angle = i / (float)divisions * Mathf.PI * 2f;
            float z = Mathf.Sin(angle);
            float y = Mathf.Cos(angle);

            verts.Add(new Vector3(stemStartX, y * startRadius, z * startRadius));
            uvs.Add(Vector2.zero);

            verts.Add(new Vector3(stemEndX, y * endRadius, z * endRadius));
            uvs.Add(Vector2.zero);
        }

        for (int i = 0; i < divisions; i++)
        {
            int next = (i + 1) % divisions;

            int frontA = stemStart + i * 2;
            int frontB = stemStart + next * 2;
            int backA = stemStart + i * 2 + 1;
            int backB = stemStart + next * 2 + 1;

            tris.Add(frontA); tris.Add(backB); tris.Add(backA);
            tris.Add(frontA); tris.Add(frontB); tris.Add(backB);
        }

        int stemCapCenter = verts.Count;
        verts.Add(new Vector3(stemEndX, 0, 0));
        uvs.Add(Vector2.zero);

        for (int i = 0; i < divisions; i++)
        {
            int next = (i + 1) % divisions;
            int backA = stemStart + i * 2 + 1;
            int backB = stemStart + next * 2 + 1;

            tris.Add(stemCapCenter);
            tris.Add(backB);
            tris.Add(backA);
        }

        Mesh mesh = new Mesh();
        mesh.name = "YeOldeKey";
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.SetUVs(0, uvs);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }

    // NOTE: size = extents * 2
    public static Mesh Cube(float extent)
    {
        Mesh mesh = new Mesh();

        Vector3[] vertices = new Vector3[4 * 6]
        {
            //front
		    new Vector3(-extent,-extent,-extent),
            new Vector3(extent, -extent, -extent),
            new Vector3(extent, extent, -extent),
            new Vector3(-extent, extent, -extent),
            
            // back
            new Vector3(-extent, -extent, extent),
            new Vector3(extent, -extent, extent),
            new Vector3(extent, extent, extent),
            new Vector3(-extent, extent, extent),
            
            // left
            new Vector3(-extent, -extent, -extent),
            new Vector3(-extent, extent, -extent),
            new Vector3(-extent, extent, extent),
            new Vector3(-extent, -extent, extent),
            
            // right
            new Vector3(extent, -extent, -extent),
            new Vector3(extent, extent, -extent),
            new Vector3(extent, extent, extent),
            new Vector3(extent, -extent, extent),
            
            // bottom
            new Vector3(-extent, -extent, -extent),
            new Vector3(-extent, -extent, extent),
            new Vector3(extent, -extent, extent),
            new Vector3(extent, -extent, -extent),
            
            // top
            new Vector3(-extent, extent, -extent),
            new Vector3(-extent, extent, extent),
            new Vector3(extent, extent, extent),
            new Vector3(extent, extent, -extent)
        };
        mesh.vertices = vertices;

        int[] tris = new int[6 * 2 * 3]
        {
            //front
            3, 2, 1,
            3, 1, 0,

            // back
            4,5,6,
            4,6,7,

            // left
            11,10,9,
            11,9,8,

            // right
            12,13,14,
            12,14,15,

            // bottom
            19,18,17,
            19,17,16,

            // top
            20,21,22,
            20,22,23
        };
        mesh.triangles = tris;
        mesh.RecalculateNormals();
        return mesh;
    }

    // divisions = number of divisions in the circle (there are no divisions in the height)
    public static Mesh Cylinder(int divisions, float radius, float height)
    {
        Mesh mesh = new Mesh();

        Vector3[] vertices = new Vector3[2 * divisions]; // need top and bottom vertices
        float dTheta = Mathf.PI * 2.0f / divisions;
        for (int i = 0; i < divisions; i++)
        {
            float theta = i * dTheta;
            float x = radius * Mathf.Cos(theta);
            float z = radius * Mathf.Sin(theta);
            // top vertex
            vertices[i] = new Vector4(x, height, z);
            // bottom vertex
            vertices[i + divisions] = new Vector4(x, -height, z);
        }

        mesh.vertices = vertices;

        int[] tris = new int[divisions * 6];                        // two tris for each side
        for (int i = 0; i < divisions; i++)
        {
            tris[i * 6] = i;                                        // current top vertex
            tris[i * 6 + 1] = (i + 1) % divisions;                  // next top vertex (wrapping)
            tris[i * 6 + 2] = divisions + (i + 1) % divisions;      // next bottom vertex (wrapping)

            tris[i * 6 + 3] = i;                                    // current top vertex
            tris[i * 6 + 4] = divisions + (i + 1) % divisions;      // next bottom vertex (wrapping)
            tris[i * 6 + 5] = divisions + i;                        // current bottom vertex
        }

        mesh.triangles = tris;

        mesh.RecalculateNormals();

        return mesh;
    }

    public static Mesh Pyramid(float extent)
    {
        Mesh mesh = new Mesh();

        // vertices
        Vector3 top = new Vector3(0, extent, 0);
        Vector3 bl = new Vector3(-extent, -extent, -extent); // bottom left
        Vector3 br = new Vector3(extent, -extent, -extent);  // bottom right
        Vector3 tr = new Vector3(extent, -extent, extent);   // top right
        Vector3 tl = new Vector3(-extent, -extent, extent);  // top left

        Vector3[] vertices = new Vector3[]
        {
        top, bl, br,
        top, br, tr,
        top, tr, tl,
        top, tl, bl,
        bl, br, tr, tl
        };
        mesh.vertices = vertices;

        int[] triangles = new int[]
        {
        // sides
        0, 1, 2,
        3, 4, 5,
        6, 7, 8,
        9, 10, 11,

        // base
        12, 13, 14,
        12, 14, 15
        };
        mesh.triangles = triangles;

        mesh.RecalculateNormals();
        return mesh;
    }

    public static Mesh Sweep(Vector3[] profile, Matrix4x4[] path, bool closed)
    {
		Mesh mesh = new Mesh();

		int numVerts = path.Length * profile.Length;
		int numTris;

		if (closed)
			numTris = 2 * path.Length * profile.Length;
		else
			numTris = 2 * (path.Length-1) * profile.Length;


		Vector3[] vertices = new Vector3[numVerts];
		int[]tris = new int[numTris * 3];

		for (int i = 0; i < path.Length; i++)
		{
			for (int j = 0; j < profile.Length; j++)
			{
                Vector3 v = path[i].MultiplyPoint(profile[j]);
				vertices[i*profile.Length+j] = v;

				if (closed || i < path.Length - 1)
				{

					tris[6 * (i * profile.Length + j)] = (j + i * profile.Length);
					tris[6 * (i * profile.Length + j) + 1] = ((j + 1) % profile.Length + i * profile.Length);
					tris[6 * (i * profile.Length + j) + 2] = ((j + 1) % profile.Length + ((i + 1) % path.Length) * profile.Length);
					tris[6 * (i * profile.Length + j) + 3] = (j + i * profile.Length);
					tris[6 * (i * profile.Length + j) + 4] = ((j + 1) % profile.Length + ((i + 1) % path.Length) * profile.Length);
					tris[6 * (i * profile.Length + j) + 5] = (j + ((i + 1) % path.Length) * profile.Length);
				}
			}
		}

		mesh.vertices = vertices;

		mesh.triangles = tris;

		mesh.RecalculateNormals();

		return mesh;
	}

	public static Matrix4x4[] MakeCirclePath(float radius, int divisions)
	{
		Matrix4x4[] path = new Matrix4x4[divisions];
		for (int i = 0; i < divisions; i++)
		{
			float angle = (360.0f * i) / divisions;
			path[i] = Matrix4x4.Rotate(Quaternion.Euler(0, -angle, 0))* Matrix4x4.Translate(new Vector3(radius,0,0));
		}
		return path;
	}

	public static Vector3[] MakeCircleProfile(float radius, int divisions)
	{
		Vector3[] profile = new Vector3[divisions];
		for (int i = 0; i < divisions; i++)
		{
			float angle = (2.0f * Mathf.PI * i) / divisions;
			profile[i] = new Vector3(radius * Mathf.Cos(angle), radius * Mathf.Sin(angle),0);
		}
		return profile;
	}

}
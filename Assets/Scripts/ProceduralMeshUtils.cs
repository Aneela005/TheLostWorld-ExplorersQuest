using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Shared procedural 3D mesh and texture generation helpers for characters, props, and terrain.
/// </summary>
public static class ProceduralMeshUtils
{
    /// <summary>
    /// Creates a tapered cylinder (frustum) with caps, centered along Y from 0 to height.
    /// </summary>
    public static Mesh CreateTaperedCylinder(
        string name,
        float bottomRadius,
        float topRadius,
        float height,
        int radialSegments = 14,
        int heightSegments = 1,
        bool capEnds = true)
    {
        Mesh mesh = new Mesh { name = name };
        List<Vector3> verts = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<int> tris = new List<int>();

        int stride = radialSegments + 1;
        for (int y = 0; y <= heightSegments; y++)
        {
            float v = (float)y / heightSegments;
            float r = Mathf.Lerp(bottomRadius, topRadius, v);
            float py = v * height;

            for (int x = 0; x <= radialSegments; x++)
            {
                float u = (float)x / radialSegments;
                float angle = u * Mathf.PI * 2f;
                verts.Add(new Vector3(Mathf.Cos(angle) * r, py, Mathf.Sin(angle) * r));
                uvs.Add(new Vector2(u, v));
            }
        }

        for (int y = 0; y < heightSegments; y++)
        {
            for (int x = 0; x < radialSegments; x++)
            {
                int i0 = y * stride + x;
                int i1 = i0 + 1;
                int i2 = (y + 1) * stride + x;
                int i3 = i2 + 1;

                tris.Add(i0); tris.Add(i2); tris.Add(i1);
                tris.Add(i1); tris.Add(i2); tris.Add(i3);
            }
        }

        if (capEnds)
        {
            if (bottomRadius > 0.0001f)
                AddCap(verts, uvs, tris, 0f, bottomRadius, radialSegments, false);
            if (topRadius > 0.0001f)
                AddCap(verts, uvs, tris, height, topRadius, radialSegments, true);
        }

        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    private static void AddCap(
        List<Vector3> verts,
        List<Vector2> uvs,
        List<int> tris,
        float y,
        float radius,
        int segments,
        bool faceUp)
    {
        int centerIdx = verts.Count;
        verts.Add(new Vector3(0f, y, 0f));
        uvs.Add(new Vector2(0.5f, 0.5f));

        int startIdx = verts.Count;
        for (int i = 0; i <= segments; i++)
        {
            float angle = ((float)i / segments) * Mathf.PI * 2f;
            float cx = Mathf.Cos(angle);
            float cz = Mathf.Sin(angle);
            verts.Add(new Vector3(cx * radius, y, cz * radius));
            uvs.Add(new Vector2(cx * 0.5f + 0.5f, cz * 0.5f + 0.5f));
        }

        for (int i = 0; i < segments; i++)
        {
            if (faceUp)
            {
                tris.Add(centerIdx);
                tris.Add(startIdx + i + 1);
                tris.Add(startIdx + i);
            }
            else
            {
                tris.Add(centerIdx);
                tris.Add(startIdx + i);
                tris.Add(startIdx + i + 1);
            }
        }
    }

    /// <summary>
    /// Creates a sculpted ellipsoid mesh (useful for heads, eyes, torsos, spider segments, and canopies).
    /// </summary>
    public static Mesh CreateEllipsoid(
        string name,
        Vector3 radii,
        int lonSegments = 16,
        int latSegments = 12,
        float noiseAmplitude = 0f,
        int seed = 0)
    {
        Mesh mesh = new Mesh { name = name };
        List<Vector3> verts = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<int> tris = new List<int>();

        Vector3 offset = new Vector3(seed * 17.3f, seed * 31.7f, seed * 11.1f);
        int stride = lonSegments + 1;

        for (int lat = 0; lat <= latSegments; lat++)
        {
            float v = (float)lat / latSegments;
            float theta = v * Mathf.PI;
            float sinT = Mathf.Sin(theta);
            float cosT = Mathf.Cos(theta);

            for (int lon = 0; lon <= lonSegments; lon++)
            {
                float u = (float)lon / lonSegments;
                float phi = u * Mathf.PI * 2f;
                Vector3 dir = new Vector3(sinT * Mathf.Cos(phi), cosT, sinT * Mathf.Sin(phi));

                float scale = 1f;
                if (noiseAmplitude > 0f)
                {
                    float n = Mathf.PerlinNoise(dir.x * 2.1f + offset.x, dir.z * 2.1f + offset.z) * 0.6f
                            + Mathf.PerlinNoise(dir.y * 2.3f + offset.y, dir.x * 1.9f + offset.z) * 0.4f;
                    scale += (n - 0.5f) * 2f * noiseAmplitude;
                }

                verts.Add(Vector3.Scale(dir * scale, radii));
                uvs.Add(new Vector2(u, v));
            }
        }

        for (int lat = 0; lat < latSegments; lat++)
        {
            for (int lon = 0; lon < lonSegments; lon++)
            {
                int i0 = lat * stride + lon;
                int i1 = i0 + 1;
                int i2 = (lat + 1) * stride + lon;
                int i3 = i2 + 1;

                tris.Add(i0); tris.Add(i1); tris.Add(i2);
                tris.Add(i1); tris.Add(i3); tris.Add(i2);
            }
        }

        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    /// <summary>
    /// Creates a curved explorer hat brim ring with thickness.
    /// </summary>
    public static Mesh CreateHatBrim(
        string name,
        float innerRadius,
        float outerRadius,
        float thickness,
        float curveDrop = 0.04f,
        int segments = 24)
    {
        Mesh mesh = new Mesh { name = name };
        List<Vector3> verts = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<int> tris = new List<int>();

        // 4 rings: inner-top, outer-top, outer-bottom, inner-bottom
        for (int i = 0; i <= segments; i++)
        {
            float u = (float)i / segments;
            float angle = u * Mathf.PI * 2f;
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);
            // Slight side curl on left/right edges for realistic safari hat silhouette
            float sideDip = -Mathf.Abs(cos) * curveDrop + Mathf.Abs(sin) * (curveDrop * 0.35f);

            verts.Add(new Vector3(cos * innerRadius, thickness * 0.5f, sin * innerRadius));
            verts.Add(new Vector3(cos * outerRadius, thickness * 0.5f + sideDip, sin * outerRadius));
            verts.Add(new Vector3(cos * outerRadius, -thickness * 0.5f + sideDip, sin * outerRadius));
            verts.Add(new Vector3(cos * innerRadius, -thickness * 0.5f, sin * innerRadius));

            uvs.Add(new Vector2(u, 0f));
            uvs.Add(new Vector2(u, 0.33f));
            uvs.Add(new Vector2(u, 0.66f));
            uvs.Add(new Vector2(u, 1f));
        }

        for (int i = 0; i < segments; i++)
        {
            int a = i * 4;
            int b = (i + 1) * 4;
            for (int side = 0; side < 4; side++)
            {
                int nextSide = (side + 1) % 4;
                int v0 = a + side;
                int v1 = a + nextSide;
                int v2 = b + side;
                int v3 = b + nextSide;

                tris.Add(v0); tris.Add(v2); tris.Add(v1);
                tris.Add(v1); tris.Add(v2); tris.Add(v3);
            }
        }

        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    /// <summary>
    /// Creates a faceted double-terminated crystal mesh with sharp flat-shaded faces.
    /// </summary>
    public static Mesh CreateFacetedCrystal(string name, float radius, float bodyHeight, float tipHeight, int sides = 6)
    {
        Mesh mesh = new Mesh { name = name };
        List<Vector3> verts = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<int> tris = new List<int>();

        float halfBody = bodyHeight * 0.5f;
        Vector3 topTip = new Vector3(0f, halfBody + tipHeight, 0f);
        Vector3 bottomTip = new Vector3(0f, -halfBody - tipHeight, 0f);

        for (int i = 0; i < sides; i++)
        {
            float a0 = ((float)i / sides) * Mathf.PI * 2f;
            float a1 = ((float)(i + 1) / sides) * Mathf.PI * 2f;

            Vector3 b0 = new Vector3(Mathf.Cos(a0) * radius, -halfBody, Mathf.Sin(a0) * radius);
            Vector3 b1 = new Vector3(Mathf.Cos(a1) * radius, -halfBody, Mathf.Sin(a1) * radius);
            Vector3 t0 = new Vector3(Mathf.Cos(a0) * radius * 0.92f, halfBody, Mathf.Sin(a0) * radius * 0.92f);
            Vector3 t1 = new Vector3(Mathf.Cos(a1) * radius * 0.92f, halfBody, Mathf.Sin(a1) * radius * 0.92f);

            // Side quad (2 flat-shaded triangles)
            AddFlatTri(verts, uvs, tris, b0, t0, t1);
            AddFlatTri(verts, uvs, tris, b0, t1, b1);
            // Top pyramid face
            AddFlatTri(verts, uvs, tris, t0, topTip, t1);
            // Bottom pyramid face
            AddFlatTri(verts, uvs, tris, b1, bottomTip, b0);
        }

        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    private static void AddFlatTri(
        List<Vector3> verts,
        List<Vector2> uvs,
        List<int> tris,
        Vector3 a,
        Vector3 b,
        Vector3 c)
    {
        int idx = verts.Count;
        verts.Add(a);
        verts.Add(b);
        verts.Add(c);
        uvs.Add(new Vector2(0f, 0f));
        uvs.Add(new Vector2(0.5f, 1f));
        uvs.Add(new Vector2(1f, 0f));
        tris.Add(idx);
        tris.Add(idx + 1);
        tris.Add(idx + 2);
    }

    /// <summary>
    /// Creates a craggy boulder mesh with flat-ish faceted shading.
    /// </summary>
    public static Mesh CreateBoulderMesh(string name, Vector3 radii, int seed)
    {
        Mesh smooth = CreateEllipsoid(name, radii, 10, 7, 0.32f, seed);
        // Flatten bottom slightly so rocks sit naturally in soil
        Vector3[] v = smooth.vertices;
        for (int i = 0; i < v.Length; i++)
        {
            if (v[i].y < -radii.y * 0.45f)
                v[i].y = -radii.y * 0.45f;
        }
        smooth.vertices = v;
        smooth.RecalculateNormals();
        smooth.RecalculateBounds();
        return smooth;
    }

    /// <summary>
    /// Creates a subdivided water plane mesh for smooth reflections and wave shading.
    /// </summary>
    public static Mesh CreateSubdividedPlane(string name, float width, float length, int segX, int segZ)
    {
        Mesh mesh = new Mesh { name = name };
        List<Vector3> verts = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<int> tris = new List<int>();

        int stride = segX + 1;
        for (int z = 0; z <= segZ; z++)
        {
            float vz = (float)z / segZ;
            float pz = (vz - 0.5f) * length;
            for (int x = 0; x <= segX; x++)
            {
                float vx = (float)x / segX;
                float px = (vx - 0.5f) * width;
                verts.Add(new Vector3(px, 0f, pz));
                uvs.Add(new Vector2(vx * 8f, vz * 2f));
            }
        }

        for (int z = 0; z < segZ; z++)
        {
            for (int x = 0; x < segX; x++)
            {
                int i0 = z * stride + x;
                int i1 = i0 + 1;
                int i2 = (z + 1) * stride + x;
                int i3 = i2 + 1;
                tris.Add(i0); tris.Add(i2); tris.Add(i1);
                tris.Add(i1); tris.Add(i2); tris.Add(i3);
            }
        }

        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    /// <summary>
    /// Generates a tileable procedural RGBA texture using multi-octave value/Perlin noise.
    /// </summary>
    public static Texture2D CreateNoiseTexture(
        string name,
        int size,
        Color colorA,
        Color colorB,
        float scale,
        int seed = 0)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true)
        {
            name = name,
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear
        };

        Color[] pixels = new Color[size * size];
        float ox = seed * 37.1f;
        float oy = seed * 53.7f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // Seamless periodic sampling via cosine/sine torus mapping
                float u = (float)x / size;
                float v = (float)y / size;
                float nx = Mathf.Cos(u * Mathf.PI * 2f) * 0.5f + 0.5f;
                float ny = Mathf.Sin(u * Mathf.PI * 2f) * 0.5f + 0.5f;
                float nz = Mathf.Cos(v * Mathf.PI * 2f) * 0.5f + 0.5f;
                float nw = Mathf.Sin(v * Mathf.PI * 2f) * 0.5f + 0.5f;

                float n1 = Mathf.PerlinNoise(nx * scale + ox, nz * scale + oy);
                float n2 = Mathf.PerlinNoise(ny * scale * 2.1f + ox + 19f, nw * scale * 2.1f + oy + 7f);
                float n3 = Mathf.PerlinNoise((nx + nw) * scale * 4f + ox, (ny + nz) * scale * 4f + oy);
                float t = Mathf.Clamp01(n1 * 0.5f + n2 * 0.35f + n3 * 0.15f);
                pixels[y * size + x] = Color.Lerp(colorA, colorB, t);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply(true);
        return tex;
    }

    /// <summary>
    /// Generates a tileable procedural normal map from Perlin ripples/grain.
    /// </summary>
    public static Texture2D CreateNormalMap(string name, int size, float scale, float strength, int seed = 0)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true)
        {
            name = name,
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear
        };

        float[,] heights = new float[size, size];
        float ox = seed * 29.3f;
        float oy = seed * 41.9f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = (float)x / size;
                float v = (float)y / size;
                float cx = Mathf.Cos(u * Mathf.PI * 2f) * 0.5f + 0.5f;
                float sx = Mathf.Sin(u * Mathf.PI * 2f) * 0.5f + 0.5f;
                float cz = Mathf.Cos(v * Mathf.PI * 2f) * 0.5f + 0.5f;
                float sz = Mathf.Sin(v * Mathf.PI * 2f) * 0.5f + 0.5f;

                float h1 = Mathf.PerlinNoise(cx * scale + ox, cz * scale + oy);
                float h2 = Mathf.PerlinNoise(sx * scale * 2.3f + ox, sz * scale * 2.3f + oy);
                heights[x, y] = h1 * 0.65f + h2 * 0.35f;
            }
        }

        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            int ym = (y - 1 + size) % size;
            int yp = (y + 1) % size;
            for (int x = 0; x < size; x++)
            {
                int xm = (x - 1 + size) % size;
                int xp = (x + 1) % size;

                float dx = (heights[xp, y] - heights[xm, y]) * strength;
                float dy = (heights[x, yp] - heights[x, ym]) * strength;
                Vector3 n = new Vector3(-dx, -dy, 1f).normalized;
                pixels[y * size + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply(true);
        return tex;
    }

    /// <summary>
    /// Generates a soft radial alpha-blended circle texture for waterfall mist and foam particles.
    /// </summary>
    public static Texture2D CreateSoftParticleTexture(string name, int size = 64)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true)
        {
            name = name,
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        Color[] pixels = new Color[size * size];
        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - half) / half;
                float dy = (y - half) / half;
                float d = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                float a = Mathf.Pow(1f - d, 2.2f);
                pixels[y * size + x] = new Color(1f, 1f, 1f, a);
            }
        }
        tex.SetPixels(pixels);
        tex.Apply(true);
        return tex;
    }

    /// <summary>
    /// Generates a tileable procedural wood-grain / bark texture for trees, planks, and logs.
    /// </summary>
    public static Texture2D CreateWoodGrainTexture(
        string name,
        int size,
        Color darkGrain,
        Color lightGrain,
        float grainScale = 14f,
        int seed = 0)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true)
        {
            name = name,
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear
        };

        Color[] pixels = new Color[size * size];
        float ox = seed * 19.7f;
        float oy = seed * 31.3f;

        for (int y = 0; y < size; y++)
        {
            float v = (float)y / size;
            for (int x = 0; x < size; x++)
            {
                float u = (float)x / size;
                float warp = Mathf.PerlinNoise(u * 4f + ox, v * 2f + oy) * 0.35f;
                float ring = Mathf.Sin((u + warp) * Mathf.PI * grainScale) * 0.5f + 0.5f;
                float fine = Mathf.PerlinNoise(u * 24f + ox, v * 6f + oy);
                float t = Mathf.Clamp01(ring * 0.65f + fine * 0.35f);
                pixels[y * size + x] = Color.Lerp(darkGrain, lightGrain, t);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply(true);
        return tex;
    }
}

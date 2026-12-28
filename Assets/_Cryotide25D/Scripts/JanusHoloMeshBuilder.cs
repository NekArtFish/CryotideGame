using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Топографический 3D-макет стола «Янус»: голографический URP-шейдер, белоснежные хребты и подсветка разлома снизу.
/// </summary>
public static class JanusHoloMeshBuilder
{
    public static GameObject Build(Vector3 worldCenter, JanusHoloTable.ExpeditionNode[] nodes, out Transform[] markers, out Transform turntable)
    {
        GameObject holoRoot = new GameObject("Janus_3D_Hologram");
        holoRoot.transform.position = worldCenter;

        GameObject turnObj = new GameObject("Holo_Turntable");
        turnObj.transform.SetParent(holoRoot.transform);
        turnObj.transform.localPosition = Vector3.zero;
        turntable = turnObj.transform;

        Vector3[,] grid = BuildHeightGrid(96, 52, 1.76f, 0.82f);
        GameObject terrainObj = new GameObject("Janus_Topography_Ridge");
        terrainObj.transform.SetParent(turntable);
        terrainObj.transform.localPosition = Vector3.zero;
        terrainObj.AddComponent<MeshFilter>().mesh = BuildSharpRidgeMesh(grid, 96, 52);

        Shader holoShader = Shader.Find("Cryotide/HoloTerrainURP") ?? Shader.Find("Sprites/Default");
        Material terrainMat = new Material(holoShader);
        terrainObj.AddComponent<MeshRenderer>().sharedMaterial = terrainMat;

        GameObject contourObj = new GameObject("Janus_Topo_Contours");
        contourObj.transform.SetParent(turntable);
        contourObj.transform.localPosition = new Vector3(0f, 0.002f, 0f);
        contourObj.AddComponent<MeshFilter>().mesh = BuildContourLinesMesh(grid, 96, 52,
            new[] { -0.20f, -0.13f, -0.06f, 0.01f, 0.07f, 0.13f, 0.19f, 0.25f });
        contourObj.AddComponent<MeshRenderer>().sharedMaterial = JanusVisualPolisher.CreateGlowMat(new Color(0.14f, 0.85f, 1.0f), 1.45f);

        Shader unlit = Shader.Find("Sprites/Default");
        Material abyssGlass = new Material(unlit) { color = new Color(0.01f, 0.18f, 0.34f, 0.48f) };
        MakeBox(turntable, new Vector3(0f, -0.14f, -0.41f), new Vector3(1.76f, 0.30f, 0.005f), abyssGlass);
        MakeBox(turntable, new Vector3(-0.88f, -0.14f, 0f), new Vector3(0.005f, 0.30f, 0.82f), abyssGlass);
        MakeBox(turntable, new Vector3(0.88f, -0.14f, 0f), new Vector3(0.005f, 0.30f, 0.82f), abyssGlass);

        MakeBox(turntable, new Vector3(0f, -0.28f, 0f), new Vector3(1.75f, 0.004f, 0.81f),
            JanusVisualPolisher.CreateGlowMat(new Color(0.06f, 0.55f, 0.88f), 1.35f));

        MakeBox(turntable, new Vector3(0f, 0.005f, 0f), new Vector3(1.75f, 0.003f, 0.81f), new Material(unlit) { color = new Color(0.03f, 0.34f, 0.54f, 0.32f) });
        Material gridMat = new Material(unlit) { color = new Color(0.16f, 0.78f, 0.98f, 0.24f) };
        for (int gx = -5; 5 >= gx; gx++)
            MakeLine(turntable, new Vector3(gx * 0.16f, 0.008f, -0.40f), new Vector3(gx * 0.16f, 0.008f, 0.40f), 0.0016f, gridMat);
        for (int gz = -2; 2 >= gz; gz++)
            MakeLine(turntable, new Vector3(-0.86f, 0.008f, gz * 0.18f), new Vector3(0.86f, 0.008f, gz * 0.18f), 0.0016f, gridMat);

        Material routeMat = JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.58f, 0.10f), 2.4f);
        for (int i = 0; nodes.Length - 1 > i; i++)
            BuildDashedSurfaceRoute(turntable, nodes[i].LocalPos, nodes[i + 1].LocalPos, routeMat);

        markers = new Transform[nodes.Length];
        for (int i = 0; nodes.Length > i; i++)
        {
            float h = SampleHeight(nodes[i].LocalPos.x, nodes[i].LocalPos.z);
            Vector3 nodePos = new Vector3(nodes[i].LocalPos.x, h, nodes[i].LocalPos.z);
            BuildNodeMiniature(turntable, i, nodePos);

            GameObject pin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pin.transform.SetParent(turntable);
            pin.transform.localPosition = nodePos + Vector3.up * 0.095f;
            Object.Destroy(pin.GetComponent<Collider>());
            pin.GetComponent<Renderer>().sharedMaterial = JanusVisualPolisher.CreateGlowMat(
                i == 0 ? new Color(1f, 0.60f, 0.10f) : new Color(0.35f, 0.95f, 1f), 2.3f);
            markers[i] = pin.transform;
        }
        GameObject depthRig = new GameObject("Janus_DepthScale_Anchor");
        depthRig.transform.SetParent(turntable);
        depthRig.transform.localPosition = new Vector3(-0.74f, 0.005f, -0.415f);
        for (int d = 0; 6 > d; d++)
            MakeLine(depthRig.transform, new Vector3(0f, -d * 0.048f, 0f), new Vector3(0.055f, -d * 0.048f, 0f), 0.0022f, gridMat);

        GameObject holoLightObj = new GameObject("Janus_Holo_CoreLight");
        holoLightObj.transform.SetParent(holoRoot.transform);
        holoLightObj.transform.localPosition = new Vector3(0f, 0.25f, -0.15f);
        Light hl = holoLightObj.AddComponent<Light>();
        hl.type = LightType.Point; hl.color = new Color(0.15f, 0.86f, 1f); hl.range = 3.2f; hl.intensity = 1.8f; hl.shadows = LightShadows.None;

        SpawnHoloDustParticles(holoRoot.transform);
        return holoRoot;
    }

    private static void BuildDashedSurfaceRoute(Transform parent, Vector3 startXZ, Vector3 endXZ, Material mat)
    {
        int dashes = 18;
        for (int d = 0; dashes > d; d++)
        {
            float t0 = (float)d / dashes;
            float t1 = (d + 0.58f) / dashes;
            Vector2 p0 = Vector2.Lerp(new Vector2(startXZ.x, startXZ.z), new Vector2(endXZ.x, endXZ.z), t0);
            Vector2 p1 = Vector2.Lerp(new Vector2(startXZ.x, startXZ.z), new Vector2(endXZ.x, endXZ.z), t1);

            Vector3 w0 = new Vector3(p0.x, SampleHeight(p0.x, p0.y) + 0.007f, p0.y);
            Vector3 w1 = new Vector3(p1.x, SampleHeight(p1.x, p1.y) + 0.007f, p1.y);
            MakeLine(parent, w0, w1, 0.005f, mat);
        }
    }

    private static Mesh BuildContourLinesMesh(Vector3[,] grid, int cols, int rows, float[] levels)
    {
        List<Vector3> pts = new List<Vector3>(4096);
        List<int> indices = new List<int>(4096);

        for (int l = 0; levels.Length > l; l++)
        {
            float h = levels[l];
            for (int r = 0; rows > r; r++)
                for (int c = 0; cols > c; c++)
                {
                    AddTriContour(grid[c, r], grid[c, r + 1], grid[c + 1, r + 1], h, pts, indices);
                    AddTriContour(grid[c, r], grid[c + 1, r + 1], grid[c + 1, r], h, pts, indices);
                }
        }

        Mesh m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        m.SetVertices(pts);
        m.SetIndices(indices, MeshTopology.Lines, 0);
        return m;
    }

    private static void AddTriContour(Vector3 a, Vector3 b, Vector3 c, float h, List<Vector3> pts, List<int> indices)
    {
        Vector3? p1 = EdgeCross(a, b, h);
        Vector3? p2 = EdgeCross(b, c, h);
        Vector3? p3 = EdgeCross(c, a, h);

        Vector3 first = Vector3.zero, second = Vector3.zero;
        int found = 0;
        if (p1.HasValue) { first = p1.Value; found++; }
        if (p2.HasValue) { if (found == 0) first = p2.Value; else second = p2.Value; found++; }
        if (p3.HasValue && 2 > found) { if (found == 0) first = p3.Value; else second = p3.Value; found++; }

        if (found == 2)
        {
            indices.Add(pts.Count); pts.Add(first);
            indices.Add(pts.Count); pts.Add(second);
        }
    }
    private static Vector3? EdgeCross(Vector3 v1, Vector3 v2, float h)
    {
        if ((v1.y >= h && v2.y >= h) || (h > v1.y && h > v2.y)) return null;
        float denom = v2.y - v1.y;
        if (0.00001f >= Mathf.Abs(denom)) return null;
        return Vector3.Lerp(v1, v2, (h - v1.y) / denom);
    }

    private static Vector3[,] BuildHeightGrid(int cols, int rows, float width, float depth)
    {
        Vector3[,] grid = new Vector3[cols + 1, rows + 1];
        for (int r = 0; rows >= r; r++)
        {
            float z = Mathf.Lerp(-depth * 0.5f, depth * 0.5f, (float)r / rows);
            for (int c = 0; cols >= c; c++)
            {
                float x = Mathf.Lerp(-width * 0.5f, width * 0.5f, (float)c / cols);
                grid[c, r] = new Vector3(x, SampleHeight(x, z), z);
            }
        }
        return grid;
    }

    private static float SampleHeight(float x, float z)
    {
        float backRidge = Mathf.SmoothStep(-0.12f, 0.36f, z) * 0.28f;
        float sidePeaks = Mathf.Pow(Mathf.Abs(x) / 0.88f, 1.7f) * 0.14f;

        float n1 = Mathf.PerlinNoise(x * 3.5f + 11.3f, z * 3.5f + 7.1f);
        float r1 = 1f - Mathf.Abs(Mathf.PerlinNoise(x * 7.0f + 3.2f, z * 7.0f + 9.4f) - 0.5f) * 2f;
        float r2 = 1f - Mathf.Abs(Mathf.PerlinNoise(x * 14.5f + 5.1f, z * 14.5f + 2.7f) - 0.5f) * 2f;
        float detail = n1 * 0.08f + r1 * r1 * 0.14f + r2 * r2 * 0.05f;

        float abyssCut = Mathf.Exp(-(x * x * 3.6f + (z + 0.18f) * (z + 0.18f) * 10.5f)) * 0.34f;
        return Mathf.Clamp(-0.04f + backRidge + sidePeaks + detail - abyssCut, -0.27f, 0.35f);
    }

    private static Mesh BuildSharpRidgeMesh(Vector3[,] grid, int cols, int rows)
    {
        int triCount = cols * rows * 2;
        Vector3[] verts = new Vector3[triCount * 3];
        Color[] colors = new Color[triCount * 3];
        int[] tris = new int[triCount * 3];
        int idx = 0;

        for (int r = 0; rows > r; r++)
            for (int c = 0; cols > c; c++)
            {
                AddFlatTri(verts, colors, tris, ref idx, grid[c, r], grid[c, r + 1], grid[c + 1, r + 1]);
                AddFlatTri(verts, colors, tris, ref idx, grid[c, r], grid[c + 1, r + 1], grid[c + 1, r]);
            }

        Mesh m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, vertices = verts, colors = colors, triangles = tris };
        m.RecalculateNormals();
        return m;
    }

    private static void AddFlatTri(Vector3[] verts, Color[] colors, int[] tris, ref int idx, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 n = Vector3.Cross(b - a, c - a).normalized;
        float slope = Mathf.Clamp01(n.y);
        float light = Mathf.Clamp(Vector3.Dot(n, new Vector3(-0.55f, 0.78f, -0.35f).normalized) * 0.65f + 0.52f, 0.12f, 1.25f);
        float avgH = (a.y + b.y + c.y) / 3f;

        Color baseCol;
        if (0f > avgH)
            baseCol = Color.Lerp(new Color(0.01f, 0.06f, 0.14f), new Color(0.03f, 0.18f, 0.30f), Mathf.InverseLerp(-0.27f, 0f, avgH));
        else
        {
            Color blackRock = new Color(0.015f, 0.03f, 0.055f);
            Color coldSlate = new Color(0.10f, 0.20f, 0.30f);
            Color brightSnow = new Color(0.96f, 0.99f, 1.0f);
            float snow = Mathf.SmoothStep(0.03f, 0.14f, avgH) * Mathf.SmoothStep(0.20f, 0.65f, slope);
            baseCol = Color.Lerp(Color.Lerp(blackRock, coldSlate, Mathf.InverseLerp(0f, 0.12f, avgH)), brightSnow, snow);
        }

        Color finalCol = baseCol * light; finalCol.a = 1f;
        verts[idx] = a; colors[idx] = finalCol; tris[idx] = idx; idx++;
        verts[idx] = b; colors[idx] = finalCol; tris[idx] = idx; idx++;
        verts[idx] = c; colors[idx] = finalCol; tris[idx] = idx; idx++;
    }
    private static void BuildNodeMiniature(Transform parent, int index, Vector3 pos)
    {
        Material bunkerMat = JanusVisualPolisher.CreateGlowMat(new Color(0.06f, 0.12f, 0.20f), 0.3f);
        Material roofSnow = JanusVisualPolisher.CreateGlowMat(new Color(0.80f, 0.90f, 1.0f), 0.5f);

        if (index == 0)
        {
            MakeBox(parent, pos + new Vector3(0f, 0.018f, 0f), new Vector3(0.11f, 0.036f, 0.07f), bunkerMat);
            MakeBox(parent, pos + new Vector3(0f, 0.038f, 0f), new Vector3(0.115f, 0.008f, 0.075f), roofSnow);
            MakeBox(parent, pos + new Vector3(0.03f, 0.046f, -0.02f), new Vector3(0.014f, 0.014f, 0.014f), JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.62f, 0.1f), 2.8f));
        }
        else if (index == 1)
        {
            MakeBox(parent, pos + new Vector3(0f, 0.028f, 0f), new Vector3(0.18f, 0.056f, 0.12f), bunkerMat);
            MakeBox(parent, pos + new Vector3(-0.048f, 0.066f, 0.025f), new Vector3(0.055f, 0.042f, 0.055f), bunkerMat);
            MakeBox(parent, pos + new Vector3(0.050f, 0.058f, -0.025f), new Vector3(0.048f, 0.026f, 0.048f), roofSnow);
            MakeBox(parent, pos + new Vector3(-0.048f, 0.088f, 0.025f), new Vector3(0.014f, 0.010f, 0.014f), JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.58f, 0.08f), 3.0f));
            MakeBox(parent, pos + new Vector3(0.050f, 0.072f, -0.025f), new Vector3(0.014f, 0.010f, 0.014f), JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.58f, 0.08f), 3.0f));
            MakeBox(parent, pos + new Vector3(0f, 0.060f, -0.03f), new Vector3(0.024f, 0.014f, 0.024f), JanusVisualPolisher.CreateGlowMat(new Color(0.12f, 0.92f, 1f), 2.8f));
        }
        else
        {
            MakeBox(parent, pos + new Vector3(0f, 0.016f, 0f), new Vector3(0.09f, 0.032f, 0.06f), bunkerMat);
            MakeBox(parent, pos + new Vector3(0.02f, 0.075f, 0.01f), new Vector3(0.010f, 0.11f, 0.010f), roofSnow);
            MakeBox(parent, pos + new Vector3(0.02f, 0.135f, 0.01f), new Vector3(0.018f, 0.018f, 0.018f), JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.20f, 0.12f), 3.2f));
        }
    }

    private static void SpawnHoloDustParticles(Transform parent)
    {
        GameObject psObj = new GameObject("Janus_Holo_Dust");
        psObj.transform.SetParent(parent);
        psObj.transform.localPosition = new Vector3(0f, 0.15f, 0f);
        var ps = psObj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 3.5f; main.startSpeed = 0.02f; main.startSize = 0.007f;
        main.startColor = new Color(0.35f, 0.95f, 1f, 0.55f); main.maxParticles = 30;
        var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = new Vector3(1.6f, 0.25f, 0.7f);
        psObj.GetComponent<ParticleSystemRenderer>().sharedMaterial = JanusVisualPolisher.CreateGlowMat(new Color(0.35f, 0.95f, 1f), 1.8f);
    }

    private static void MakeBox(Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b.transform.SetParent(parent); b.transform.localPosition = pos; b.transform.localScale = scale;
        Object.Destroy(b.GetComponent<Collider>()); b.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private static void MakeLine(Transform parent, Vector3 p1, Vector3 p2, float thickness, Material mat)
    {
        GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        seg.transform.SetParent(parent); seg.transform.localPosition = (p1 + p2) * 0.5f;
        seg.transform.localRotation = Quaternion.LookRotation(p2 - p1);
        seg.transform.localScale = new Vector3(thickness, thickness, Vector3.Distance(p1, p2));
        Object.Destroy(seg.GetComponent<Collider>()); seg.GetComponent<Renderer>().sharedMaterial = mat;
    }
}

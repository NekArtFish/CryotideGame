using UnityEngine;

/// <summary>
/// Процедурный 3D-макет стола «Янус»: заснеженный хребет в границах рамы, HDR-бездна, мини-базы и голо-частицы.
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

        // 1. Детализированный хребет строго в габаритах стола (1.74 x 0.80 м)
        GameObject terrainObj = new GameObject("Janus_Procedural_Ridge");
        terrainObj.transform.SetParent(turntable);
        terrainObj.transform.localPosition = Vector3.zero;
        terrainObj.AddComponent<MeshFilter>().mesh = BuildSharpRidgeMesh(76, 40, 1.74f, 0.80f);
        terrainObj.AddComponent<MeshRenderer>().material = new Material(Shader.Find("Sprites/Default"));

        // 2. Светящаяся толща воды -500 m с HDR-свечением под Bloom
        Material waterGlow = JanusVisualPolisher.CreateGlowMat(new Color(0.05f, 0.65f, 0.95f), 2.1f);
        MakeBox(turntable, new Vector3(0f, 0.048f, 0f), new Vector3(1.74f, 0.005f, 0.80f), waterGlow);

        // 3. Светящаяся координатная сетка
        Material gridMat = JanusVisualPolisher.CreateGlowMat(new Color(0.18f, 0.88f, 1f), 1.9f);
        for (int gx = -5; 5 >= gx; gx++)
            MakeLine(turntable, new Vector3(gx * 0.16f, 0.052f, -0.39f), new Vector3(gx * 0.16f, 0.052f, 0.39f), 0.0022f, gridMat);
        for (int gz = -2; 2 >= gz; gz++)
            MakeLine(turntable, new Vector3(-0.85f, 0.052f, gz * 0.18f), new Vector3(0.85f, 0.052f, gz * 0.18f), 0.0022f, gridMat);

        // 4. Голографические пылинки в воздухе над картой (атмосфера проектора)
        SpawnHoloDustParticles(holoRoot.transform);

        // 5. Маяки, лазерные лучи и 3D-миниатюры объектов
        markers = new Transform[nodes.Length];
        Material routeMat = JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.56f, 0.08f), 2.8f);

        for (int i = 0; nodes.Length > i; i++)
        {
            float h = SampleHeight(nodes[i].LocalPos.x, nodes[i].LocalPos.z);
            Vector3 nodePos = new Vector3(nodes[i].LocalPos.x, h, nodes[i].LocalPos.z);

            BuildNodeMiniature(turntable, i, nodePos);

            GameObject pin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pin.transform.SetParent(turntable);
            pin.transform.localPosition = nodePos + Vector3.up * 0.09f;
            Object.Destroy(pin.GetComponent<Collider>());
            pin.GetComponent<Renderer>().material = JanusVisualPolisher.CreateGlowMat(
                i == 0 ? new Color(1f, 0.6f, 0.1f) : new Color(0.35f, 0.95f, 1f), 2.6f);
            markers[i] = pin.transform;

            if (nodes.Length - 1 > i)
            {
                float hNext = SampleHeight(nodes[i + 1].LocalPos.x, nodes[i + 1].LocalPos.z);
                Vector3 p2 = new Vector3(nodes[i + 1].LocalPos.x, hNext, nodes[i + 1].LocalPos.z);
                MakeLine(turntable, nodePos + Vector3.up * 0.015f, p2 + Vector3.up * 0.015f, 0.007f, routeMat);
            }
        }

        return holoRoot;
    }

    private static void SpawnHoloDustParticles(Transform parent)
    {
        GameObject psObj = new GameObject("Janus_Holo_Dust");
        psObj.transform.SetParent(parent);
        psObj.transform.localPosition = new Vector3(0f, 0.18f, 0f);
        var ps = psObj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 3.5f; main.startSpeed = 0.03f; main.startSize = 0.012f;
        main.startColor = new Color(0.35f, 0.95f, 1f, 0.75f); main.maxParticles = 45;
        var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = new Vector3(1.6f, 0.25f, 0.7f);
        var rend = psObj.GetComponent<ParticleSystemRenderer>();
        rend.material = JanusVisualPolisher.CreateGlowMat(new Color(0.35f, 0.95f, 1f), 2.5f);
    }

    private static void BuildNodeMiniature(Transform parent, int index, Vector3 pos)
    {
        Material bunkerMat = JanusVisualPolisher.CreateGlowMat(new Color(0.10f, 0.18f, 0.26f), 0.4f);
        Material roofSnow = JanusVisualPolisher.CreateGlowMat(new Color(0.75f, 0.88f, 0.98f), 0.6f);

        if (index == 0)
        {
            MakeBox(parent, pos + new Vector3(0f, 0.018f, 0f), new Vector3(0.11f, 0.036f, 0.07f), bunkerMat);
            MakeBox(parent, pos + new Vector3(0f, 0.038f, 0f), new Vector3(0.115f, 0.008f, 0.075f), roofSnow);
            MakeBox(parent, pos + new Vector3(0.03f, 0.046f, -0.02f), new Vector3(0.014f, 0.014f, 0.014f), JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.62f, 0.1f), 3.4f));
        }
        else if (index == 1)
        {
            MakeBox(parent, pos + new Vector3(0f, 0.022f, 0f), new Vector3(0.14f, 0.044f, 0.09f), bunkerMat);
            MakeBox(parent, pos + new Vector3(-0.04f, 0.052f, 0.02f), new Vector3(0.04f, 0.03f, 0.04f), bunkerMat);
            MakeBox(parent, pos + new Vector3(0f, 0.048f, -0.02f), new Vector3(0.02f, 0.015f, 0.02f), JanusVisualPolisher.CreateGlowMat(new Color(0.1f, 0.95f, 1f), 3.4f));
        }
        else
        {
            MakeBox(parent, pos + new Vector3(0f, 0.016f, 0f), new Vector3(0.09f, 0.032f, 0.06f), bunkerMat);
            MakeBox(parent, pos + new Vector3(0.02f, 0.075f, 0.01f), new Vector3(0.010f, 0.11f, 0.010f), roofSnow);
            MakeBox(parent, pos + new Vector3(0.02f, 0.135f, 0.01f), new Vector3(0.018f, 0.018f, 0.018f), JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.20f, 0.12f), 3.8f));
        }
    }

    private static float SampleHeight(float x, float z)
    {
        // Аккуратное затухание по краям стола, чтобы скалы не вылезали за неоновую рамку
        float edgeMask = Mathf.Clamp01(1f - Mathf.Pow(Mathf.Abs(x) / 0.87f, 6f)) * Mathf.Clamp01(1f - Mathf.Pow(Mathf.Abs(z) / 0.40f, 6f));
        float ridge = Mathf.SmoothStep(-0.18f, 0.34f, z) * 0.21f;
        float sidePeaks = Mathf.Pow(Mathf.Abs(x) / 0.88f, 1.6f) * 0.11f;
        float n1 = Mathf.PerlinNoise(x * 3.4f + 11.3f, z * 3.4f + 7.1f);
        float n2 = Mathf.Abs(Mathf.PerlinNoise(x * 6.8f + 3.2f, z * 6.8f + 9.4f) - 0.5f) * 2f;
        float canyonCut = Mathf.Exp(-(x * x * 4.2f + (z + 0.14f) * (z + 0.14f) * 13f)) * 0.16f;
        return Mathf.Clamp((0.015f + ridge + sidePeaks + (n1 * 0.11f + (1f - n2) * 0.10f) - canyonCut) * edgeMask, 0.0f, 0.28f);
    }

    private static Mesh BuildSharpRidgeMesh(int cols, int rows, float width, float depth)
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

        Mesh m = new Mesh { vertices = verts, colors = colors, triangles = tris };
        m.RecalculateNormals();
        return m;
    }

    private static void AddFlatTri(Vector3[] verts, Color[] colors, int[] tris, ref int idx, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 n = Vector3.Cross(b - a, c - a).normalized;
        float shade = Mathf.Clamp(Vector3.Dot(n, new Vector3(-0.45f, 0.82f, -0.35f).normalized) * 0.55f + 0.55f, 0.25f, 1.15f);
        float avgH = (a.y + b.y + c.y) / 3f;

        Color baseCol = avgH > 0.15f
            ? Color.Lerp(new Color(0.45f, 0.70f, 0.86f), new Color(0.95f, 0.99f, 1.0f), Mathf.InverseLerp(0.15f, 0.25f, avgH))
            : Color.Lerp(new Color(0.02f, 0.16f, 0.30f), new Color(0.24f, 0.54f, 0.74f), Mathf.InverseLerp(0.01f, 0.15f, avgH));

        Color finalCol = baseCol * shade; finalCol.a = 1f;
        verts[idx] = a; colors[idx] = finalCol; tris[idx] = idx; idx++;
        verts[idx] = b; colors[idx] = finalCol; tris[idx] = idx; idx++;
        verts[idx] = c; colors[idx] = finalCol; tris[idx] = idx; idx++;
    }

    private static void MakeBox(Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b.transform.SetParent(parent); b.transform.localPosition = pos; b.transform.localScale = scale;
        Object.Destroy(b.GetComponent<Collider>()); b.GetComponent<Renderer>().material = mat;
    }

    private static void MakeLine(Transform parent, Vector3 p1, Vector3 p2, float thickness, Material mat)
    {
        GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        seg.transform.SetParent(parent); seg.transform.localPosition = (p1 + p2) * 0.5f;
        seg.transform.localRotation = Quaternion.LookRotation(p2 - p1);
        seg.transform.localScale = new Vector3(thickness, thickness, Vector3.Distance(p1, p2));
        Object.Destroy(seg.GetComponent<Collider>()); seg.GetComponent<Renderer>().material = mat;
    }
}

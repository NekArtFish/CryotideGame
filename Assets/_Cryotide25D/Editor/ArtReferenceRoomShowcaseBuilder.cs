using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Вылизанный 1-в-1 стенд концепт-арта: монолитный бетонный разрез без висящих камней,
/// тактически одетые X-Bot, многослойная голограмма, снежные наносы и мягкий свет URP.
/// </summary>
public static class ArtReferenceRoomShowcaseBuilder
{
    [MenuItem("Cryotide/Build Concept Art Room (1-to-1 Test)")]
    public static void BuildShowcaseRoom()
    {
        var old = GameObject.Find("ArtReference_Showcase");
        if (old != null) Object.DestroyImmediate(old);

        Transform root = new GameObject("ArtReference_Showcase").transform;
        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

        Texture2D albedo = GenerateConcreteAlbedo(512);
        Texture2D normal = GenerateConcreteNormal(albedo);
        Material concreteMat = new Material(lit) { color = new Color(0.22f, 0.25f, 0.29f), mainTexture = albedo };
        concreteMat.SetTexture("_BumpMap", normal); concreteMat.SetFloat("_BumpScale", 0.85f); concreteMat.SetFloat("_Smoothness", 0.30f);

        Material slabMat = new Material(lit) { color = new Color(0.08f, 0.09f, 0.11f), mainTexture = albedo };
        slabMat.SetTexture("_BumpMap", normal); slabMat.SetFloat("_BumpScale", 1.25f);
        Material iceMat = new Material(lit) { color = new Color(0.64f, 0.82f, 0.95f) }; iceMat.SetFloat("_Smoothness", 0.90f);

        // Задняя стена, полы и замкнутый толстый контур бетонного разреза
        Box(root, "BackWall", new Vector3(0f, 3.8f, 1.5f), new Vector3(15.2f, 7.8f, 0.2f), concreteMat);
        Box(root, "Floor_U", new Vector3(0f, 3.96f, 0.4f), new Vector3(15.0f, 0.08f, 2.2f), concreteMat);
        Box(root, "Floor_L", new Vector3(0f, 0.0f, 0.4f), new Vector3(15.0f, 0.08f, 2.2f), concreteMat);

        Box(root, "Slab_Bottom", new Vector3(0f, -0.35f, 0.2f), new Vector3(16.2f, 0.7f, 2.8f), slabMat);
        Box(root, "Slab_Mid", new Vector3(0f, 3.74f, 0.2f), new Vector3(15.4f, 0.42f, 2.8f), slabMat);
        Box(root, "Slab_Top", new Vector3(0f, 7.90f, 0.2f), new Vector3(16.2f, 0.7f, 2.8f), slabMat);
        Box(root, "Wall_Left", new Vector3(-7.75f, 3.8f, 0.2f), new Vector3(0.7f, 8.8f, 2.8f), slabMat);
        Box(root, "Wall_Right", new Vector3(7.75f, 3.8f, 0.2f), new Vector3(0.7f, 8.8f, 2.8f), slabMat);

        BuildEmbeddedRubble(root, slabMat);
        BuildIceSnowAndDoor(root, concreteMat, slabMat, iceMat);
        BuildBeamHoloAndOperatives(root, concreteMat, slabMat);
        SetupLightingAndVolume(root);
        Selection.activeGameObject = root.gameObject;
    }

    private static void BuildEmbeddedRubble(Transform root, Material slabMat)
    {
        Mesh rockMesh = CreateSculptedMesh(14, 16, true, 1.85f);
        // Сколы строго вплавлены в переднюю кромку бетонного среза (ни один не висит в пустоте!)
        for (int i = 0; i < 48; i++)
        {
            float rx = -7.45f + i * 0.315f;
            float s = Random.Range(0.18f, 0.38f);
            SpawnMesh(root, "RubbleM", rockMesh, slabMat, new Vector3(rx, 3.74f + Random.Range(-0.11f, 0.11f), -1.16f),
                new Vector3(s * 1.4f, s * 0.8f, s), Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360)));
            if (i % 3 == 0)
                Box(root, "Rebar", new Vector3(rx, 3.73f + Random.Range(-0.08f, 0.08f), -1.22f), new Vector3(0.38f, 0.014f, 0.014f), slabMat)
                    .transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(-25f, 25f));
        }
        for (int j = 0; j < 25; j++)
        {
            float ry = -0.1f + j * 0.325f;
            float s = Random.Range(0.20f, 0.38f);
            SpawnMesh(root, "RubbleL", rockMesh, slabMat, new Vector3(-7.42f + Random.Range(-0.06f, 0.08f), ry, -1.16f), new Vector3(s, s * 1.3f, s), Random.rotation);
            SpawnMesh(root, "RubbleR", rockMesh, slabMat, new Vector3(7.42f + Random.Range(-0.08f, 0.06f), ry, -1.16f), new Vector3(s, s * 1.3f, s), Random.rotation);
        }
    }
    private static void BuildIceSnowAndDoor(Transform root, Material concreteMat, Material darkMat, Material iceMat)
    {
        Mesh icicleMesh = CreateSculptedMesh(18, 18, false, 1.3f);
        Mesh driftMesh = CreateSculptedMesh(12, 18, true, 0.65f);
        float[] corners = { -7.15f, -6.7f, -6.2f, -5.6f, -5.0f, 5.0f, 5.6f, 6.2f, 6.7f, 7.15f };

        foreach (float x in corners)
        {
            for (int tier = 0; tier < 2; tier++)
            {
                float ceilY = tier == 0 ? 3.52f : 7.54f;
                float floorY = tier == 0 ? 0.0f : 3.96f;
                for (int k = 0; k < 2; k++)
                    SpawnMesh(root, "Icicle", icicleMesh, iceMat, new Vector3(x + Random.Range(-0.18f, 0.18f), ceilY, Random.Range(0.2f, 1.2f)),
                        new Vector3(Random.Range(0.14f, 0.28f), Random.Range(0.55f, 1.45f), Random.Range(0.14f, 0.28f)), Quaternion.Euler(0f, Random.Range(0, 360), Random.Range(-5f, 5f)));

                // Мягкий снежный нанос у основания + острые кристаллы льда поверх него
                SpawnMesh(root, "SnowBase", driftMesh, iceMat, new Vector3(x, floorY, 0.7f), new Vector3(1.1f, 0.24f, 0.95f), Quaternion.identity);
                for (int c = 0; c < 2; c++)
                {
                    float distFromWall = Mathf.Abs(Mathf.Abs(x) - 7.3f);
                    float crystalH = Mathf.Clamp(1.15f - distFromWall * 0.35f, 0.28f, 1.15f) * Random.Range(0.75f, 1.2f);
                    SpawnMesh(root, "IceCrystal", icicleMesh, iceMat, new Vector3(x + Random.Range(-0.14f, 0.14f), floorY + crystalH * 0.90f, Random.Range(0.25f, 1.15f)),
                        new Vector3(Random.Range(0.22f, 0.40f), crystalH, Random.Range(0.22f, 0.40f)),
                        Quaternion.Euler(Random.Range(-16f, 16f), Random.Range(0, 360), x < 0 ? Random.Range(-22f, -6f) : Random.Range(6f, 22f)));
                }
            }
        }

        Material cyanGlow = GlowMat(new Color(0.12f, 0.92f, 1f), 3.0f);
        Material sparkGlow = GlowMat(new Color(1f, 0.62f, 0.16f), 4.0f);
        Material steelTrim = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")) { color = new Color(0.36f, 0.40f, 0.45f) };
        steelTrim.SetFloat("_Metallic", 0.75f); steelTrim.SetFloat("_Smoothness", 0.55f);

        Box(root, "Pipe_1", new Vector3(0f, 7.24f, 1.25f), new Vector3(14.5f, 0.08f, 0.08f), darkMat);
        Box(root, "Pipe_2", new Vector3(0f, 7.06f, 1.32f), new Vector3(14.5f, 0.05f, 0.05f), darkMat);

        Box(root, "Door_Outer", new Vector3(1.6f, 5.18f, 1.34f), new Vector3(2.42f, 2.46f, 0.28f), steelTrim);
        Box(root, "Door_Inner", new Vector3(1.6f, 5.16f, 1.25f), new Vector3(2.06f, 2.18f, 0.22f), darkMat);
        Box(root, "Door_Leaf", new Vector3(1.6f, 5.14f, 1.18f), new Vector3(1.78f, 1.96f, 0.14f), concreteMat);
        Box(root, "Door_Rib1", new Vector3(1.6f, 5.66f, 1.10f), new Vector3(1.52f, 0.14f, 0.06f), steelTrim);
        Box(root, "Door_Rib2", new Vector3(1.6f, 4.64f, 1.10f), new Vector3(1.52f, 0.14f, 0.06f), steelTrim);
        Box(root, "Door_Lock", new Vector3(1.16f, 5.14f, 1.07f), new Vector3(0.30f, 0.15f, 0.09f), steelTrim);
        Box(root, "Door_Sign", new Vector3(1.6f, 6.58f, 1.26f), new Vector3(0.56f, 0.14f, 0.08f), cyanGlow);

        Vector3 spPos = new Vector3(4.1f, 7.24f, 0.6f);
        Box(root, "Wire_Bundle", spPos, new Vector3(0.36f, 0.14f, 0.36f), darkMat);
        for (int s = 0; s < 16; s++)
            Box(root, $"Spark_{s}", spPos + new Vector3(Random.Range(-0.38f, 0.38f), Random.Range(-0.35f, -0.04f), Random.Range(-0.25f, 0.25f)),
                new Vector3(0.018f, Random.Range(0.10f, 0.26f), 0.018f), sparkGlow).transform.localRotation = Quaternion.Euler(Random.Range(-35f, 35f), 0f, Random.Range(-45f, 45f));
    }
    private static void BuildBeamHoloAndOperatives(Transform root, Material concreteMat, Material darkMat)
    {
        Material cyanGlow = GlowMat(new Color(0.12f, 0.92f, 1f), 3.0f);
        Material redGlow = GlowMat(new Color(1f, 0.12f, 0.16f), 3.4f);

        Vector3 lensPos = new Vector3(-2.08f, 6.77f, 0.45f);
        Box(root, "Cam_Mount", new Vector3(-2.3f, 6.85f, 0.45f), new Vector3(0.45f, 0.36f, 0.45f), darkMat);
        Box(root, "Cam_Cable", new Vector3(-2.85f, 7.18f, 0.65f), new Vector3(1.1f, 0.06f, 0.06f), darkMat).transform.localRotation = Quaternion.Euler(0f, 0f, -24f);
        Box(root, "Cam_Eye", lensPos, new Vector3(0.15f, 0.15f, 0.15f), redGlow);

        Box(root, "Laser_Beam", new Vector3(-1.42f, 4.98f, 0.15f), new Vector3(0.032f, 1.98f, 0.032f), redGlow);
        Box(root, "Laser_Dot", new Vector3(-1.42f, 4.01f, 0.15f), new Vector3(0.15f, 0.035f, 0.15f), redGlow);

        Material softBeamMat = BuildSoftBeamMaterial(new Color(1f, 0.10f, 0.14f, 0.54f));
        for (int p = 0; p < 2; p++)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.transform.SetParent(root, false);
            q.transform.localPosition = lensPos + new Vector3(1.12f, -1.42f, 0.22f);
            q.transform.localRotation = Quaternion.Euler(0f, p * 20f, 37f); q.transform.localScale = new Vector3(2.7f, 4.1f, 1f);
            q.GetComponent<Renderer>().material = softBeamMat;
        }

        // Наклонный терминал и голо-дисплей с рамками + графиками
        Box(root, "Term_Base", new Vector3(-1.55f, 0.48f, 0.35f), new Vector3(0.82f, 0.96f, 0.68f), darkMat);
        Box(root, "Term_Deck", new Vector3(-1.58f, 0.98f, 0.35f), new Vector3(0.96f, 0.12f, 0.72f), concreteMat).transform.localRotation = Quaternion.Euler(0f, 0f, -24f);

        Quaternion hRot = Quaternion.Euler(10f, -26f, 0f);
        Vector3 hPos = new Vector3(-1.62f, 1.56f, 0.16f);
        Box(root, "Holo_GlassMain", hPos, new Vector3(1.45f, 0.90f, 0.01f), BuildSoftBeamMaterial(new Color(0.12f, 0.90f, 1f, 0.26f))).transform.localRotation = hRot;
        Box(root, "Holo_TopRim", hPos + new Vector3(0f, 0.44f, 0f), new Vector3(1.46f, 0.022f, 0.02f), cyanGlow).transform.localRotation = hRot;
        Box(root, "Holo_BotRim", hPos + new Vector3(0f, -0.44f, 0f), new Vector3(1.46f, 0.022f, 0.02f), cyanGlow).transform.localRotation = hRot;
        for (int g = 0; g < 6; g++)
            Box(root, $"Holo_Chart_{g}", hPos + new Vector3(-0.45f + g * 0.18f, -0.15f + (g % 3) * 0.12f, -0.02f), new Vector3(0.06f, 0.22f + (g % 3) * 0.14f, 0.015f), cyanGlow).transform.localRotation = hRot;

        Box(root, "Trace_Cyan_V", new Vector3(-0.35f, 2.3f, 1.38f), new Vector3(0.042f, 2.4f, 0.02f), cyanGlow);
        Box(root, "Trace_Cyan_H", new Vector3(-1.2f, 1.8f, 1.38f), new Vector3(1.7f, 0.042f, 0.02f), cyanGlow);
        Box(root, "Trace_Node_C", new Vector3(-2.05f, 1.8f, 1.36f), new Vector3(0.12f, 0.12f, 0.04f), cyanGlow);
        Box(root, "Trace_Red_V", new Vector3(0.85f, 2.1f, 1.38f), new Vector3(0.042f, 2.6f, 0.02f), redGlow);
        Box(root, "Trace_Red_H", new Vector3(0.05f, 2.6f, 1.38f), new Vector3(1.6f, 0.042f, 0.02f), redGlow);
        Box(root, "Trace_Node_R", new Vector3(-0.75f, 2.6f, 1.36f), new Vector3(0.12f, 0.12f, 0.04f), redGlow);

        Box(root, "Stair_Beam", new Vector3(4.5f, 1.8f, 0.6f), new Vector3(5.2f, 0.18f, 1.15f), darkMat).transform.localRotation = Quaternion.Euler(0f, 0f, 41f);
        for (int s = 0; s < 10; s++)
            Box(root, $"Stair_{s}", new Vector3(2.8f + s * 0.38f, 0.25f + s * 0.34f, 0.6f), new Vector3(0.45f, 0.10f, 1.12f), concreteMat);

        SpawnTacticalHuman(root, new Vector3(-3.35f, 4.00f, 0.25f), false, darkMat, cyanGlow);
        SpawnTacticalHuman(root, new Vector3(-2.55f, 0.04f, 0.25f), true, darkMat, cyanGlow);
    }
    private static void SpawnTacticalHuman(Transform root, Vector3 floorPos, bool kneeling, Material suitMat, Material visorMat)
    {
        string[] guids = AssetDatabase.FindAssets("X Bot t:Model");
        if (guids.Length > 0)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guids[0]));
            var human = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            human.transform.SetParent(root, false);
            human.transform.localPosition = floorPos + (kneeling ? new Vector3(0f, -0.42f, 0f) : Vector3.zero);
            human.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            foreach (var smr in human.GetComponentsInChildren<SkinnedMeshRenderer>()) smr.sharedMaterial = suitMat;

            var anim = human.GetComponentInChildren<Animator>();
            if (anim != null && anim.isHuman)
            {
                var head = anim.GetBoneTransform(HumanBodyBones.Head);
                if (head != null)
                {
                    Box(head, "Visor", new Vector3(0f, 0.085f, 0.115f), new Vector3(0.17f, 0.05f, 0.055f), visorMat);
                    var hood = GameObject.CreatePrimitive(PrimitiveType.Sphere); hood.transform.SetParent(head, false);
                    hood.transform.localPosition = new Vector3(0f, 0.10f, -0.02f); hood.transform.localScale = new Vector3(0.24f, 0.25f, 0.26f);
                    hood.GetComponent<Renderer>().material = suitMat;
                }
                var chest = anim.GetBoneTransform(HumanBodyBones.UpperChest) ?? anim.GetBoneTransform(HumanBodyBones.Chest);
                if (chest != null)
                {
                    Box(chest, "Armor", new Vector3(0f, 0.06f, 0.055f), new Vector3(0.35f, 0.25f, 0.23f), suitMat);
                    Box(chest, "Pack", new Vector3(0f, 0.06f, -0.15f), new Vector3(0.26f, 0.34f, 0.14f), suitMat);
                }
                var spine = anim.GetBoneTransform(HumanBodyBones.Spine);
                if (spine != null) spine.localRotation *= Quaternion.Euler(kneeling ? 22f : 10f, 0f, 0f);
                var rArm = anim.GetBoneTransform(HumanBodyBones.RightUpperArm);
                var lArm = anim.GetBoneTransform(HumanBodyBones.LeftUpperArm);
                if (rArm != null) rArm.localRotation *= Quaternion.Euler(kneeling ? -55f : -35f, 0f, 0f);
                if (lArm != null) lArm.localRotation *= Quaternion.Euler(kneeling ? -48f : -20f, 0f, 0f);
                var lLeg = anim.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
                var rLeg = anim.GetBoneTransform(HumanBodyBones.RightUpperLeg);
                if (lLeg != null) lLeg.localRotation *= Quaternion.Euler(kneeling ? -85f : -26f, 0f, 0f);
                if (rLeg != null) rLeg.localRotation *= Quaternion.Euler(kneeling ? 35f : 20f, 0f, 0f);
            }
            AddPoint(human.transform, "Rim", new Vector3(-0.35f, 1.3f, -0.35f), new Color(0.35f, 0.72f, 1f), 2.5f, 1.8f);
            return;
        }
        Box(root, "FallbackOp", floorPos + Vector3.up * 0.8f, new Vector3(0.4f, 1.6f, 0.3f), suitMat);
    }

    private static Mesh CreateSculptedMesh(int rings, int segs, bool roundedRock, float noiseFreq)
    {
        Mesh m = new Mesh(); Vector3[] verts = new Vector3[(rings + 1) * segs]; int[] tris = new int[rings * segs * 6]; float seed = Random.Range(0f, 50f);
        for (int r = 0; r <= rings; r++)
        {
            float t = (float)r / rings; float profile = roundedRock ? Mathf.Sin(t * Mathf.PI) : (1f - t * 0.96f); float y = roundedRock ? (t * 0.9f) : (-t);
            for (int s = 0; s < segs; s++) { float ang = s * Mathf.PI * 2f / segs; float n = Mathf.PerlinNoise(Mathf.Cos(ang) * noiseFreq + seed, t * noiseFreq * 2.2f + seed); float rad = profile * (0.32f + n * 0.42f); verts[r * segs + s] = new Vector3(Mathf.Cos(ang) * rad, y, Mathf.Sin(ang) * rad); }
        }
        int ti = 0;
        for (int r = 0; r < rings; r++) for (int s = 0; s < segs; s++) { int sn = (s + 1) % segs; int a = r * segs + s, b = r * segs + sn, c = (r + 1) * segs + s, d = (r + 1) * segs + sn; tris[ti++] = a; tris[ti++] = roundedRock ? c : b; tris[ti++] = roundedRock ? b : c; tris[ti++] = b; tris[ti++] = roundedRock ? c : d; tris[ti++] = roundedRock ? d : c; }
        m.vertices = verts; m.triangles = tris; m.RecalculateNormals(); return m;
    }

    private static Material BuildSoftBeamMaterial(Color tint)
    {
        Texture2D tex = new Texture2D(128, 128);
        for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++) { float v = (float)y / 127f; float hw = Mathf.Lerp(0.48f, 0.04f, v); float edge = Mathf.Clamp01(1f - Mathf.Abs((x / 127f) - 0.5f) / hw); tex.SetPixel(x, y, new Color(tint.r, tint.g, tint.b, Mathf.Pow(edge, 1.8f) * Mathf.Pow(v, 0.85f) * tint.a)); }
        tex.Apply();
        var m = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Standard")) { mainTexture = tex, color = Color.white };
        m.SetFloat("_Surface", 1f); m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha); m.SetInt("_DstBlend", (int)BlendMode.One); m.SetInt("_ZWrite", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000; return m;
    }

    private static void SetupLightingAndVolume(Transform root)
    {
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) l.intensity = 0.02f;
        RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.02f, 0.03f, 0.05f);
        AddSpot(root, "Spot_Beam", new Vector3(-2.08f, 6.77f, 0.45f), Quaternion.Euler(52f, 90f, 0f), new Color(1f, 0.10f, 0.14f), 9.5f, 44f, 18f);
        AddSpot(root, "Spot_Ice", new Vector3(-5.8f, 7.2f, 0.4f), Quaternion.Euler(85f, 0f, 0f), new Color(0.32f, 0.62f, 0.92f), 8f, 68f, 3.2f);
        AddPoint(root, "Light_Holo", new Vector3(-1.3f, 1.5f, -0.1f), new Color(0.12f, 0.88f, 1f), 7.5f, 4.2f);
        AddPoint(root, "Light_Trace", new Vector3(0.8f, 2.2f, 0.8f), new Color(1f, 0.15f, 0.2f), 5.5f, 2.2f);
        AddPoint(root, "Light_Spark", new Vector3(4.1f, 7.0f, 0.6f), new Color(1f, 0.55f, 0.15f), 4.5f, 2.8f);

        var vol = new GameObject("Showcase_PostFX").AddComponent<Volume>(); vol.transform.SetParent(root, false); vol.isGlobal = true;
        var prof = ScriptableObject.CreateInstance<VolumeProfile>(); prof.Add<Bloom>(true).intensity.value = 0.9f; prof.Add<Vignette>(true).intensity.value = 0.45f; vol.profile = prof;
        if (Camera.main != null) { Camera.main.transform.position = new Vector3(0f, 3.8f, -12.5f); Camera.main.transform.rotation = Quaternion.identity; Camera.main.clearFlags = CameraClearFlags.SolidColor; Camera.main.backgroundColor = Color.black; }
    }

    private static Texture2D GenerateConcreteAlbedo(int sz) { var tex = new Texture2D(sz, sz); for (int y = 0; y < sz; y++) for (int x = 0; x < sz; x++) { float n = Mathf.PerlinNoise(x * 0.05f, y * 0.05f) * 0.55f + Mathf.PerlinNoise(x * 0.24f, y * 0.24f) * 0.35f; float seam = (x % (sz / 4) < 2 || y % (sz / 3) < 2) ? 0.5f : 1f; tex.SetPixel(x, y, new Color(n * seam, n * seam, n * seam)); } tex.Apply(); return tex; }
    private static Texture2D GenerateConcreteNormal(Texture2D hMap) { int sz = hMap.width; var norm = new Texture2D(sz, sz, TextureFormat.RGBA32, false, true); for (int y = 1; y < sz - 1; y++) for (int x = 1; x < sz - 1; x++) { float dx = (hMap.GetPixel(x + 1, y).r - hMap.GetPixel(x - 1, y).r) * 2.5f; float dy = (hMap.GetPixel(x, y + 1).r - hMap.GetPixel(x, y - 1).r) * 2.5f; Vector3 n = new Vector3(-dx, -dy, 1f).normalized * 0.5f + Vector3.one * 0.5f; norm.SetPixel(x, y, new Color(n.x, n.y, n.z)); } norm.Apply(); return norm; }
    private static GameObject SpawnMesh(Transform p, string n, Mesh mesh, Material mat, Vector3 pos, Vector3 scl, Quaternion rot) { var go = new GameObject(n); go.transform.SetParent(p, false); go.transform.localPosition = pos; go.transform.localScale = scl; go.transform.localRotation = rot; go.AddComponent<MeshFilter>().sharedMesh = mesh; go.AddComponent<MeshRenderer>().material = mat; return go; }
    private static Material GlowMat(Color c, float i) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")) { color = c }; m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * i); return m; }
    private static GameObject Box(Transform p, string n, Vector3 pos, Vector3 scl, Material m) { var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = n; go.transform.SetParent(p, false); go.transform.localPosition = pos; go.transform.localScale = scl; go.GetComponent<Renderer>().material = m; return go; }
    private static void AddPoint(Transform p, string n, Vector3 pos, Color c, float r, float i) { var l = new GameObject(n).AddComponent<Light>(); l.transform.SetParent(p, false); l.transform.localPosition = pos; l.type = LightType.Point; l.color = c; l.range = r; l.intensity = i; }
    private static void AddSpot(Transform p, string n, Vector3 pos, Quaternion rot, Color c, float r, float angle, float i) { var l = new GameObject(n).AddComponent<Light>(); l.transform.SetParent(p, false); l.transform.localPosition = pos; l.transform.localRotation = rot; l.type = LightType.Spot; l.color = c; l.range = r; l.spotAngle = angle; l.intensity = i; }
}

using UnityEngine;

/// <summary>
/// Эталонный Жилой кубрик (X = -8..0, Y = 0) в стиле референса TWoM × SOMA:
/// глубокие теневые фаски, пучок труб с фланцами, реечные ящики, трубчатые кровати и 2.5D-декали.
/// </summary>
public static class TwomShowcaseBunkRoom
{
    public static void Build(Transform parent, TwomMaterialLibrary m)
    {
        GameObject room = new GameObject("Showcase_BunkRoom_TWoM");
        room.transform.SetParent(parent);
        room.transform.localPosition = Vector3.zero;
        Transform r = room.transform;

        // 1. Затенение стыков и углов отсека (Corner AO)
        TwomArchitectureKit.MakeBox(r, "AO_Ceil", new Vector3(-4.0f, 3.74f, 1.72f), new Vector3(7.9f, 0.14f, 0.06f), m.CutawayBlack);
        TwomArchitectureKit.MakeBox(r, "AO_SideL", new Vector3(-7.84f, 1.9f, 1.72f), new Vector3(0.14f, 3.7f, 0.06f), m.CutawayBlack);
        TwomArchitectureKit.MakeBox(r, "AO_SideR", new Vector3(-0.16f, 1.9f, 1.72f), new Vector3(0.14f, 3.7f, 0.06f), m.CutawayBlack);

        // 2. Индустриальные трубы с фланцами по задней стене
        TwomArchitectureKit.MakeBox(r, "Pipe_MainH", new Vector3(-4.3f, 2.86f, 1.56f), new Vector3(6.6f, 0.22f, 0.22f), m.CastIron);
        TwomArchitectureKit.MakeBox(r, "Pipe_SubH", new Vector3(-4.6f, 2.56f, 1.62f), new Vector3(5.8f, 0.11f, 0.11f), m.DarkSteel);
        for (int i = 0; i < 4; i++)
        {
            float px = -7.35f + i * 0.34f;
            TwomArchitectureKit.MakeBox(r, $"Pipe_Vert_{i}", new Vector3(px, 1.95f, 1.62f), new Vector3(0.12f, 3.65f, 0.12f), i % 2 == 0 ? m.CastIron : m.DarkSteel);
            TwomArchitectureKit.MakeBox(r, $"Pipe_Flange_{i}", new Vector3(px, 2.86f, 1.56f), new Vector3(0.24f, 0.28f, 0.28f), m.DarkSteel);
        }

        // 3. Реечные деревянные ящики слева (из дощечек с просветами)
        BuildSlattedCrate(r, "SlattedCrate_L", new Vector3(-7.15f, 0.02f, 1.15f), 0.72f, 0.74f, m.WarmWood);
        BuildSlattedCrate(r, "SlattedCrate_R", new Vector3(-6.32f, 0.02f, 1.22f), 0.68f, 0.68f, m.WarmWood);

        // 4. Двухъярусная трубчатая кровать у стены и передняя кровать
        BuildTubularBed(r, "Bunk_Rear", new Vector3(-4.25f, 0.0f, 1.18f), 2.15f, 0.92f, true, m);
        BuildTubularBed(r, "Bunk_Front", new Vector3(-1.85f, 0.0f, 0.62f), 2.10f, 1.05f, false, m);

        // 5. Настенный светильник + 2.5D-панель с прозрачностью (подвесное снаряжение на стене)
        TwomArchitectureKit.MakeBox(r, "Sconce_Arm", new Vector3(-2.65f, 2.38f, 1.66f), new Vector3(0.08f, 0.18f, 0.22f), m.CastIron);
        TwomArchitectureKit.MakeBox(r, "Sconce_Bulb", new Vector3(-2.65f, 2.28f, 1.54f), new Vector3(0.14f, 0.12f, 0.14f), m.AmberGlow);
        BuildWallGearCutout(r, new Vector3(-1.65f, 2.18f, 1.71f), m);
    }

    private static void BuildSlattedCrate(Transform p, string name, Vector3 basePos, float w, float h, Material wood)
    {
        for (int s = 0; s < 4; s++)
            TwomArchitectureKit.MakeBox(p, $"{name}_Slat_{s}", basePos + new Vector3(0f, 0.10f + s * (h * 0.23f), 0f), new Vector3(w, 0.09f, w * 0.85f), wood);
        TwomArchitectureKit.MakeBox(p, $"{name}_PostL", basePos + new Vector3(-w * 0.42f, h * 0.5f, -w * 0.36f), new Vector3(0.07f, h, 0.07f), wood);
        TwomArchitectureKit.MakeBox(p, $"{name}_PostR", basePos + new Vector3(w * 0.42f, h * 0.5f, -w * 0.36f), new Vector3(0.07f, h, 0.07f), wood);
    }

    private static void BuildTubularBed(Transform p, string name, Vector3 pos, float len, float wid, bool doubleTier, TwomMaterialLibrary m)
    {
        float h = doubleTier ? 2.12f : 1.08f;
        float[] xs = { -len * 0.5f, len * 0.5f };
        float[] zs = { -wid * 0.5f, wid * 0.5f };
        for (int ix = 0; ix < 2; ix++)
            for (int iz = 0; iz < 2; iz++)
                TwomArchitectureKit.MakeBox(p, $"{name}_Post_{ix}_{iz}", pos + new Vector3(xs[ix], h * 0.5f, zs[iz]), new Vector3(0.055f, h, 0.055f), m.CastIron);

        TwomArchitectureKit.MakeBox(p, $"{name}_RailL", pos + new Vector3(-len * 0.5f, h, 0f), new Vector3(0.055f, 0.06f, wid + 0.05f), m.CastIron);
        TwomArchitectureKit.MakeBox(p, $"{name}_RailR", pos + new Vector3(len * 0.5f, h * (doubleTier ? 1f : 0.78f), 0f), new Vector3(0.055f, 0.06f, wid + 0.05f), m.CastIron);

        int tiers = doubleTier ? 2 : 1;
        for (int t = 0; t < tiers; t++)
        {
            float ty = 0.46f + t * 0.98f;
            TwomArchitectureKit.MakeBox(p, $"{name}_Frame_{t}", pos + new Vector3(0f, ty, 0f), new Vector3(len, 0.06f, wid), m.DarkSteel);
            TwomArchitectureKit.MakeBox(p, $"{name}_Matt_{t}", pos + new Vector3(0f, ty + 0.10f, 0f), new Vector3(len - 0.12f, 0.15f, wid - 0.10f), m.Blanket);
            TwomArchitectureKit.MakeBox(p, $"{name}_Pillow_{t}", pos + new Vector3(-len * 0.32f, ty + 0.21f, 0f), new Vector3(0.42f, 0.11f, wid * 0.62f), m.Pillow);
        }
    }

    private static void BuildWallGearCutout(Transform p, Vector3 pos, TwomMaterialLibrary m)
    {
        Texture2D tex = Resources.Load<Texture2D>("ShelterArt/bunk_wall_gear");
        if (tex == null)
        {
            tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            for (int y = 0; y < 32; y++)
                for (int x = 0; x < 32; x++)
                {
                    bool hook = (x >= 14 && x <= 17 && y >= 6 && y <= 28) || (y >= 24 && y <= 27 && x >= 11 && x <= 20) || (Vector2.Distance(new Vector2(x, y), new Vector2(16, 11)) < 5.5f && Vector2.Distance(new Vector2(x, y), new Vector2(16, 11)) > 2.5f);
                    tex.SetPixel(x, y, hook ? new Color(0.16f, 0.14f, 0.12f, 1f) : Color.clear);
                }
            tex.Apply();
        }
        GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        q.name = "WallGear_25D_Cutout"; q.transform.SetParent(p); q.transform.position = pos; q.transform.localScale = new Vector3(0.68f, 0.68f, 1f);
        Object.Destroy(q.GetComponent<Collider>());
        q.GetComponent<Renderer>().sharedMaterial = m.CreateCutoutArtMaterial(tex, Color.white);
    }
}

using UnityEngine;

/// <summary>
/// Гибридный 2.5D Жилой кубрик (X = -8..0, Y = 0) в стиле This War of Mine:
/// чистая 3D-коробка с теневыми фасками + 2.5D-спрайты (Alpha Clipping) и реальная 3D-лампа.
/// </summary>
public static class TwomShowcaseBunkRoom
{
    public static void Build(Transform parent, TwomMaterialLibrary m)
    {
        GameObject room = new GameObject("Showcase_BunkRoom_TWoM");
        room.transform.SetParent(parent);
        room.transform.localPosition = Vector3.zero;
        Transform r = room.transform;

        // 1. Угловые тени отсека (Corner AO)
        TwomArchitectureKit.MakeBox(r, "AO_Ceil", new Vector3(-4.0f, 3.74f, 1.72f), new Vector3(7.9f, 0.14f, 0.06f), m.CutawayBlack);
        TwomArchitectureKit.MakeBox(r, "AO_SideL", new Vector3(-7.84f, 1.9f, 1.72f), new Vector3(0.14f, 3.7f, 0.06f), m.CutawayBlack);
        TwomArchitectureKit.MakeBox(r, "AO_SideR", new Vector3(-0.16f, 1.9f, 1.72f), new Vector3(0.14f, 3.7f, 0.06f), m.CutawayBlack);

        // 2. Индустриальные трубы с фланцами по задней стене
        TwomArchitectureKit.MakeBox(r, "Bunk_PipeH", new Vector3(-4.2f, 3.05f, 1.58f), new Vector3(6.8f, 0.16f, 0.16f), m.CastIron);
        for (int i = 0; i < 3; i++)
        {
            float px = -7.35f + i * 0.34f;
            TwomArchitectureKit.MakeBox(r, $"Bunk_PipeV_{i}", new Vector3(px, 1.95f, 1.62f), new Vector3(0.10f, 3.65f, 0.10f), m.DarkSteel);
            TwomArchitectureKit.MakeBox(r, $"Bunk_Flange_{i}", new Vector3(px, 3.05f, 1.58f), new Vector3(0.20f, 0.24f, 0.24f), m.DarkSteel);
        }

        // 3. Реечные деревянные ящики слева (если нет PNG bunk_crates — строим аккуратные реечные ящики)
        Texture2D cratesTex = Resources.Load<Texture2D>("ShelterArt/bunk_crates");
        if (cratesTex != null)
            Spawn25DPanel(r, "Bunk_Crates", cratesTex, new Vector3(-6.75f, 0.65f, 1.38f), new Vector2(1.85f, 1.30f), m);
        else
        {
            BuildSlattedCrate(r, "Bunk_CrateL", new Vector3(-7.15f, 0.02f, 1.18f), 0.70f, 0.72f, m.WarmWood);
            BuildSlattedCrate(r, "Bunk_CrateR", new Vector3(-6.35f, 0.02f, 1.24f), 0.64f, 0.64f, m.WarmWood);
        }

        // 4. Сгенерированная двухъярусная кровать у стены (ножки ровно на полу, без белой тени)
        Texture2D bedTex = Resources.Load<Texture2D>("ShelterArt/bunk_double_bed");
        if (bedTex != null)
            Spawn25DPanel(r, "Bunk_DoubleBed", bedTex, new Vector3(-4.35f, 1.18f, 1.15f), new Vector2(3.15f, 2.50f), m);

        // 5. Тёплый фронтально-верхний свет кубрика для объёма 2.5D и 3D кроватей
        TwomArchitectureKit.AddPointLight(r, "Bunk_25D_FrontFill", new Vector3(-4.1f, 2.55f, 0.15f), new Color(1.0f, 0.68f, 0.26f), 9.5f, 2.8f, false);
    }

    private static void Spawn25DPanel(Transform parent, string objName, Texture2D tex, Vector3 pos, Vector2 size, TwomMaterialLibrary m)
    {
        GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        q.name = objName;
        q.transform.SetParent(parent);
        q.transform.position = pos;
        q.transform.localScale = new Vector3(size.x, size.y, 1f);
        Object.DestroyImmediate(q.GetComponent<Collider>());
        q.GetComponent<Renderer>().sharedMaterial = m.CreateCutoutArtMaterial(tex, Color.white);
    }

    private static void BuildSlattedCrate(Transform p, string name, Vector3 basePos, float w, float h, Material wood)
    {
        for (int s = 0; s < 4; s++)
            TwomArchitectureKit.MakeBox(p, $"{name}_Slat_{s}", basePos + new Vector3(0f, 0.10f + s * (h * 0.23f), 0f), new Vector3(w, 0.09f, w * 0.85f), wood);
        TwomArchitectureKit.MakeBox(p, $"{name}_PostL", basePos + new Vector3(-w * 0.42f, h * 0.5f, -w * 0.36f), new Vector3(0.07f, h, 0.07f), wood);
        TwomArchitectureKit.MakeBox(p, $"{name}_PostR", basePos + new Vector3(w * 0.42f, h * 0.5f, -w * 0.36f), new Vector3(0.07f, h, 0.07f), wood);
    }
}

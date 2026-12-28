using UnityEngine;

/// <summary>
/// Строительный завал у гермолюка SECTOR ZERO в глухом левом углу станции (X = -14.5):
/// обрушенные плиты обшивки, двутавр, арматура и старые ящики у внешней стены.
/// </summary>
public static class SectorZeroRubbleBuilder
{
    public const float CenterX = -14.5f;

    public static void Build(Transform parent, Material steelMat, Shader lit)
    {
        GameObject root = new GameObject("SectorZero_IceBlockade");
        root.transform.SetParent(parent);
        root.transform.localPosition = Vector3.zero;

        Material concreteMat = new Material(lit) { color = new Color(0.11f, 0.13f, 0.16f) };
        Material darkIronMat = new Material(lit) { color = new Color(0.06f, 0.07f, 0.09f) };
        darkIronMat.SetFloat("_Metallic", 0.82f);
        Material crateMat = new Material(lit) { color = new Color(0.16f, 0.21f, 0.25f) };
        Material hazardGlow = JanusVisualPolisher.CreateGlowMat(new Color(0.95f, 0.48f, 0.08f), 1.4f);

        float cx = CenterX;
        SpawnPiece(root.transform, "Rubble_SlabLeft", new Vector3(cx - 0.55f, 0.44f, 1.02f), new Vector3(1.35f, 0.24f, 1.32f), new Vector3(4f, 6f, 24f), concreteMat);
        SpawnPiece(root.transform, "Rubble_SlabRight", new Vector3(cx + 0.48f, 0.36f, 0.96f), new Vector3(1.30f, 0.22f, 1.28f), new Vector3(-5f, -8f, -18f), concreteMat);
        SpawnPiece(root.transform, "Rubble_CoreBlock", new Vector3(cx - 0.10f, 0.30f, 1.06f), new Vector3(1.45f, 0.48f, 1.20f), new Vector3(2f, 12f, -9f), darkIronMat);

        SpawnPiece(root.transform, "Rubble_IBeam", new Vector3(cx + 0.05f, 0.76f, 0.92f), new Vector3(2.05f, 0.14f, 0.20f), new Vector3(3f, 11f, -19f), steelMat);
        SpawnPiece(root.transform, "Rubble_Rebar1", new Vector3(cx + 0.32f, 0.82f, 0.80f), new Vector3(0.84f, 0.032f, 0.032f), new Vector3(12f, 25f, 34f), darkIronMat);
        SpawnPiece(root.transform, "Rubble_Rebar2", new Vector3(cx - 0.38f, 0.86f, 1.12f), new Vector3(0.78f, 0.032f, 0.032f), new Vector3(-15f, -18f, -38f), darkIronMat);

        SpawnPiece(root.transform, "Rubble_CrateA", new Vector3(cx - 0.72f, 0.42f, 0.86f), new Vector3(0.84f, 0.66f, 0.74f), new Vector3(-4f, 14f, 12f), crateMat);
        SpawnPiece(root.transform, "Rubble_CrateB", new Vector3(cx + 0.56f, 0.34f, 1.14f), new Vector3(0.76f, 0.54f, 0.66f), new Vector3(6f, -16f, -11f), crateMat);
        SpawnPiece(root.transform, "Rubble_CrateStripe", new Vector3(cx - 0.69f, 0.54f, 0.49f), new Vector3(0.68f, 0.06f, 0.025f), new Vector3(-4f, 14f, 12f), hazardGlow);
    }

    private static void SpawnPiece(Transform parent, string name, Vector3 pos, Vector3 scale, Vector3 rot, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.transform.rotation = Quaternion.Euler(rot);
        var col = go.GetComponent<Collider>();
        if (col != null) { if (Application.isPlaying) Object.Destroy(col); else Object.DestroyImmediate(col); }
        go.GetComponent<Renderer>().sharedMaterial = mat;
    }
}

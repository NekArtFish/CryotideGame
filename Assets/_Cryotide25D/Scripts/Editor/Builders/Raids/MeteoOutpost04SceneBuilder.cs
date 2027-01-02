using UnityEditor;
using UnityEngine;

/// <summary>
/// Editor-сборщик открытой рейдовой локации «Метеопост-04 / Скважина „Борей“» (Inside x Signalis x TWoM).
/// </summary>
public static class MeteoOutpost04SceneBuilder
{
    [MenuItem("Cryotide/Build MeteoOutpost-04 (Raid Scene)")]
    public static void BuildRaidScene()
    {
        var old = GameObject.Find("MeteoOutpost04_Root");
        if (old != null) Object.DestroyImmediate(old);

        Transform root = new GameObject("MeteoOutpost04_Root").transform;
        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

        Material snowMat = new Material(lit) { color = new Color(0.76f, 0.84f, 0.92f) };
        Material steelMat = new Material(lit) { color = new Color(0.11f, 0.13f, 0.16f) };
        Material rustMat = new Material(lit) { color = new Color(0.24f, 0.16f, 0.14f) };
        Material cyanGlow = JanusVisualPolisher.CreateGlowMat(new Color(0.14f, 0.90f, 1f), 2.4f);
        Material amberGlow = JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.56f, 0.12f), 2.2f);

        // 1. Арктический рельеф, ледяные уступы и укрытия от пурги (X = -26..+36)
        MakeBlock(root, "Snow_Ground_Main", new Vector3(5f, -0.5f, 0f), new Vector3(64f, 1.0f, 5f), snowMat, true);
        MakeBlock(root, "Snow_Ridge_Mid", new Vector3(6f, 0.6f, 0f), new Vector3(8f, 1.2f, 4.5f), snowMat, true);
        MakeBlock(root, "Snow_Hill_Rig", new Vector3(22f, 1.1f, 0f), new Vector3(14f, 2.2f, 4.5f), snowMat, true);
        MakeBlock(root, "Cover_ConcreteBarrier_1", new Vector3(-2f, 0.65f, 0f), new Vector3(0.45f, 1.3f, 2.4f), steelMat, true);
        MakeBlock(root, "Cover_ConcreteBarrier_2", new Vector3(12f, 0.65f, 0f), new Vector3(0.45f, 1.3f, 2.4f), steelMat, true);

        // 2. Разрушенный модуль метеопоста (X = 2..9) с лестницей на крышу-укрытие
        MakeBlock(root, "MeteoCabin_Back", new Vector3(5.5f, 2.6f, 1.6f), new Vector3(6.8f, 3.0f, 0.12f), rustMat, false);
        MakeBlock(root, "MeteoCabin_Roof", new Vector3(5.5f, 4.15f, 0.4f), new Vector3(7.4f, 0.25f, 2.8f), steelMat, true);
        MakeBlock(root, "MeteoTower_Mast", new Vector3(8.2f, 7.2f, 1.1f), new Vector3(0.24f, 6.2f, 0.24f), steelMat, false);
        MakeBlock(root, "MeteoTower_Beacon", new Vector3(8.2f, 10.4f, 1.1f), new Vector3(0.26f, 0.26f, 0.26f), amberGlow, false);

        BuildRigSnowcatAndLoot(root, steelMat, rustMat, cyanGlow, amberGlow);
        SetupAtmosphere(root);
        Selection.activeGameObject = root.gameObject;
    }
    private static void BuildRigSnowcatAndLoot(Transform root, Material steel, Material rust, Material cyan, Material amber)
    {
        // 3. Буровая скважина «Борей» с живой «Талассой» (X = 24, Y = 2.2)
        MakeBlock(root, "BoreyRig_Frame", new Vector3(24f, 4.5f, 0.8f), new Vector3(3.2f, 5.2f, 2.4f), steel, false);
        MakeBlock(root, "BoreyRig_ThalassaPipe", new Vector3(24f, 3.8f, 0.2f), new Vector3(0.42f, 3.6f, 0.42f), cyan, false);
        MakeBlock(root, "BoreyRig_Tank", new Vector3(26.4f, 3.2f, 0.6f), new Vector3(1.5f, 2.2f, 1.5f), rust, true);

        // 4. Гусеничный вездеход эвакуации (X = -18, привязка для RaidEvacSnowcat.cs)
        GameObject snowcat = MakeBlock(root, "RaidEvac_Snowcat", new Vector3(-18f, 1.05f, 0.2f), new Vector3(4.2f, 1.8f, 2.2f), rust, true);
        MakeBlock(snowcat.transform, "Snowcat_Tracks", new Vector3(0f, -0.65f, 0f), new Vector3(4.5f, 0.55f, 2.4f), steel, false);
        MakeBlock(snowcat.transform, "Snowcat_Headlights", new Vector3(2.12f, 0.1f, 0f), new Vector3(0.08f, 0.28f, 1.5f), amber, false);

        // 5. Интерактивные контейнеры (привязка для RaidLootContainer.cs)
        MakeBlock(root, "RaidLoot_Supply_Cabin", new Vector3(4.2f, 1.55f, 0.4f), new Vector3(1.05f, 0.72f, 0.75f), rust, true);
        MakeBlock(root, "RaidLoot_NeuroChip_Rig", new Vector3(22.2f, 2.55f, 0.4f), new Vector3(0.95f, 0.68f, 0.72f), cyan, true);
    }

    private static void SetupAtmosphere(Transform root)
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.11f, 0.18f, 0.26f);
        RenderSettings.fogDensity = 0.028f;

        AddLight(root, "Snowcat_Spot", new Vector3(-15.5f, 1.5f, 0f), new Color(1f, 0.65f, 0.25f), 14f, 2.8f);
        AddLight(root, "Cabin_AmberLamp", new Vector3(5.5f, 3.6f, 0.3f), new Color(1f, 0.55f, 0.16f), 9f, 2.2f);
        AddLight(root, "Borey_ThalassaGlow", new Vector3(24f, 3.8f, -0.8f), new Color(0.16f, 0.85f, 1f), 11f, 2.6f);
    }

    private static GameObject MakeBlock(Transform p, string n, Vector3 pos, Vector3 scl, Material m, bool col)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = n;
        go.transform.SetParent(p, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scl;
        go.GetComponent<Renderer>().material = m;
        if (!col) Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    private static void AddLight(Transform p, string n, Vector3 pos, Color c, float range, float intensity)
    {
        var l = new GameObject(n).AddComponent<Light>();
        l.transform.SetParent(p, false);
        l.transform.localPosition = pos;
        l.type = LightType.Point; l.color = c; l.range = range; l.intensity = intensity;
    }
}

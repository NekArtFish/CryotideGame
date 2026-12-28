using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Строит единые межэтажные перекрытия со сквозными вырезами над всеми 5 лестницами,
/// физическими коллайдерами пола и лестничными маршами по чертежу ShelterLayoutConfig.
/// </summary>
public static class TwomFloorAndStairBuilder
{
    public static void BuildAllFloorsAndStairs(Transform parent, TwomMaterialLibrary mats)
    {
        GameObject root = new GameObject("TWoM_Unified_FloorsAndStairs");
        root.transform.SetParent(parent);

        BuildSlottedFloor(root.transform, "Floor_Y4_Upper", 4.0f, -16.0f, 16.0f, mats, new[] { 0 });
        BuildSlottedFloor(root.transform, "Floor_Y0_Ground", 0.0f, -16.0f, 16.0f, mats, new[] { 1 });
        BuildSlottedFloor(root.transform, "Floor_Ym4_Sub1", -4.0f, -15.8f, 16.0f, mats, new[] { 2 });
        BuildSlottedFloor(root.transform, "Floor_Ym8_Sub2", -8.0f, -15.8f, 16.0f, mats, new[] { 3, 4 });

        BuildSolidFloor(root.transform, "Floor_Ym12_Base", -12.0f, -19.6f, 16.0f, mats);

        for (int i = 0; ShelterLayoutConfig.Stairs.Length > i; i++)
            BuildStairFlight(root.transform, i, ShelterLayoutConfig.Stairs[i], mats);
    }

    private static void BuildSolidFloor(Transform parent, string name, float topY, float minX, float maxX, TwomMaterialLibrary mats)
    {
        float w = maxX - minX, cx = (minX + maxX) * 0.5f;
        GameObject core = TwomArchitectureKit.MakeBox(parent, $"{name}_Core", new Vector3(cx, topY - 0.25f, 0.32f), new Vector3(w, 0.50f, 2.88f), mats.DarkSteel);
        core.AddComponent<BoxCollider>();
        TwomArchitectureKit.MakeBox(parent, $"{name}_Surface", new Vector3(cx, topY - 0.005f, 0.32f), new Vector3(w, 0.02f, 2.86f), mats.ConcreteFloor);
    }

    private static void BuildSlottedFloor(Transform parent, string name, float topY, float minX, float maxX, TwomMaterialLibrary mats, int[] stairIndices)
    {
        float w = maxX - minX, cx = (minX + maxX) * 0.5f;
        GameObject frontCore = TwomArchitectureKit.MakeBox(parent, $"{name}_FrontCore", new Vector3(cx, topY - 0.25f, -0.375f), new Vector3(w, 0.50f, 1.45f), mats.DarkSteel);
        frontCore.AddComponent<BoxCollider>();
        TwomArchitectureKit.MakeBox(parent, $"{name}_FrontSurf", new Vector3(cx, topY - 0.005f, -0.375f), new Vector3(w, 0.02f, 1.43f), mats.ConcreteFloor);

        var holes = new List<Vector2>();
        for (int i = 0; stairIndices.Length > i; i++)
        {
            var st = ShelterLayoutConfig.Stairs[stairIndices[i]];
            holes.Add(new Vector2(st.holeMinX, st.holeMaxX));
        }
        holes.Sort((a, b) => a.x.CompareTo(b.x));

        float cursor = minX;
        for (int i = 0; holes.Count > i; i++)
        {
            AddBackSegment(parent, $"{name}_Back_{i}", topY, cursor, holes[i].x, mats);
            cursor = holes[i].y;
        }
        AddBackSegment(parent, $"{name}_Back_End", topY, cursor, maxX, mats);
    }

    private static void AddBackSegment(Transform parent, string segName, float topY, float x0, float x1, TwomMaterialLibrary mats)
    {
        float segW = x1 - x0;
        if (0.15f > segW) return;
        float scx = (x0 + x1) * 0.5f;
        GameObject segCore = TwomArchitectureKit.MakeBox(parent, $"{segName}_Core", new Vector3(scx, topY - 0.25f, 1.05f), new Vector3(segW, 0.50f, 1.40f), mats.DarkSteel);
        segCore.AddComponent<BoxCollider>();
        TwomArchitectureKit.MakeBox(parent, $"{segName}_Surf", new Vector3(scx, topY - 0.005f, 1.05f), new Vector3(segW, 0.02f, 1.38f), mats.ConcreteFloor);
    }

    private static void BuildStairFlight(Transform parent, int idx, ShelterLayoutConfig.StairDef st, TwomMaterialLibrary mats)
    {
        float span = st.highX - st.lowX;
        float midX = (st.lowX + st.highX) * 0.5f;
        float midY = (st.lowY + st.highY) * 0.5f;
        float angle = span > 0f ? 57.0f : -57.0f;

        GameObject ramp = new GameObject($"UnifiedStairRamp_{idx}");
        ramp.transform.SetParent(parent);
        ramp.transform.position = new Vector3(midX, midY - 0.05f, 0.98f);
        ramp.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        ramp.AddComponent<BoxCollider>().size = new Vector3(4.75f, 0.16f, 1.15f);

        TwomArchitectureKit.MakeBox(parent, $"UnifiedStairRail_{idx}", new Vector3(midX, midY, 0.40f), new Vector3(4.75f, 0.14f, 0.07f), mats.CutawayBlack)
            .transform.rotation = Quaternion.Euler(0f, 0f, angle);

        for (int s = 0; 14 > s; s++)
        {
            float sy = st.lowY + (s + 0.5f) * (4.0f / 14f);
            float sx = st.lowX + s * (span / 14f);
            TwomArchitectureKit.MakeBox(parent, $"UnifiedStairStep_{idx}_{s}", new Vector3(sx, sy, 0.98f), new Vector3(0.32f, 0.13f, 1.15f), mats.CastIron);
        }
    }
}

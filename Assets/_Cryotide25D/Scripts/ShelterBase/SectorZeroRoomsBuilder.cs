using System;
using UnityEngine;

public static class SectorZeroRoomsBuilder
{
    public static void Build(Transform root, TwomMaterialLibrary m)
    {
        BuildBunkerShell(root, m);
        BuildSolarisShaft(root, m);
        BuildSubstationBuffer(root, m);
        BuildHydroponics(root, m);
        BuildWorkshop(root, m);
        BuildFieldMedBay(root, m);
        BuildJanusMainframe(root, m);
        BuildCryoVault(root, m);
        BuildDeepGallery(root, m);
        BuildBulkheads(root, m);
    }

    private static void BuildBunkerShell(Transform root, TwomMaterialLibrary m)
    {
        // Сплошная бетонная задняя стена и правый торец разреза для всех 3 подземных ярусов (Y = -12..0)
        TwomArchitectureKit.MakeBox(root, "SZ_Wall_Back", new Vector3(-2.0f, -6.0f, 1.78f), new Vector3(36.0f, 12.2f, 0.08f), m.ConcreteWall);
        TwomArchitectureKit.MakeBox(root, "SZ_OuterWall_R", new Vector3(16.15f, -6.0f, -0.25f), new Vector3(0.50f, 12.4f, 1.85f), m.CutawayBlack);
        TwomArchitectureKit.MakeBox(root, "SZ_Cutaway_Bottom", new Vector3(-2.0f, -12.35f, -0.58f), new Vector3(36.6f, 0.42f, 1.25f), m.CutawayBlack);

        // Герметичный потолок и левая стена над левым генераторным отсеком яруса -1 (X = -20..-15.7, Y = -4..0)
        TwomArchitectureKit.MakeBox(root, "SZ_Gen_RoofCap", new Vector3(-17.85f, -0.18f, 0.55f), new Vector3(4.55f, 0.42f, 2.75f), m.CutawayBlack);
        TwomArchitectureKit.MakeBox(root, "SZ_Gen_WallL", new Vector3(-20.0f, -2.0f, 0.55f), new Vector3(0.55f, 4.10f, 2.75f), m.CutawayBlack);

        for (int tier = 0; tier < 3; tier++)
        {
            float baseY = -4.0f - tier * 4.0f;
            TwomArchitectureKit.MakeBox(root, $"SZ_Pipe_{tier}", new Vector3(0.0f, baseY + 3.55f, 1.56f), new Vector3(31.5f, 0.13f, 0.13f), m.DarkSteel);
            TwomArchitectureKit.MakeBox(root, $"SZ_Baseboard_{tier}", new Vector3(0.0f, baseY + 0.11f, 1.70f), new Vector3(31.5f, 0.20f, 0.10f), m.CutawayBlack);
            for (int p = 0; p < 9; p++)
            {
                float px = -15.4f + p * 3.9f;
                TwomArchitectureKit.MakeBox(root, $"SZ_Pilaster_{tier}_{p}", new Vector3(px, baseY + 2.0f, 1.71f), new Vector3(0.24f, 3.85f, 0.16f), m.CutawayBlack);
            }
        }

        TwomArchitectureKit.AddPointLight(root, "SZ_Ambient_Sub1_L", new Vector3(-6.5f, -1.6f, -0.8f), new Color(0.26f, 0.68f, 0.92f), 11.0f, 2.2f, false);
        TwomArchitectureKit.AddPointLight(root, "SZ_Ambient_Sub1_R", new Vector3(5.5f, -1.6f, -0.8f), new Color(0.85f, 0.62f, 0.34f), 11.0f, 2.0f, false);
        TwomArchitectureKit.AddPointLight(root, "SZ_Ambient_Sub2_L", new Vector3(-8.0f, -5.6f, -0.8f), new Color(0.22f, 0.64f, 0.90f), 11.0f, 2.2f, false);
        TwomArchitectureKit.AddPointLight(root, "SZ_Ambient_Sub2_R", new Vector3(8.5f, -5.6f, -0.8f), new Color(0.24f, 0.72f, 0.96f), 11.0f, 2.2f, false);
        TwomArchitectureKit.AddPointLight(root, "SZ_Ambient_Sub3_L", new Vector3(-6.5f, -9.6f, -0.8f), new Color(0.20f, 0.58f, 0.86f), 11.0f, 2.1f, false);
        TwomArchitectureKit.AddPointLight(root, "SZ_Ambient_Sub3_R", new Vector3(6.5f, -9.6f, -0.8f), new Color(0.24f, 0.62f, 0.88f), 11.0f, 2.1f, false);
    }

    private static void BuildSolarisShaft(Transform root, TwomMaterialLibrary m)
    {
        float cx = -17.8f;
        TwomArchitectureKit.MakeBox(root, "Solaris_ShaftWallL", new Vector3(-20.0f, -8.2f, 0f), new Vector3(0.45f, 8.6f, 4.4f), m.ConcreteWall);
        // Правая стенка шахты только на ярусах -2 и -3, чтобы на ярусе -1 был свободный проход от лестницы в генераторную
        TwomArchitectureKit.MakeBox(root, "Solaris_ShaftWallR", new Vector3(-15.7f, -8.2f, 0.9f), new Vector3(0.32f, 8.6f, 2.5f), m.DarkSteel);
        TwomArchitectureKit.MakeBox(root, "Solaris_BasePedestal", new Vector3(cx, -11.75f, 0.4f), new Vector3(3.4f, 0.5f, 2.8f), m.CastIron);
        TwomArchitectureKit.MakeBox(root, "Solaris_CoreVessel", new Vector3(cx, -8.2f, 0.5f), new Vector3(1.85f, 6.2f, 1.85f), m.DarkSteel);
        TwomArchitectureKit.MakeBox(root, "Solaris_CoreGlow", new Vector3(cx, -8.2f, 0.45f), new Vector3(0.85f, 4.6f, 1.92f), m.CyanGlow);

        for (int i = 0; i < 4; i++)
        {
            float ry = -10.5f + i * 1.55f;
            TwomArchitectureKit.MakeBox(root, "Solaris_Ring_" + i, new Vector3(cx, ry, 0.5f), new Vector3(2.25f, 0.24f, 2.25f), m.CastIron);
            TwomArchitectureKit.MakeBox(root, "Solaris_RingGlow_" + i, new Vector3(cx, ry, 0.48f), new Vector3(2.3f, 0.06f, 2.3f), m.AmberGlow);
        }

        TwomArchitectureKit.MakeBox(root, "Solaris_UpperCollar", new Vector3(cx, -3.2f, 0.5f), new Vector3(2.5f, 1.8f, 2.4f), m.CastIron);
        TwomArchitectureKit.MakeBox(root, "Solaris_CoolantPipeA", new Vector3(-16.4f, -6.2f, 1.35f), new Vector3(0.24f, 11.8f, 0.24f), m.DarkSteel);
        TwomArchitectureKit.MakeBox(root, "Solaris_CoolantPipeB", new Vector3(-19.2f, -6.2f, 1.35f), new Vector3(0.24f, 11.8f, 0.24f), m.DarkSteel);
        TwomArchitectureKit.AddPointLight(root, "Light_SolarisCore", new Vector3(cx, -8.0f, -0.85f), new Color(0.18f, 0.78f, 1f), 8.5f, 2.5f, false);
        TwomArchitectureKit.AddPointLight(root, "Light_SolarisTop", new Vector3(cx, -2.6f, -0.8f), new Color(1f, 0.62f, 0.22f), 5.5f, 1.4f, false);
    }
    private static void BuildSubstationBuffer(Transform root, TwomMaterialLibrary m)
    {
        float cx = -11.35f;
        float y = -4.0f;
        var hub = new GameObject("SolarisSubstationHub");
        hub.transform.SetParent(root, false);
        hub.transform.localPosition = new Vector3(cx, y, 0.75f);

        TwomArchitectureKit.MakeBox(hub.transform, "Sub_BasePlinth", new Vector3(0f, 0.14f, 0f), new Vector3(2.2f, 0.28f, 1.05f), m.CastIron);
        TwomArchitectureKit.MakeBox(hub.transform, "Sub_CabinetMain", new Vector3(-0.3f, 1.38f, 0.08f), new Vector3(1.4f, 2.25f, 0.82f), m.DarkSteel);
        TwomArchitectureKit.MakeBox(hub.transform, "Sub_Transformer", new Vector3(0.68f, 1.05f, 0.05f), new Vector3(0.62f, 1.55f, 0.72f), m.CastIron);

        for (int i = 0; i < 3; i++)
        {
            float cellY = 0.72f + i * 0.64f;
            TwomArchitectureKit.MakeBox(hub.transform, "Sub_Cell_" + i, new Vector3(-0.3f, cellY, -0.35f), new Vector3(1.08f, 0.36f, 0.12f), m.CastIron);
            TwomArchitectureKit.MakeBox(hub.transform, "Sub_CellGlow_" + i, new Vector3(-0.3f, cellY, -0.42f), new Vector3(0.88f, 0.1f, 0.04f), i == 1 ? m.AmberGlow : m.CyanGlow);
        }

        TwomArchitectureKit.MakeBox(hub.transform, "Sub_BusbarTop", new Vector3(0.1f, 2.68f, 0.12f), new Vector3(1.95f, 0.14f, 0.18f), m.CastIron);
        TwomArchitectureKit.MakeBox(hub.transform, "Sub_FeedConduit", new Vector3(-0.95f, 2.35f, 0.25f), new Vector3(0.95f, 0.18f, 0.18f), m.DarkSteel);
        TwomArchitectureKit.AddPointLight(hub.transform, "Light_Substation", new Vector3(0f, 1.9f, -1.05f), new Color(1f, 0.64f, 0.22f), 5.2f, 1.35f, false);

        Type subType = Type.GetType("SolarisSubstationModule, Assembly-CSharp");
        if (subType != null && hub.GetComponent(subType) == null)
            hub.AddComponent(subType);
    }

    private static void BuildHydroponics(Transform root, TwomMaterialLibrary m)
    {
        float y = -4.0f;
        for (int i = 0; i < 2; i++)
        {
            float rx = -9.1f + i * 2.5f;
            TwomArchitectureKit.MakeBox(root, "Hydro_Rack_" + i, new Vector3(rx, y + 1.15f, 0.95f), new Vector3(2.05f, 2.25f, 0.85f), m.DarkSteel);
            for (int tier = 0; tier < 3; tier++)
            {
                float ty = y + 0.42f + tier * 0.68f;
                TwomArchitectureKit.MakeBox(root, "Hydro_Tray_" + i + "_" + tier, new Vector3(rx, ty, 0.85f), new Vector3(1.88f, 0.14f, 0.75f), m.CastIron);
                TwomArchitectureKit.MakeBox(root, "Hydro_Glow_" + i + "_" + tier, new Vector3(rx, ty + 0.26f, 0.82f), new Vector3(1.72f, 0.06f, 0.45f), m.RadarGlow);
            }
        }
        TwomArchitectureKit.MakeBox(root, "Hydro_WaterTank", new Vector3(-5.2f, y + 1.3f, 1.1f), new Vector3(0.95f, 2.5f, 0.95f), m.DarkSteel);
        TwomArchitectureKit.AddPointLight(root, "Light_Hydro", new Vector3(-8.2f, y + 2.6f, -0.6f), new Color(0.28f, 0.88f, 0.72f), 6.5f, 1.45f, false);
    }
    private static void BuildWorkshop(Transform root, TwomMaterialLibrary m)
    {
        float y = -4.0f;
        TwomArchitectureKit.MakeBox(root, "SZ_WorkBench", new Vector3(-2.2f, y + 0.46f, 0.95f), new Vector3(2.9f, 0.92f, 1.0f), m.CastIron);
        TwomArchitectureKit.MakeBox(root, "SZ_ToolWall", new Vector3(-2.2f, y + 1.55f, 1.55f), new Vector3(2.7f, 1.15f, 0.12f), m.DarkSteel);
        TwomArchitectureKit.MakeBox(root, "SZ_WelderUnit", new Vector3(-0.2f, y + 0.55f, 1.0f), new Vector3(0.85f, 1.1f, 0.75f), m.DarkSteel);
        TwomArchitectureKit.MakeBox(root, "SZ_WelderSpark", new Vector3(-0.2f, y + 0.92f, 0.6f), new Vector3(0.25f, 0.12f, 0.05f), m.AmberGlow);
        TwomArchitectureKit.AddPointLight(root, "Light_SZWorkshop", new Vector3(-1.8f, y + 2.5f, -0.5f), new Color(1f, 0.68f, 0.28f), 6.2f, 1.4f, false);
    }

    private static void BuildFieldMedBay(Transform root, TwomMaterialLibrary m)
    {
        float y = -4.0f;
        TwomArchitectureKit.MakeBox(root, "Med_AutoDocBed", new Vector3(11.2f, y + 0.45f, 0.85f), new Vector3(2.2f, 0.85f, 0.95f), m.DarkSteel);
        TwomArchitectureKit.MakeBox(root, "Med_AutoDocMattress", new Vector3(11.2f, y + 0.92f, 0.85f), new Vector3(2.05f, 0.14f, 0.85f), m.Blanket);
        TwomArchitectureKit.MakeBox(root, "Med_MonitorBank", new Vector3(13.0f, y + 1.35f, 1.15f), new Vector3(1.1f, 2.2f, 0.75f), m.DarkSteel);
        TwomArchitectureKit.MakeBox(root, "Med_MonitorScreen", new Vector3(13.0f, y + 1.55f, 0.75f), new Vector3(0.82f, 0.58f, 0.05f), m.MedGlow);
        TwomArchitectureKit.AddPointLight(root, "Light_SZMedBay", new Vector3(11.8f, y + 2.5f, -0.5f), new Color(0.45f, 0.88f, 1f), 6.2f, 1.45f, false);
    }

    private static void BuildJanusMainframe(Transform root, TwomMaterialLibrary m)
    {
        float y = -8.0f;
        for (int i = 0; i < 4; i++)
        {
            float sx = -2.1f + i * 1.4f;
            TwomArchitectureKit.MakeBox(root, "Janus_Server_" + i, new Vector3(sx, y + 1.35f, 1.15f), new Vector3(0.95f, 2.65f, 0.95f), m.DarkSteel);
            TwomArchitectureKit.MakeBox(root, "Janus_LED_" + i, new Vector3(sx, y + 1.55f, 0.65f), new Vector3(0.18f, 1.85f, 0.04f), i % 2 == 0 ? m.CyanGlow : m.AmberGlow);
        }
        TwomArchitectureKit.MakeBox(root, "Janus_Console", new Vector3(0.0f, y + 0.52f, 0.15f), new Vector3(2.4f, 1.02f, 0.82f), m.CastIron);
        TwomArchitectureKit.MakeBox(root, "Janus_HoloCore", new Vector3(0.0f, y + 1.35f, 0.15f), new Vector3(0.65f, 0.45f, 0.06f), m.CyanGlow);
        TwomArchitectureKit.AddPointLight(root, "Light_Janus", new Vector3(0.0f, y + 2.5f, -0.7f), new Color(0.22f, 0.82f, 1f), 7.0f, 1.75f, false);
    }
    private static void BuildCryoVault(Transform root, TwomMaterialLibrary m)
    {
        float y = -8.0f;
        for (int i = 0; i < 3; i++)
        {
            float px = 10.6f + i * 1.9f;
            TwomArchitectureKit.MakeBox(root, "Cryo_PodFrame_" + i, new Vector3(px, y + 1.28f, 1.05f), new Vector3(1.28f, 2.52f, 1.05f), m.DarkSteel);
            TwomArchitectureKit.MakeBox(root, "Cryo_PodGlass_" + i, new Vector3(px, y + 1.32f, 0.5f), new Vector3(0.84f, 1.88f, 0.08f), m.FrostedGlass);
            TwomArchitectureKit.MakeBox(root, "Cryo_PodGlow_" + i, new Vector3(px, y + 1.32f, 0.62f), new Vector3(0.6f, 1.55f, 0.06f), i == 1 ? m.AmberGlow : m.CyanGlow);
        }
        TwomArchitectureKit.AddPointLight(root, "Light_CryoVault", new Vector3(12.5f, y + 2.6f, -0.6f), new Color(0.25f, 0.78f, 1f), 7.5f, 1.6f, false);
    }

    private static void BuildDeepGallery(Transform root, TwomMaterialLibrary m)
    {
        float y = -12.0f;
        TwomArchitectureKit.MakeBox(root, "Deep_SampleVault", new Vector3(-4.2f, y + 1.35f, 1.1f), new Vector3(3.0f, 2.6f, 1.0f), m.CastIron);
        TwomArchitectureKit.MakeBox(root, "Deep_CoreScanner", new Vector3(1.2f, y + 1.15f, 0.9f), new Vector3(2.4f, 2.2f, 1.1f), m.DarkSteel);
        TwomArchitectureKit.MakeBox(root, "Deep_ScannerBeam", new Vector3(1.2f, y + 1.25f, 0.35f), new Vector3(0.45f, 1.45f, 0.08f), m.CyanGlow);
        TwomArchitectureKit.MakeBox(root, "Deep_ArchiveRack", new Vector3(13.2f, y + 1.35f, 1.0f), new Vector3(2.6f, 2.6f, 0.95f), m.DarkSteel);
        TwomArchitectureKit.AddPointLight(root, "Light_DeepGallery", new Vector3(0.0f, y + 2.6f, -0.7f), new Color(0.2f, 0.72f, 0.95f), 8.0f, 1.4f, false);
    }

    private static void BuildBulkheads(Transform root, TwomMaterialLibrary m)
    {
        TwomArchitectureKit.BuildBulkheadDoor(root, "SZ1_Stair_MedBay", "SZ_WORKSHOP", "SZ_MEDBAY", 9.4f, -4.0f, m, true);
        TwomArchitectureKit.BuildBulkheadDoor(root, "SZ3_Solaris_Gate", "SZ_DEEP_GALLERY", "SOLARIS_CORE", -15.8f, -12.0f, m, true);
        TwomArchitectureKit.BuildBulkheadDoor(root, "SZ3_Deep_Airlock", "SZ_DEEP_GALLERY", "SZ_ARCHIVE", 11.2f, -12.0f, m, true);
    }
}

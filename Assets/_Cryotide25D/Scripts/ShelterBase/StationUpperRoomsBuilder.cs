using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Модульный сборщик всей наземной станции AURORA SITE 7 (X = -16..+16, этажи Y = 0 и Y = 4)
/// с 6 отсеками, переборками-порталами с живыми дверями, надстройкой крыши и конусным светом.
/// </summary>
public static class StationUpperRoomsBuilder
{
    public static void Build(Transform root, TwomMaterialLibrary mats)
    {
        GameObject station = new GameObject("Station_Upper_Modular_Cutaway");
        station.transform.SetParent(root);
        station.transform.localPosition = Vector3.zero;

        BuildShellAndRoof(station.transform, mats);
        BuildPortalsAndDoors(station.transform, mats);
        BuildWindows(station.transform, mats);

        BuildBoilerAndHatchRoom(station.transform, mats);
        BuildBunkRoom(station.transform, mats);
        BuildCargoAndTraderRooms(station.transform, mats);
        BuildRadioAndMedRooms(station.transform, mats);
        BuildUpperLandingAndAirlock(station.transform, mats);

        SetupLighting(station.transform);
        EnsurePostProcessing(station.transform);
    }

    private static void BuildShellAndRoof(Transform parent, TwomMaterialLibrary mats)
    {
        TwomArchitectureKit.MakeBox(parent, "Wall_Back_Ground", new Vector3(0.0f, 2.0f, 1.78f), new Vector3(32.0f, 3.92f, 0.08f), mats.ConcreteWall);
        TwomArchitectureKit.MakeBox(parent, "Wall_Back_Upper", new Vector3(0.0f, 6.0f, 1.78f), new Vector3(32.0f, 3.92f, 0.08f), mats.ConcreteWall);

        // Потолок верхнего этажа Y = 8 (сами перекрытия Y = 0 и Y = 4 строит TwomFloorAndStairBuilder с проёмами)
        TwomArchitectureKit.MakeBox(parent, "Ceiling_Upper", new Vector3(0.0f, 7.86f, 0.55f), new Vector3(32.0f, 0.16f, 2.5f), mats.DarkSteel);

        TwomArchitectureKit.MakeBox(parent, "Cutaway_RoofBeam", new Vector3(0.0f, 8.08f, -0.58f), new Vector3(32.8f, 0.34f, 1.25f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Cutaway_MidSlab", new Vector3(0.0f, 3.96f, -0.58f), new Vector3(32.8f, 0.26f, 1.25f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Cutaway_GroundSlab", new Vector3(0.0f, -0.24f, 0.35f), new Vector3(33.1f, 0.48f, 3.15f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Cutaway_OuterWall_L", new Vector3(-16.25f, 3.85f, 0.55f), new Vector3(0.62f, 8.70f, 2.75f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Cutaway_OuterWall_R", new Vector3(16.25f, 3.85f, 0.55f), new Vector3(0.62f, 8.70f, 2.75f), mats.CutawayBlack);

        for (int p = 0; p < 9; p++)
        {
            float px = -15.6f + p * 3.9f;
            TwomArchitectureKit.MakeBox(parent, $"Pilaster_G_{p}", new Vector3(px, 2.0f, 1.71f), new Vector3(0.24f, 3.85f, 0.16f), mats.CutawayBlack);
            TwomArchitectureKit.MakeBox(parent, $"Pilaster_U_{p}", new Vector3(px, 6.0f, 1.71f), new Vector3(0.24f, 3.85f, 0.16f), mats.CutawayBlack);
        }
        TwomArchitectureKit.MakeBox(parent, "Baseboard_G", new Vector3(0.0f, 0.11f, 1.70f), new Vector3(31.8f, 0.20f, 0.10f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Baseboard_U", new Vector3(0.0f, 4.11f, 1.70f), new Vector3(31.8f, 0.20f, 0.10f), mats.CutawayBlack);

        TwomArchitectureKit.MakeBox(parent, "Pipe_Upper_Main", new Vector3(0.0f, 7.56f, 1.56f), new Vector3(31.8f, 0.14f, 0.14f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Pipe_Upper_Sub", new Vector3(0.0f, 7.34f, 1.60f), new Vector3(31.8f, 0.09f, 0.09f), mats.CastIron);
        TwomArchitectureKit.MakeBox(parent, "Pipe_Ground_Main", new Vector3(-2.5f, 3.54f, 1.56f), new Vector3(26.5f, 0.13f, 0.13f), mats.DarkSteel);

        TwomArchitectureKit.MakeBox(parent, "Roof_VentBox", new Vector3(-6.2f, 8.75f, 0.65f), new Vector3(3.2f, 1.05f, 1.85f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Roof_VentRoof", new Vector3(-6.2f, 9.32f, 0.65f), new Vector3(3.45f, 0.14f, 2.05f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Roof_AirlockTower", new Vector3(13.2f, 8.85f, 0.65f), new Vector3(3.8f, 1.25f, 2.15f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Roof_AirlockCap", new Vector3(13.2f, 9.52f, 0.65f), new Vector3(4.05f, 0.16f, 2.35f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Roof_AntennaMast", new Vector3(11.8f, 10.45f, 0.85f), new Vector3(0.10f, 1.85f, 0.10f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Roof_Beacon", new Vector3(11.8f, 11.42f, 0.85f), new Vector3(0.20f, 0.20f, 0.20f), mats.CyanGlow);
        float[] xs = { -14.2f, -10.8f, -6.2f, -2.0f, 3.2f, 8.4f, 13.2f };
        float[] ws = { 4.4f, 4.6f, 3.6f, 4.6f, 5.2f, 4.8f, 4.2f };
        float[] hs = { 0.56f, 0.74f, 0.36f, 0.62f, 0.68f, 0.52f, 0.38f };
        float[] ys = { 8.42f, 8.48f, 9.52f, 8.45f, 8.46f, 8.42f, 9.72f };
        for (int i = 0; i < xs.Length; i++)
            TwomArchitectureKit.MakeBox(parent, $"RoofSnow_{i}", new Vector3(xs[i], ys[i], 0.25f), new Vector3(ws[i], hs[i], 3.85f), mats.SnowDrift);
    }

    private static void BuildPortalsAndDoors(Transform parent, TwomMaterialLibrary mats)
    {
        TwomArchitectureKit.BuildBulkheadDoor(parent, "G_Boiler_To_Bunks", "Room_Boiler", "Room_Bunks", -8.0f, 0.0f, mats);
        TwomArchitectureKit.BuildBulkheadDoor(parent, "G_Bunks_To_Cargo", "Room_Bunks", "Room_Cargo", 0.0f, 0.0f, mats);
        TwomArchitectureKit.BuildBulkheadDoor(parent, "G_Cargo_To_Trader", "Room_Cargo", "Room_Trader", 6.2f, 0.0f, mats);

        TwomArchitectureKit.BuildBulkheadDoor(parent, "U_Radio_To_Med", "Room_Radio", "Room_MedStorage", -8.0f, 4.0f, mats);
        TwomArchitectureKit.BuildBulkheadDoor(parent, "U_Med_To_Stairs", "Room_MedStorage", "Room_UpperHall", 0.0f, 4.0f, mats);
        TwomArchitectureKit.BuildBulkheadDoor(parent, "U_Stairs_To_Airlock", "Room_UpperHall", "Room_Airlock", 11.2f, 4.0f, mats);
    }

    private static void BuildWindows(Transform parent, TwomMaterialLibrary mats)
    {
        TwomArchitectureKit.Build3DPortholeWindow(parent, "Win_Ground_L", -10.8f, 2.15f, 2.75f, 1.55f, mats);
        TwomArchitectureKit.Build3DPortholeWindow(parent, "Win_Ground_R", 4.0f, 2.15f, 2.45f, 1.55f, mats);
        TwomArchitectureKit.Build3DPortholeWindow(parent, "Win_Upper_L", -11.6f, 5.95f, 2.75f, 1.55f, mats);
        TwomArchitectureKit.Build3DPortholeWindow(parent, "Win_Upper_M", -4.4f, 5.95f, 2.75f, 1.55f, mats);
        TwomArchitectureKit.Build3DPortholeWindow(parent, "Win_Upper_R", 3.6f, 5.95f, 2.75f, 1.55f, mats);
    }

    private static void BuildBoilerAndHatchRoom(Transform parent, TwomMaterialLibrary mats)
    {
        float sx = -9.2f;
        TwomArchitectureKit.MakeBox(parent, "Stove_Body", new Vector3(sx, 0.62f, 1.15f), new Vector3(0.92f, 1.12f, 0.78f), mats.CastIron);
        TwomArchitectureKit.MakeBox(parent, "Stove_TopPlate", new Vector3(sx, 1.21f, 1.15f), new Vector3(1.04f, 0.08f, 0.88f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Stove_Firebox", new Vector3(sx, 0.54f, 0.75f), new Vector3(0.56f, 0.40f, 0.04f), mats.FireCoreGlow);
        for (int g = -2; g <= 2; g++)
            TwomArchitectureKit.MakeBox(parent, $"Stove_Grate_{g}", new Vector3(sx + g * 0.11f, 0.54f, 0.72f), new Vector3(0.025f, 0.42f, 0.03f), mats.CastIron);

        GameObject sparkGo = new GameObject("TWoM_StoveSparks");
        sparkGo.transform.SetParent(parent);
        sparkGo.transform.position = new Vector3(sx, 0.48f, 0.68f);
        ParticleSystem ps = sparkGo.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.6f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.18f, 0.55f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.020f, 0.042f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1.0f, 0.58f, 0.12f, 0.95f), new Color(1.0f, 0.28f, 0.04f, 0.85f));
        main.gravityModifier = -0.14f;
        main.maxParticles = 32;
        var emission = ps.emission; emission.rateOverTime = 7f;
        var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = new Vector3(0.46f, 0.26f, 0.06f);
        sparkGo.GetComponent<ParticleSystemRenderer>().sharedMaterial = mats.SoftParticle;

        TwomArchitectureKit.MakeBox(parent, "Chimney_G", new Vector3(sx, 2.55f, 1.32f), new Vector3(0.24f, 2.65f, 0.24f), mats.CastIron);
        TwomArchitectureKit.MakeBox(parent, "Chimney_U", new Vector3(sx, 6.25f, 1.32f), new Vector3(0.24f, 4.6f, 0.24f), mats.CastIron);
        TwomArchitectureKit.MakeBox(parent, "Chimney_Roof", new Vector3(sx, 9.05f, 1.32f), new Vector3(0.32f, 1.15f, 0.32f), mats.DarkSteel);

        TwomArchitectureKit.MakeBox(parent, "Firewood_Box", new Vector3(-8.45f, 0.32f, 1.25f), new Vector3(0.54f, 0.56f, 0.55f), mats.WarmWood);
        float cx = -11.6f;
        TwomArchitectureKit.MakeBox(parent, "WallCot_Frame", new Vector3(cx, 0.38f, 1.24f), new Vector3(1.82f, 0.10f, 0.74f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "WallCot_Matt", new Vector3(cx, 0.48f, 1.24f), new Vector3(1.74f, 0.14f, 0.68f), mats.Blanket);
        TwomArchitectureKit.MakeBox(parent, "WallCot_Pillow", new Vector3(cx - 0.62f, 0.59f, 1.24f), new Vector3(0.36f, 0.11f, 0.50f), mats.Pillow);
    }

    private static void BuildBunkRoom(Transform parent, TwomMaterialLibrary mats)
    {
        float bx1 = -5.6f;
        TwomArchitectureKit.MakeBox(parent, "Bunk2_PostL", new Vector3(bx1 - 0.92f, 1.12f, 1.25f), new Vector3(0.07f, 2.20f, 0.76f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Bunk2_PostR", new Vector3(bx1 + 0.92f, 1.12f, 1.25f), new Vector3(0.07f, 2.20f, 0.76f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Bunk2_LowMatt", new Vector3(bx1, 0.56f, 1.25f), new Vector3(1.80f, 0.16f, 0.72f), mats.Blanket);
        TwomArchitectureKit.MakeBox(parent, "Bunk2_LowPillow", new Vector3(bx1 - 0.64f, 0.68f, 1.25f), new Vector3(0.38f, 0.11f, 0.52f), mats.Pillow);
        TwomArchitectureKit.MakeBox(parent, "Bunk2_TopFrame", new Vector3(bx1, 1.56f, 1.25f), new Vector3(1.84f, 0.09f, 0.76f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Bunk2_TopMatt", new Vector3(bx1, 1.66f, 1.25f), new Vector3(1.78f, 0.15f, 0.70f), mats.Blanket);
        TwomArchitectureKit.MakeBox(parent, "Bunk2_TopPillow", new Vector3(bx1 - 0.64f, 1.78f, 1.25f), new Vector3(0.38f, 0.11f, 0.50f), mats.Pillow);

        float bx2 = -2.4f;
        TwomArchitectureKit.MakeBox(parent, "Bunk1_Head", new Vector3(bx2 + 0.95f, 0.62f, 1.12f), new Vector3(0.08f, 1.20f, 0.92f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Bunk1_Foot", new Vector3(bx2 - 0.95f, 0.50f, 1.12f), new Vector3(0.08f, 0.96f, 0.92f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Bunk1_Matt", new Vector3(bx2, 0.56f, 1.12f), new Vector3(1.86f, 0.20f, 0.86f), mats.Blanket);
        TwomArchitectureKit.MakeBox(parent, "Bunk1_Pillow", new Vector3(bx2 + 0.65f, 0.70f, 1.12f), new Vector3(0.40f, 0.13f, 0.60f), mats.Pillow);

        TwomArchitectureKit.MakeBox(parent, "Bunk_LampHood", new Vector3(-3.9f, 2.58f, 1.62f), new Vector3(0.46f, 0.08f, 0.22f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Bunk_LampBulb", new Vector3(-3.9f, 2.51f, 1.62f), new Vector3(0.30f, 0.07f, 0.14f), mats.AmberGlow);
        TwomArchitectureKit.MakeBox(parent, "Bunk_Crate1", new Vector3(-7.2f, 0.34f, 1.32f), new Vector3(0.68f, 0.62f, 0.58f), mats.WarmWood);
        TwomArchitectureKit.MakeBox(parent, "Bunk_Crate2", new Vector3(-7.2f, 0.96f, 1.34f), new Vector3(0.58f, 0.54f, 0.50f), mats.WarmWood);
    }

    private static void BuildCargoAndTraderRooms(Transform parent, TwomMaterialLibrary mats)
    {
        TwomArchitectureKit.MakeBox(parent, "Right_Pallet", new Vector3(2.2f, 0.07f, 0.90f), new Vector3(1.65f, 0.10f, 1.05f), mats.WarmWood);
        for (int s = 0; s < 2; s++)
            TwomArchitectureKit.MakeBox(parent, $"Right_ChestShelf_{s}", new Vector3(1.05f, 0.85f + s * 0.95f, 1.38f), new Vector3(1.25f, 0.07f, 0.54f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Right_ShelfCrate1", new Vector3(0.95f, 1.12f, 1.38f), new Vector3(0.68f, 0.42f, 0.44f), mats.WarmWood);
        TwomArchitectureKit.MakeBox(parent, "Right_ShelfCrate2", new Vector3(1.15f, 2.04f, 1.38f), new Vector3(0.62f, 0.38f, 0.42f), mats.CastIron);

        TwomArchitectureKit.MakeBox(parent, "Trader_BackRack", new Vector3(14.7f, 1.25f, 1.38f), new Vector3(1.55f, 2.45f, 0.56f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Trader_CrateStack1", new Vector3(14.6f, 0.42f, 1.32f), new Vector3(0.78f, 0.72f, 0.54f), mats.WarmWood);
        TwomArchitectureKit.MakeBox(parent, "Trader_LampHood", new Vector3(12.2f, 2.72f, 1.48f), new Vector3(0.52f, 0.08f, 0.24f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Trader_LampBulb", new Vector3(12.2f, 2.65f, 1.48f), new Vector3(0.34f, 0.06f, 0.15f), mats.AmberGlow);
    }
    private static void BuildRadioAndMedRooms(Transform parent, TwomMaterialLibrary mats)
    {
        TwomArchitectureKit.MakeBox(parent, "Upper_ServerRack", new Vector3(-14.6f, 5.18f, 1.32f), new Vector3(0.86f, 2.25f, 0.66f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Upper_ServerLED1", new Vector3(-14.6f, 5.85f, 0.98f), new Vector3(0.52f, 0.07f, 0.03f), mats.CyanGlow);
        TwomArchitectureKit.MakeBox(parent, "Upper_ServerLED2", new Vector3(-14.6f, 5.45f, 0.98f), new Vector3(0.52f, 0.05f, 0.03f), mats.AmberGlow);

        TwomArchitectureKit.MakeBox(parent, "RadioDesk_Top", new Vector3(-11.4f, 4.78f, 1.22f), new Vector3(1.85f, 0.07f, 0.70f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "RadioDesk_LegL", new Vector3(-12.22f, 4.38f, 1.22f), new Vector3(0.08f, 0.76f, 0.64f), mats.CastIron);
        TwomArchitectureKit.MakeBox(parent, "RadioDesk_LegR", new Vector3(-10.58f, 4.38f, 1.22f), new Vector3(0.08f, 0.76f, 0.64f), mats.CastIron);
        TwomArchitectureKit.MakeBox(parent, "Radio_Transceiver", new Vector3(-11.75f, 5.04f, 1.30f), new Vector3(0.64f, 0.44f, 0.34f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Radio_RadarScreen", new Vector3(-11.75f, 5.06f, 1.12f), new Vector3(0.42f, 0.26f, 0.02f), mats.RadarGlow);
        TwomArchitectureKit.MakeBox(parent, "Radio_Oscilloscope", new Vector3(-10.95f, 5.00f, 1.32f), new Vector3(0.48f, 0.36f, 0.28f), mats.CastIron);
        TwomArchitectureKit.MakeBox(parent, "Radio_OscScreen", new Vector3(-10.95f, 5.02f, 1.17f), new Vector3(0.32f, 0.20f, 0.02f), mats.CyanGlow);

        TwomArchitectureKit.MakeBox(parent, "Upper_WallMapFrame", new Vector3(-9.2f, 5.95f, 1.71f), new Vector3(1.35f, 0.95f, 0.04f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Upper_WallMapBoard", new Vector3(-9.2f, 5.95f, 1.685f), new Vector3(1.22f, 0.82f, 0.02f), mats.Blanket);
        TwomArchitectureKit.MakeBox(parent, "Upper_RadioLampHood", new Vector3(-11.4f, 6.72f, 1.48f), new Vector3(0.44f, 0.08f, 0.22f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Upper_RadioLampBulb", new Vector3(-11.4f, 6.65f, 1.48f), new Vector3(0.28f, 0.06f, 0.14f), mats.AmberGlow);

        TwomArchitectureKit.MakeBox(parent, "Upper_MedCotFrame", new Vector3(-6.4f, 4.44f, 1.24f), new Vector3(1.75f, 0.10f, 0.72f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Upper_MedCotMatt", new Vector3(-6.4f, 4.54f, 1.24f), new Vector3(1.68f, 0.14f, 0.66f), mats.Blanket);
        TwomArchitectureKit.MakeBox(parent, "Upper_MedCabinet", new Vector3(-6.6f, 5.85f, 1.68f), new Vector3(0.68f, 0.82f, 0.16f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Upper_MedCrossH", new Vector3(-6.6f, 5.85f, 1.59f), new Vector3(0.32f, 0.09f, 0.02f), mats.MedGlow);
        TwomArchitectureKit.MakeBox(parent, "Upper_MedCrossV", new Vector3(-6.6f, 5.85f, 1.59f), new Vector3(0.09f, 0.32f, 0.02f), mats.MedGlow);

        for (int s = 0; s < 3; s++)
            TwomArchitectureKit.MakeBox(parent, $"Upper_Shelf_{s}", new Vector3(-1.8f, 4.58f + s * 0.82f, 1.32f), new Vector3(2.35f, 0.07f, 0.62f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Upper_CrateA", new Vector3(-2.25f, 4.86f, 1.32f), new Vector3(0.76f, 0.46f, 0.50f), mats.WarmWood);
        TwomArchitectureKit.MakeBox(parent, "Upper_CrateB", new Vector3(-1.25f, 4.84f, 1.32f), new Vector3(0.68f, 0.42f, 0.48f), mats.CastIron);
        TwomArchitectureKit.MakeBox(parent, "Upper_CrateC", new Vector3(-1.45f, 5.66f, 1.32f), new Vector3(0.84f, 0.42f, 0.48f), mats.WarmWood);
    }

    private static void BuildUpperLandingAndAirlock(Transform parent, TwomMaterialLibrary mats)
    {
        TwomArchitectureKit.MakeBox(parent, "UpperR_Bench", new Vector3(1.6f, 4.44f, 1.32f), new Vector3(1.95f, 0.12f, 0.56f), mats.WarmWood);
        TwomArchitectureKit.MakeBox(parent, "UpperR_Rail", new Vector3(9.25f, 4.55f, 0.98f), new Vector3(0.08f, 1.05f, 1.15f), mats.DarkSteel);

        TwomArchitectureKit.MakeBox(parent, "Airlock_BulkheadFrame", new Vector3(13.8f, 5.25f, 1.56f), new Vector3(2.35f, 2.45f, 0.34f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Airlock_HeavyDoor", new Vector3(13.8f, 5.18f, 1.46f), new Vector3(1.85f, 2.18f, 0.22f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Airlock_DoorStrip", new Vector3(13.8f, 6.26f, 1.34f), new Vector3(1.65f, 0.10f, 0.04f), mats.CyanGlow);
        TwomArchitectureKit.MakeBox(parent, "Airlock_HazardBar", new Vector3(13.8f, 4.16f, 1.34f), new Vector3(1.90f, 0.12f, 0.04f), mats.AmberGlow);
        TwomArchitectureKit.MakeBox(parent, "Airlock_LockerL", new Vector3(11.6f, 5.05f, 1.36f), new Vector3(0.72f, 2.05f, 0.58f), mats.DarkSteel);
        TwomArchitectureKit.MakeBox(parent, "Airlock_LockerR", new Vector3(12.38f, 5.05f, 1.36f), new Vector3(0.72f, 2.05f, 0.58f), mats.CutawayBlack);
        TwomArchitectureKit.MakeBox(parent, "Airlock_O2Tank1", new Vector3(15.35f, 4.72f, 1.34f), new Vector3(0.32f, 1.35f, 0.32f), mats.CyanGlow);
        TwomArchitectureKit.MakeBox(parent, "Airlock_MedPack", new Vector3(11.6f, 6.32f, 1.66f), new Vector3(0.45f, 0.45f, 0.12f), mats.MedGlow);
    }

    private static void SetupLighting(Transform parent)
    {
        Light stoveFire = TwomArchitectureKit.AddPointLight(parent, "TWoM_StoveFire", new Vector3(-9.2f, 0.85f, 0.45f), new Color(1.0f, 0.44f, 0.06f), 7.5f, 3.9f, true);
        DioramaFireFlicker flicker = stoveFire.gameObject.AddComponent<DioramaFireFlicker>();
        flicker.targetLight = stoveFire;
        flicker.baseIntensity = 3.9f;

        Color warmLamp = new Color(1.0f, 0.62f, 0.18f);
        Color coldSky = new Color(0.32f, 0.70f, 0.98f);

        TwomArchitectureKit.AddSpotLight(parent, "TWoM_BunkSpot", new Vector3(-3.9f, 2.48f, 1.25f), Quaternion.Euler(78f, 0f, 0f), warmLamp, 8.5f, 95f, 7.5f, true);
        TwomArchitectureKit.AddSpotLight(parent, "TWoM_RadioSpot", new Vector3(-11.4f, 6.62f, 1.28f), Quaternion.Euler(78f, 0f, 0f), warmLamp, 7.5f, 90f, 6.2f, false);
        TwomArchitectureKit.AddSpotLight(parent, "TWoM_TraderSpot", new Vector3(12.2f, 2.62f, 1.25f), Quaternion.Euler(78f, 0f, 0f), warmLamp, 8.5f, 95f, 6.8f, false);
        TwomArchitectureKit.AddPointLight(parent, "TWoM_AirlockLight", new Vector3(13.8f, 6.2f, 0.55f), new Color(0.24f, 0.78f, 1.0f), 8.0f, 2.4f, false);

        TwomArchitectureKit.AddSpotLight(parent, "TWoM_WinSpot_GL", new Vector3(-10.8f, 2.35f, 1.55f), Quaternion.Euler(34f, 180f, 0f), coldSky, 8.5f, 88f, 5.2f, true);
        TwomArchitectureKit.AddSpotLight(parent, "TWoM_WinSpot_GR", new Vector3(4.0f, 2.35f, 1.55f), Quaternion.Euler(34f, 180f, 0f), coldSky, 8.5f, 88f, 4.8f, false);
        TwomArchitectureKit.AddSpotLight(parent, "TWoM_WinSpot_UL", new Vector3(-11.6f, 6.15f, 1.55f), Quaternion.Euler(34f, 180f, 0f), coldSky, 8.5f, 88f, 4.8f, false);
        TwomArchitectureKit.AddSpotLight(parent, "TWoM_WinSpot_UM", new Vector3(-4.4f, 6.15f, 1.55f), Quaternion.Euler(34f, 180f, 0f), coldSky, 8.5f, 88f, 4.8f, false);
        TwomArchitectureKit.AddSpotLight(parent, "TWoM_WinSpot_UR", new Vector3(3.6f, 6.15f, 1.55f), Quaternion.Euler(34f, 180f, 0f), coldSky, 8.5f, 88f, 4.8f, false);
    }

    private static void EnsurePostProcessing(Transform parent)
    {
        if (Object.FindFirstObjectByType<Volume>() != null) return;
        GameObject volGo = new GameObject("TWoM_Cinematic_Volume");
        volGo.transform.SetParent(parent);
        Volume vol = volGo.AddComponent<Volume>();
        vol.isGlobal = true;
        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        ColorAdjustments colorAdj = profile.Add<ColorAdjustments>(true);
        colorAdj.postExposure.value = 0.15f; colorAdj.contrast.value = 18f; colorAdj.saturation.value = -12f;
        Bloom bloom = profile.Add<Bloom>(true);
        bloom.threshold.value = 1.05f; bloom.intensity.value = 0.42f; bloom.scatter.value = 0.65f;
        Vignette vignette = profile.Add<Vignette>(true);
        vignette.intensity.value = 0.32f; vignette.smoothness.value = 0.45f;
        vol.profile = profile;
    }
}

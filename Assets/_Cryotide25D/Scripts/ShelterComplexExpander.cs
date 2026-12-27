using UnityEngine;

/// <summary>
/// Комплекс AURORA SITE 7: физические лестницы, двойные лестницы буквой Л и полный возврат 3D-модели стола Янус.
/// </summary>
public class ShelterComplexExpander : MonoBehaviour
{
    public const float FloorH = 4.0f;
    public static bool SectorZeroOpened { get; set; }

    private Transform hero;
    private int lastRestDay = -1;
    private string toastMsg = "";
    private float toastTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSectorZero() => SectorZeroOpened = false;

    public static void GetShortestStairEndpoints(float fromY, float toY, float heroX, float finalTargetX, out float entryX, out float exitX)
    {
        float lowY = Mathf.Min(fromY, toY);
        if (lowY > -1.0f) { entryX = toY > fromY ? 7.0f : 9.6f; exitX = toY > fromY ? 9.6f : 7.0f; }
        else if (lowY > -5.0f) { entryX = toY > fromY ? -14.8f : -12.2f; exitX = toY > fromY ? -12.2f : -14.8f; }
        else if (lowY > -9.0f) { entryX = toY > fromY ? 5.5f : 8.1f; exitX = toY > fromY ? 8.1f : 5.5f; }
        else
        {
            float lIn = toY > fromY ? -9.8f : -7.2f, lOut = toY > fromY ? -7.2f : -9.8f;
            float rIn = toY > fromY ? 9.8f : 7.2f, rOut = toY > fromY ? 7.2f : 9.8f;
            float leftCost = Mathf.Abs(heroX - lIn) + Mathf.Abs(lOut - finalTargetX);
            float rightCost = Mathf.Abs(heroX - rIn) + Mathf.Abs(rOut - finalTargetX);
            if (rightCost >= leftCost) { entryX = lIn; exitX = lOut; }
            else { entryX = rIn; exitX = rOut; }
        }
    }

    void Start()
    {
        var mover = FindFirstObjectByType<ShelterPlayerMover>();
        if (mover != null) hero = mover.transform;
        HideLegacyShell();
        BuildMilitaryBunkerAndStation();
        Invoke(nameof(ArrangeAllStationsOnFloors), 0.15f);
    }

    private void HideLegacyShell()
    {
        foreach (var rend in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (rend.transform.IsChildOf(transform) || rend.GetComponentInParent<ShelterPlayerMover>() != null) continue;
            // Сохраняем все дочерние 3D-детали интерактивных станций и объёмную голокарту стола «Янус»!
            if (rend.GetComponentInParent<PolarTraderStation>() != null || rend.GetComponentInParent<WorkbenchCore>() != null ||
                rend.GetComponentInParent<ShelterChestStation>() != null || rend.GetComponentInParent<JanusTacticalUI>() != null) continue;
            rend.gameObject.SetActive(false);
        }
    }

    private void BuildMilitaryBunkerAndStation()
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material stationWallMat = new Material(lit) { color = new Color(0.11f, 0.14f, 0.18f) };
        Material bunkerRibMat = new Material(lit) { color = new Color(0.14f, 0.17f, 0.21f) };
        Material steelMat = new Material(lit) { color = new Color(0.20f, 0.25f, 0.31f) };
        steelMat.SetFloat("_Metallic", 0.68f);
        Material snowMat = new Material(lit) { color = new Color(0.76f, 0.86f, 0.94f) };

        MakeBlock("Glacier_Snow_Left", new Vector3(-26.5f, -0.45f, 0.5f), new Vector3(14.0f, 0.9f, 6.0f), snowMat);
        MakeBlock("Glacier_Snow_Right", new Vector3(24.0f, -0.45f, 0.5f), new Vector3(16.0f, 0.9f, 6.0f), snowMat);
        MakeBlock("Roof_Station_Snow", new Vector3(0f, 8.25f, 0.25f), new Vector3(33.2f, 0.5f, 3.8f), snowMat);

        MakeBlock("BackWall_Complex", new Vector3(-1.8f, -2.0f, 1.85f), new Vector3(36.0f, 20.6f, 0.2f), stationWallMat);
        MakeBlock("Wall_Left_Upper", new Vector3(-16.1f, 4.0f, 0.25f), new Vector3(0.45f, 8.2f, 3.4f), stationWallMat);
        MakeBlock("Wall_Left_ReactorBay", new Vector3(-19.8f, -6.0f, 0.25f), new Vector3(0.55f, 12.6f, 3.4f), bunkerRibMat);
        MakeBlock("Wall_Right_Complex", new Vector3(16.1f, -2.0f, 0.25f), new Vector3(0.50f, 20.6f, 3.4f), bunkerRibMat);

        for (float rx = -14.5f; 15.0f >= rx; rx += 5.8f)
        {
            GameObject rib = MakeBlock($"Bunker_Rib_{rx:F0}", new Vector3(rx, -6.0f, 1.55f), new Vector3(0.55f, 12.0f, 0.45f), bunkerRibMat);
            Destroy(rib.GetComponent<Collider>());
        }

        BuildTwoLaneFloor("L_Top_Y4", 4.0f, -16.0f, 16.0f, 7.0f, -999f, steelMat);
        BuildTwoLaneFloor("L_Ground_Y0", 0.0f, -16.0f, 16.0f, -14.8f, -999f, steelMat);
        BuildTwoLaneFloor("L_Sub1_Ym4", -4.0f, -16.0f, 16.0f, 5.5f, -999f, steelMat);
        BuildTwoLaneFloor("L_Sub2_Ym8", -8.0f, -15.6f, 16.0f, -9.8f, 7.0f, steelMat);
        MakeBlock("L_Sub3_Base_Ym12", new Vector3(-1.8f, -12.25f, 0.25f), new Vector3(36.2f, 0.50f, 3.4f), steelMat);

        BuildPhysicalRampStaircases(steelMat);
        BuildReactorBayAndSectorZero(steelMat, lit);
        BuildWindowsAndFurniture(steelMat);
    }
    private void BuildTwoLaneFloor(string prefix, float topY, float minX, float maxX, float holeA, float holeB, Material mat)
    {
        float w = maxX - minX, cx = (minX + maxX) * 0.5f;
        MakeBlock($"{prefix}_FrontWalk", new Vector3(cx, topY - 0.25f, -0.375f), new Vector3(w, 0.50f, 1.45f), mat);

        if (-500f > holeB)
        {
            float leftW = holeA - minX;
            if (leftW > 0.2f) MakeBlock($"{prefix}_BackL", new Vector3(minX + leftW * 0.5f, topY - 0.25f, 1.05f), new Vector3(leftW, 0.50f, 1.4f), mat);
            float rightW = maxX - (holeA + 2.8f);
            if (rightW > 0.2f) MakeBlock($"{prefix}_BackR", new Vector3(holeA + 2.8f + rightW * 0.5f, topY - 0.25f, 1.05f), new Vector3(rightW, 0.50f, 1.4f), mat);
        }
        else
        {
            float w1 = holeA - minX;
            if (w1 > 0.2f) MakeBlock($"{prefix}_Back1", new Vector3(minX + w1 * 0.5f, topY - 0.25f, 1.05f), new Vector3(w1, 0.50f, 1.4f), mat);
            float midStart = holeA + 2.8f, w2 = holeB - midStart;
            if (w2 > 0.2f) MakeBlock($"{prefix}_Back2", new Vector3(midStart + w2 * 0.5f, topY - 0.25f, 1.05f), new Vector3(w2, 0.50f, 1.4f), mat);
            float rStart = holeB + 2.8f, w3 = maxX - rStart;
            if (w3 > 0.2f) MakeBlock($"{prefix}_Back3", new Vector3(rStart + w3 * 0.5f, topY - 0.25f, 1.05f), new Vector3(w3, 0.50f, 1.4f), mat);
        }
    }

    private void BuildPhysicalRampStaircases(Material steelMat)
    {
        float[] baseYs = { -4.0f, 0.0f, -8.0f, -12.0f, -12.0f };
        float[] startXs = { -14.8f, 7.0f, 5.5f, -9.8f, 9.8f };
        float[] spans = { 2.6f, 2.6f, 2.6f, 2.6f, -2.6f };

        for (int f = 0; 5 > f; f++)
        {
            float bx = startXs[f], by = baseYs[f], sp = spans[f];
            float angle = sp > 0f ? 57.0f : -57.0f;

            GameObject ramp = new GameObject($"PhysicalStairRamp_{f}");
            ramp.transform.SetParent(transform);
            ramp.transform.position = new Vector3(bx + sp * 0.5f, by + 1.95f, 0.98f);
            ramp.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            BoxCollider bc = ramp.AddComponent<BoxCollider>();
            bc.size = new Vector3(4.75f, 0.16f, 1.15f);

            GameObject rail = MakeBlock($"StairRail_L{f}", new Vector3(bx + sp * 0.5f, by + 2.0f, 0.42f), new Vector3(4.75f, 0.16f, 0.08f), steelMat);
            rail.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            Destroy(rail.GetComponent<Collider>());

            for (int s = 0; 14 > s; s++)
            {
                float sy = by + (s + 0.5f) * (FloorH / 14f);
                float sx = bx + s * (sp / 14f);
                GameObject st = MakeBlock($"StairStep_{f}_{s}", new Vector3(sx, sy, 0.98f), new Vector3(0.32f, 0.14f, 1.15f), steelMat);
                Destroy(st.GetComponent<Collider>());
            }
        }
    }

    private void BuildReactorBayAndSectorZero(Material steelMat, Shader lit)
    {
        MakeBlock("ReactorBay_Ceiling", new Vector3(-17.8f, -3.8f, 0.25f), new Vector3(4.2f, 0.45f, 3.4f), steelMat);
        GameObject core = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        core.name = "DeusEx_AmberReactor_Bay";
        Destroy(core.GetComponent<Collider>());
        core.transform.SetParent(transform);
        core.transform.position = new Vector3(-17.8f, -8.0f, 0.65f);
        core.transform.localScale = new Vector3(1.85f, 3.7f, 1.85f);
        core.GetComponent<Renderer>().material = JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.55f, 0.06f), 2.2f);

        for (int r = 0; 5 > r; r++)
        {
            GameObject ring = MakeBlock($"ReactorRing_{r}", new Vector3(-17.8f, -11.2f + r * 1.6f, 0.65f), new Vector3(2.45f, 0.24f, 2.45f), steelMat);
            Destroy(ring.GetComponent<Collider>());
        }
        MakeBlock("Solaris_Console_Desk", new Vector3(-14.6f, -11.45f, 0.65f), new Vector3(1.2f, 1.1f, 0.8f), steelMat);

        MakeBlock("Cable_Main_Top", new Vector3(-2.0f, -4.45f, 1.15f), new Vector3(31.0f, 0.16f, 0.16f), steelMat);
        MakeBlock("Cable_Main_Glow", new Vector3(-2.0f, -4.68f, 1.22f), new Vector3(31.0f, 0.11f, 0.11f),
            JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.52f, 0.06f), 1.6f));

        MakeBlock("SectorZero_FloorHatch", new Vector3(-13.6f, 0.06f, 0.98f), new Vector3(2.8f, 0.18f, 1.45f),
            JanusVisualPolisher.CreateGlowMat(new Color(0.95f, 0.52f, 0.08f), 1.6f));
        MakeBlock("SectorZero_IceBlockade", new Vector3(-13.6f, 0.68f, 0.98f), new Vector3(2.9f, 1.25f, 1.5f),
            new Material(lit) { color = new Color(0.45f, 0.78f, 0.95f) });
    }

    private void BuildWindowsAndFurniture(Material steelMat)
    {
        MakeBlock("Small_Heater_Unit", new Vector3(-10.8f, 0.65f, 0.98f), new Vector3(1.1f, 1.3f, 0.85f), steelMat);
        GameObject heaterGlow = MakeBlock("Heater_FireGlow", new Vector3(-10.8f, 0.55f, 0.52f), new Vector3(0.65f, 0.45f, 0.06f),
            JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.45f, 0.05f), 2.2f));
        Destroy(heaterGlow.GetComponent<Collider>());

        for (int b = 0; 3 > b; b++)
            MakeBlock($"Crew_Bunk_{b}", new Vector3(-8.2f + b * 2.3f, 0.38f, 0.98f), new Vector3(1.9f, 0.75f, 0.85f), steelMat);

        var winMod = gameObject.AddComponent<ShelterWindowsHazardModule>();
        for (int w = 0; 3 > w; w++)
        {
            GameObject win = MakeBlock($"Blizzard_Window_{w}", new Vector3(-12.5f + w * 4.0f, 5.85f, 1.68f), new Vector3(2.8f, 1.65f, 0.08f), steelMat);
            Destroy(win.GetComponent<Collider>());
            winMod.RegisterWindowRenderer(w, win.GetComponent<Renderer>());
        }
    }
    private void ArrangeAllStationsOnFloors()
    {
        var trader = FindFirstObjectByType<PolarTraderStation>();
        if (trader != null) { trader.gameObject.SetActive(true); trader.transform.position = new Vector3(12.2f, 0.90f, 0.65f); }
        var chest = FindFirstObjectByType<ShelterChestStation>();
        if (chest != null) { chest.gameObject.SetActive(true); chest.transform.position = new Vector3(4.5f, 0.45f, 0.75f); }

        // Стол с объёмной голокартой «Янус» строго перед мейнфреймом «ЯНУС-ПРАЙМ» на Y = -8.0!
        var janus = FindFirstObjectByType<JanusTacticalUI>();
        if (janus != null) { janus.gameObject.SetActive(true); janus.transform.position = new Vector3(0.0f, -7.52f, 0.42f); }

        var wb = FindFirstObjectByType<WorkbenchCore>();
        if (wb != null) { wb.gameObject.SetActive(true); wb.transform.position = new Vector3(-2.5f, -3.45f, 0.75f); }

        ActivateAndPlace("Hydroponics_UpperWing", new Vector3(-8.5f, -3.35f, 0.75f));
        ActivateAndPlace("MedBay_UpperWing", new Vector3(11.5f, -3.45f, 0.75f));
        ActivateAndPlace("Broken_CryoLocker", new Vector3(12.5f, -7.25f, 0.75f));

        foreach (var inter in FindObjectsByType<ShelterInteractable>(FindObjectsSortMode.None))
        {
            if (inter.gameObject.name.Contains("Exit") || inter.gameObject.name.Contains("Airlock") || inter.gameObject.name.Contains("Door"))
            { inter.gameObject.SetActive(true); inter.transform.position = new Vector3(13.8f, 4.9f, 0.65f); }
        }

        AddPointLight("Light_Top", new Vector3(-2.0f, 6.2f, -1.2f), new Color(0.55f, 0.78f, 1f), 22f, 2.7f);
        AddPointLight("Light_Ground", new Vector3(-5.5f, 2.2f, -1.2f), new Color(1f, 0.68f, 0.25f), 22f, 2.8f);
        AddPointLight("Light_Sub1", new Vector3(2.0f, -1.5f, -1.2f), new Color(0.55f, 0.85f, 1f), 22f, 2.7f);
        AddPointLight("Light_Sub2_Janus", new Vector3(0.0f, -5.5f, -1.2f), new Color(0.25f, 0.85f, 1f), 22f, 2.9f);
        AddPointLight("Light_ReactorBay", new Vector3(-16.5f, -8.5f, -1.2f), new Color(1f, 0.58f, 0.12f), 20f, 3.6f);
    }

    private void ActivateAndPlace(string objName, Vector3 pos)
    {
        foreach (var tr in Resources.FindObjectsOfTypeAll<Transform>())
            if (tr.name == objName && tr.gameObject.scene.IsValid()) { tr.gameObject.SetActive(true); tr.position = pos; break; }
    }

    private void AddPointLight(string lightName, Vector3 pos, Color col, float range, float intensity)
    {
        GameObject lgo = new GameObject(lightName); lgo.transform.SetParent(transform); lgo.transform.position = pos;
        Light l = lgo.AddComponent<Light>(); l.type = LightType.Point; l.color = col; l.range = range; l.intensity = intensity;
    }

    private GameObject MakeBlock(string objName, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = objName; go.transform.SetParent(transform); go.transform.position = pos; go.transform.localScale = scale;
        go.GetComponent<Renderer>().material = mat;
        return go;
    }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        if (hero == null || ShelterChestStation.IsOpen || WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen) return;

        if (2.2f > Mathf.Abs(hero.transform.position.y) && -3.0f > hero.transform.position.x && hero.transform.position.x > -9.2f && Input.GetKeyDown(KeyCode.E))
        {
            if (lastRestDay == ShelterState.Day) { toastMsg = "🛏️ Отряд уже отдыхал в кубрике сегодня."; toastTimer = 2.5f; }
            else
            {
                lastRestDay = ShelterState.Day;
                SquadAndThreatState.SquadMorale = Mathf.Min(100f, SquadAndThreatState.SquadMorale + 12f);
                ShelterCrisisAndDictaphoneHUD.AddEntry("💭 СОН У ОБОГРЕВАТЕЛЯ",
                    "Спал урывками. В ушах до сих пор стоит странный высокочастотный писк… P.S. Иней у люка за печкой тает неровными полосами.", "", new Color(1f, 0.76f, 0.28f));
                toastMsg = "🛏️ Смена отдохнула в кубрике (+12% морали). Проверьте диктофон!";
                toastTimer = 3.2f;
            }
        }
    }

    void OnGUI()
    {
        if (hero == null || Camera.main == null) return;
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        if (2.2f > Mathf.Abs(hero.transform.position.y) && -3.0f > hero.transform.position.x && hero.transform.position.x > -9.2f)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(new Vector3(-6.0f, 1.35f, 0.98f));
            if (sp.z > 0f)
            {
                Rect r = new Rect(Mathf.Clamp(sp.x - 185f, 14f, Screen.width - 384f), Screen.height - sp.y - 16f, 370f, 28f);
                GUI.color = new Color(0.32f, 0.20f, 0.06f, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
                GUI.Label(r, "🛏️ ЖИЛОЙ КУБРИК — ОТДЫХ ОТРЯДА [E]", st);
            }
        }

        if (toastTimer > 0f)
        {
            Rect tr = new Rect(Screen.width * 0.5f - 290f, 40f, 580f, 32f);
            GUI.color = new Color(0.08f, 0.42f, 0.28f, 0.99f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(tr, toastMsg, st);
        }
    }
}

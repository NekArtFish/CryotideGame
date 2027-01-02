using UnityEngine;

/// <summary>
/// Комплекс AURORA SITE 7: единые перекрытия с проёмами, синхронизация лестниц, интерактивы и кубрик.
/// </summary>
public class ShelterComplexExpander : MonoBehaviour
{
    public const float FloorH = 4.0f;
    public static bool SectorZeroOpened { get; set; }

    private Transform hero;
    private int lastRestDay = -1;
    private string toastMsg = "";
    private float toastTimer;
    private GUIStyle cachedLabelStyle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSectorZero() => SectorZeroOpened = false;

    public static void GetShortestStairEndpoints(float fromY, float toY, float heroX, float finalTargetX, out float entryX, out float exitX)
    {
        ShelterLayoutConfig.ResolveStairEndpoints(fromY, toY, heroX, finalTargetX, out entryX, out exitX);
    }

    void Start()
    {
        var mover = FindFirstObjectByType<ShelterPlayerMover>();
        if (mover != null) hero = mover.transform;

        bool alreadyBaked = GameObject.Find("Aurora_Station_Baked") != null;
        if (!alreadyBaked) HideLegacyShell();

        BuildMilitaryBunkerAndStation(alreadyBaked);
        Invoke(nameof(ArrangeAllStationsOnFloors), 0.15f);
    }

    private void HideLegacyShell()
    {
        foreach (var rend in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (rend.transform.IsChildOf(transform) || rend.GetComponentInParent<ShelterPlayerMover>() != null) continue;
            if (rend.GetComponentInParent<PolarTraderStation>() != null || rend.GetComponentInParent<WorkbenchCore>() != null ||
                rend.GetComponentInParent<ShelterChestStation>() != null || rend.GetComponentInParent<JanusTacticalUI>() != null) continue;
            rend.gameObject.SetActive(false);
        }
    }

    private void BuildMilitaryBunkerAndStation(bool alreadyBaked)
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material steelMat = new Material(lit) { color = new Color(0.20f, 0.25f, 0.31f) };
        steelMat.SetFloat("_Metallic", 0.68f);

        if (!alreadyBaked)
        {
            Material snowMat = new Material(lit) { color = new Color(0.76f, 0.86f, 0.94f) };
            MakeBlock("Glacier_Snow_Left", new Vector3(-26.5f, -0.45f, 0.5f), new Vector3(14.0f, 0.9f, 6.0f), snowMat);
            MakeBlock("Glacier_Snow_Right", new Vector3(24.0f, -0.45f, 0.5f), new Vector3(16.0f, 0.9f, 6.0f), snowMat);

            ShelterLeftWingCutawayBuilder.BuildLeftHalfShowcase(transform, steelMat, lit);
            TwomFloorAndStairBuilder.BuildAllFloorsAndStairs(transform, ShelterLeftWingCutawayBuilder.SharedMaterials);
        }

        BuildSectorZeroHatchAndCables(steelMat, lit, alreadyBaked);
        RegisterBlizzardWindows(steelMat);
    }
    private void BuildSectorZeroHatchAndCables(Material steelMat, Shader lit, bool alreadyBaked)
    {
        if (GameObject.Find("Cable_Main_Top") == null)
        {
            MakeBlock("Cable_Main_Top", new Vector3(-2.0f, -4.45f, 1.15f), new Vector3(31.0f, 0.16f, 0.16f), steelMat);
            MakeBlock("Cable_Main_Glow", new Vector3(-2.0f, -4.68f, 1.22f), new Vector3(31.0f, 0.11f, 0.11f),
                JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.52f, 0.06f), 1.6f));
        }

        if (GameObject.Find("SectorZero_FloorHatch") == null)
        {
            Material armorHatchMat = new Material(lit) { color = new Color(0.08f, 0.10f, 0.13f) };
            armorHatchMat.SetFloat("_Metallic", 0.86f);
            armorHatchMat.SetFloat("_Smoothness", 0.42f);
            GameObject hatchPlate = MakeBlock("SectorZero_FloorHatch", new Vector3(-14.5f, 0.045f, 0.98f), new Vector3(2.85f, 0.09f, 1.38f), armorHatchMat);
            GameObject hatchTrim = MakeBlock("SectorZero_HatchTrim", new Vector3(0f, 0.15f, -0.49f), new Vector3(0.96f, 0.22f, 0.03f),
                JanusVisualPolisher.CreateGlowMat(new Color(0.96f, 0.52f, 0.08f), 1.15f));
            hatchTrim.transform.SetParent(hatchPlate.transform, false);
            Destroy(hatchTrim.GetComponent<Collider>());
        }

        if (!alreadyBaked && GameObject.Find("SectorZero_RubblePile") == null)
            SectorZeroRubbleBuilder.Build(transform, steelMat, lit);
    }

    private void RegisterBlizzardWindows(Material steelMat)
    {
        var winMod = gameObject.GetComponent<ShelterWindowsHazardModule>() ?? gameObject.AddComponent<ShelterWindowsHazardModule>();
        for (int w = 0; w < 3; w++)
        {
            GameObject win = MakeBlock($"Blizzard_Window_{w}", new Vector3(-12.5f + w * 4.0f, 5.85f, 1.68f), new Vector3(2.8f, 1.65f, 0.08f), steelMat);
            Destroy(win.GetComponent<Collider>());
            Renderer wr = win.GetComponent<Renderer>();
            wr.enabled = false;
            winMod.RegisterWindowRenderer(w, wr);
        }
    }

    private void ArrangeAllStationsOnFloors()
    {
        var trader = FindFirstObjectByType<PolarTraderStation>();
        if (trader != null) { trader.gameObject.SetActive(true); trader.transform.position = new Vector3(12.2f, 0.90f, 0.65f); }
        var chest = FindFirstObjectByType<ShelterChestStation>();
        if (chest != null) { chest.gameObject.SetActive(true); chest.transform.position = new Vector3(2.2f, 0.45f, 0.75f); }

        var janus = FindFirstObjectByType<JanusTacticalUI>();
        if (janus != null) { janus.gameObject.SetActive(true); janus.transform.position = new Vector3(0.0f, -7.52f, 0.42f); }

        var wb = FindFirstObjectByType<WorkbenchCore>();
        if (wb != null) { wb.gameObject.SetActive(true); wb.transform.position = new Vector3(-2.5f, -3.52f, 0.75f); }

        ActivateAndPlace("Hydroponics_UpperWing", new Vector3(-8.5f, -3.98f, 0.75f));
        ActivateAndPlace("MedBay_UpperWing", new Vector3(11.5f, -3.98f, 0.75f));
        ActivateAndPlace("Broken_CryoLocker", new Vector3(12.5f, -7.98f, 0.75f));

        foreach (var inter in FindObjectsByType<ShelterInteractable>(FindObjectsSortMode.None))
        {
            if (inter.gameObject.name.Contains("Exit") || inter.gameObject.name.Contains("Airlock") || inter.gameObject.name.Contains("Door"))
            { inter.gameObject.SetActive(true); inter.transform.position = new Vector3(13.8f, 4.9f, 0.65f); }
        }
    }
    private void ActivateAndPlace(string objName, Vector3 pos)
    {
        foreach (var tr in Resources.FindObjectsOfTypeAll<Transform>())
            if (tr.name == objName && tr.gameObject.scene.IsValid()) { tr.gameObject.SetActive(true); tr.position = pos; break; }
    }

    private GameObject MakeBlock(string objName, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = objName; go.transform.SetParent(transform); go.transform.position = pos; go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    private void TriggerBunkRest()
    {
        if (lastRestDay == ShelterState.Day) { toastMsg = "🛏️ Отряд уже отдыхал в кубрике сегодня."; toastTimer = 2.5f; }
        else
        {
            lastRestDay = ShelterState.Day;
            SquadAndThreatState.SquadMorale = Mathf.Min(100f, SquadAndThreatState.SquadMorale + 12f);
            SectorZeroBreachModule.DiscoverRubbleClue(
                "Спал на крайней койке у тёплой стены. Из-под строительного завала в глухом левом углу тянет сухим теплом и слышен низкий гул… Нужно разобрать этот завал!");
            toastMsg = "🛏️ Смена отдохнула (+12% морали). Появилась зацепка в глухом левом углу!";
            toastTimer = 3.4f;
        }
    }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        if (hero == null || ShelterChestStation.IsOpen || WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen) return;

        bool nearBunks = 2.2f > Mathf.Abs(hero.transform.position.y) && -0.4f > hero.transform.position.x && hero.transform.position.x > -7.8f;
        if (nearBunks && Input.GetKeyDown(KeyCode.E)) TriggerBunkRest();
    }

    void OnGUI()
    {
        if (hero == null || Camera.main == null || JanusTacticalUI.IsOpen) return;
        if (cachedLabelStyle == null)
        {
            cachedLabelStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            cachedLabelStyle.normal.textColor = Color.white;
        }
        bool nearBunks = 2.2f > Mathf.Abs(hero.transform.position.y) && -0.4f > hero.transform.position.x && hero.transform.position.x > -7.8f;
        if (CryotideVisorIcon.Draw(
        new Vector3(-4.1f, 2.15f, 0.98f),
        "🛏",
        "ЖИЛОЙ КУБРИК",
        lastRestDay == ShelterState.Day ? "Смена уже отдыхала сегодня" : "Отдых отряда (+12% морали)",
        false,
        nearBunks))
        {
            if (nearBunks) TriggerBunkRest();
            else { toastMsg = "🚶 Подойдите ближе к койкам в кубрике."; toastTimer = 2.2f; }
        }
        if (toastTimer > 0f)
        {
            Rect tr = new Rect(Screen.width * 0.5f - 290f, 40f, 580f, 32f);
            GUI.color = new Color(0.08f, 0.42f, 0.28f, 0.99f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(tr, toastMsg, cachedLabelStyle);
        }
    }
}

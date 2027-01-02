using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Тактический голографический стол «Янус»: правая панель миссии, слои и нижняя док-панель.
/// </summary>
public class JanusTacticalUI : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    private static Rect lastRightPanelRect;
    private static Rect lastBottomDockRect;

    private Transform hero;
    private ShelterCameraRig camRig;
    private JanusHoloTable holoTable;
    private bool openedFromFieldUnit;
    private int selectedSector;

    private GUIStyle titleStyle, subStyle, bodyStyle, labelBold, slotStyle, btnPrimaryStyle, btnDockStyle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetJanus()
    {
        IsOpen = false;
        lastRightPanelRect = Rect.zero;
        lastBottomDockRect = Rect.zero;
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoAttachToShelterTable()
    {
        if (FindFirstObjectByType<JanusTacticalUI>() != null) return;
        foreach (var go in FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (go.name.Contains("Janus") && (go.name.Contains("Table") || go.name.Contains("Holo") || go.name.Contains("Console")))
            {
                go.AddComponent<JanusTacticalUI>();
                return;
            }
        }
    }

    public static bool IsPointerOverUI()
    {
        if (!IsOpen) return false;
        Vector2 guiMouse = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
        return lastRightPanelRect.Contains(guiMouse) || lastBottomDockRect.Contains(guiMouse);
    }

    void Start()
    {
        IsOpen = false;
        ResolveActiveHero();
        camRig = FindFirstObjectByType<ShelterCameraRig>();
        EnsureHoloTable();
    }

    private void ResolveActiveHero()
    {
        var movers = FindObjectsByType<ShelterPlayerMover>(FindObjectsSortMode.None);
        for (int i = 0; i < movers.Length; i++)
            if (movers[i] != null && movers[i].enabled && movers[i].gameObject.activeInHierarchy) { hero = movers[i].transform; return; }
        var loco = FindFirstObjectByType<HeroLocomotion25D>();
        if (loco != null) hero = loco.transform;
    }


    private void EnsureHoloTable()
    {
        if (holoTable != null) return;
        holoTable = GetComponent<JanusHoloTable>() ?? FindFirstObjectByType<JanusHoloTable>(FindObjectsInactive.Include);
        if (holoTable == null) holoTable = gameObject.AddComponent<JanusHoloTable>();
        holoTable.OnNodeClicked += idx => selectedSector = idx;
    }

    public void OpenTable(bool isFieldUnit = false)
    {
        IsOpen = true;
        openedFromFieldUnit = isFieldUnit;
        EnsureHoloTable();

        Vector3 basePos = isFieldUnit ? new Vector3(3.5f, 4.45f, 1.15f) : transform.position;
        Vector3 holoCenter = basePos + new Vector3(0f, isFieldUnit ? 0.95f : 1.10f, isFieldUnit ? -0.35f : 0f);

        holoTable.SetAnchor(holoCenter);
        holoTable.SelectNode(selectedSector);
        holoTable.SetVisible(true);

        if (camRig == null) camRig = FindFirstObjectByType<ShelterCameraRig>();
        if (camRig != null)
            camRig.FocusOnTable(holoCenter + new Vector3(0f, 1.25f, -2.55f), holoCenter + new Vector3(0f, -0.15f, 0f));
    }

    public void CloseTable()
    {
        IsOpen = false;
        openedFromFieldUnit = false;
        lastRightPanelRect = Rect.zero;
        lastBottomDockRect = Rect.zero;
        if (holoTable != null) holoTable.SetVisible(false);
        if (camRig != null) camRig.ClearTableFocus();
    }

    public void SyncOpenedExternally(JanusHoloTable table)
    {
        holoTable = table;
        IsOpen = true;
        openedFromFieldUnit = table.HoloCenterWorld.y > 0f;
    }

        void Update()
    {
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape)) { CloseTable(); return; }

        // Находим ближайшего к столу бойца отряда на базе
        var movers = FindObjectsByType<ShelterPlayerMover>(FindObjectsSortMode.None);
        float bestDist = 999f;
        for (int i = 0; i < movers.Length; i++)
        {
            if (movers[i] == null || !movers[i].gameObject.activeInHierarchy) continue;
            float d = Vector3.Distance(movers[i].transform.position, transform.position);
            if (d < bestDist) { bestDist = d; hero = movers[i].transform; }
        }

        if (hero == null || ShelterChestStation.IsOpen || WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen) return;

        if (!IsOpen && bestDist < 2.6f && Input.GetKeyDown(KeyCode.E))
            OpenTable(false);
    }


    private void InitStyles()
    {
        if (titleStyle != null) return;
        titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        titleStyle.normal.textColor = new Color(0.94f, 0.98f, 1f);
        subStyle = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        subStyle.normal.textColor = new Color(0.45f, 0.78f, 0.95f);
        bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, wordWrap = true, alignment = TextAnchor.UpperLeft };
        bodyStyle.normal.textColor = new Color(0.76f, 0.84f, 0.90f);
        labelBold = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        labelBold.normal.textColor = Color.white;
        slotStyle = new GUIStyle(GUI.skin.label) { fontSize = 9, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        slotStyle.normal.textColor = new Color(0.82f, 0.94f, 1f);
        btnPrimaryStyle = new GUIStyle(GUI.skin.button) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        btnPrimaryStyle.normal.textColor = Color.white;
        btnDockStyle = new GUIStyle(GUI.skin.button) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        btnDockStyle.normal.textColor = new Color(0.88f, 0.96f, 1f);
    }

    void OnGUI()
    {
        if (Camera.main == null) return;
        InitStyles();
        GUI.depth = -30;

        if (!IsOpen && hero != null)
        {
            bool inRange = 2.5f > Vector3.Distance(hero.position, transform.position);
            if (CryotideVisorIcon.Draw(transform.position + Vector3.up * 1.15f, "radio", "ТАКТИЧЕСКИЙ СТОЛ «ЯНУС»", "Открыть голографическую карту сектора", inRange, inRange) && inRange)
                OpenTable(false);
        }

        if (!IsOpen) return;
        Cursor.visible = true; Cursor.lockState = CursorLockMode.None;

        var node = JanusHoloTable.Nodes[selectedSector];
        bool scanned = FrostpunkReconModule.SectorScanned[selectedSector];

        float rw = Mathf.Clamp(Screen.width * 0.23f, 290f, 355f);
        float rh = Screen.height - 96f;
        lastRightPanelRect = new Rect(Screen.width - rw - 16f, 16f, rw, rh);
        DrawPanelBg(lastRightPanelRect, new Color(0.03f, 0.05f, 0.09f, 0.93f), new Color(0.16f, 0.52f, 0.76f, 0.65f));

        float px = lastRightPanelRect.x + 16f, pw = rw - 32f, cy = lastRightPanelRect.y + 14f;
        string systemTag = openedFromFieldUnit ? "ПУЛЬТ «ЯНУС-М1»" : (JanusPrimeMainframeModule.IsPrimeOnline ? "МЕЙНФРЕЙМ «ЯНУС-ПРАЙМ»" : "СТОЛ «ЯНУС»");
        GUI.Label(new Rect(px, cy, pw, 16f), systemTag, subStyle);
        cy += 20f;

        float tabW = (pw - 8f) / 3f;
        for (int i = 0; 3 > i; i++)
        {
            Rect tr = new Rect(px + i * (tabW + 4f), cy, tabW, 24f);
            GUI.color = selectedSector == i ? new Color(0.95f, 0.55f, 0.08f, 1f) : new Color(0.08f, 0.14f, 0.22f, 1f);
            GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            if (GUI.Button(tr, JanusHoloTable.Nodes[i].Name, slotStyle))
            {
                selectedSector = i;
                if (holoTable != null) holoTable.SelectNode(i);
            }
        }
        cy += 34f;

        GUI.Label(new Rect(px, cy, pw * 0.65f, 22f), node.Name, titleStyle);
        subStyle.alignment = TextAnchor.MiddleRight;
        GUI.Label(new Rect(px + pw * 0.55f, cy + 2f, pw * 0.45f, 18f), node.Coords, subStyle);
        subStyle.alignment = TextAnchor.MiddleLeft;
        cy += 20f;

        GUI.Label(new Rect(px, cy, pw, 16f), "EXPEDITION NODE", subStyle);
        cy += 22f;
        GUI.Label(new Rect(px, cy, pw, 62f), node.Description, bodyStyle);
        cy += 66f;

        Rect reconRect = new Rect(px, cy, pw, 36f);
        DrawPanelBg(reconRect, scanned ? new Color(0.06f, 0.22f, 0.30f, 0.9f) : new Color(0.14f, 0.10f, 0.08f, 0.9f),
            scanned ? new Color(0.20f, 0.85f, 1f, 0.7f) : new Color(0.95f, 0.52f, 0.12f, 0.7f));
        GUI.Label(new Rect(reconRect.x + 8f, reconRect.y + 4f, pw - 16f, 28f),
            scanned ? "РАЗВЕДАНО: патрули, камеры и лазы <=8 кг на карте." : "ТУМАН ВОЙНЫ: разведданных нет (вылазка вслепую).", slotStyle);
        cy += 46f;

        GUI.Label(new Rect(px, cy, pw, 16f), "EXPECTED LOOT", subStyle);
        cy += 20f;
        float sSize = (pw - 18f) / 4f;
        for (int s = 0; 4 > s; s++)
        {
            Rect sr = new Rect(px + s * (sSize + 6f), cy, sSize, sSize * 0.85f);
            DrawPanelBg(sr, new Color(0.07f, 0.11f, 0.17f, 1f), new Color(0.24f, 0.58f, 0.80f, 0.65f));
            string itemName = (node.ExpectedLoot != null && node.ExpectedLoot.Length > s) ? node.ExpectedLoot[s] : "---";
            GUI.Label(sr, itemName, slotStyle);
        }
        cy += sSize * 0.85f + 14f;

        GUI.Label(new Rect(px, cy, pw, 16f), "DANGER LEVEL", subStyle);
        cy += 20f;
        float segW = (pw - 64f) / 5f;
        for (int b = 0; 5 > b; b++)
        {
            Rect br = new Rect(px + b * (segW + 4f), cy, segW, 10f);
            GUI.color = (node.DangerBars > b) ? new Color(0.95f, 0.30f, 0.14f, 1f) : new Color(0.12f, 0.16f, 0.22f, 1f);
            GUI.DrawTexture(br, Texture2D.whiteTexture);
        }
        GUI.color = Color.white;
        labelBold.normal.textColor = node.DangerBars >= 4 ? new Color(1f, 0.36f, 0.18f) : new Color(1f, 0.72f, 0.20f);
        GUI.Label(new Rect(px + pw - 44f, cy - 4f, 44f, 18f), node.DangerBars >= 4 ? "HIGH" : (node.DangerBars == 3 ? "MED" : "LOW"), labelBold);
        labelBold.normal.textColor = Color.white;
        cy += 22f;

        GUI.Label(new Rect(px, cy, pw, 14f), "RADIATION RISK", subStyle);
        cy += 16f;
        GUI.Label(new Rect(px, cy, pw, 18f), $"☢  {node.RadiationRisk}", labelBold);
        cy += 24f;

        GUI.Label(new Rect(px, cy, pw, 14f), "PRESSURE / ENVIRONMENT", subStyle);
        cy += 16f;
        GUI.Label(new Rect(px, cy, pw, 18f), $"≈  {node.PressureHazard}", labelBold);

        Rect launchRect = new Rect(px, lastRightPanelRect.yMax - 52f, pw, 38f);
        GUI.color = new Color(0.14f, 0.56f, 0.84f, 1f); GUI.DrawTexture(launchRect, Texture2D.whiteTexture); GUI.color = Color.white;
        if (GUI.Button(launchRect, "PLAN EXPEDITION  →", btnPrimaryStyle))
        {
            CloseTable();
            SceneManager.LoadScene(node.SceneName);
        }
        lastBottomDockRect = new Rect(16f, Screen.height - 64f, Screen.width - 32f, 48f);
        DrawPanelBg(lastBottomDockRect, new Color(0.03f, 0.05f, 0.08f, 0.95f), new Color(0.16f, 0.50f, 0.72f, 0.55f));
        float dx = lastBottomDockRect.x + 14f, dy = lastBottomDockRect.y + 9f;
        string[] layerNames = { "[1] ТОПОГРАФИЯ", "[2] СВЯЗИ / УЛИКИ", "[3] ТАЛАССА / ФОН" };
        for (int l = 0; 3 > l; l++)
        {
            Rect lr = new Rect(dx + l * 146f, dy, 140f, 30f);
            bool active = holoTable != null && (int)holoTable.ActiveLayer == l;
            GUI.color = active ? new Color(0.14f, 0.52f, 0.78f, 1f) : new Color(0.08f, 0.12f, 0.18f, 1f);
            GUI.DrawTexture(lr, Texture2D.whiteTexture); GUI.color = Color.white;
            if (GUI.Button(lr, layerNames[l], btnDockStyle) && holoTable != null)
                holoTable.SetLayer((JanusHoloTable.HoloLayerMode)l);
        }
        float infoX = lastBottomDockRect.xMax - 390f;
        GUI.Label(new Rect(infoX, dy + 4f, 230f, 22f), $"❄ -28°C  |  {node.StormWindow}", subStyle);
        Rect escRect = new Rect(lastBottomDockRect.xMax - 150f, dy, 136f, 30f);
        GUI.color = new Color(0.16f, 0.18f, 0.22f, 1f); GUI.DrawTexture(escRect, Texture2D.whiteTexture); GUI.color = Color.white;
        if (GUI.Button(escRect, "ОТОЙТИ [ESC]", btnDockStyle)) CloseTable();
    }
    private static void DrawPanelBg(Rect r, Color bg, Color border)
    {
        GUI.color = border; GUI.DrawTexture(new Rect(r.x - 1f, r.y - 1f, r.width + 2f, r.height + 2f), Texture2D.whiteTexture);
        GUI.color = bg; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Модуль тактического интерфейса стола «Янус»: клик прямо по 3D-меткам на карте + кинематографичный рендер стола.
/// </summary>
[RequireComponent(typeof(JanusHoloTable))]
public class JanusTacticalUI : MonoBehaviour
{
    public bool IsOpen { get; private set; }

    private JanusHoloTable holoTable;
    private JanusVisualPolisher polisher;
    private int selectedNode = 0;
    private int activeTab = 1;

    void Awake()
    {
        holoTable = GetComponent<JanusHoloTable>();
        polisher = GetComponent<JanusVisualPolisher>() ?? gameObject.AddComponent<JanusVisualPolisher>();
        holoTable.OnNodeClicked += idx => selectedNode = idx;
    }

    public void OpenTable()
    {
        IsOpen = true;
        ShelterInteractable.IsReadingArchive = true;
        holoTable.SetVisible(true);
        holoTable.SelectNode(selectedNode);
        polisher.ApplyCinematicLook(holoTable.HoloCenterWorld);

        var mover = FindFirstObjectByType<ShelterPlayerMover>();
        Vector3 holoCenter = holoTable.HoloCenterWorld;

        if (mover != null)
        {
            Vector3 standPos = new Vector3(transform.position.x - 1.35f, mover.transform.position.y, transform.position.z - 0.1f);
            mover.transform.position = standPos;
            mover.transform.rotation = Quaternion.LookRotation(new Vector3(holoCenter.x - standPos.x, 0f, holoCenter.z - standPos.z));
        }

        if (Camera.main != null)
        {
            var rig = Camera.main.GetComponent<ShelterCameraRig>();
            if (rig != null)
            {
                Vector3 camPos = new Vector3(transform.position.x - 1.25f, transform.position.y + 1.65f, transform.position.z - 1.75f);
                rig.FocusOnTable(camPos, holoCenter + Vector3.right * 0.25f);
            }
        }
    }

    public void CloseTable()
    {
        IsOpen = false;
        ShelterInteractable.IsReadingArchive = false;
        holoTable.SetVisible(false);
        polisher.HideCinematicLook();

        if (Camera.main != null)
        {
            var rig = Camera.main.GetComponent<ShelterCameraRig>();
            if (rig != null) rig.ClearTableFocus();
        }
    }

    void Update()
    {
        if (!IsOpen) return;

        if (Input.GetKeyDown(KeyCode.Escape)) { CloseTable(); return; }
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            selectedNode = (selectedNode + 1) % JanusHoloTable.Nodes.Length;
            holoTable.SelectNode(selectedNode);
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            selectedNode = (selectedNode - 1 + JanusHoloTable.Nodes.Length) % JanusHoloTable.Nodes.Length;
            holoTable.SelectNode(selectedNode);
        }
    }

    void OnGUI()
    {
        if (!IsOpen) return;

        GUI.depth = 1;
        float sw = Screen.width;
        float sh = Screen.height;

        GUIStyle panelStyle = new GUIStyle(GUI.skin.box) { fontSize = 11, fontStyle = FontStyle.Bold, wordWrap = true, alignment = TextAnchor.UpperLeft };
        panelStyle.normal.textColor = new Color(0.88f, 0.96f, 1f);

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold };
        titleStyle.normal.textColor = Color.white;

        GUI.color = new Color(0.03f, 0.08f, 0.14f, 0.94f);
        GUI.Box(new Rect(14, 48, 255, 50), "");
        GUI.color = Color.cyan;
        GUI.Label(new Rect(24, 52, 240, 22), "AURORA SITE 7 // JANUS", titleStyle);
        GUI.color = Color.white;
        GUI.Label(new Rect(24, 72, 240, 20), "КЛИКНИТЕ ПО МАЯКУ НА 3D-КАРТЕ");

        var node = JanusHoloTable.Nodes[selectedNode];
        float cardW = Mathf.Clamp(sw * 0.27f, 250f, 320f);
        float cardX = sw - cardW - 14f;
        float botH = 44f;
        float cardH = sh - 48f - botH - 14f;

        GUI.color = new Color(0.04f, 0.09f, 0.15f, 0.96f);
        GUI.Box(new Rect(cardX, 48, cardW, cardH), "");

        GUI.color = new Color(1f, 0.65f, 0.1f);
        GUI.Label(new Rect(cardX + 12, 54, cardW - 24, 24), $"◈ {node.Name}", titleStyle);
        GUI.color = new Color(0.6f, 0.85f, 1f);
        GUI.Label(new Rect(cardX + 12, 76, cardW - 24, 18), $"{node.Coords} | ⏳ {node.StormWindow}");
        GUI.Label(new Rect(cardX + 12, 98, cardW - 24, 58), node.Description, panelStyle);

        GUI.color = Color.cyan;
        GUI.Label(new Rect(cardX + 12, 160, cardW - 24, 18), "ОЖИДАЕМАЯ ДОБЫЧА:");
        float slotW = (cardW - 36f) / 4f;
        GUI.color = new Color(0.12f, 0.34f, 0.46f);
        GUI.Box(new Rect(cardX + 12, 180, slotW, 34), "⚙️\nЛОМ");
        GUI.Box(new Rect(cardX + 16 + slotW, 180, slotW, 34), "🔋\nТОК");
        GUI.Box(new Rect(cardX + 20 + slotW * 2f, 180, slotW, 34), "🏹\nСХЕМА");
        GUI.Box(new Rect(cardX + 24 + slotW * 3f, 180, slotW, 34), "💊\nМЕД");

        GUI.color = Color.white;
        GUI.Label(new Rect(cardX + 12, 220, 180, 18), "УРОВЕНЬ УГРОЗЫ:");
        float barW = (cardW - 40f) / 5f;
        for (int b = 0; 5 > b; b++)
        {
            GUI.color = (node.DangerBars > b) ? new Color(1f, 0.25f, 0.1f) : new Color(0.18f, 0.22f, 0.28f);
            GUI.Box(new Rect(cardX + 12 + b * (barW + 4f), 240, barW, 10), "");
        }

        GUI.color = new Color(1f, 0.82f, 0.25f);
        GUI.Label(new Rect(cardX + 12, 256, cardW - 24, 18), $"☢ РАДИАЦИЯ: {node.RadiationRisk}");
        GUI.color = new Color(0.45f, 0.88f, 1f);
        GUI.Label(new Rect(cardX + 12, 274, cardW - 24, 18), $"🌊 СРЕДА: {node.PressureHazard}");

        GUI.color = new Color(1f, 0.55f, 0.08f);
        if (GUI.Button(new Rect(cardX + 12, 48 + cardH - 40f, cardW - 24, 32), "⚡ НАЧАТЬ ВЫЛАЗКУ В СЕКТОР →"))
        {
            CloseTable();
            SceneManager.LoadScene(node.SceneName);
        }

        float botY = sh - botH - 8f;
        GUI.color = new Color(0.03f, 0.08f, 0.14f, 0.96f);
        GUI.Box(new Rect(14, botY, sw - 28, botH), "");

        GUI.color = Color.white;
        GUI.Box(new Rect(22, botY + 5, 102, 34), "👤 КИРА [OK]");
        GUI.Box(new Rect(130, botY + 5, 102, 34), "👤 КАЙ [ШТАБ]");

        string[] tabs = { "INTEL", "MAP", "GEAR", "SQUAD" };
        float tabW = 58f;
        float tabsStart = sw * 0.5f - (tabs.Length * (tabW + 4f)) * 0.5f;
        for (int t = 0; tabs.Length > t; t++)
        {
            GUI.color = (activeTab == t) ? new Color(0.2f, 0.78f, 0.98f) : new Color(0.1f, 0.2f, 0.28f);
            if (GUI.Button(new Rect(tabsStart + t * (tabW + 4f), botY + 6, tabW, 32), tabs[t]))
                activeTab = t;
        }

        GUI.color = new Color(0.75f, 0.94f, 1f);
        GUI.Label(new Rect(sw - 195, botY + 4, 185, 36), "❄ -28°C | 32 km/h\n🕒 04:17 | [ESC] ВЫХОД");
    }
}

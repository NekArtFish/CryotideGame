using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Модуль тактического интерфейса стола «Янус»: портреты 4 классов в нижней панели и адаптивная вёрстка.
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
            Vector3 standPos = new Vector3(transform.position.x - 1.38f, mover.transform.position.y, transform.position.z - 0.1f);
            mover.transform.position = standPos;
            mover.transform.rotation = Quaternion.LookRotation(new Vector3(holoCenter.x - standPos.x, 0f, holoCenter.z - standPos.z));
        }

        if (Camera.main != null && Camera.main.TryGetComponent<ShelterCameraRig>(out var rig))
            rig.FocusOnTable(new Vector3(transform.position.x - 1.25f, transform.position.y + 1.55f, transform.position.z - 1.72f), holoCenter + Vector3.right * 0.28f);
    }

    public void CloseTable()
    {
        IsOpen = false;
        ShelterInteractable.IsReadingArchive = false;
        holoTable.SetVisible(false);
        polisher.HideCinematicLook();
        if (Camera.main != null && Camera.main.TryGetComponent<ShelterCameraRig>(out var rig)) rig.ClearTableFocus();
    }

    void Update()
    {
        if (!IsOpen) return;
        if (Input.GetKeyDown(KeyCode.Escape)) { CloseTable(); return; }
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) { selectedNode = (selectedNode + 1) % JanusHoloTable.Nodes.Length; holoTable.SelectNode(selectedNode); }
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) { selectedNode = (selectedNode - 1 + JanusHoloTable.Nodes.Length) % JanusHoloTable.Nodes.Length; holoTable.SelectNode(selectedNode); }
    }
    void OnGUI()
    {
        if (!IsOpen) return;

        GUI.depth = -10;
        float sw = Screen.width, sh = Screen.height;

        GUIStyle titleSt = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold };
        titleSt.normal.textColor = Color.white;
        GUIStyle textSt = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, wordWrap = true };
        textSt.normal.textColor = new Color(0.84f, 0.94f, 1f);

        DrawSolidBox(new Rect(14, 14, 275, 48), new Color(0.04f, 0.09f, 0.14f, 0.96f), new Color(0.18f, 0.72f, 0.92f));
        GUI.Label(new Rect(24, 17, 255, 22), "AURORA SITE 7 // JANUS", titleSt);
        GUI.Label(new Rect(24, 37, 255, 20), "КЛИКНИТЕ ПО МАЯКУ НА 3D-КАРТЕ", textSt);

        var node = JanusHoloTable.Nodes[selectedNode];
        float cardW = Mathf.Clamp(sw * 0.25f, 260f, 340f);
        float cardX = sw - cardW - 14f;
        float botH = 46f;
        float cardH = Mathf.Max(290f, sh - 14f - botH - 12f);

        DrawSolidBox(new Rect(cardX, 14, cardW, cardH), new Color(0.05f, 0.09f, 0.14f, 0.97f), new Color(0.22f, 0.55f, 0.72f));
        titleSt.normal.textColor = new Color(1f, 0.68f, 0.16f);
        GUI.Label(new Rect(cardX + 12, 20, cardW - 24, 24), $"◈ {node.Name}", titleSt);
        GUI.Label(new Rect(cardX + 12, 44, cardW - 24, 20), $"{node.Coords} | ⏳ {node.StormWindow}", textSt);
        GUI.Label(new Rect(cardX + 12, 66, cardW - 24, 54), node.Description, textSt);

        float slotW = (cardW - 36f) / 4f;
        string[] icons = { "⚙\nЛОМ", "🔋\nТОК", "🏹\nСХЕМА", "💊\nМЕД" };
        for (int s = 0; 4 > s; s++)
        {
            Rect sr = new Rect(cardX + 12 + s * (slotW + 4f), 126, slotW, 38);
            DrawSolidBox(sr, new Color(0.10f, 0.22f, 0.30f, 0.98f), new Color(0.25f, 0.65f, 0.85f));
            GUI.Label(sr, icons[s], new GUIStyle(textSt) { alignment = TextAnchor.MiddleCenter });
        }

        GUI.Label(new Rect(cardX + 12, 170, cardW - 24, 18), "УРОВЕНЬ УГРОЗЫ:", textSt);
        float barW = (cardW - 40f) / 5f;
        for (int b = 0; 5 > b; b++)
        {
            GUI.color = (node.DangerBars > b) ? new Color(1f, 0.26f, 0.12f, 1f) : new Color(0.15f, 0.20f, 0.26f, 1f);
            GUI.DrawTexture(new Rect(cardX + 12 + b * (barW + 4f), 190, barW, 8), Texture2D.whiteTexture);
        }
        GUI.color = Color.white;

        GUI.Label(new Rect(cardX + 12, 204, cardW - 24, 18), $"☢ {node.RadiationRisk}", textSt);
        GUI.Label(new Rect(cardX + 12, 222, cardW - 24, 18), $"🌊 {node.PressureHazard}", textSt);

        Rect launchBtn = new Rect(cardX + 12, 14 + cardH - 42f, cardW - 24, 34);
        GUI.color = new Color(0.88f, 0.46f, 0.08f, 1f); GUI.DrawTexture(launchBtn, Texture2D.whiteTexture); GUI.color = Color.white;
        if (GUI.Button(launchBtn, "⚡ НАЧАТЬ ВЫЛАЗКУ →", new GUIStyle(titleSt) { fontSize = 13, alignment = TextAnchor.MiddleCenter }))
        { ExpeditionSectorProfile.SelectedNodeName = node.Name; CloseTable(); SceneManager.LoadScene(node.SceneName); }

        float botY = sh - botH - 8f;
        DrawSolidBox(new Rect(14, botY, sw - 28, botH), new Color(0.04f, 0.08f, 0.13f, 0.97f), new Color(0.18f, 0.45f, 0.62f));

        // 4 карточки оперативников с портретами
        float opW = 114f;
        GUIStyle opSt = new GUIStyle(textSt) { fontSize = 10, alignment = TextAnchor.MiddleLeft };
        for (int i = 0; CrewRosterState.Roster.Count > i; i++)
        {
            var op = CrewRosterState.Roster[i];
            bool isSel = (i == CrewRosterState.ActiveIndex);
            Rect or = new Rect(22 + i * (opW + 5f), botY + 5, opW, 36);
            DrawSolidBox(or, isSel ? new Color(0.14f, 0.50f, 0.72f, 1f) : new Color(0.08f, 0.14f, 0.20f, 1f), isSel ? Color.cyan : Color.gray);

            Texture2D av = OperativePortraitBank.GetPortrait(op.Id, op.SuitTint);
            if (av != null) GUI.DrawTexture(new Rect(or.x + 3f, or.y + 3f, 30f, 30f), av);
            if (GUI.Button(or, "", GUIStyle.none)) CrewRosterState.SelectOperative(i);
            GUI.Label(new Rect(or.x + 36f, or.y + 2f, or.width - 38f, 32f), $"{op.DisplayName}\n{op.MaxWeight:F0}кг/{op.BagSlots}яч", opSt);
        }

        string[] tabs = { "INTEL", "MAP", "GEAR", "SQUAD" };
        float tabW = 54f, tabsStart = Mathf.Max(505f, sw * 0.56f);
        for (int t = 0; tabs.Length > t; t++)
        {
            Rect tr = new Rect(tabsStart + t * (tabW + 4f), botY + 7, tabW, 32);
            GUI.color = (activeTab == t) ? new Color(0.16f, 0.68f, 0.90f, 1f) : new Color(0.09f, 0.18f, 0.26f, 1f);
            GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            if (GUI.Button(tr, tabs[t], new GUIStyle(textSt) { alignment = TextAnchor.MiddleCenter })) activeTab = t;
        }

        GUI.Label(new Rect(sw - 205, botY + 4, 190, 38), "❄ -28°C | 32 km/h\n🕒 04:17 | [ESC] ВЫХОД", new GUIStyle(textSt) { alignment = TextAnchor.MiddleRight });
    }

    private void DrawSolidBox(Rect r, Color bg, Color border)
    {
        GUI.color = border; GUI.DrawTexture(new Rect(r.x - 1, r.y - 1, r.width + 2, r.height + 2), Texture2D.whiteTexture);
        GUI.color = bg; GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}

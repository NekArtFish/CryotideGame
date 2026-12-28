using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Компактный тактический HUD базы в стиле Deus Ex: полоска-цель Циклона и свёрнутый диктофон под кнопкой чертежей.
/// </summary>
public class ShelterCrisisAndDictaphoneHUD : MonoBehaviour
{
    public struct VoiceLogEntry
    {
        public string Speaker;
        public string Message;
        public string LinkedSector;
        public Color TagColor;
    }

    public static readonly List<VoiceLogEntry> Logs = new List<VoiceLogEntry>(16);
    public static string BoostedLootSector { get; private set; } = "";
    public static int CycloneDeadlineDay = 5;

    private static readonly Color AmberGold = new Color(0.961f, 0.557f, 0.078f, 1f);
    private static readonly Color IceCyan = new Color(0.141f, 0.784f, 1.0f, 1f);

    private bool isExpanded = false;
    private int lastCheckedDay = -1;
    private bool hasUnread;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        Logs.Clear();
        BoostedLootSector = "";
        CycloneDeadlineDay = 5;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoSpawnOnBase()
    {
        if (Object.FindFirstObjectByType<ShelterPlayerMover>() == null) return;
        if (Object.FindFirstObjectByType<ShelterCrisisAndDictaphoneHUD>() != null) return;
        new GameObject("Shelter_CrisisAndDictaphone").AddComponent<ShelterCrisisAndDictaphoneHUD>();
    }

    public static void AddEntry(string speaker, string msg, string sector = "", Color? col = null)
    {
        if (Logs.Count >= 12) Logs.RemoveAt(0);
        Logs.Add(new VoiceLogEntry
        {
            Speaker = speaker,
            Message = msg,
            LinkedSector = sector,
            TagColor = col ?? IceCyan
        });
        if (!string.IsNullOrEmpty(sector)) BoostedLootSector = sector;
    }

    void Start()
    {
        if (Logs.Count == 0)
            AddEntry("КИРА", "Связь с центром оборвана. Нужно укрепить обшивку и заправить Талассу до Циклона.", "", IceCyan);
    }

    void Update()
    {
        if (lastCheckedDay != ShelterState.Day)
        {
            lastCheckedDay = ShelterState.Day;
            EvaluateCrewScouting();
            hasUnread = true;
        }
    }

    private void EvaluateCrewScouting()
    {
        if (35f > ShelterState.Thalassa)
            AddEntry("ЕЛЕНА (МЕДИК)", "По «Янусу» в ABYSSAL DOCK уцелела капсула Талассы (+25%), но давление высокое.",
                "ABYSSAL DOCK", new Color(0.22f, 0.95f, 0.65f));
        else if (12f > ExpeditionBagData.StoredScrapKg)
            AddEntry("КАЙ (ИНЖЕНЕР)", "На складе мало лома. Сканер «Януса» показал залежи титана в SECTOR B7.",
                "SECTOR B7", AmberGold);
        else if (!ExpeditionSectorProfile.Relay04NetworkRestored)
            AddEntry("КАЙ (ИНЖЕНЕР)", "Помехи на частоте. Запуск ядра в RELAY 04 усилит сканер и дух отряда.",
                "RELAY 04", IceCyan);
    }
    void OnGUI()
    {
        if (ShelterInteractable.IsReadingArchive || ShelterChestStation.IsOpen ||
            WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen) return;

        GUI.depth = -15;
        DrawCycloneBar();
        DrawCompactDictaphone();
    }

    private void DrawCycloneBar()
    {
        int daysLeft = Mathf.Max(0, CycloneDeadlineDay - ShelterState.Day);
        bool ready = ShelterState.Thalassa >= 75f && ShelterState.Hull >= 80f;
        Color accent = ready ? new Color(0.22f, 0.95f, 0.65f, 1f) : AmberGold;

        Rect r = new Rect(18f, 44f, 446f, 26f);
        GUI.color = new Color(accent.r, accent.g, accent.b, 0.45f);
        GUI.DrawTexture(new Rect(r.x - 1f, r.y - 1f, r.width + 2f, r.height + 2f), Texture2D.whiteTexture);
        GUI.color = new Color(0.025f, 0.04f, 0.065f, 0.94f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = accent;
        GUI.DrawTexture(new Rect(r.x, r.y, 3.5f, r.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(10, 6, 0, 0) };
        st.normal.textColor = ready ? new Color(0.55f, 1f, 0.72f) : new Color(0.98f, 0.85f, 0.42f);

        string txt = ready
            ? $"✅ СТАНЦИЯ ГОТОВА К ЦИКЛОНУ (Таласса {ShelterState.Thalassa:F0}% | Обшивка {ShelterState.Hull:F0}%)"
            : $"⏳ ДО БОЛЬШОГО ЦИКЛОНА: {daysLeft} ДН.  |  Цель: Таласса ≥75%, Обшивка ≥80%";
        GUI.Label(r, txt, st);
    }

    private void DrawCompactDictaphone()
    {
        float btnW = 236f;
        float x = Screen.width - btnW - 16f;
        float y = 76f;
        Color accent = hasUnread ? AmberGold : IceCyan;

        GUIStyle hdrSt = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        hdrSt.normal.textColor = hasUnread ? new Color(1f, 0.84f, 0.34f) : new Color(0.92f, 0.97f, 1f);

        Rect hdrRect = new Rect(x, y, btnW, 28f);
        GUI.color = new Color(accent.r, accent.g, accent.b, 0.55f);
        GUI.DrawTexture(new Rect(hdrRect.x - 1f, hdrRect.y - 1f, hdrRect.width + 2f, hdrRect.height + 2f), Texture2D.whiteTexture);
        GUI.color = new Color(0.025f, 0.04f, 0.065f, 0.96f);
        GUI.DrawTexture(hdrRect, Texture2D.whiteTexture);
        GUI.color = accent;
        GUI.DrawTexture(new Rect(hdrRect.x, hdrRect.y, 3.5f, hdrRect.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        string label = isExpanded ? "🎙️ ДИКТОФОН [СВЕРНУТЬ ▲]" : $"🎙️ ДИКТОФОН ({Logs.Count}){(hasUnread ? " ●" : "")}";
        if (GUI.Button(hdrRect, label, hdrSt))
        {
            isExpanded = !isExpanded;
            if (isExpanded) hasUnread = false;
        }

        if (!isExpanded) return;

        // Раскрываемся на Y = 140 (строго под кнопкой Разведки ледника Y = 108..136)
        float panelW = 340f;
        float panelX = Screen.width - panelW - 16f;
        float dropY = 140f;
        int showCount = Mathf.Min(3, Logs.Count);
        float bodyH = showCount * 54f + 8f;

        GUI.color = new Color(IceCyan.r, IceCyan.g, IceCyan.b, 0.45f);
        GUI.DrawTexture(new Rect(panelX - 1f, dropY - 1f, panelW + 2f, bodyH + 2f), Texture2D.whiteTexture);
        GUI.color = new Color(0.025f, 0.04f, 0.065f, 0.97f);
        GUI.DrawTexture(new Rect(panelX, dropY, panelW, bodyH), Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUIStyle msgSt = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, wordWrap = true, padding = new RectOffset(8, 8, 3, 3) };
        for (int i = 0; showCount > i; i++)
        {
            var entry = Logs[Logs.Count - 1 - i];
            Rect row = new Rect(panelX + 5f, dropY + 4f + i * 54f, panelW - 10f, 50f);
            GUI.color = new Color(0.05f, 0.08f, 0.13f, 0.96f);
            GUI.DrawTexture(row, Texture2D.whiteTexture);
            GUI.color = Color.white;

            msgSt.normal.textColor = entry.TagColor;
            string tag = string.IsNullOrEmpty(entry.LinkedSector) ? "" : $" [📍 {entry.LinkedSector}]";
            GUI.Label(row, $"{entry.Speaker}{tag}:\n{entry.Message}", msgSt);
        }
    }
}

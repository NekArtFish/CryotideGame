using UnityEngine;

/// <summary>
/// Модуль автоматизации базы: авто-дозатор Талассы в Реактор и утренний конденсатор стрел у шлюза.
/// </summary>
public class ShelterAutomationModule : MonoBehaviour
{
    public static bool AutoThalassaFeederBuilt { get; private set; }
    public static bool AutoArrowCondenserBuilt { get; private set; }

    private int lastDayProcessed = 1;
    private string toastMsg = "";
    private float toastTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        AutoThalassaFeederBuilt = false;
        AutoArrowCondenserBuilt = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoSpawnOnBase()
    {
        if (Object.FindFirstObjectByType<ShelterPlayerMover>() == null) return;
        if (Object.FindFirstObjectByType<ShelterAutomationModule>() != null) return;
        new GameObject("Shelter_AutomationModule").AddComponent<ShelterAutomationModule>();
    }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;

        if (AutoThalassaFeederBuilt && 35f > ShelterState.Thalassa && ExpeditionBagData.TryConsumeScrap(2f))
        {
            ShelterState.Thalassa = Mathf.Min(100f, ShelterState.Thalassa + 15f);
            ShelterCrisisAndDictaphoneHUD.AddEntry("АВТО-КОНТУР", "Крио-магистраль переработала 2 кг лома -> +15% Талассы в Реактор.", "", new Color(0.25f, 0.90f, 1f));
        }

        if (ShelterState.Day != lastDayProcessed)
        {
            lastDayProcessed = ShelterState.Day;
            if (AutoArrowCondenserBuilt && 5 > SyzygyBowCombat.CurrentArrows)
            {
                SyzygyBowCombat.CurrentArrows = Mathf.Min(5, SyzygyBowCombat.CurrentArrows + 2);
                ShelterCrisisAndDictaphoneHUD.AddEntry("КОНДЕНСАТОР", "Станция у шлюза сконденсировала +2 гидро-стрелы к утру.", "", new Color(0.35f, 0.95f, 1f));
            }
        }
    }

    public static bool TryBuildFeeder(out string msg)
    {
        bool isEng = CrewRosterState.Active != null && CrewRosterState.Active.Id == "eng_kai";
        if (!isEng) { msg = "⚠️ Собрать авто-дозатор может только Инженер Кай!"; return false; }
        if (!ExpeditionBagData.TryConsumeScrap(10f)) { msg = "⚠️ Нужно 10 кг титанового лома на складе."; return false; }
        AutoThalassaFeederBuilt = true;
        msg = "🔋 Авто-дозатор Талассы запущен! Реактор сам подпитывается при падении заряда <35%.";
        return true;
    }

    public static bool TryBuildCondenser(out string msg)
    {
        bool isEng = CrewRosterState.Active != null && CrewRosterState.Active.Id == "eng_kai";
        if (!isEng) { msg = "⚠️ Собрать конденсатор стрел может только Инженер Кай!"; return false; }
        if (!ExpeditionBagData.TryConsumeScrap(8f)) { msg = "⚠️ Нужно 8 кг титанового лома на складе."; return false; }
        AutoArrowCondenserBuilt = true;
        msg = "🏹 Конденсатор стрел построен! Каждое утро добавляется +2 гидро-стрелы.";
        return true;
    }

    void OnGUI()
    {
        if (ShelterInteractable.IsReadingArchive || ShelterChestStation.IsOpen ||
            WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen) return;

        GUI.depth = -14;
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        if (!AutoThalassaFeederBuilt)
        {
            Rect b1 = new Rect(466f, 50f, 195f, 24f);
            GUI.color = new Color(0.10f, 0.24f, 0.34f, 0.94f); GUI.DrawTexture(b1, Texture2D.whiteTexture); GUI.color = Color.white;
            if (GUI.Button(b1, "⚙️ АВТО-РЕАКТОР (10 кг)", st)) { TryBuildFeeder(out toastMsg); toastTimer = 3.2f; }
        }
        if (!AutoArrowCondenserBuilt)
        {
            Rect b2 = new Rect(666f, 50f, 195f, 24f);
            GUI.color = new Color(0.10f, 0.24f, 0.34f, 0.94f); GUI.DrawTexture(b2, Texture2D.whiteTexture); GUI.color = Color.white;
            if (GUI.Button(b2, "🏹 КОНДЕНСАТОР (8 кг)", st)) { TryBuildCondenser(out toastMsg); toastTimer = 3.2f; }
        }

        if (toastTimer > 0f)
        {
            Rect tr = new Rect(Screen.width * 0.5f - 290f, 82f, 580f, 28f);
            GUI.color = new Color(0.08f, 0.35f, 0.24f, 0.96f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(tr, toastMsg, st);
        }
    }
}

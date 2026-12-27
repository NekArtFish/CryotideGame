using UnityEngine;

/// <summary>
/// Инженерный верстак Syzygy_Workbench: мостик Инженера, крафт всех стрел, апгрейд лука и сортировка лома.
/// </summary>
[RequireComponent(typeof(WorkbenchCore))]
public class WorkbenchBowModule : MonoBehaviour
{
    public static bool IsOpen { get; private set; }
    public float upgradeCost = 25f;
    public int maxLevel = 5;

    private WorkbenchCore core;
    private string feedbackText = "";
    private float feedbackTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetWorkbench() { IsOpen = false; ExpeditionBagData.UpperBridgeBuilt = false; }

    void Start()
    {
        core = GetComponent<WorkbenchCore>();
        if (ExpeditionBagData.UpperBridgeBuilt) SpawnUpperCatwalkVisual();
    }

    void Update()
    {
        if (feedbackTimer > 0f) feedbackTimer -= Time.deltaTime;
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape)) { IsOpen = false; return; }
        if (core != null && core.IsPlayerNear && Input.GetKeyDown(KeyCode.E)) IsOpen = !IsOpen;
    }

    void OnGUI()
    {
        if (Camera.main == null || core == null) return;

        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        if (!IsOpen && core.IsPlayerNear)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.25f);
            if (sp.z > 0f)
            {
                float boxW = 340f;
                float clampedX = Mathf.Clamp(sp.x - boxW * 0.5f, 14f, Screen.width - boxW - 14f);
                Rect hr = new Rect(clampedX, Screen.height - sp.y - 20f, boxW, 32f);
                GUI.color = new Color(0.72f, 0.44f, 0.08f, 0.98f); GUI.DrawTexture(hr, Texture2D.whiteTexture); GUI.color = Color.white;
                if (GUI.Button(hr, "🔧 ВЕРСТАК «СИЗИГИЯ» — ОТКРЫТЬ [E / КЛИК]", st)) IsOpen = true;
            }
        }

        if (feedbackTimer > 0f)
        {
            Rect tr = new Rect(Screen.width * 0.5f - 290f, 82f, 580f, 30f);
            GUI.color = new Color(0.10f, 0.36f, 0.24f, 0.96f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(tr, feedbackText, st);
        }

        if (IsOpen) DrawWorkbenchWindow(st);
    }
    private void DrawWorkbenchWindow(GUIStyle st)
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        float w = 560f, h = 400f;
        Rect win = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
        GUI.color = new Color(0.07f, 0.09f, 0.12f, 0.98f); GUI.DrawTexture(win, Texture2D.whiteTexture); GUI.color = Color.white;

        bool isEngineer = CrewRosterState.Active != null && CrewRosterState.Active.Id == "eng_kai";
        float scrap = ExpeditionBagData.StoredScrapKg;

        GUI.Label(new Rect(win.x + 15, win.y + 10, w - 30, 26),
            $"🔧 ВЕРСТАК «СИЗИГИЯ» | Лом на складе: {scrap:F1} кг | Таласса: {ShelterState.Thalassa:F0}%", st);

        string bridgeBtn = ExpeditionBagData.UpperBridgeBuilt
            ? "✅ ПЕРЕКИДНОЙ МОСТИК НА 2-Й ЭТАЖ ПОСТРОЕН"
            : "🌉 СВАРИТЬ МОСТИК НА 2-Й ЭТАЖ (15 кг лома | Нужен Инженер Кай)";
        if (GUI.Button(new Rect(win.x + 24, win.y + 44, w - 48, 42), bridgeBtn) && !ExpeditionBagData.UpperBridgeBuilt)
        {
            if (!isEngineer) ShowMsg("⚠️ Нужен Инженер Кай! Переключитесь на Кая в нижней панели отряда.");
            else if (!ExpeditionBagData.TryConsumeScrap(15f)) ShowMsg($"⚠️ Нужно 15 кг титанового лома на складе (сейчас {scrap:F1} кг).");
            else { ExpeditionBagData.UpperBridgeBuilt = true; SpawnUpperCatwalkVisual(); ShowMsg("🌉 Мостик сварен! Левое крыло 2-го этажа теперь открыто!"); }
        }

        if (GUI.Button(new Rect(win.x + 24, win.y + 94, w - 48, 42),
            $"🏹 СКРАФТИТЬ +2 ГИДРО-СТРЕЛЫ (3 кг лома | В колчане: {SyzygyBowCombat.CurrentArrows}/5)"))
        {
            if (SyzygyBowCombat.CurrentArrows >= 5) ShowMsg("💧 Колчан уже полон (5/5 стрел)!");
            else if (!ExpeditionBagData.TryConsumeScrap(3f)) ShowMsg("⚠️ Нужно 3 кг титанового лома в Сундуке Склада.");
            else { SyzygyBowCombat.CurrentArrows = Mathf.Min(5, SyzygyBowCombat.CurrentArrows + 2); ShowMsg($"🏹 Скрафчены стрелы! В колчане: {SyzygyBowCombat.CurrentArrows}/5"); }
        }

        string upgBtn = SyzygyBowState.PumpLevel >= maxLevel
            ? $"⚡ НАСОС ЛУКА «СИЗИГИЯ» — МАКС. УРОВЕНЬ ({maxLevel})"
            : $"⚡ УЛУЧШИТЬ НАСОС ЛУКА -> Ур.{SyzygyBowState.PumpLevel + 1} (-{upgradeCost:F0}% Талассы)";
        if (GUI.Button(new Rect(win.x + 24, win.y + 144, w - 48, 42), upgBtn) && maxLevel > SyzygyBowState.PumpLevel)
        {
            if (upgradeCost > ShelterState.Thalassa) ShowMsg($"⚠️ Недостаточно Талассы (нужно {upgradeCost:F0}%).");
            else { ShelterState.Thalassa -= upgradeCost; SyzygyBowState.PumpLevel++; ShowMsg($"⚡ Насос улучшен до Ур.{SyzygyBowState.PumpLevel}!"); }
        }

        if (GUI.Button(new Rect(win.x + 24, win.y + 194, w - 48, 42),
            "♻️ ГЛУБОКАЯ СОРТИРОВКА 15 КГ ЛОМА (Перк Кая -> +18% Талассы и +1 стрела)"))
        {
            if (!isEngineer) ShowMsg("⚠️ Глубокую сортировку умеет проводить только Инженер Кай!");
            else if (!ExpeditionBagData.TryConsumeScrap(15f)) ShowMsg($"⚠️ Нужно минимум 15 кг лома на складе (сейчас {scrap:F1} кг).");
            else
            {
                ShelterState.Thalassa = Mathf.Min(100f, ShelterState.Thalassa + 18f);
                SyzygyBowCombat.CurrentArrows = Mathf.Min(5, SyzygyBowCombat.CurrentArrows + 1);
                ShowMsg("♻️ Из партии лома извлечён конденсат (+18% Талассы) и +1 титановая стрела!");
            }
        }

        if (GUI.Button(new Rect(win.x + 24, win.y + 244, w - 48, 42),
            $"⚡ СКРАФТИТЬ +1 ЭМИ И +1 ГАРПУН-КАТУШКУ (5 кг лома | ЭМИ: {SyzygyArrowTypes.EmpCharges}, Трос: {SyzygyArrowTypes.GrappleSpools})"))
        {
            if (!ExpeditionBagData.TryConsumeScrap(5f)) ShowMsg("⚠️ Нужно 5 кг титанового лома на складе.");
            else { SyzygyArrowTypes.EmpCharges++; SyzygyArrowTypes.GrappleSpools++; ShowMsg("⚡ Скрафчены +1 ЭМИ-заряд и +1 Гарпун-катушка!"); }
        }

        if (GUI.Button(new Rect(win.x + w * 0.5f - 120f, win.y + 340f, 240f, 40f), "ЗАКРЫТЬ ВЕРСТАК [ESC]")) IsOpen = false;
    }

    private void ShowMsg(string msg) { feedbackText = msg; feedbackTimer = 3.2f; }

    private void SpawnUpperCatwalkVisual()
    {
        if (GameObject.Find("Catwalk_Upper_B2") != null) return;
        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        GameObject bridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bridge.name = "Catwalk_Upper_B2";
        bridge.transform.position = new Vector3(-1.5f, -3.32f, 0.25f);
        bridge.transform.localScale = new Vector3(9.2f, 0.18f, 2.2f);
        bridge.GetComponent<Renderer>().material = new Material(lit) { color = new Color(0.28f, 0.34f, 0.40f) };
    }


}

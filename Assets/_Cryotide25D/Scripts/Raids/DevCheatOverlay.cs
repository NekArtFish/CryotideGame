using UnityEngine;
using UnityEngine.SceneManagement;
using Cryotide25D.UI;

/// <summary>
/// Компактная адаптивная панель разработчика [F1]: проверка всех механик, ресурсов, дней, SECTOR ZERO и концовок.
/// </summary>
public class DevCheatOverlay : MonoBehaviour
{
    public static bool IsOpen { get; private set; }
    private string statusLog = "Готово к тестированию";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetDev() => IsOpen = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) IsOpen = !IsOpen;
    }

    void OnGUI()
    {
        GUI.depth = -100;
        GUIStyle btnSt = new GUIStyle(GUI.skin.button) { fontSize = 11, fontStyle = FontStyle.Bold };
        btnSt.normal.textColor = Color.white;

        Rect toggleRect = new Rect(Screen.width * 0.5f - 52f, 8f, 104f, 24f);
        GUI.color = IsOpen ? new Color(0.82f, 0.35f, 0.08f, 0.98f) : new Color(0.12f, 0.22f, 0.32f, 0.92f);
        GUI.DrawTexture(toggleRect, Texture2D.whiteTexture);
        GUI.color = Color.white;
        if (GUI.Button(toggleRect, IsOpen ? "✖ DEV [F1]" : "🛠 DEV [F1]", btnSt)) IsOpen = !IsOpen;

        if (!IsOpen) return;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        float w = 450f, h = 412f;
        float topY = Mathf.Clamp(36f, 34f, Mathf.Max(34f, Screen.height - h - 8f));
        Rect win = new Rect(Screen.width * 0.5f - w * 0.5f, topY, w, h);
        GUI.color = new Color(0.05f, 0.08f, 0.12f, 0.98f);
        GUI.DrawTexture(win, Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUIStyle hdrSt = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        hdrSt.normal.textColor = new Color(1f, 0.78f, 0.25f);
        GUI.Label(new Rect(win.x + 8, win.y + 4, w - 16, 20), "🛠 ПУЛЬТ РАЗРАБОТЧИКА CRYOTIDE", hdrSt);

        float y = win.y + 26f;
        float bw = (w - 28f) * 0.5f;

        if (GUI.Button(new Rect(win.x + 10, y, bw, 26), "+25% Талассы", btnSt))
        { ShelterState.Thalassa = Mathf.Min(100f, ShelterState.Thalassa + 25f); statusLog = $"Таласса: {ShelterState.Thalassa:F0}%"; }
        if (GUI.Button(new Rect(win.x + 18 + bw, y, bw, 26), "-25% Талассы (тест авто)", btnSt))
        { ShelterState.Thalassa = Mathf.Max(5f, ShelterState.Thalassa - 25f); statusLog = $"Таласса: {ShelterState.Thalassa:F0}%"; }
        y += 30f;

        if (GUI.Button(new Rect(win.x + 10, y, bw, 26), "+15 кг Титанового лома", btnSt))
        { ExpeditionBagData.BaseChest.Add(new ExpeditionBagData.ItemSlot { name = "🔩 Титановый лом (DEV)", kg = 15f }); statusLog = $"Лом на складе: {ExpeditionBagData.StoredScrapKg:F1} кг"; }
        if (GUI.Button(new Rect(win.x + 18 + bw, y, bw, 26), "+Титановый стержень", btnSt))
        { ExpeditionBagData.BaseChest.Add(new ExpeditionBagData.ItemSlot { name = "🔩 Титановый стержень", kg = 0.5f }); statusLog = "Добавлен стержень для заказа"; }
        y += 30f;

        if (GUI.Button(new Rect(win.x + 10, y, bw, 26), "+25% Обшивка и +5°C", btnSt))
        { ShelterState.Hull = Mathf.Min(100f, ShelterState.Hull + 25f); ShelterState.Temperature += 5f; statusLog = $"Обшивка: {ShelterState.Hull:F0}%, +{ShelterState.Temperature:F1}°C"; }
        if (GUI.Button(new Rect(win.x + 18 + bw, y, bw, 26), "Мораль +20% / -20%", btnSt))
        { SquadAndThreatState.SquadMorale = SquadAndThreatState.SquadMorale >= 85f ? 50f : Mathf.Min(100f, SquadAndThreatState.SquadMorale + 20f); statusLog = $"Мораль: {SquadAndThreatState.SquadMorale:F0}%"; }
        y += 30f;

        if (GUI.Button(new Rect(win.x + 10, y, bw, 26), "Полный боекомплект лука", btnSt))
        { SyzygyBowCombat.CurrentArrows = 5; SyzygyArrowTypes.EmpCharges = 5; SyzygyArrowTypes.GrappleSpools = 5; statusLog = "Стрелы 5/5, ЭМИ 5, Гарпун 5"; }
        if (GUI.Button(new Rect(win.x + 18 + bw, y, bw, 26), "Лечение 100% HP (рейд)", btnSt))
        { AegisHealthAndAlertHUD.ApplyDamage(-100f); statusLog = "Здоровье восстановлено на 100%"; }
        y += 30f;

        // Переключение тиров 3D-сканера визора
        float tw = (w - 32f) / 3f;
        for (int t = 1; t <= 3; t++)
        {
            Rect tr = new Rect(win.x + 10 + (t - 1) * (tw + 6f), y, tw, 26);
            bool active = VisorLineOfSightOverlay.ScannerTier == t;
            GUI.color = active ? new Color(0.14f, 0.68f, 0.88f, 1f) : Color.white;
            string label = t == 1 ? "📡 Скан Тир 1 (15м)" : (t == 2 ? "📡 Скан Тир 2 (30м)" : "📡 Скан Тир 3 (65м)");
            if (GUI.Button(tr, label, btnSt))
            {
                VisorLineOfSightOverlay.ScannerTier = t;
                statusLog = t == 1 ? "Сканер Тир 1: 15м (не пробивает этажи)" : (t == 2 ? "Сканер Тир 2: 30м (+ патрули)" : "Сканер Тир 3: 65м (полный спектр)");
            }
        }
        GUI.color = Color.white;
        y += 30f;

        if (GUI.Button(new Rect(win.x + 10, y, bw, 26), "⏭ +1 ДЕНЬ (дозор/окна)", btnSt))
        { ShelterState.Day++; statusLog = $"Наступил День {ShelterState.Day}"; }
        if (GUI.Button(new Rect(win.x + 18 + bw, y, bw, 26), "🌪 ДЕНЬ 5 (Тест Циклона)", btnSt))
        { ShelterState.Day = ShelterCrisisAndDictaphoneHUD.CycloneDeadlineDay; statusLog = "Запущен финал Циклона!"; }
        y += 30f;

        string szBtn = ShelterComplexExpander.SectorZeroOpened ? "🔒 ЗАКРЫТЬ SECTOR ZERO" : "🔓 ОТКРЫТЬ SECTOR ZERO";
        if (GUI.Button(new Rect(win.x + 10, y, bw, 26), szBtn, btnSt))
        {
            ShelterComplexExpander.SectorZeroOpened = !ShelterComplexExpander.SectorZeroOpened;
            var ice = GameObject.Find("SectorZero_IceBlockade");
            if (ice != null) ice.SetActive(!ShelterComplexExpander.SectorZeroOpened);
            var hatch = GameObject.Find("SectorZero_FloorHatch");
            if (hatch != null) hatch.SetActive(!ShelterComplexExpander.SectorZeroOpened);
            statusLog = ShelterComplexExpander.SectorZeroOpened ? "SECTOR ZERO ОТКРЫТ — спуск вниз свободен!" : "SECTOR ZERO запечатан";
        }
        if (GUI.Button(new Rect(win.x + 18 + bw, y, bw, 26), "🌉 Мостик на 2-й/подвал", btnSt))
        { ExpeditionBagData.UpperBridgeBuilt = true; statusLog = "Мостик активирован"; }
        y += 30f;

        if (GUI.Button(new Rect(win.x + 10, y, bw, 26), "🏠 В Убежище (Shelter_25D)", btnSt))
        { IsOpen = false; ShelterInteractable.IsReadingArchive = false; SceneManager.LoadScene("Shelter_25D"); }
        if (GUI.Button(new Rect(win.x + 18 + bw, y, bw, 26), "⚡ В Рейд (Sector_B7)", btnSt))
        { IsOpen = false; ShelterInteractable.IsReadingArchive = false; SceneManager.LoadScene("Sector_B7"); }
        y += 30f;

        if (GUI.Button(new Rect(win.x + 10, y, w - 20, 26), "🏆 ПОДГОТОВИТЬ БАЗУ К ИДЕАЛЬНОМУ ФИНАЛУ (85% / 90%)", btnSt))
        {
            ShelterState.Thalassa = 85f; ShelterState.Hull = 90f; SquadAndThreatState.SquadMorale = 85f;
            statusLog = "Готово: нажмите [🌪 ДЕНЬ 5] для Концовки I";
        }
        y += 32f;

        GUIStyle logSt = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        logSt.normal.textColor = new Color(0.45f, 0.96f, 0.72f);
        GUI.Box(new Rect(win.x + 10, y, w - 20, 26), "");
        GUI.Label(new Rect(win.x + 14, y, w - 28, 26), $"Статус: {statusLog}", logSt);

        if (GUI.Button(new Rect(win.x + w * 0.5f - 85f, win.y + h - 32f, 170f, 26f), "ЗАКРЫТЬ [F1]", btnSt))
            IsOpen = false;
    }
}

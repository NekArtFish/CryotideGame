using UnityEngine;

/// <summary>
/// Автономная суточная разведка ледника (Frostpunk): отправка разведчика (<=8 кг) и голо-схема секторов.
/// </summary>
public class FrostpunkReconModule : MonoBehaviour
{
    public static bool ReconWindowOpen;
    public static bool ScoutInField;
    public static string ScoutOperativeId = "scout_kira";
    public static int TargetSectorIndex;
    public static int ReturnOnDay = -1;
    public static readonly bool[] SectorScanned = { false, false, false };

    private static readonly string[] SectorNames = { "Sector B7 (Периметр)", "Relay 04 (Вышка связи)", "Abyssal Dock (Подлёдный док)" };
    private static readonly Color AmberGold = new Color(0.961f, 0.557f, 0.078f, 1f);
    private static readonly Color IceCyan = new Color(0.141f, 0.784f, 1.0f, 1f);

    private string toastMsg = "";
    private float toastTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRecon()
    {
        ReconWindowOpen = false; ScoutInField = false; ReturnOnDay = -1;
        for (int i = 0; 3 > i; i++) SectorScanned[i] = false;
    }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.M)) ReconWindowOpen = !ReconWindowOpen;

        if (ScoutInField && ShelterState.Day >= ReturnOnDay)
        {
            ScoutInField = false;
            SectorScanned[TargetSectorIndex] = true;
            SectorZeroBreachModule.DecryptorFragments = Mathf.Min(3, SectorZeroBreachModule.DecryptorFragments + 1);
            ExpeditionBagData.BaseChest.Add(new ExpeditionBagData.ItemSlot { name = "🐟 Улов из подлёдной верши", kg = 1.5f });

            var vitals = OperativeVitalsSystem.Get(ScoutOperativeId);
            vitals.Fatigue = Mathf.Min(100f, vitals.Fatigue + 55f);
            vitals.Hunger = Mathf.Max(5f, vitals.Hunger - 35f);

            string msg = $"🧭 Разведчик вернулся из {SectorNames[TargetSectorIndex]}! Открыта голо-схема + фрагмент дешифратора ({SectorZeroBreachModule.DecryptorFragments}/3)!";
            ShelterCrisisAndDictaphoneHUD.AddEntry("🧭 ОТЧЁТ РАЗВЕДКИ (FROSTPUNK)", msg, "", IceCyan);
            ShowToast(msg);
        }
    }

    void OnGUI()
    {
        GUI.depth = -34;
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = new Color(0.95f, 0.98f, 1f);

        // Слот 3 правого верхнего HUD (Y = 108, строго под Диктофоном, ширина 236px)
        Rect btnRect = new Rect(Screen.width - 252f, 108f, 236f, 28f);
        Color accent = (ReconWindowOpen || ScoutInField) ? AmberGold : IceCyan;
        GUI.color = new Color(accent.r, accent.g, accent.b, 0.55f);
        GUI.DrawTexture(new Rect(btnRect.x - 1f, btnRect.y - 1f, btnRect.width + 2f, btnRect.height + 2f), Texture2D.whiteTexture);
        GUI.color = new Color(0.025f, 0.04f, 0.065f, 0.96f);
        GUI.DrawTexture(btnRect, Texture2D.whiteTexture);
        GUI.color = accent;
        GUI.DrawTexture(new Rect(btnRect.x, btnRect.y, 3.5f, btnRect.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        string topBtn = ScoutInField ? $"🧭 РАЗВЕДКА В ПУТИ (Д.{ReturnOnDay}) [M]" : "🧭 РАЗВЕДКА ЛЕДНИКА [M]";
        if (GUI.Button(btnRect, ReconWindowOpen ? "✖ ЗАКРЫТЬ РАЗВЕДКУ [M]" : topBtn, st))
            ReconWindowOpen = !ReconWindowOpen;

        if (ReconWindowOpen) DrawReconAndHoloMap(st);

        if (toastTimer > 0f)
        {
            Rect tr = new Rect(Screen.width * 0.5f - 300f, 40f, 600f, 32f);
            GUI.color = AmberGold;
            GUI.DrawTexture(new Rect(tr.x - 1f, tr.y - 1f, tr.width + 2f, tr.height + 2f), Texture2D.whiteTexture);
            GUI.color = new Color(0.03f, 0.05f, 0.08f, 0.98f);
            GUI.DrawTexture(tr, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(tr, toastMsg, st);
        }
    }
    private void DrawReconAndHoloMap(GUIStyle st)
    {
        Cursor.visible = true; Cursor.lockState = CursorLockMode.None;
        float w = 720f, h = 410f;
        Rect win = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
        GUI.color = new Color(IceCyan.r, IceCyan.g, IceCyan.b, 0.55f);
        GUI.DrawTexture(new Rect(win.x - 1f, win.y - 1f, win.width + 2f, win.height + 2f), Texture2D.whiteTexture);
        GUI.color = new Color(0.025f, 0.04f, 0.065f, 0.98f);
        GUI.DrawTexture(win, Texture2D.whiteTexture);
        GUI.color = AmberGold;
        GUI.DrawTexture(new Rect(win.x, win.y, 4f, win.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        string termName = JanusPrimeMainframeModule.IsPrimeOnline ? "МЕЙНФРЕЙМ «ЯНУС-ПРАЙМ»" : "ПОРТАТИВНЫЙ ТЕРМИНАЛ «ЯНУС-М1»";
        GUI.Label(new Rect(win.x + 15, win.y + 8, w - 30, 24),
            $"🧭 {termName} — АВТОНОМНАЯ РАЗВЕДКА И ГОЛО-СХЕМА РЕЙДОВ", st);

        for (int i = 0; 3 > i; i++)
        {
            float y = win.y + 40f + i * 44f;
            bool scanned = SectorScanned[i];
            GUI.Box(new Rect(win.x + 18, y, 420f, 36f), "");
            GUI.Label(new Rect(win.x + 24, y, 408f, 36f),
                $"{SectorNames[i]} — {(scanned ? "✅ ГОЛО-СХЕМА ОТКРЫТА" : "🌫️ СНЕЖНЫЙ ТУМАН ВОЙНЫ")}", st);

            if (!ScoutInField && GUI.Button(new Rect(win.x + 448, y, 254f, 36f),
                scanned ? "🔄 Повторный поиск (1 день)" : "🎿 Отправить разведчика (<=8 кг)"))
            {
                if (ExpeditionBagData.HeroBagWeight > 8.0f)
                    ShowToast($"⚠️ Разгрузка тяжелее 8.0 кг ({ExpeditionBagData.HeroBagWeight:F1} кг)! Сбросьте лишнее в сундук!");
                else
                {
                    TargetSectorIndex = i;
                    ScoutOperativeId = "scout_kira";
                    ScoutInField = true;
                    ReturnOnDay = ShelterState.Day + 1;
                    ShowToast($"🎿 Кира вышла на лыжах в {SectorNames[i]}! Возврат утром Дня {ReturnOnDay}.");
                }
            }
        }

        Rect preview = new Rect(win.x + 18, win.y + 182f, w - 36f, 170f);
        GUI.color = SectorScanned[TargetSectorIndex] ? new Color(0.05f, 0.14f, 0.22f, 1f) : new Color(0.015f, 0.02f, 0.03f, 1f);
        GUI.DrawTexture(preview, Texture2D.whiteTexture); GUI.color = Color.white;

        if (!SectorScanned[TargetSectorIndex])
        {
            GUI.Label(preview, $"⬛ НЕТ РАЗВЕДАННЫХ ПО «{SectorNames[TargetSectorIndex]}»\nОтправьте разведчика налегке (<=8 кг), чтобы снять туман войны\nи подсветить камеры, ловушки и маршруты дронов перед рейдом!", st);
        }
        else
        {
            GUI.Label(preview,
                $"🔷 ГОЛО-СХЕМА СЕКТОРА: {SectorNames[TargetSectorIndex]}\n" +
                "[ВЕРХНИЕ ЯРУСЫ ПРОСВЕЧЕНЫ]: 📷 Камера на входе | 🤖 Дрон-патруль (интервал 12с) | 🕳️ Вент-лаз (<=8 кг)\n" +
                "[ГЛУБИННЫЕ ПОДВАЛЫ СЕКТОРА]: ▒▒▒ БЕЛЫЙ ШУМ ПОМЕХ (Требуется личный спуск) ▒▒▒", st);
        }

        if (GUI.Button(new Rect(win.x + w * 0.5f - 110f, win.y + h - 44f, 220f, 32f), "ЗАКРЫТЬ [M]")) ReconWindowOpen = false;
    }

    private void ShowToast(string msg) { toastMsg = msg; toastTimer = 3.6f; }
}

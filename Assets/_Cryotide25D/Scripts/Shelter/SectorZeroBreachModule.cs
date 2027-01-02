using UnityEngine;

/// <summary>
/// Буржуйка ближе к центру (X = -9.2) и строительный завал / гермолюк SECTOR ZERO в глухом левом углу (X = -14.5).
/// Кнопка разбора завала появляется только после сюжетной зацепки (сон у стены или сигнал рации).
/// </summary>
public class SectorZeroBreachModule : MonoBehaviour
{
    public static bool IsMenuOpen { get; private set; }
    public static bool RubbleClueFound { get; private set; }
    public static float RubbleIntegrity = 100f;
    public static bool HeaterBoosted;
    public static bool HasPickaxe = true;
    public static bool HasPlasmaCutter;
    public static int DecryptorFragments;
    public static bool HasThermiteCharge;
    public static bool BunksDestroyedByBlast;

    private const float HeaterX = -9.2f;
    private const float HatchX = -14.5f;

    private Transform hero;
    private bool reportedContour;
    private string toastMsg = "";
    private float toastTimer;
    private GUIStyle cachedModalStyle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetBreach()
    {
        IsMenuOpen = false; RubbleClueFound = false; RubbleIntegrity = 100f; HeaterBoosted = false;
        HasPickaxe = true; HasPlasmaCutter = false; DecryptorFragments = 0; HasThermiteCharge = false; BunksDestroyedByBlast = false;
    }

    public static void DiscoverRubbleClue(string sourceNote)
    {
        if (RubbleClueFound) return;
        RubbleClueFound = true;
        ShelterCrisisAndDictaphoneHUD.AddEntry("🔍 ЗАЦЕПКА В ГЛУХОМ УГЛУ", sourceNote, "", new Color(1f, 0.76f, 0.28f));
    }

    void Start() { var mover = FindFirstObjectByType<ShelterPlayerMover>(); if (mover != null) hero = mover.transform; }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        if (hero == null || ShelterComplexExpander.SectorZeroOpened) { IsMenuOpen = false; return; }
        if (IsMenuOpen && Input.GetKeyDown(KeyCode.Escape)) { IsMenuOpen = false; return; }

        bool nearHeater = 2.2f > Mathf.Abs(hero.position.y) && 2.0f > Mathf.Abs(hero.position.x - HeaterX);
        bool nearHatch = 2.2f > Mathf.Abs(hero.position.y) && 2.3f > Mathf.Abs(hero.position.x - HatchX);

        if (nearHeater && Input.GetKeyDown(KeyCode.E)) ToggleHeater();
        else if (nearHatch && Input.GetKeyDown(KeyCode.E)) TryInteractWithRubble();
    }

    private void ToggleHeater()
    {
        HeaterBoosted = !HeaterBoosted;
        ShowToast(HeaterBoosted ? "🔥 Буржуйка на максимуме: отсек прогрет, работать в углу легче!" : "❄️ Буржуйка переведена в экономный режим.");
    }

    private void TryInteractWithRubble()
    {
        if (!RubbleClueFound)
        {
            ShowToast("🧱 Старый завал обшивки в глухом углу. Без зацепки тратить силы на разбор мусора незачем.");
            return;
        }
        IsMenuOpen = !IsMenuOpen;
    }

    private void OnRubbleCleared()
    {
        var rubble = GameObject.Find("SectorZero_IceBlockade"); if (rubble != null) rubble.SetActive(false);
        if (!reportedContour)
        {
            reportedContour = true;
            ShelterCrisisAndDictaphoneHUD.AddEntry("🚨 КОНТУР «SECTOR ZERO»",
                "Кай: «Обломки в левом углу расчищены! Под ними в плиту вварен тяжёлый гермолюк SECTOR ZERO в подземный бункер!»", "", new Color(1f, 0.65f, 0.15f));
            ShowToast("🚨 Завал расчищен! Обнаружен Гермолюк «SECTOR ZERO»!");
        }
    }
    void OnGUI()
    {
        if (hero == null || Camera.main == null || ShelterComplexExpander.SectorZeroOpened || JanusTacticalUI.IsOpen) return;
        if (cachedModalStyle == null)
        {
            cachedModalStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            cachedModalStyle.normal.textColor = Color.white;
        }
        bool nearHeater = 2.2f > Mathf.Abs(hero.position.y) && 2.0f > Mathf.Abs(hero.position.x - HeaterX);
        bool nearHatch = 2.2f > Mathf.Abs(hero.position.y) && 2.3f > Mathf.Abs(hero.position.x - HatchX);

        if (!IsMenuOpen)
        {
            if (CryotideVisorIcon.Draw(
                new Vector3(HeaterX, 2.35f, 0.98f),
                "🔥",
                HeaterBoosted ? "БУРЖУЙКА: ФОРСАЖ" : "БУРЖУЙКА",
                HeaterBoosted ? "Отсек прогрет (+скорость работ)" : "Растопить на полную мощность",
                HeaterBoosted,
                nearHeater))
            {
                if (nearHeater) ToggleHeater();
                else ShowToast("🚶 Подойдите к буржуйке.");
            }

            if (RubbleClueFound)
            {
                string title = RubbleIntegrity > 0f ? $"РАЗОБРАТЬ ЗАВАЛ ({100f - RubbleIntegrity:F0}%)" : "ГЕРМОЛЮК «SECTOR ZERO»";
                string sub = RubbleIntegrity > 0f ? "Расчистить обломки в глухом углу" : "Вскрыть гермоконтур бункера";
                if (CryotideVisorIcon.Draw(
                    new Vector3(HatchX, 1.85f, 0.98f),
                    RubbleIntegrity > 0f ? "⚒" : "☢",
                    title,
                    sub,
                    RubbleIntegrity <= 0f,
                    nearHatch,
                    RubbleIntegrity / 100f))
                {
                    if (nearHatch) IsMenuOpen = true;
                    else ShowToast("🚶 Подойдите к завалу в глухом левом углу.");
                }
            }
        }

        if (IsMenuOpen) DrawBreachModal(cachedModalStyle);
        if (toastTimer > 0f)
        {
            Rect tr = new Rect(Screen.width * 0.5f - 295f, 40f, 590f, 32f);
            GUI.color = new Color(0.08f, 0.42f, 0.28f, 0.99f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(tr, toastMsg, cachedModalStyle);
        }
    }

    private void DrawBreachModal(GUIStyle st)
    {
        Cursor.visible = true; Cursor.lockState = CursorLockMode.None;
        float w = 560f, h = 330f;
        Rect win = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
        GUI.color = new Color(0.06f, 0.09f, 0.13f, 0.98f); GUI.DrawTexture(win, Texture2D.whiteTexture); GUI.color = Color.white;

        GUI.Label(new Rect(win.x + 15, win.y + 10, w - 30, 26), RubbleIntegrity > 0f ? $"⚒ РАЗБОР СТРОИТЕЛЬНОГО ЗАВАЛА ({100f - RubbleIntegrity:F0}%)" : "🔒 ВСКРЫТИЕ ГЕРМОЛЮКА «SECTOR ZERO»", st);
        if (RubbleIntegrity > 0f)
        {
            float step = HeaterBoosted ? 35f : 15f;
            if (GUI.Button(new Rect(win.x + 24, win.y + 52, w - 48, 44), $"⚒️ РАЗГРЕБАТЬ ОБЛОМКИ И БАЛКИ (+{step:F0}% прогресса)"))
            {
                RubbleIntegrity = Mathf.Max(0f, RubbleIntegrity - step);
                if (!HeaterBoosted) SquadAndThreatState.SquadMorale = Mathf.Max(10f, SquadAndThreatState.SquadMorale - 4f);
                if (0f >= RubbleIntegrity) OnRubbleCleared();
            }
        }
        else
        {
            if (GUI.Button(new Rect(win.x + 24, win.y + 48, w - 48, 44), $"⚡ ПУТЬ I: ПЛАЗМЕННЫЙ РЕЗАК ({(HasPlasmaCutter ? "ГОТОВ" : "Нужен чертёж")})"))
            { if (HasPlasmaCutter) OpenSectorZero("⚡ Засовы срезаны плазменным резаком!"); else ShowToast("⚠️ Изучите Резак в сетке [B]!"); }
            if (GUI.Button(new Rect(win.x + 24, win.y + 100, w - 48, 44), $"💾 ПУТЬ II: КОД-ДЕШИФРАТОР ({DecryptorFragments}/3)"))
            { if (DecryptorFragments >= 3) OpenSectorZero("💾 Протокол «SECTOR ZERO» взломан!"); else ShowToast("⚠️ Соберите 3 фрагмента через разведку [M]!"); }
            if (GUI.Button(new Rect(win.x + 24, win.y + 152, w - 48, 52), "🧨 ПУТЬ III: ТЕРМИТНЫЙ КУМУЛЯТИВ (Внимание: высокая фугасная отдача,\nуберите оборудование из смежного отсека перед подрывом!)"))
            {
                if (!HasThermiteCharge && !ExpeditionBagData.TryConsumeScrap(18f)) ShowToast("⚠️ Нужно 18 кг лома у Снабженца!");
                else
                {
                    if (!BlueprintGridAndSolarisModule.BunksRelocated)
                    { BunksDestroyedByBlast = true; for (int b = 0; 3 > b; b++) { var bk = GameObject.Find($"Crew_Bunk_{b}"); if (bk != null) bk.SetActive(false); } OpenSectorZero("💥 ВЗРЫВ! Люк пробит, но фугасной волной УНИЧТОЖИЛО койки!"); }
                    else OpenSectorZero("💥 Термит пробил люк! Перенесённые койки уцелели!");
                }
            }
        }
        if (GUI.Button(new Rect(win.x + w * 0.5f - 110f, win.y + h - 46f, 220f, 34f), "ЗАКРЫТЬ [ESC]")) IsMenuOpen = false;
    }

    private void OpenSectorZero(string msg)
    {
        ShelterComplexExpander.SectorZeroOpened = true; IsMenuOpen = false;
        var hatch = GameObject.Find("SectorZero_FloorHatch"); if (hatch != null) hatch.SetActive(false);
        BlueprintGridAndSolarisModule.JanusPrimeAwakened = true;
        ShelterCrisisAndDictaphoneHUD.AddEntry("🌅 SECTOR ZERO ОТКРЫТ", $"{msg} Внизу открылся секретный военный бункер, мейнфрейм «ЯНУС-ПРАЙМ» и Реактор «Солярис»!", "", new Color(0.35f, 0.98f, 0.72f));
        ShowToast(msg);
    }

    private void ShowToast(string msg) { toastMsg = msg; toastTimer = 3.6f; }
}

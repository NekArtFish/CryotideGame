using UnityEngine;

/// <summary>
/// Завал и Гермолюк SECTOR ZERO в левом углу уровня земли (X = -13.6, Y = 0.0) рядом с печкой (X = -10.8).
/// </summary>
public class SectorZeroBreachModule : MonoBehaviour
{
    public static bool IsMenuOpen { get; private set; }
    public static float IceIntegrity = 100f;
    public static bool HeaterBoosted;
    public static bool HasPickaxe = true;
    public static bool HasPlasmaCutter;
    public static int DecryptorFragments;
    public static bool HasThermiteCharge;
    public static bool BunksDestroyedByBlast;

    private Transform hero;
    private bool reportedContour;
    private string toastMsg = "";
    private float toastTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetBreach()
    {
        IsMenuOpen = false; IceIntegrity = 100f; HeaterBoosted = false; HasPickaxe = true;
        HasPlasmaCutter = false; DecryptorFragments = 0; HasThermiteCharge = false; BunksDestroyedByBlast = false;
    }

    void Start() { var mover = FindFirstObjectByType<ShelterPlayerMover>(); if (mover != null) hero = mover.transform; }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        if (HeaterBoosted && IceIntegrity > 0f)
        {
            IceIntegrity = Mathf.Max(0f, IceIntegrity - Time.deltaTime * 2.2f);
            if (0f >= IceIntegrity) OnIceCleared();
        }

        if (hero == null || ShelterComplexExpander.SectorZeroOpened) { IsMenuOpen = false; return; }
        if (IsMenuOpen && Input.GetKeyDown(KeyCode.Escape)) { IsMenuOpen = false; return; }

        bool nearHeater = 2.2f > Mathf.Abs(hero.position.y) && 1.8f > Mathf.Abs(hero.position.x - (-10.8f));
        bool nearHatch = 2.2f > Mathf.Abs(hero.position.y) && 2.3f > Mathf.Abs(hero.position.x - (-13.6f));

        if (nearHeater && Input.GetKeyDown(KeyCode.E))
        {
            HeaterBoosted = !HeaterBoosted;
            ShowToast(HeaterBoosted ? "🔥 Обогреватель растоплен на максимум: жар плавит завал у люка слева!" : "❄️ Обогреватель в экономном режиме.");
        }
        else if (nearHatch && Input.GetKeyDown(KeyCode.E)) IsMenuOpen = !IsMenuOpen;
    }

    private void OnIceCleared()
    {
        var ice = GameObject.Find("SectorZero_IceBlockade"); if (ice != null) ice.SetActive(false);
        if (!reportedContour)
        {
            reportedContour = true;
            ShelterCrisisAndDictaphoneHUD.AddEntry("🚨 КОНТУР «SECTOR ZERO»",
                "Кай: «Лёд в левом углу у печки сошёл! В полу вварен гермолюк SECTOR ZERO в подземный бункер!»", "", new Color(1f, 0.65f, 0.15f));
            ShowToast("🚨 Лёд сошёл! Обнаружен Гермолюк «SECTOR ZERO»!");
        }
    }

    void OnGUI()
    {
        if (hero == null || Camera.main == null || ShelterComplexExpander.SectorZeroOpened) return;
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        if (2.2f > Mathf.Abs(hero.position.y) && 1.8f > Mathf.Abs(hero.position.x - (-10.8f)))
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(new Vector3(-10.8f, 1.5f, 0.98f));
            if (sp.z > 0f)
            {
                Rect r = new Rect(Mathf.Clamp(sp.x - 190f, 14f, Screen.width - 394f), Screen.height - sp.y - 16f, 380f, 28f);
                GUI.color = new Color(0.55f, 0.24f, 0.06f, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
                GUI.Label(r, HeaterBoosted ? "🔥 ПЕЧКА НА МАКСИМУМЕ (ТАЕТ ЗАВАЛ) [E]" : "🔥 РАСТОПИТЬ ОБОГРЕВАТЕЛЬ НА МАКСИМУМ [E]", st);
            }
        }

        if (!IsMenuOpen && 2.2f > Mathf.Abs(hero.position.y) && 2.3f > Mathf.Abs(hero.position.x - (-13.6f)))
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(new Vector3(-13.6f, 1.4f, 0.98f));
            if (sp.z > 0f)
            {
                Rect r = new Rect(Mathf.Clamp(sp.x - 195f, 14f, Screen.width - 404f), Screen.height - sp.y - 16f, 390f, 28f);
                GUI.color = new Color(0.14f, 0.34f, 0.52f, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
                string lbl = IceIntegrity > 0f ? $"🧊 ЛЕДЯНОЙ ЗАВАЛ ({IceIntegrity:F0}%) — ОСМОТР [E]" : "🔒 ГЕРМОЛЮК «SECTOR ZERO» — ВСКРЫТЬ [E]";
                if (GUI.Button(r, lbl, st)) IsMenuOpen = true;
            }
        }

        if (IsMenuOpen) DrawBreachModal(st);
        if (toastTimer > 0f)
        {
            Rect tr = new Rect(Screen.width * 0.5f - 290f, 40f, 580f, 32f);
            GUI.color = new Color(0.08f, 0.42f, 0.28f, 0.99f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(tr, toastMsg, st);
        }
    }

    private void DrawBreachModal(GUIStyle st)
    {
        Cursor.visible = true; Cursor.lockState = CursorLockMode.None;
        float w = 560f, h = 330f;
        Rect win = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
        GUI.color = new Color(0.06f, 0.09f, 0.13f, 0.98f); GUI.DrawTexture(win, Texture2D.whiteTexture); GUI.color = Color.white;

        GUI.Label(new Rect(win.x + 15, win.y + 10, w - 30, 26), IceIntegrity > 0f ? $"🧊 РАСЧИСТКА ЗАВАЛА ({IceIntegrity:F0}%)" : "🔒 ВСКРЫТИЕ ГЕРМОЛЮКА «SECTOR ZERO»", st);
        if (IceIntegrity > 0f)
        {
            float step = HeaterBoosted ? 35f : 12f;
            if (GUI.Button(new Rect(win.x + 24, win.y + 52, w - 48, 44), $"⛏️ ДОЛБИТЬ ЛЁД КИРКОЙ (-{step:F0}% льда)"))
            {
                IceIntegrity = Mathf.Max(0f, IceIntegrity - step);
                if (!HeaterBoosted) SquadAndThreatState.SquadMorale = Mathf.Max(10f, SquadAndThreatState.SquadMorale - 5f);
                if (0f >= IceIntegrity) OnIceCleared();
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

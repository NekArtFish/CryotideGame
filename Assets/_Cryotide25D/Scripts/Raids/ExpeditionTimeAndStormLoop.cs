using UnityEngine;

/// <summary>
/// Ночной цикл вылазки (21:00–05:00, 3 фазы бурана, штраф за опоздание)
/// и клиффхэнгер финала демки: подача тока на гильотинный шлюз SECTOR ZERO.
/// </summary>
public class ExpeditionTimeAndStormLoop : MonoBehaviour
{
    public bool IsRaidActive { get; private set; }
    public float RaidMinutesElapsed { get; private set; } // 0..480 игровых минут (21:00 -> 05:00)
    public int StormPhase => RaidMinutesElapsed < 180f ? 1 : (RaidMinutesElapsed < 360f ? 2 : 3);
    public bool SectorZeroOpened { get; private set; }

    private Transform airlockAnchor, guillotineDoor;
    private Vector3 guillotineClosedPos;
    private bool menuOpen, demoEndingShown;
    private float statusTimer;
    private string statusMsg = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Object.FindFirstObjectByType<ExpeditionTimeAndStormLoop>() == null)
            new GameObject("ExpeditionTimeAndStormLoop").AddComponent<ExpeditionTimeAndStormLoop>();
    }

    void Start()
    {
        IsRaidActive = Object.FindFirstObjectByType<ShelterPlayerMover>() == null;
        FindSceneAnchors();
    }

    private void FindSceneAnchors()
    {
        if (airlockAnchor == null) { var a = GameObject.Find("Airlock_HeavyDoor"); if (a != null) airlockAnchor = a.transform; }
        if (guillotineDoor == null)
        {
            var g = GameObject.Find("SZ1_Stair_MedBay") ?? GameObject.Find("G_Cargo_To_Trader");
            if (g != null) { guillotineDoor = g.transform; guillotineClosedPos = guillotineDoor.localPosition; }
        }
    }

    void Update()
    {
        FindSceneAnchors();
        if (statusTimer > 0f) statusTimer -= Time.deltaTime;

        if (IsRaidActive)
            RaidMinutesElapsed += Time.deltaTime * 1.05f; // 480 игровых минут за ~7.6 реальных минут

        if (SectorZeroOpened && guillotineDoor != null)
            guillotineDoor.localPosition = Vector3.MoveTowards(guillotineDoor.localPosition, guillotineClosedPos + Vector3.up * 2.35f, Time.deltaTime * 0.65f);

        HandleStationPrompts();
    }

    private void HandleStationPrompts()
    {
        var hero = Object.FindFirstObjectByType<ShelterPlayerMover>();
        if (hero == null) return;
        Vector2 hp = hero.transform.position;

        if (airlockAnchor != null && Vector2.Distance(hp, airlockAnchor.position) < 2.4f && Input.GetKeyDown(KeyCode.E))
            menuOpen = !menuOpen;
        else if (airlockAnchor == null || Vector2.Distance(hp, airlockAnchor.position) >= 2.4f)
            menuOpen = false;

        if (menuOpen) HandleChoice();
    }
    private void HandleChoice()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) { menuOpen = false; return; }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            IsRaidActive = true; RaidMinutesElapsed = 0f; menuOpen = false;
            Notify("21:00 — Шлюз открыт. Вылазка началась (Фаза бурана 1). Вернитесь до 05:00!");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) && IsRaidActive)
        {
            CompleteRaidReturn();
            menuOpen = false;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) && !SectorZeroOpened)
        {
            SectorZeroOpened = true; demoEndingShown = true; menuOpen = false;
            ShelterBanterSystem.BroadcastRaidRadio("ЯНУС // КОНТУР-0", "Питание подано. Гермозатвор SECTOR ZERO разблокирован.");
        }
    }

    public void AdvanceActionTime(float gameMinutes)
    {
        if (!IsRaidActive) return;
        RaidMinutesElapsed += gameMinutes;
        if (RaidMinutesElapsed > 480f)
            ShelterBanterSystem.BroadcastRaidRadio("БАЗА", "05:00 ПРОШЛО! Буран накрыл сектор — возвращайся немедленно!");
    }

    public void CompleteRaidReturn()
    {
        bool late = RaidMinutesElapsed > 480f;
        IsRaidActive = false;
        string id = CrewRosterState.Active != null ? CrewRosterState.Active.Id : "snp_kira";
        if (late)
        {
            OperativeHealthState.ApplyHit(id, OperativeHealthState.BodyZone.Legs, 18f, 0f);
            if (ShelterBanterSystem.Instance != null) ShelterBanterSystem.Instance.AdjustMental(id, -18f);
            Notify("ОПОЗДАНИЕ ПОСЛЕ 05:00: часть хабара потеряна в сугробах, получено обморожение ног!");
        }
        else
            Notify("Возвращение до рассвета: весь хабар доставлен на склад без потерь.");
    }

    private void Notify(string msg) { statusMsg = msg; statusTimer = 4.5f; }

    void OnGUI()
    {
        if (statusTimer > 0f) GUI.Box(new Rect(Screen.width * 0.5f - 270f, Screen.height - 215f, 540f, 34f), statusMsg);

        if (IsRaidActive)
        {
            int totalMins = (21 * 60 + Mathf.FloorToInt(RaidMinutesElapsed)) % (24 * 60);
            string clock = $"{totalMins / 60:00}:{totalMins % 60:00}";
            string phase = StormPhase == 1 ? "Фаза 1: Снежный наст" : (StormPhase == 2 ? "Фаза 2: Поземка" : "Фаза 3: УРАГАННЫЙ БУРАН");
            GUI.Box(new Rect(Screen.width * 0.5f - 155f, 16f, 310f, 44f), $"<b>ВРЕМЯ РЕЙДА: {clock}</b> (лимит 05:00)\n{phase}");
        }

        if (menuOpen)
            GUI.Box(new Rect(Screen.width * 0.5f - 215f, Screen.height * 0.5f - 70f, 430f, 130f),
                "<b>ВЕРХНИЙ ШЛЮЗ И КОНТУР «ЯНУС»</b>\n\n" +
                "[1] Начать отсчёт ночной вылазки (21:00 -> 05:00)\n" +
                "[2] Зафиксировать возврат на базу (проверка лимита 05:00)\n" +
                "[3] ФИНАЛ ДЕМКИ: Подать ток на гильотину SECTOR ZERO\n[Esc] Закрыть");

        if (demoEndingShown)
        {
            GUI.Box(new Rect(Screen.width * 0.5f - 250f, Screen.height * 0.5f - 90f, 500f, 165f),
                "<b>CRYOTIDE // AURORA SITE 7 — КОНЕЦ ДЕМО-ВЕРСИИ</b>\n\n" +
                "Гильотинный затвор SECTOR ZERO со скрежетом уходит вверх...\n" +
                "В глубине ангара загорается рельсовый голо-дрон «Януса».\n\n" +
                "<b>ДОБАВЬТЕ CRYOTIDE В СПИСОК ЖЕЛАЕМОГО STEAM!</b>\n[Нажмите Backspace, чтобы скрыть титр]");
            if (Input.GetKeyDown(KeyCode.Backspace)) demoEndingShown = false;
        }
    }
}

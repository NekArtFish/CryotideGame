using UnityEngine;

/// <summary>
/// Интерактивный медпункт (привязка к Upper_MedCotFrame): ручной выбор лечения, дробные бинты % и био-коагуляция «Талассой».
/// </summary>
public class SmartMedicalModule : MonoBehaviour
{
    [Range(0f, 100f)] public float NormalBandagePct = 100f;
    [Range(0f, 100f)] public float SterileBandagePct = 100f;
    public int MedicineCount = 1;
    public int ThalassaCharges = 2;

    private Transform medAnchor;
    private bool menuOpen;
    private string statusMsg = "";
    private float statusTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Object.FindFirstObjectByType<ShelterPlayerMover>() != null && Object.FindFirstObjectByType<SmartMedicalModule>() == null)
            new GameObject("SmartMedicalModule").AddComponent<SmartMedicalModule>();
    }

    void Update()
    {
        if (medAnchor == null) { var go = GameObject.Find("Upper_MedCotFrame"); if (go != null) medAnchor = go.transform; }
        string activeId = CrewRosterState.Active != null ? CrewRosterState.Active.Id : "snp_kira";
        OperativeHealthState.TickVitals(activeId, Time.deltaTime);
        if (statusTimer > 0f) statusTimer -= Time.deltaTime;

        var hero = Object.FindFirstObjectByType<ShelterPlayerMover>();
        if (hero == null || medAnchor == null) return;
        if (Vector2.Distance(hero.transform.position, medAnchor.position) < 2.2f)
        {
            if (Input.GetKeyDown(KeyCode.E)) menuOpen = !menuOpen;
            if (Input.GetKeyDown(KeyCode.Escape)) menuOpen = false;
            if (menuOpen) HandleChoice(OperativeHealthState.Get(activeId));
        }
        else menuOpen = false;
    }

    private void HandleChoice(OperativeHealthState.OperativeVitals v)
    {
        float cost = v.TotalWound <= 35f ? 35f : 75f;
        if (Input.GetKeyDown(KeyCode.Alpha1) && v.BleedingRate > 0f)
        {
            v.ManualPressureTimer = 60f;
            if (Random.value < 0.35f) v.HasInfection = true;
            Notify(v.HasInfection ? "Кровь прижата на 60 сек, но занесена ИНФЕКЦИЯ!" : "Кровь прижата на 60 сек (нужен бинт).");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) && NormalBandagePct >= cost)
        {
            NormalBandagePct -= cost; v.BleedingRate = 0f; ReduceWounds(v, 30f);
            Notify($"Обычный бинт (-{cost:0}%): остаток {NormalBandagePct:0}%.");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) && SterileBandagePct >= cost)
        {
            SterileBandagePct -= cost; v.BleedingRate = 0f; v.HasInfection = false; ReduceWounds(v, 45f);
            Notify($"Стерильный бинт (-{cost:0}%): чисто, остаток {SterileBandagePct:0}%.");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4) && MedicineCount > 0)
        {
            MedicineCount--; v.HasInfection = false; v.ThalassaResonance = Mathf.Max(0f, v.ThalassaResonance - 30f); ReduceWounds(v, 35f);
            Notify($"Лекарства приняты (осталось {MedicineCount}). Инфекция и резонанс снижены.");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5) && ThalassaCharges > 0 && v.BleedingRate > 0f)
        {
            ThalassaCharges--; v.BleedingRate = 0f; v.ThalassaResonance = Mathf.Clamp(v.ThalassaResonance + 35f, 0f, 100f);
            if (ShelterBanterSystem.Instance != null) ShelterBanterSystem.Instance.AdjustMental(v.Id, -12f);
            Notify($"Био-коагуляция «Талассой»: сосуды запечатаны! Резонанс: {v.ThalassaResonance:0}%.");
        }
    }

    private void ReduceWounds(OperativeHealthState.OperativeVitals v, float amt)
    {
        v.HeadWound = Mathf.Max(0f, v.HeadWound - amt);
        v.TorsoWound = Mathf.Max(0f, v.TorsoWound - amt);
        v.LegsWound = Mathf.Max(0f, v.LegsWound - amt);
    }

    private void Notify(string msg) { statusMsg = msg; statusTimer = 3.8f; menuOpen = false; }

    void OnGUI()
    {
        if (statusTimer > 0f) GUI.Box(new Rect(Screen.width * 0.5f - 260f, Screen.height - 135f, 520f, 34f), statusMsg);
        if (!menuOpen) return;
        string id = CrewRosterState.Active != null ? CrewRosterState.Active.Id : "snp_kira";
        var v = OperativeHealthState.Get(id);
        float cost = v.TotalWound <= 35f ? 35f : 75f;
        GUI.Box(new Rect(Screen.width * 0.5f - 230f, Screen.height * 0.5f - 95f, 460f, 180f),
            $"<b>МЕДПУНКТ</b> | HP: {v.Hp:0} | Раны (Г/Т/Н): {v.HeadWound:0}/{v.TorsoWound:0}/{v.LegsWound:0}% | Резонанс: {v.ThalassaResonance:0}%\n\n" +
            "[1] Зажать рану вручную (60 сек, не лечит рану, риск инфекции 35%)\n" +
            $"[2] Обычный бинт ({NormalBandagePct:0}%) — расход {cost:0}%\n" +
            $"[3] Стерильный бинт ({SterileBandagePct:0}%) — расход {cost:0}%, без инфекции\n" +
            $"[4] Лекарства ({MedicineCount} шт.) — лечит инфекцию и выводит «Талассу»\n" +
            $"[5] Приварка «Талассой» ({ThalassaCharges} зар.) — мгновенно стоп кровь (+35% резонанс)\n[Esc] Закрыть");
    }
}

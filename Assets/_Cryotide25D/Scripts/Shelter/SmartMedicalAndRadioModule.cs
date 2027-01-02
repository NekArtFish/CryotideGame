using UnityEngine;

/// <summary>
/// Умная медицина (дробный расход % бинтов, риск инфекции) и локальное радио базы AURORA SITE 7.
/// Привязывается напрямую к объектам Upper_MedCotFrame и RadioDesk_Top.
/// </summary>
public class SmartMedicalAndRadioModule : MonoBehaviour
{
    [Header("Запасы аптечки (в % для бинтов)")]
    public int RagCount = 2;
    [Range(0f, 100f)] public float NormalBandagePct = 100f;
    [Range(0f, 100f)] public float SterileBandagePct = 100f;
    public int MedicineCount = 1;

    [Header("Состояние активного бойца")]
    [Range(0f, 100f)] public float WoundSeverity = 35f;
    public bool HasInfection = false;
    public bool RadioMusicOn = true;

    private Transform medAnchor, radioAnchor;
    private AudioSource radioAudio;
    private float statusTimer, moraleTickTimer = 12f, phantomRadioTimer = 28f;
    private string statusText = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoAttach()
    {
        if (Object.FindFirstObjectByType<ShelterPlayerMover>() != null && Object.FindFirstObjectByType<SmartMedicalAndRadioModule>() == null)
            new GameObject("SmartMedicalAndRadioModule").AddComponent<SmartMedicalAndRadioModule>();
    }

    void Start()
    {
        var medGo = GameObject.Find("Upper_MedCotFrame");
        medAnchor = medGo != null ? medGo.transform : null;

        var radioGo = GameObject.Find("RadioDesk_Top");
        radioAnchor = radioGo != null ? radioGo.transform : null;
        SetupProceduralRadioAudio();
    }

    void Update()
    {
        if (medAnchor == null) { var m = GameObject.Find("Upper_MedCotFrame"); if (m != null) medAnchor = m.transform; }
        if (radioAnchor == null) { var r = GameObject.Find("RadioDesk_Top"); if (r != null) radioAnchor = r.transform; }

        HandleInteraction();
        UpdateRadioAttenuationAndMorale();
        if (statusTimer > 0f) statusTimer -= Time.deltaTime;
    }

    private void HandleInteraction()
    {
        var hero = Object.FindFirstObjectByType<ShelterPlayerMover>();
        if (hero == null) return;
        Vector2 hp = hero.transform.position;

        if (medAnchor != null && Vector2.Distance(hp, medAnchor.position) < 2.2f && Input.GetKeyDown(KeyCode.E))
            ApplyBestTreatment();

        if (radioAnchor != null && Vector2.Distance(hp, radioAnchor.position) < 2.2f && Input.GetKeyDown(KeyCode.E))
        {
            RadioMusicOn = !RadioMusicOn;
            Notify(RadioMusicOn ? "Радиорубка: ламповая волна включена на 1–2 этажи." : "Радиорубка: эфир приглушён.");
        }
    }

    public void ApplyBestTreatment()
    {
        if (HasInfection && MedicineCount > 0)
        {
            MedicineCount--; HasInfection = false; WoundSeverity = Mathf.Max(0f, WoundSeverity - 45f);
            Notify($"Приняты лекарства (осталось {MedicineCount}). Инфекция подавлена.");
            return;
        }
        if (WoundSeverity <= 0f) { Notify("Боец здоров — перевязка не требуется."); return; }

        float needed = WoundSeverity <= 35f ? 35f : 75f;
        if (SterileBandagePct >= needed)
        {
            SterileBandagePct -= needed; WoundSeverity = Mathf.Max(0f, WoundSeverity - 50f); HasInfection = false;
            Notify($"Стерильный бинт (-{needed:0}%): рана обработана, остаток {SterileBandagePct:0}%.");
        }
        else if (NormalBandagePct >= needed)
        {
            NormalBandagePct -= needed; WoundSeverity = Mathf.Max(0f, WoundSeverity - 40f);
            Notify($"Обычный бинт (-{needed:0}%): рана перевязана, остаток {NormalBandagePct:0}%.");
        }
        else if (RagCount > 0)
        {
            RagCount--; WoundSeverity = Mathf.Max(0f, WoundSeverity - 25f);
            if (Random.value < 0.25f) HasInfection = true;
            Notify(HasInfection ? "Перевязка ветошью: рана закрыта, но занесена ИНФЕКЦИЯ!" : "Перевязка ветошью: кровотечение остановлено.");
        }
        else Notify("В медпункте пусто — нужны бинты, ветошь или лекарства!");
    }
    private void SetupProceduralRadioAudio()
    {
        radioAudio = gameObject.AddComponent<AudioSource>();
        radioAudio.loop = true;
        radioAudio.spatialBlend = 0f;
        int sr = 22050, len = sr * 4;
        var clip = AudioClip.Create("AuroraWarmRadio", len, 1, sr, false);
        float[] data = new float[len];
        float[] chord = { 220f, 261.63f, 329.63f, 392f };
        for (int i = 0; i < len; i++)
        {
            float t = (float)i / sr;
            float env = 0.5f + 0.5f * Mathf.Sin(t * Mathf.PI * 0.5f);
            float note = Mathf.Sin(2f * Mathf.PI * chord[(i / (sr)) % chord.Length] * t) * 0.035f * env;
            float vinylCrackle = (Random.value - 0.5f) * 0.008f;
            data[i] = note + vinylCrackle;
        }
        clip.SetData(data, 0);
        radioAudio.clip = clip;
        radioAudio.Play();
    }

    private void UpdateRadioAttenuationAndMorale()
    {
        var hero = Object.FindFirstObjectByType<ShelterPlayerMover>();
        bool inBunker = hero != null && hero.transform.position.y < -0.5f;
        float targetVol = !RadioMusicOn ? 0f : (inBunker ? 0.06f : 0.42f);
        if (radioAudio != null) radioAudio.volume = Mathf.MoveTowards(radioAudio.volume, targetVol, Time.deltaTime * 0.5f);

        if (!RadioMusicOn) return;
        moraleTickTimer -= Time.deltaTime;
        if (moraleTickTimer <= 0f)
        {
            moraleTickTimer = 18f;
            if (ShelterBanterSystem.Instance != null)
                ShelterBanterSystem.Instance.AdjustMental("med_elena", 1.5f);
        }

        phantomRadioTimer -= Time.deltaTime;
        if (phantomRadioTimer <= 0f)
        {
            phantomRadioTimer = Random.Range(35f, 55f);
            ShelterBanterSystem.BroadcastRaidRadio("ЭФИР 72° С.Ш.", "...помехи... ледокол «Борей» держит связь... буран идёт с севера...");
        }
    }

    private void Notify(string msg) { statusText = msg; statusTimer = 3.8f; }

    void OnGUI()
    {
        if (statusTimer > 0f && !string.IsNullOrEmpty(statusText))
            GUI.Box(new Rect(Screen.width * 0.5f - 260f, Screen.height - 135f, 520f, 34f), statusText);
    }
}

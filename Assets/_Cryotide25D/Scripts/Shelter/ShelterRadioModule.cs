using UnityEngine;

/// <summary>
/// Интерактивная радиорубка (привязка к RadioDesk_Top): выбор волны/сканирования эфира и затухание в бункере.
/// </summary>
public class ShelterRadioModule : MonoBehaviour
{
    public bool RadioMusicOn = true;

    private Transform radioAnchor;
    private AudioSource radioAudio;
    private bool menuOpen;
    private float moraleTimer = 18f, statusTimer;
    private string statusMsg = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Object.FindFirstObjectByType<ShelterPlayerMover>() != null && Object.FindFirstObjectByType<ShelterRadioModule>() == null)
            new GameObject("ShelterRadioModule").AddComponent<ShelterRadioModule>();
    }

    void Start()
    {
        var go = GameObject.Find("RadioDesk_Top");
        radioAnchor = go != null ? go.transform : null;
        BuildProceduralRadioClip();
    }

    void Update()
    {
        if (radioAnchor == null) { var go = GameObject.Find("RadioDesk_Top"); if (go != null) radioAnchor = go.transform; }
        if (statusTimer > 0f) statusTimer -= Time.deltaTime;

        var hero = Object.FindFirstObjectByType<ShelterPlayerMover>();
        bool inBunker = hero != null && hero.transform.position.y < -0.5f;
        if (radioAudio != null)
            radioAudio.volume = Mathf.MoveTowards(radioAudio.volume, !RadioMusicOn ? 0f : (inBunker ? 0.06f : 0.42f), Time.deltaTime * 0.5f);

        if (RadioMusicOn && (moraleTimer -= Time.deltaTime) <= 0f)
        {
            moraleTimer = 18f;
            if (ShelterBanterSystem.Instance != null) ShelterBanterSystem.Instance.AdjustMental("med_elena", 1.5f);
        }

        if (hero == null || radioAnchor == null) return;
        if (Vector2.Distance(hero.transform.position, radioAnchor.position) < 2.2f)
        {
            if (Input.GetKeyDown(KeyCode.E)) menuOpen = !menuOpen;
            if (Input.GetKeyDown(KeyCode.Escape)) menuOpen = false;
            if (menuOpen) HandleChoice();
        }
        else menuOpen = false;
    }

    private void HandleChoice()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            RadioMusicOn = !RadioMusicOn;
            statusMsg = RadioMusicOn ? "Радиорубка: ламповая волна включена на 1–2 этажи." : "Радиорубка: музыка выключена.";
            statusTimer = 3.5f; menuOpen = false;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ShelterBanterSystem.BroadcastRaidRadio("СКАНЕР 72° С.Ш.", "Пойман слабый маяк метеовышки-4 и гул траков торговца на севере.");
            menuOpen = false;
        }
    }

    private void BuildProceduralRadioClip()
    {
        radioAudio = gameObject.AddComponent<AudioSource>();
        radioAudio.loop = true; radioAudio.spatialBlend = 0f;
        int sr = 22050, len = sr * 4;
        var clip = AudioClip.Create("AuroraWarmRadio", len, 1, sr, false);
        float[] data = new float[len];
        float[] chord = { 220f, 261.63f, 329.63f, 392f };
        for (int i = 0; i < len; i++)
            data[i] = Mathf.Sin(2f * Mathf.PI * chord[(i / sr) % chord.Length] * ((float)i / sr)) * 0.032f + (Random.value - 0.5f) * 0.007f;
        clip.SetData(data, 0); radioAudio.clip = clip; radioAudio.Play();
    }

    void OnGUI()
    {
        if (statusTimer > 0f) GUI.Box(new Rect(Screen.width * 0.5f - 260f, Screen.height - 175f, 520f, 34f), statusMsg);
        if (menuOpen)
            GUI.Box(new Rect(Screen.width * 0.5f - 205f, Screen.height * 0.5f - 60f, 410f, 110f),
                "<b>РАДИОРУБКА // 72° С.Ш.</b>\n\n[1] Переключить ламповую музыку базы\n[2] Сканировать частоты соседей и торговца\n[Esc] Закрыть");
    }
}

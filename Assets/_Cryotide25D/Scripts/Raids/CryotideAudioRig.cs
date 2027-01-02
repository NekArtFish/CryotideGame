using UnityEngine;

/// <summary>
/// Процедурный звуковой движок Cryotide: синтезирует ветер Арктики, гул реактора, выстрел лука и щелчки UI из кода.
/// </summary>
public class CryotideAudioRig : MonoBehaviour
{
    public static CryotideAudioRig Instance { get; private set; }

    private AudioSource ambientSource;
    private AudioSource sfxSource;
    private AudioClip bowShotClip;
    private AudioClip uiClickClip;
    private AudioClip empBlastClip;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoSpawnAudio()
    {
        if (Instance != null) return;
        GameObject go = new GameObject("Cryotide_ProceduralAudio");
        DontDestroyOnLoad(go);
        Instance = go.AddComponent<CryotideAudioRig>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        ambientSource = gameObject.AddComponent<AudioSource>();
        ambientSource.loop = true;
        ambientSource.volume = 0.22f;
        ambientSource.clip = GenerateArcticWindAndReactorClip();
        ambientSource.Play();

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.volume = 0.45f;
        bowShotClip = GenerateBowSnapClip();
        uiClickClip = GenerateUiClickClip();
        empBlastClip = GenerateEmpPulseClip();
    }

    public static void PlayBowShot() { if (Instance != null) Instance.sfxSource.PlayOneShot(Instance.bowShotClip, 0.65f); }
    public static void PlayUiClick() { if (Instance != null) Instance.sfxSource.PlayOneShot(Instance.uiClickClip, 0.35f); }
    public static void PlayEmpBlast() { if (Instance != null) Instance.sfxSource.PlayOneShot(Instance.empBlastClip, 0.75f); }

    private AudioClip GenerateArcticWindAndReactorClip()
    {
        int rate = 22050;
        int samples = rate * 4;
        float[] data = new float[samples];
        float lp = 0f;
        for (int i = 0; samples > i; i++)
        {
            float t = (float)i / rate;
            float white = Random.Range(-1f, 1f);
            lp = Mathf.Lerp(lp, white, 0.035f + Mathf.Sin(t * 1.57f) * 0.015f);
            float reactorHum = Mathf.Sin(2f * Mathf.PI * 58f * t) * 0.14f + Mathf.Sin(2f * Mathf.PI * 116f * t) * 0.06f;
            data[i] = Mathf.Clamp(lp * 0.85f + reactorHum, -1f, 1f);
        }
        AudioClip clip = AudioClip.Create("ArcticWind_Loop", samples, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
    private AudioClip GenerateBowSnapClip()
    {
        int rate = 22050;
        int samples = (int)(rate * 0.28f);
        float[] data = new float[samples];
        for (int i = 0; samples > i; i++)
        {
            float t = (float)i / rate;
            float env = Mathf.Exp(-t * 16f);
            float freq = Mathf.Lerp(520f, 110f, t / 0.28f);
            float twang = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.6f + Random.Range(-0.35f, 0.35f);
            data[i] = twang * env;
        }
        AudioClip clip = AudioClip.Create("BowSnap_SFX", samples, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private AudioClip GenerateUiClickClip()
    {
        int rate = 22050;
        int samples = (int)(rate * 0.05f);
        float[] data = new float[samples];
        for (int i = 0; samples > i; i++)
        {
            float t = (float)i / rate;
            data[i] = Mathf.Sin(2f * Mathf.PI * 880f * t) * Mathf.Exp(-t * 65f) * 0.5f;
        }
        AudioClip clip = AudioClip.Create("UiClick_SFX", samples, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private AudioClip GenerateEmpPulseClip()
    {
        int rate = 22050;
        int samples = (int)(rate * 0.55f);
        float[] data = new float[samples];
        for (int i = 0; samples > i; i++)
        {
            float t = (float)i / rate;
            float env = Mathf.Exp(-t * 6.5f);
            float sweep = Mathf.Lerp(980f, 48f, t / 0.55f);
            data[i] = (Mathf.Sin(2f * Mathf.PI * sweep * t) * 0.7f + Random.Range(-0.25f, 0.25f)) * env;
        }
        AudioClip clip = AudioClip.Create("EmpPulse_SFX", samples, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) PlayUiClick();
    }
}

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Живая система отношений, привычек, диалогов у печки и модуля визора НЕЙРОКОНТУР на базе AURORA SITE 7.
/// </summary>
public class ShelterBanterSystem : MonoBehaviour
{
    public enum PsychType { Pragmatist, Stoic, Empath, Adventurer }

    [System.Serializable]
    public class CrewProfile
    {
        public string id, name, habitName, persuasionKey;
        public PsychType type;
        [Range(-100f, 100f)] public float resilience; // -100 Надлом <-> +100 Закалка
        public string bondedPartnerId;
        [Range(0f, 100f)] public float bondStrength;
        public bool breakdownTriggeredToday;
    }

    public static ShelterBanterSystem Instance { get; private set; }
    public bool IsNeuroContourUnlocked = false; // Открывается чипом из рейда или на верстаке
    public List<CrewProfile> Crew = new List<CrewProfile>();

    private bool neuroOverlayOpen;
    private string speakerName = "", bubbleText = "", raidChannelText = "";
    private float bubbleTimer, banterCooldown = 9f, raidChannelTimer;
    private Transform bubbleAnchor;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Object.FindFirstObjectByType<ShelterPlayerMover>() != null && Instance == null)
            new GameObject("ShelterBanterSystem").AddComponent<ShelterBanterSystem>();
    }

    void Awake()
    {
        Instance = this;
        Crew = new List<CrewProfile>
        {
            new CrewProfile { id = "snp_kira", name = "Кира", type = PsychType.Pragmatist, habitName = "Крепкий чай", persuasionKey = "Факты, цифры и расчёт", resilience = 20f, bondedPartnerId = "eng_kai", bondStrength = 35f },
            new CrewProfile { id = "car_boris", name = "Борис", type = PsychType.Stoic, habitName = "Табак / самокрутки", persuasionKey = "Прямой разговор и уважение к труду", resilience = 15f, bondedPartnerId = "med_elena", bondStrength = 40f },
            new CrewProfile { id = "med_elena", name = "Елена", type = PsychType.Empath, habitName = "Книги и радио-музыка", persuasionKey = "Забота о людях и совесть", resilience = 10f, bondedPartnerId = "car_boris", bondStrength = 40f },
            new CrewProfile { id = "eng_kai", name = "Кай", type = PsychType.Adventurer, habitName = "Конденсированный кофе", persuasionKey = "Тайны «Талассы» и вызов", resilience = 25f, bondedPartnerId = "snp_kira", bondStrength = 35f }
        };
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V)) ToggleNeuroContour();
        if (bubbleTimer > 0f) bubbleTimer -= Time.deltaTime;
        if (raidChannelTimer > 0f) raidChannelTimer -= Time.deltaTime;

        banterCooldown -= Time.deltaTime;
        if (banterCooldown <= 0f) { RunAmbientBanter(); banterCooldown = Random.Range(15f, 24f); }
        CheckCriticalBreakdowns();
    }

    public void UnlockNeuroContour()
    {
        IsNeuroContourUnlocked = true;
        Say("НЕЙРОКОНТУР", "Биометрический контур визора откалиброван [V].", 4.0f);
    }

    public void AdjustMental(string id, float resilienceDelta, float bondDelta = 0f)
    {
        var p = Crew.Find(x => x.id == id);
        if (p == null) return;
        p.resilience = Mathf.Clamp(p.resilience + resilienceDelta, -100f, 100f);
        if (bondDelta != 0f) p.bondStrength = Mathf.Clamp(p.bondStrength + bondDelta, 0f, 100f);
    }
    private void ToggleNeuroContour()
    {
        if (!IsNeuroContourUnlocked)
        {
            Say("ВИЗОР", "[НЕЙРОКОНТУР: НЕТ МОДУЛЯ — нужен чип из рейда или сборка на верстаке]", 3.5f);
            return;
        }
        neuroOverlayOpen = !neuroOverlayOpen;
    }

    private void CheckCriticalBreakdowns()
    {
        var pipe = Object.FindFirstObjectByType<ThalassaPipelineAndHydroModule>();
        foreach (var p in Crew)
        {
            if (p.resilience > -80f || p.breakdownTriggeredToday) continue;
            p.breakdownTriggeredToday = true;

            if (pipe != null && pipe.BaseTemperatureC < 5f)
            {
                if (pipe.StoveHeatSeconds <= 0f)
                    Say(p.name, "Всё, хватит! Я больше не могу трястись... Пусто?! Ни щепки, ни капли солярки!", 5.0f);
                else
                    Say(p.name, "К чёрту экономию, у меня уже зубы стучат — кидаю полено в топку!", 4.5f);
            }
            else
                Say(p.name, $"Всё достало... Мне просто нужно побыть в тишине ({p.habitName.ToLower()}).", 4.5f);
        }
    }

    private void RunAmbientBanter()
    {
        var hero = Object.FindFirstObjectByType<ShelterPlayerMover>();
        var pipe = Object.FindFirstObjectByType<ThalassaPipelineAndHydroModule>();
        bool nearStove = hero != null && Vector2.Distance(hero.transform.position, new Vector2(-9.2f, 0.6f)) < 3.6f;

        if (pipe != null && pipe.BaseTemperatureC < 5f)
            Say("Борис", "Печь остыла. Ещё час такого дубака — и пальцы к затвору примёрзнут.", 4.2f);
        else if (nearStove)
        {
            int r = Random.Range(0, 4);
            if (r == 0) Say("Кай", "Смотри на манометр: «Таласса» в змеевике греет контур лучше солярки!", 4.5f);
            else if (r == 1) Say("Борис", "Меньше мистики, Кай. Пока в топке сухие дрова — мы живы, и точка.", 4.5f);
            else if (r == 2) Say("Елена", "Хорошо у огня... Только бы ребята на метеовышке тоже дотянули до утра.", 4.5f);
            else Say("Кира", "Не расслабляйтесь у печки. В 21:00 выход в рейд, проверьте снаряжение.", 4.5f);
        }
        else
            Say("Кира", "Снег у шлюза усиливается. Не задерживайтесь на вылазке после 05:00.", 4.0f);
    }

    public static void BroadcastRaidRadio(string speaker, string msg)
    {
        if (Instance == null) return;
        Instance.raidChannelText = $"[РАЦИЯ // {speaker}]: {msg}";
        Instance.raidChannelTimer = 5.5f;
    }

    private void Say(string speaker, string text, float sec)
    {
        speakerName = speaker; bubbleText = text; bubbleTimer = sec;
        var hero = Object.FindFirstObjectByType<ShelterPlayerMover>();
        bubbleAnchor = hero != null ? hero.transform : null;
    }

    void OnGUI()
    {
        if (bubbleTimer > 0f && !string.IsNullOrEmpty(bubbleText))
        {
            Vector3 sp = bubbleAnchor != null && Camera.main != null ? Camera.main.WorldToScreenPoint(bubbleAnchor.position + Vector3.up * 2.15f) : new Vector3(Screen.width * 0.5f, 140f, 0f);
            GUI.Box(new Rect(Mathf.Clamp(sp.x - 195f, 16f, Screen.width - 406f), Mathf.Clamp(Screen.height - sp.y - 46f, 16f, Screen.height - 90f), 390f, 44f), $"<b>{speakerName}:</b> {bubbleText}");
        }
        if (raidChannelTimer > 0f) GUI.Box(new Rect(20f, 20f, 460f, 32f), raidChannelText);
        if (!neuroOverlayOpen || !IsNeuroContourUnlocked) return;

        GUI.Box(new Rect(Screen.width - 340f, 20f, 320f, 225f), "<b>НЕЙРОКОНТУР // ПСИХОГРАММА ЭКИПАЖА</b>");
        for (int i = 0; i < Crew.Count; i++)
        {
            var c = Crew[i];
            string mood = c.resilience >= 0 ? $"Закалка +{c.resilience:0}" : $"Надлом {c.resilience:0}";
            GUI.Label(new Rect(Screen.width - 328f, 48f + i * 44f, 300f, 42f),
                $"<b>{c.name}</b> [{c.type}] — {mood} | Связь: {c.bondStrength:0}%\n<size=10>Радость: {c.habitName} | Ключ: {c.persuasionKey}</size>");
        }
    }
}

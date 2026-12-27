using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Модуль вылазки: Таймер бури, Вес рюкзака (кг) и окно инвентаря по клавише [I].
/// </summary>
public class StormAndWeightSystem : MonoBehaviour
{
    public static StormAndWeightSystem Instance { get; private set; }

    public float raidDurationSec = 240f;
    public float maxCarryWeight = 25f;

    public float CurrentWeight { get; private set; }
    public float StormProgress => Mathf.Clamp01(elapsed / raidDurationSec);
    public static bool IsInventoryOpen { get; private set; }

    private float elapsed, baseRunSpeed;
    private HeroLocomotion25D hero;

    void Awake() { Instance = this; IsInventoryOpen = false; }

    void Start()
    {
        hero = FindFirstObjectByType<HeroLocomotion25D>();
        if (hero != null) baseRunSpeed = hero.runSpeed;
        CurrentWeight = ExpeditionBagData.HeroBagWeight;
    }

    public void AddLootWeight(float kg) { CurrentWeight = Mathf.Clamp(CurrentWeight + kg, 0f, maxCarryWeight + 5f); UpdateEncumbrance(); }

    private void UpdateEncumbrance()
    {
        if (hero == null) return;
        float overRatio = Mathf.Clamp01((CurrentWeight - 12f) / (maxCarryWeight - 12f));
        hero.runSpeed = Mathf.Lerp(baseRunSpeed, baseRunSpeed * 0.65f, overRatio);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I)) IsInventoryOpen = !IsInventoryOpen;
        if (IsInventoryOpen && Input.GetKeyDown(KeyCode.Escape)) IsInventoryOpen = false;

        elapsed += Time.deltaTime;
        if (StormProgress > 0.75f) RenderSettings.fogDensity = Mathf.Lerp(0.018f, 0.085f, (StormProgress - 0.75f) / 0.25f);

        if (elapsed >= raidDurationSec)
        {
            IsInventoryOpen = false; Time.timeScale = 1f; RenderSettings.fog = false;
            RaidSummaryOrchestrator.ProcessRaidCompletion(false);
            SceneManager.LoadScene("Shelter_25D");
        }
    }

    void OnGUI()
    {
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        int totalMins = Mathf.FloorToInt(StormProgress * 300f);
        bool stormAlert = StormProgress >= 0.75f;
        Rect stormRect = new Rect(Screen.width - 375, 14, 355, 32);
        GUI.color = stormAlert ? new Color(0.75f, 0.16f, 0.08f, 0.96f) : new Color(0.12f, 0.26f, 0.36f, 0.96f);
        GUI.DrawTexture(stormRect, Texture2D.whiteTexture); GUI.color = Color.white;
        GUI.Label(stormRect, stormAlert ? $"🌪 БУРЯ НАКРЫВАЕТ! {totalMins / 60:D2}:{totalMins % 60:D2} / 05:00" : $"❄ ДО БУРИ: {totalMins / 60:D2}:{totalMins % 60:D2} / 05:00", st);

        Rect bagRect = new Rect(18, 168, 265, 30);
        GUI.color = CurrentWeight > 15f ? new Color(0.72f, 0.38f, 0.08f, 0.96f) : new Color(0.12f, 0.28f, 0.38f, 0.96f);
        GUI.DrawTexture(bagRect, Texture2D.whiteTexture); GUI.color = Color.white;
        GUI.Label(bagRect, $"🎒 РЮКЗАК: {CurrentWeight:F1}/{maxCarryWeight:F0} кг [I]", st);

        if (IsInventoryOpen) DrawBackpackWindow();
    }

    private void DrawBackpackWindow()
    {
        float w = 540f, h = 340f;
        Rect win = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
        GUI.color = new Color(0.08f, 0.10f, 0.13f, 0.98f); GUI.DrawTexture(win, Texture2D.whiteTexture); GUI.color = Color.white;

        GUIStyle hdr = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        hdr.normal.textColor = new Color(0.95f, 0.78f, 0.35f);
        GUI.Label(new Rect(win.x + 15, win.y + 12, w - 30, 28), $"🎒 РЮКЗАК: {ExpeditionBagData.ActiveCharacterName} ({CurrentWeight:F1} / {maxCarryWeight:F0} кг)", hdr);

        for (int i = 0; 6 > i; i++)
        {
            Rect r = new Rect(win.x + 24, win.y + 52 + i * 36, w - 48, 32);
            var s = ExpeditionBagData.HeroBag[i];
            if (!s.IsEmpty)
            {
                if (GUI.Button(r, $"[{i + 1}] {s.name} ({s.kg:F1} кг) — [Выбросить]")) ExpeditionBagData.RemoveFromHeroBag(i);
            }
            else GUI.Box(r, $"[{i + 1}] — пустая ячейка —");
        }

        if (GUI.Button(new Rect(win.x + w * 0.5f - 120, win.y + 282, 240, 38), "ЗАКРЫТЬ РЮКЗАК [I / ESC]")) IsInventoryOpen = false;
    }
}

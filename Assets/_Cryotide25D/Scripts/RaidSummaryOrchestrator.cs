using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Оркестратор итогов вылазки: реверс-импульс с «Чёрной меткой» и прямой переход в Сундук Склада с ячейками.
/// </summary>
public static class RaidSummaryOrchestrator
{
    public static float PendingLootThalassa = 0f;
    public static bool JustReturnedFromRaid = false;

    public static bool HasPendingSummary { get; private set; }
    public static bool LastRaidSucceeded { get; private set; }
    public static bool UsedReversePulse { get; private set; }
    public static float LastLootThalassa { get; private set; }
    public static float LastCarryWeight { get; private set; }
    public static int LastArrowsLeft { get; private set; }

    public static bool HasBlackMark { get; private set; }
    public static Vector3 BlackMarkPos { get; private set; }
    private static bool pulseUsedThisNight;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession() { HasBlackMark = false; pulseUsedThisNight = false; HasPendingSummary = false; }

    public static void CollectBlackMarkEcho() { HasBlackMark = false; PendingLootThalassa += 5f; }

    public static void ProcessRaidCompletion(bool escapedSafely)
    {
        if (!escapedSafely && !pulseUsedThisNight && ShelterState.Thalassa >= 15f)
        {
            pulseUsedThisNight = true;
            UsedReversePulse = true;
            ShelterState.Thalassa = Mathf.Max(0f, ShelterState.Thalassa - 15f);
            var hero = Object.FindFirstObjectByType<HeroLocomotion25D>();
            if (hero != null) { HasBlackMark = true; BlackMarkPos = hero.transform.position; }
            PendingLootThalassa = 0f;
            ExpeditionBagData.ClearHeroBagOnDeath();
            SyzygyBowCombat.CurrentArrows = 5;
            SceneManager.LoadScene("Sector_B7");
            return;
        }

        pulseUsedThisNight = false;
        UsedReversePulse = false;
        ShelterState.Day++;
        LastRaidSucceeded = escapedSafely;
        LastLootThalassa = escapedSafely ? PendingLootThalassa : 0f;
        LastCarryWeight = escapedSafely ? ExpeditionBagData.HeroBagWeight : 0f;
        LastArrowsLeft = escapedSafely ? SyzygyBowCombat.CurrentArrows : 0;
        HasPendingSummary = true;

        if (escapedSafely)
        {
            ShelterState.Temperature = Mathf.Max(4f, ShelterState.Temperature - 3.5f);
            SquadAndThreatState.SquadMorale = Mathf.Min(100f, SquadAndThreatState.SquadMorale + 5f);
            JustReturnedFromRaid = (LastLootThalassa > 0f);
        }
        else
        {
            ExpeditionBagData.ClearHeroBagOnDeath();
            ShelterState.Hull = Mathf.Max(10f, ShelterState.Hull - 15f);
            SquadAndThreatState.SquadMorale = Mathf.Max(0f, SquadAndThreatState.SquadMorale - 15f);
            JustReturnedFromRaid = false;
        }

        PendingLootThalassa = 0f;
        SyzygyBowCombat.CurrentArrows = 5;
    }

    public static void DismissSummary() => HasPendingSummary = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void HookSceneLoaded() { SceneManager.sceneLoaded -= OnSceneLoaded; SceneManager.sceneLoaded += OnSceneLoaded; }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Shelter_25D" && HasPendingSummary)
            new GameObject("RaidSummary_Overlay").AddComponent<RaidSummaryOverlayDrawer>();
    }
}

public class RaidSummaryOverlayDrawer : MonoBehaviour
{
    void Update()
    {
        if (!RaidSummaryOrchestrator.HasPendingSummary) { Destroy(gameObject); return; }
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape))
            ProceedToChest();
    }

    private void ProceedToChest()
    {
        bool openChest = RaidSummaryOrchestrator.LastRaidSucceeded && (RaidSummaryOrchestrator.LastCarryWeight > 0f || RaidSummaryOrchestrator.LastLootThalassa > 0f);
        RaidSummaryOrchestrator.DismissSummary();
        if (openChest) ShelterChestStation.OpenChest();
        Destroy(gameObject);
    }

    void OnGUI()
    {
        if (!RaidSummaryOrchestrator.HasPendingSummary) return;

        GUI.depth = -100;
        GUI.color = new Color(0.01f, 0.015f, 0.02f, 0.88f); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);

        float w = 620f, h = 350f;
        Rect panel = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
        GUI.color = new Color(0.32f, 0.42f, 0.48f, 1f); GUI.DrawTexture(new Rect(panel.x - 2, panel.y - 2, w + 4, h + 4), Texture2D.whiteTexture);
        GUI.color = new Color(0.09f, 0.11f, 0.14f, 1f); GUI.DrawTexture(panel, Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUIStyle titleSt = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        titleSt.normal.textColor = RaidSummaryOrchestrator.LastRaidSucceeded ? new Color(0.28f, 0.96f, 0.58f) : new Color(1f, 0.36f, 0.28f);
        GUI.Label(new Rect(panel.x + 20, panel.y + 18, w - 40, 34),
            RaidSummaryOrchestrator.LastRaidSucceeded ? $"ДЕНЬ {ShelterState.Day}: ВЫЛАЗКА УСПЕШНО ЗАВЕРШЕНА" : $"ДЕНЬ {ShelterState.Day}: ПРОВАЛ ВЫЛАЗКИ (ГРУЗ ПОТЕРЯН)", titleSt);

        GUIStyle bodySt = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
        bodySt.normal.textColor = Color.white;
        string report = RaidSummaryOrchestrator.LastRaidSucceeded
            ? $"• Добыто энергии Талассы:   +{RaidSummaryOrchestrator.LastLootThalassa:F0}%\n\n• Вынесено груза в рюкзаке:   {RaidSummaryOrchestrator.LastCarryWeight:F1} кг\n\n• Остаток гидро-стрел:   {RaidSummaryOrchestrator.LastArrowsLeft} / 5\n\n• Убежище:   Темп. {ShelterState.Temperature:F1} °C  |  Обшивка {ShelterState.Hull:F0}%  |  Мораль {SquadAndThreatState.SquadMorale:F0}%"
            : $"• Вынесено груза из сектора:   0,0 кг (рюкзак потерян при гибели)\n\n• Остаток гидро-стрел:   0 / 5\n\n• Убежище:   Темп. {ShelterState.Temperature:F1} °C  |  Обшивка {ShelterState.Hull:F0}% (-15%)  |  Мораль {SquadAndThreatState.SquadMorale:F0}% (-15%)";

        GUI.Label(new Rect(panel.x + 36, panel.y + 72, w - 72, 195), report, bodySt);
        if (GUI.Button(new Rect(panel.x + w * 0.5f - 150, panel.y + h - 56, 300, 40), RaidSummaryOrchestrator.LastRaidSucceeded ? "ОТКРЫТЬ СУНДУК СКЛАДА (ЯЧЕЙКИ) [ENTER]" : "ВЕРНУТЬСЯ В УБЕЖИЩЕ [ENTER]"))
            ProceedToChest();
    }
}

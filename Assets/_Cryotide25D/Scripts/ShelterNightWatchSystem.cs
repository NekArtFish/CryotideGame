using UnityEngine;

/// <summary>
/// Система ночного дежурства и ночных событий на базе (налёты мародёров, патрули «Эгиды», перехват буёв).
/// </summary>
public class ShelterNightWatchSystem : MonoBehaviour
{
    public static int GuardOperativeIndex { get; private set; } = 3; // По умолчанию на посту Борис (Носильщик)
    private int lastEvaluatedDay = 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetWatch() => GuardOperativeIndex = 3;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoSpawnOnBase()
    {
        if (Object.FindFirstObjectByType<ShelterPlayerMover>() == null) return;
        if (Object.FindFirstObjectByType<ShelterNightWatchSystem>() != null) return;
        new GameObject("Shelter_NightWatchSystem").AddComponent<ShelterNightWatchSystem>();
    }

    public static void CycleGuard()
    {
        if (CrewRosterState.Roster.Count == 0) return;
        GuardOperativeIndex = (GuardOperativeIndex + 1) % CrewRosterState.Roster.Count;
    }

    void Update()
    {
        if (ShelterState.Day != lastEvaluatedDay)
        {
            lastEvaluatedDay = ShelterState.Day;
            ProcessNightEvent();
        }
    }

    private void ProcessNightEvent()
    {
        int threat = ShelterManager.Instance != null ? ShelterManager.Instance.aegisThreat : 2;
        bool hasGuard = GuardOperativeIndex >= 0 && CrewRosterState.Roster.Count > GuardOperativeIndex &&
                        GuardOperativeIndex != CrewRosterState.ActiveIndex;

        string guardName = hasGuard ? CrewRosterState.Roster[GuardOperativeIndex].DisplayName : "НИКТО";

        if (threat >= 2 || 70f > ShelterState.Hull)
        {
            if (hasGuard)
            {
                ShelterState.Hull = Mathf.Max(20f, ShelterState.Hull - 3f);
                ShelterCrisisAndDictaphoneHUD.AddEntry($"🛡️ ДОЗОР ({guardName})",
                    "Ночью к шлюзу вышли мародёры! Дежурный открыл огонь и отбил налёт (склад спасён, обшивка -3%).",
                    "", new Color(0.35f, 0.92f, 0.65f));
            }
            else
            {
                ShelterState.Hull = Mathf.Max(10f, ShelterState.Hull - 14f);
                ShelterState.Thalassa = Mathf.Max(5f, ShelterState.Thalassa - 8f);
                SquadAndThreatState.SquadMorale = Mathf.Max(10f, SquadAndThreatState.SquadMorale - 6f);
                ShelterCrisisAndDictaphoneHUD.AddEntry("⚠️ ТРЕВОГА ШЛЮЗА",
                    "База осталась без ночного дозора! Мародёры вскрыли шлюз: Обшивка -14%, Таласса -8%!",
                    "", new Color(1f, 0.36f, 0.32f));
            }
        }
        else
        {
            ExpeditionBagData.BaseChest.Add(new ExpeditionBagData.ItemSlot { name = "🔩 Лом с дрейфующего буя", kg = 2.5f });
            ShelterCrisisAndDictaphoneHUD.AddEntry($"🛡️ ДОЗОР ({guardName})",
                "Ночь прошла спокойно. Утром у шлюза выловили дрейфующий буй (+2.5 кг лома на склад).",
                "", new Color(0.30f, 0.85f, 1f));
        }
    }

    void OnGUI()
    {
        if (ShelterInteractable.IsReadingArchive || ShelterChestStation.IsOpen ||
            WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen) return;

        GUI.depth = -14;
        int count = CrewRosterState.Roster.Count;
        if (count == 0) return;

        var guard = CrewRosterState.Roster[Mathf.Clamp(GuardOperativeIndex, 0, count - 1)];
        bool validGuard = GuardOperativeIndex != CrewRosterState.ActiveIndex;

        float x = 540f;
        float y = Screen.height - 88f;
        Rect r = new Rect(x, y, 255f, 74f);

        GUI.color = validGuard ? new Color(0.06f, 0.14f, 0.20f, 0.96f) : new Color(0.34f, 0.14f, 0.10f, 0.96f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true };
        st.normal.textColor = validGuard ? new Color(0.55f, 0.96f, 0.78f) : new Color(1f, 0.65f, 0.45f);

        string status = validGuard
            ? $"🛡️ НОЧНОЙ ДОЗОР ШЛЮЗА:\n{guard.DisplayName} [{guard.RoleTitle}]\n(Клик — сменить дежурного)"
            : $"⚠️ ПОСТ ШЛЮЗА ПУСТ!\n({guard.DisplayName} выбран в рейд)\n(Клик — назначить замену)";

        if (GUI.Button(r, status, st)) CycleGuard();
    }
}

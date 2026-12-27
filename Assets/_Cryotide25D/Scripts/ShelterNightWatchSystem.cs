using UnityEngine;

/// <summary>
/// Система ночного дежурства и налётов: если мародёры не прорвались в шлюз, они закидывают камнями окна!
/// </summary>
public class ShelterNightWatchSystem : MonoBehaviour
{
    public static int GuardOperativeIndex { get; private set; } = 3;
    private int lastEvaluatedDay = 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetWatch() => GuardOperativeIndex = 3;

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

        if (threat >= 2 || 75f > ShelterState.Hull)
        {
            if (hasGuard)
            {
                string windowResult = ShelterWindowsHazardModule.TriggerMarauderStoneAttack();
                ShelterCrisisAndDictaphoneHUD.AddEntry($"🛡️ ДОЗОР ({guardName})",
                    $"Шлюз удержан, но мародёры в отместку швырнули камни! {windowResult}", "", new Color(1f, 0.72f, 0.22f));
            }
            else
            {
                string windowResult = ShelterWindowsHazardModule.TriggerMarauderStoneAttack();
                ShelterState.Hull = Mathf.Max(10f, ShelterState.Hull - 12f);
                ShelterState.Thalassa = Mathf.Max(5f, ShelterState.Thalassa - 7f);
                ShelterCrisisAndDictaphoneHUD.AddEntry("⚠️ НАЛЁТ НА ШЛЮЗ",
                    $"Пост пуст! Обшивка -12%, Таласса -7%. {windowResult}", "", new Color(1f, 0.36f, 0.32f));
            }
        }
        else
        {
            ExpeditionBagData.BaseChest.Add(new ExpeditionBagData.ItemSlot { name = "🔩 Лом с дрейфующего буя", kg = 2.5f });
            ShelterCrisisAndDictaphoneHUD.AddEntry($"🛡️ ДОЗОР ({guardName})",
                "Ночь прошла тихо. Утром у шлюза выловили аварийный буй (+2.5 кг лома).", "", new Color(0.30f, 0.85f, 1f));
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

        // Чётко выше панели виталов (Screen.height - 134) и карточки отряда (Screen.height - 88)
        Rect r = new Rect(16f, Screen.height - 208f, 340f, 66f);
        GUI.color = validGuard ? new Color(0.06f, 0.14f, 0.20f, 0.96f) : new Color(0.34f, 0.14f, 0.10f, 0.96f);
        GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;

        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true };
        st.normal.textColor = validGuard ? new Color(0.55f, 0.96f, 0.78f) : new Color(1f, 0.65f, 0.45f);

        string status = validGuard
            ? $"🛡️ НОЧНОЙ ДОЗОР ШЛЮЗА: {guard.DisplayName} [{guard.RoleTitle}]\n(Клик — сменить дежурного)"
            : $"⚠️ ПОСТ ШЛЮЗА ПУСТ! ({guard.DisplayName} в рейде)\n(Клик — назначить замену)";
        if (GUI.Button(r, status, st)) CycleGuard();
    }
}

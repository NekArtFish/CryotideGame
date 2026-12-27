using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Индивидуальные показатели сытости и усталости каждого из 4 оперативников + Полевой Камбуз.
/// </summary>
public class OperativeVitalsSystem : MonoBehaviour
{
    public class Vitals { public float Hunger = 85f; public float Fatigue = 15f; }
    public static readonly Dictionary<string, Vitals> ById = new Dictionary<string, Vitals>();

    private string toastMsg = "";
    private float toastTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetVitals() => ById.Clear();

    public static Vitals Get(string id)
    {
        if (!ById.TryGetValue(id, out var v)) { v = new Vitals(); ById[id] = v; }
        return v;
    }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        foreach (var op in CrewRosterState.Roster)
        {
            var v = Get(op.Id);
            v.Hunger = Mathf.Max(0f, v.Hunger - Time.deltaTime * 0.14f);
            v.Fatigue = Mathf.Min(100f, v.Fatigue + Time.deltaTime * 0.10f);
        }
    }

    public void FeedOperative(string id, bool hotMeal)
    {
        var v = Get(id);
        float add = hotMeal ? 40f : 20f;
        v.Hunger = Mathf.Min(100f, v.Hunger + add);
        if (hotMeal) SquadAndThreatState.SquadMorale = Mathf.Min(100f, SquadAndThreatState.SquadMorale + 6f);
        toastMsg = hotMeal ? $"🍲 Горячий ужин выдан (+{add:F0}% сытости, +6% морали)!" : $"🥫 Сухпаёк выдан (+{add:F0}% сытости)";
        toastTimer = 2.6f;
    }

    void OnGUI()
    {
        if (ShelterInteractable.IsReadingArchive || ShelterChestStation.IsOpen ||
            WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen || CrewRosterState.Active == null) return;

        GUI.depth = -14;
        var activeV = Get(CrewRosterState.Active.Id);
        Rect panel = new Rect(16f, Screen.height - 134f, 340f, 38f);
        GUI.color = new Color(0.05f, 0.08f, 0.12f, 0.94f); GUI.DrawTexture(panel, Texture2D.whiteTexture); GUI.color = Color.white;

        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        st.normal.textColor = activeV.Hunger > 30f ? new Color(0.55f, 0.95f, 0.72f) : new Color(1f, 0.42f, 0.35f);
        GUI.Label(new Rect(panel.x + 8, panel.y + 4, 215, 30),
            $"🍲 Сытость: {activeV.Hunger:F0}% | 💤 Усталость: {activeV.Fatigue:F0}%", st);

        if (GUI.Button(new Rect(panel.x + 226, panel.y + 6, 106, 26), "🍲 Покормить"))
        {
            if (ExpeditionBagData.TryConsumeScrap(1.5f)) FeedOperative(CrewRosterState.Active.Id, true);
            else { toastMsg = "⚠️ Нужно 1.5 кг припасов/лома для камбуза!"; toastTimer = 2.5f; }
        }

        if (toastTimer > 0f)
        {
            Rect tr = new Rect(Screen.width * 0.5f - 280f, 40f, 560f, 30f);
            GUI.color = new Color(0.08f, 0.42f, 0.28f, 0.99f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            st.alignment = TextAnchor.MiddleCenter; st.normal.textColor = Color.white;
            GUI.Label(tr, toastMsg, st);
        }
    }
}


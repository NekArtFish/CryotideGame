using UnityEngine;

/// <summary>
/// Нижняя панель отряда с выровненными по высоте квадратными аватарками классов.
/// </summary>
public class CrewSquadSwitcherHUD : MonoBehaviour
{
    private GUIStyle cachedBtnStyle;
    private GUIStyle cachedPerkStyle;

    void Start() => CrewRosterState.ApplyActiveSuitTint();

    void OnGUI()
    {
        if (ShelterInteractable.IsReadingArchive || ShelterChestStation.IsOpen ||
            WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen || CrewRosterState.Active == null) return;

        if (cachedBtnStyle == null)
            cachedBtnStyle = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };

        if (cachedPerkStyle == null)
        {
            cachedPerkStyle = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            cachedPerkStyle.normal.textColor = new Color(0.95f, 0.78f, 0.32f);
        }

        GUI.depth = -15;
        int count = CrewRosterState.Roster.Count;
        float cardW = 126f;
        float panelW = Mathf.Max(460f, count * (cardW + 4f) + 12f);
        float panelH = 76f;
        float x0 = 16f, y0 = Screen.height - panelH - 12f;

        GUI.color = new Color(0.05f, 0.08f, 0.12f, 0.96f);
        GUI.DrawTexture(new Rect(x0, y0, panelW, panelH), Texture2D.whiteTexture);
        GUI.color = Color.white;

        for (int i = 0; count > i; i++)
        {
            var op = CrewRosterState.Roster[i];
            bool active = (i == CrewRosterState.ActiveIndex);
            Rect r = new Rect(x0 + 6f + i * (cardW + 4f), y0 + 6f, cardW, 42f);

            GUI.color = active ? new Color(0.14f, 0.56f, 0.78f, 1f) : new Color(0.10f, 0.15f, 0.21f, 1f);
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = Color.white;

            Texture2D avatar = OperativePortraitBank.GetPortrait(op.Id, op.SuitTint);
            if (avatar != null)
                GUI.DrawTexture(new Rect(r.x + 3f, r.y + 3f, 36f, 36f), avatar, ScaleMode.ScaleAndCrop);

            cachedBtnStyle.normal.textColor = active ? Color.white : new Color(0.75f, 0.88f, 0.96f);
            if (GUI.Button(r, "", GUIStyle.none)) CrewRosterState.SelectOperative(i);
            GUI.Label(new Rect(r.x + 43f, r.y + 3f, r.width - 45f, 36f), $"{op.DisplayName}\n[{op.RoleTitle}]", cachedBtnStyle);
        }

        var cur = CrewRosterState.Active;
        GUI.Label(new Rect(x0 + 10f, y0 + 51f, panelW - 20f, 20f), $"★ {cur.DisplayName} ({cur.MaxWeight:F0} кг | {cur.BagSlots} яч.): {cur.PerkSummary}", cachedPerkStyle);
    }
}

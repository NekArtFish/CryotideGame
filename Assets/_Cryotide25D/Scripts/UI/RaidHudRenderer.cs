using UnityEngine;

/// <summary>
/// Отрисовка боевого HUD вылазки (HP, зоны ранений Г/Т/Н, резервуар «Талассы» и 3 слота гаджетов).
/// </summary>
public class RaidHudRenderer : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Object.FindFirstObjectByType<ShelterPlayerMover>() == null && Object.FindFirstObjectByType<RaidHudRenderer>() == null)
            new GameObject("RaidHudRenderer").AddComponent<RaidHudRenderer>();
    }

    void Update()
    {
        string id = CrewRosterState.Active != null ? CrewRosterState.Active.Id : "snp_kira";
        OperativeHealthState.TickVitals(id, Time.deltaTime);
        ThalassaTankState.Tick(Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Alpha1)) RaidGadgetSlots.SelectSlot(1);
        if (Input.GetKeyDown(KeyCode.Alpha2)) RaidGadgetSlots.SelectSlot(2);
        if (Input.GetKeyDown(KeyCode.Alpha3)) RaidGadgetSlots.SelectSlot(3);
        if (Input.GetKeyDown(KeyCode.H)) ThalassaTankState.TryFieldCoagulation(id);
    }

    void OnGUI()
    {
        if (ThalassaTankState.LastEventTimer > 0f)
            GUI.Box(new Rect(Screen.width * 0.5f - 250f, Screen.height - 125f, 500f, 32f), ThalassaTankState.LastEventMsg);

        string id = CrewRosterState.Active != null ? CrewRosterState.Active.Id : "snp_kira";
        var v = OperativeHealthState.Get(id);

        GUI.Box(new Rect(18f, Screen.height - 138f, 345f, 120f), "");
        GUI.Label(new Rect(30f, Screen.height - 132f, 320f, 22f),
            $"<b>HP: {v.Hp:0}/100</b>  |  Раны Г/Т/Н: {v.HeadWound:0}/{v.TorsoWound:0}/{v.LegsWound:0}%");

        string bleed = v.BleedingRate > 0f ? "<color=#ff5555>КРОВЬ! [H — приварить «Талассой»]</color>" : "Кровотечения нет";
        GUI.Label(new Rect(30f, Screen.height - 110f, 320f, 20f), bleed);
        GUI.Label(new Rect(30f, Screen.height - 88f, 320f, 22f),
            $"<b>РЕЗЕРВУАР «ТАЛАССЫ»: {ThalassaTankState.CurrentPct:0}%</b>  (Резонанс: {v.ThalassaResonance:0}%)");

        string g0 = FormatSlot(1), g1 = FormatSlot(2), g2 = FormatSlot(3);
        GUI.Label(new Rect(30f, Screen.height - 62f, 320f, 36f), $"{g0}   {g1}\n{g2}");
    }

    private string FormatSlot(int slot)
    {
        string text = $"[{slot}] {RaidGadgetSlots.Names[slot - 1]} ({RaidGadgetSlots.Charges[slot - 1]})";
        return RaidGadgetSlots.ActiveSlot == slot ? $"<b><color=#22eeff>{text}</color></b>" : text;
    }
}

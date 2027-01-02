using System.Collections.Generic;
using UnityEngine;

public interface IOperativeClassModule
{
    string Id { get; }
    string DisplayName { get; }
    string RoleTitle { get; }
    string PerkSummary { get; }
    float MaxWeight { get; }
    int BagSlots { get; }
    float TorchSpeedMult { get; }
    float HackZoneBonus { get; }
    float MedHealMult { get; }
    Color SuitTint { get; }
}

public static class CrewRosterState
{
    public static readonly List<IOperativeClassModule> Roster = new List<IOperativeClassModule>();
    public static int ActiveIndex { get; private set; }
    public static IOperativeClassModule Active => Roster.Count > 0 ? Roster[Mathf.Clamp(ActiveIndex, 0, Roster.Count - 1)] : null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void InitRegistry()
    {
        Roster.Clear();
        ActiveIndex = 0;

        Register(new ScoutKiraModule());
        Register(new EngineerKaiModule());
        Register(new MedicElenaModule());
        Register(new CarrierBorisModule());
    }

    public static void Register(IOperativeClassModule module)
    {
        if (module != null) Roster.Add(module);
    }

    public static bool SelectOperative(int index)
    {
        if (0 > index || index >= Roster.Count) return false;
        ActiveIndex = index;
        ExpeditionBagData.ActiveCharacterName = Active.DisplayName;
        ApplyActiveSuitTint();
        return true;
    }

    public static void ApplyActiveSuitTint()
    {
        if (Active == null) return;

        if (ShelterSquadController.Instance != null)
            ShelterSquadController.Instance.SwitchToMember(ActiveIndex);

        var raidHero = Object.FindFirstObjectByType<HeroLocomotion25D>();
        if (raidHero != null && raidHero.GetComponentInChildren<SkinnedMeshRenderer>() == null)
            foreach (var r in raidHero.GetComponentsInChildren<Renderer>()) r.material.color = Active.SuitTint;
    }
}

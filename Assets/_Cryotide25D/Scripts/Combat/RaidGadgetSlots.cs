using UnityEngine;

/// <summary>
/// Тактические слоты гаджетов бойца в рейде (SOLID: только состояние и переключение 3 слотов).
/// </summary>
public static class RaidGadgetSlots
{
    public static int ActiveSlot = 1;
    public static readonly string[] Names = { "Приманка-импульс", "Дымовая шашка", "Сенсор-маяк" };
    public static readonly int[] Charges = { 2, 1, 2 };

    public static void SelectSlot(int slotIndex1To3)
    {
        ActiveSlot = Mathf.Clamp(slotIndex1To3, 1, 3);
    }

    public static bool TryUseActiveGadget(out string usedName)
    {
        int idx = ActiveSlot - 1;
        usedName = Names[idx];
        if (Charges[idx] <= 0) return false;
        Charges[idx]--;
        return true;
    }

    public static void ResetDefaults()
    {
        ActiveSlot = 1;
        Charges[0] = 2;
        Charges[1] = 1;
        Charges[2] = 2;
    }
}

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Единая модель ячеек личного рюкзака персонажа (6 слотов) и Сундука Склада убежища (12+ слотов).
/// </summary>
public static class ExpeditionBagData
{
    public struct ItemSlot
    {
        public string name;
        public float thalassa;
        public float kg;
        public int arrows;
        public bool IsEmpty => string.IsNullOrEmpty(name);
    }

    public static string ActiveCharacterName = "КИРА";
    public static readonly ItemSlot[] HeroBag = new ItemSlot[6];
    public static readonly List<ItemSlot> BaseChest = new List<ItemSlot>(24);
    public static int ChestLevel = 1;

    public static int MaxChestSlots => 6 + ChestLevel * 6;
    public static float HeroBagWeight
    {
        get { float w = 0f; for (int i = 0; 6 > i; i++) w += HeroBag[i].kg; return w; }
    }
    public static float StoredScrapKg
    {
        get { float sum = 0f; for (int i = 0; BaseChest.Count > i; i++) sum += BaseChest[i].kg; return sum; }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetAll()
    {
        ActiveCharacterName = "КИРА";
        for (int i = 0; 6 > i; i++) HeroBag[i] = default;
        BaseChest.Clear();
        ChestLevel = 1;
    }

    public static bool TryAddToHeroBag(ItemSlot item)
    {
        for (int i = 0; 6 > i; i++)
        {
            if (HeroBag[i].IsEmpty)
            {
                HeroBag[i] = item;
                RaidSummaryOrchestrator.PendingLootThalassa += item.thalassa;
                if (item.arrows > 0) SyzygyBowCombat.CurrentArrows = Mathf.Min(5, SyzygyBowCombat.CurrentArrows + item.arrows);
                StormAndWeightSystem.Instance?.AddLootWeight(item.kg);
                return true;
            }
        }
        return false;
    }

    public static void RemoveFromHeroBag(int idx)
    {
        if (0 > idx || idx >= 6 || HeroBag[idx].IsEmpty) return;
        ItemSlot it = HeroBag[idx];
        RaidSummaryOrchestrator.PendingLootThalassa = Mathf.Max(0f, RaidSummaryOrchestrator.PendingLootThalassa - it.thalassa);
        if (it.arrows > 0) SyzygyBowCombat.CurrentArrows = Mathf.Max(0, SyzygyBowCombat.CurrentArrows - it.arrows);
        StormAndWeightSystem.Instance?.AddLootWeight(-it.kg);
        HeroBag[idx] = default;
    }

    public static void ClearHeroBagOnDeath() { for (int i = 0; 6 > i; i++) HeroBag[i] = default; }

    public static bool TransferHeroSlotToChest(int bagIdx)
    {
        if (0 > bagIdx || bagIdx >= 6 || HeroBag[bagIdx].IsEmpty || BaseChest.Count >= MaxChestSlots) return false;
        ItemSlot it = HeroBag[bagIdx];
        HeroBag[bagIdx] = default;
        if (it.thalassa > 0f) ShelterState.Thalassa = Mathf.Min(100f, ShelterState.Thalassa + it.thalassa);
        else BaseChest.Add(it);
        return true;
    }

    public static bool TransferChestSlotToHero(int chestIdx)
    {
        if (0 > chestIdx || chestIdx >= BaseChest.Count) return false;
        for (int i = 0; 6 > i; i++)
        {
            if (HeroBag[i].IsEmpty)
            {
                HeroBag[i] = BaseChest[chestIdx];
                BaseChest.RemoveAt(chestIdx);
                return true;
            }
        }
        return false;
    }

    public static bool TryUpgradeChest()
    {
        float costKg = ChestLevel * 12f;
        if (costKg > StoredScrapKg) return false;
        float toConsume = costKg;
        for (int i = BaseChest.Count - 1; i >= 0 && toConsume > 0f; i--)
        {
            float take = Mathf.Min(BaseChest[i].kg, toConsume);
            var s = BaseChest[i]; s.kg -= take; toConsume -= take;
            if (0.05f >= s.kg) BaseChest.RemoveAt(i); else BaseChest[i] = s;
        }
        ChestLevel++;
        return true;
    }
}

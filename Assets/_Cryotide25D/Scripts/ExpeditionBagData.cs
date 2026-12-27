using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Единая модель ячеек личного рюкзака персонажа (6–8 слотов по классу) и Сундука Склада убежища.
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
    public static readonly ItemSlot[] HeroBag = new ItemSlot[8];
    public static readonly List<ItemSlot> BaseChest = new List<ItemSlot>(24);
    public static int ChestLevel = 1;

    public static int ActiveBagSlots => CrewRosterState.Active != null ? Mathf.Clamp(CrewRosterState.Active.BagSlots, 4, 8) : 6;
    public static float ActiveMaxWeight => CrewRosterState.Active != null ? CrewRosterState.Active.MaxWeight : 25f;
    public static int MaxChestSlots => 6 + ChestLevel * 6;

    public static float HeroBagWeight
    {
        get { float w = 0f; for (int i = 0; ActiveBagSlots > i; i++) w += HeroBag[i].kg; return w; }
    }
    public static float StoredScrapKg
    {
        get { float sum = 0f; for (int i = 0; BaseChest.Count > i; i++) sum += BaseChest[i].kg; return sum; }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetAll()
    {
        ActiveCharacterName = "КИРА";
        for (int i = 0; HeroBag.Length > i; i++) HeroBag[i] = default;
        BaseChest.Clear();
        ChestLevel = 1;
    }

    public static bool TryAddToHeroBag(ItemSlot item)
    {
        if (HeroBagWeight + item.kg > ActiveMaxWeight + 0.05f) return false;
        for (int i = 0; ActiveBagSlots > i; i++)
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
        if (0 > idx || idx >= HeroBag.Length || HeroBag[idx].IsEmpty) return;
        ItemSlot it = HeroBag[idx];
        RaidSummaryOrchestrator.PendingLootThalassa = Mathf.Max(0f, RaidSummaryOrchestrator.PendingLootThalassa - it.thalassa);
        if (it.arrows > 0) SyzygyBowCombat.CurrentArrows = Mathf.Max(0, SyzygyBowCombat.CurrentArrows - it.arrows);
        StormAndWeightSystem.Instance?.AddLootWeight(-it.kg);
        HeroBag[idx] = default;
    }

    public static void ClearHeroBagOnDeath() { for (int i = 0; HeroBag.Length > i; i++) HeroBag[i] = default; }

    public static bool TransferHeroSlotToChest(int bagIdx)
    {
        if (0 > bagIdx || bagIdx >= HeroBag.Length || HeroBag[bagIdx].IsEmpty || BaseChest.Count >= MaxChestSlots) return false;
        ItemSlot it = HeroBag[bagIdx];
        HeroBag[bagIdx] = default;
        if (it.thalassa > 0f) ShelterState.Thalassa = Mathf.Min(100f, ShelterState.Thalassa + it.thalassa);
        else BaseChest.Add(it);
        return true;
    }

    public static bool TransferChestSlotToHero(int chestIdx)
    {
        if (0 > chestIdx || chestIdx >= BaseChest.Count) return false;
        if (HeroBagWeight + BaseChest[chestIdx].kg > ActiveMaxWeight + 0.05f) return false;
        for (int i = 0; ActiveBagSlots > i; i++)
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
    public static bool TryConsumeScrap(float costKg)
    {
        if (costKg > StoredScrapKg + 0.05f) return false;
        float toConsume = costKg;
        for (int i = BaseChest.Count - 1; i >= 0 && toConsume > 0f; i--)
        {
            float take = Mathf.Min(BaseChest[i].kg, toConsume);
            var s = BaseChest[i]; s.kg -= take; toConsume -= take;
            if (0.05f >= s.kg) BaseChest.RemoveAt(i); else BaseChest[i] = s;
        }
        return true;
    }

    public static bool UpperBridgeBuilt { get; set; }

}

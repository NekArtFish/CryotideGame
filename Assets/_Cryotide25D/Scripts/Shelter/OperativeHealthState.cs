using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Единый сквозной реестр здоровья и био-резонанса «Талассы» между вылазкой и базой (SOLID: только данные и правила состояния).
/// </summary>
public static class OperativeHealthState
{
    public enum BodyZone { Head, Torso, Legs }

    public class OperativeVitals
    {
        public string Id;
        public float Hp = 100f;
        public float HeadWound, TorsoWound, LegsWound; // Тяжесть раны 0..100%
        public float BleedingRate;                      // Потеря HP в секунду
        public float ManualPressureTimer;               // Таймер зажатия раны рукой
        public bool HasInfection;
        public float ThalassaResonance;                 // Накопленный след «приварки Талассой» 0..100%

        public float TotalWound => Mathf.Clamp(HeadWound + TorsoWound + LegsWound, 0f, 100f);
        public float MoveSpeedMultiplier => LegsWound > 20f ? 0.65f : 1f;
        public bool HasConcussion => HeadWound > 25f;
    }

    private static readonly Dictionary<string, OperativeVitals> Records = new Dictionary<string, OperativeVitals>();

    public static OperativeVitals Get(string operativeId)
    {
        if (string.IsNullOrEmpty(operativeId)) operativeId = "snp_kira";
        if (!Records.TryGetValue(operativeId, out var v))
        {
            v = new OperativeVitals { Id = operativeId, TorsoWound = 30f, BleedingRate = 0.08f };
            Records[operativeId] = v;
        }
        return v;
    }

    public static void ApplyHit(string id, BodyZone zone, float damage, float bleedAdded)
    {
        var v = Get(id);
        v.Hp = Mathf.Max(0f, v.Hp - damage);
        if (zone == BodyZone.Head) v.HeadWound = Mathf.Clamp(v.HeadWound + damage, 0f, 100f);
        else if (zone == BodyZone.Torso) v.TorsoWound = Mathf.Clamp(v.TorsoWound + damage, 0f, 100f);
        else v.LegsWound = Mathf.Clamp(v.LegsWound + damage, 0f, 100f);
        v.BleedingRate = Mathf.Max(v.BleedingRate, bleedAdded);
    }

    public static void TickVitals(string id, float dt)
    {
        var v = Get(id);
        if (v.ManualPressureTimer > 0f) v.ManualPressureTimer -= dt;
        float bleedMult = v.ManualPressureTimer > 0f ? 0.45f : 1f;
        if (v.BleedingRate > 0f) v.Hp = Mathf.Max(0f, v.Hp - v.BleedingRate * bleedMult * dt);
        if (v.HasInfection) v.Hp = Mathf.Max(0f, v.Hp - 0.05f * dt);
    }
}

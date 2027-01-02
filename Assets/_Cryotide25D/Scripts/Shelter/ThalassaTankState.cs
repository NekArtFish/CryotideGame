using UnityEngine;

/// <summary>
/// Резервуар «Талассы» бойца и экстренная полевая био-коагуляция раны (SOLID: только данные и правила расхода «Талассы»).
/// </summary>
public static class ThalassaTankState
{
    public static float CurrentPct = 100f;
    public static string LastEventMsg = "";
    public static float LastEventTimer = 0f;

    public static void Tick(float dt)
    {
        if (LastEventTimer > 0f) LastEventTimer -= dt;
    }

    public static bool TryConsume(float amountPct)
    {
        if (CurrentPct < amountPct) return false;
        CurrentPct = Mathf.Max(0f, CurrentPct - amountPct);
        return true;
    }

    public static void Refill(float amountPct)
    {
        CurrentPct = Mathf.Clamp(CurrentPct + amountPct, 0f, 100f);
    }

    public static bool TryFieldCoagulation(string operativeId)
    {
        var v = OperativeHealthState.Get(operativeId);
        if (v.BleedingRate <= 0f)
        {
            SetEvent("Кровотечения нет.");
            return false;
        }
        if (!TryConsume(35f))
        {
            SetEvent("Недостаточно «Талассы» в резервуаре (нужно 35%).");
            return false;
        }

        v.BleedingRate = 0f;
        v.ThalassaResonance = Mathf.Clamp(v.ThalassaResonance + 35f, 0f, 100f);
        SetEvent($"Био-коагуляция «Талассой»: кровь остановлена! Резонанс {v.ThalassaResonance:0}%.");
        return true;
    }

    private static void SetEvent(string msg)
    {
        LastEventMsg = msg;
        LastEventTimer = 3.5f;
    }
}

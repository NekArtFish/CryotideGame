using UnityEngine;

/// <summary>
/// Параметры и уровни модернизации гидро-лука «Сизигия» (5 узлов прокачки).
/// </summary>
public static class SyzygyBowState
{
    public static int PumpLevel = 1;       // Насос высокого давления (скорость натяжения)
    public static int StabilizerLevel = 1; // Гиро-стабилизатор (длительность замедления)
    public static int NozzleLevel = 1;     // Кавитационные сопла (сила и число рикошетов)

    public static float GetChargeTime() => Mathf.Max(0.5f, 1.3f - (PumpLevel - 1) * 0.2f);
}

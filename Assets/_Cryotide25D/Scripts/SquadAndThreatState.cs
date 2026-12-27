using UnityEngine;

/// <summary>
/// Состояние отряда выживших (здоровье, мораль/обещания) и прогресс проекта «Эгида».
/// </summary>
public static class SquadAndThreatState
{
    public static float KiraHealth = 100f;
    public static float SquadMorale = 75f;     // Настроение/радость отряда (0..100)
    public static int AegisProjectProgress = 1; // Шкала угрозы корпорации «Эгида» (1..10)
}

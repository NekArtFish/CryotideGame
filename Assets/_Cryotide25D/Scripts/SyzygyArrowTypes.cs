using UnityEngine;

/// <summary>
/// Состояние 3 тактических наконечников лука «Сизигия»: Гидро, ЭМИ-импульс и Гарпун-трос.
/// </summary>
public static class SyzygyArrowTypes
{
    public enum ArrowKind { Hydro = 0, Emp = 1, Grapple = 2 }

    public static ArrowKind CurrentKind { get; private set; } = ArrowKind.Hydro;
    public static int EmpCharges { get; set; } = 2;
    public static int GrappleSpools { get; set; } = 2;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetTypes()
    {
        CurrentKind = ArrowKind.Hydro;
        EmpCharges = 2;
        GrappleSpools = 2;
    }

    public static void Select(ArrowKind kind) => CurrentKind = kind;

    public static Color GetActiveColor()
    {
        switch (CurrentKind)
        {
            case ArrowKind.Emp: return new Color(0.68f, 0.35f, 1.0f);
            case ArrowKind.Grapple: return new Color(1.0f, 0.65f, 0.14f);
            default: return new Color(0.15f, 0.95f, 1.0f);
        }
    }
}

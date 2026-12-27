using UnityEngine;

public class ScoutKiraModule : IOperativeClassModule
{
    public string Id => "scout_kira";
    public string DisplayName => "КИРА";
    public string RoleTitle => "РАЗВЕДЧИК";
    public string PerkSummary => "Полный прицел рикошетов «Сизигии» и бесшумный рывок в тени";
    public float MaxWeight => 25f;
    public int BagSlots => 6;
    public float TorchSpeedMult => 1.0f;
    public float HackZoneBonus => 0f;
    public float MedHealMult => 1.0f;
    public Color SuitTint => new Color(0.08f, 0.16f, 0.22f);
}

public class EngineerKaiModule : IOperativeClassModule
{
    public string Id => "eng_kai";
    public string DisplayName => "КАЙ";
    public string RoleTitle => "ИНЖЕНЕР";
    public string PerkSummary => "Резка дверей в 2 раза быстрее, +18% зона взлома и крафт мостика";
    public float MaxWeight => 28f;
    public int BagSlots => 6;
    public float TorchSpeedMult => 2.0f;
    public float HackZoneBonus => 0.18f;
    public float MedHealMult => 1.0f;
    public Color SuitTint => new Color(0.14f, 0.14f, 0.16f);
}

public class MedicElenaModule : IOperativeClassModule
{
    public string Id => "med_elena";
    public string DisplayName => "ЕЛЕНА";
    public string RoleTitle => "МЕДИК";
    public string PerkSummary => "Стимуляторы дают +75% HP и двойная стойкость к крио-буре";
    public float MaxWeight => 22f;
    public int BagSlots => 6;
    public float TorchSpeedMult => 1.0f;
    public float HackZoneBonus => 0f;
    public float MedHealMult => 1.65f;
    public Color SuitTint => new Color(0.32f, 0.40f, 0.46f);
}

public class CarrierBorisModule : IOperativeClassModule
{
    public string Id => "car_boris";
    public string DisplayName => "БОРИС";
    public string RoleTitle => "НОСИЛЬЩИК";
    public string PerkSummary => "Грузоподъёмность 40 кг, 8 ячеек рюкзака и быстрый перенос тел";
    public float MaxWeight => 40f;
    public int BagSlots => 8;
    public float TorchSpeedMult => 1.15f;
    public float HackZoneBonus => 0f;
    public float MedHealMult => 1.0f;
    public Color SuitTint => new Color(0.18f, 0.22f, 0.16f);
}

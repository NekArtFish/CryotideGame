using UnityEngine;

public enum ElementType
{
    None,
    Fire,
    Cryo,
    Toxic,
    Lightning
}

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance;

    [Header("Движение")]
    public float moveSpeed = 7f;

    [Header("Базовое оружие")]
    public int baseDamage = 35;
    public float bulletSpeed = 45f;
    public float fireRate = 4.5f;
    public float attackRange = 22f;

    [Header("Криты")]
    [Range(0f, 100f)] public float critChance = 15f;
    public float critMultiplier = 2.0f;

    [Header("Стихии (Доп. урон в % и эффекты)")]
    public ElementType activeElement = ElementType.None;
    public float fireDamageBonus = 0f;
    public float cryoDamageBonus = 0f;
    public float toxicDamageBonus = 0f;
    public float lightningDamageBonus = 0f;

    void Awake()
    {
        Instance = this;
    }

    public int CalculateShotDamage(out bool isCrit)
    {
        float dmg = baseDamage;

        if (activeElement == ElementType.Fire) dmg *= (1f + fireDamageBonus / 100f);
        else if (activeElement == ElementType.Cryo) dmg *= (1f + cryoDamageBonus / 100f);
        else if (activeElement == ElementType.Toxic) dmg *= (1f + toxicDamageBonus / 100f);
        else if (activeElement == ElementType.Lightning) dmg *= (1f + lightningDamageBonus / 100f);

        isCrit = Random.Range(0f, 100f) <= critChance;
        if (isCrit)
        {
            dmg *= critMultiplier;
        }

        return Mathf.RoundToInt(dmg);
    }
}

using UnityEngine;

public class CombatLevelSystem : MonoBehaviour
{
    public static CombatLevelSystem Instance;

    public int level = 1;
    public int currentXp = 0;
    public int xpToNextLevel = 100;
    public int skillPoints = 0;

    public int barrelTier = 1;
    public int reactorTier = 1;
    public int elementTier = 1;

    void Awake() => Instance = this;

    void Update()
    {
        if (PlayerHealth.Instance != null && PlayerHealth.Instance.isDead) return;

        if (skillPoints > 0)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1) && barrelTier < 5)
            {
                barrelTier++;
                skillPoints--;
                if (PlayerStats.Instance != null && (barrelTier == 3 || barrelTier == 5))
                {
                    PlayerStats.Instance.baseDamage = Mathf.RoundToInt(PlayerStats.Instance.baseDamage * 1.2f);
                }
                DamagePopup.CreateText(transform.position, "СТВОЛ УР." + barrelTier, Color.cyan);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2) && reactorTier < 5)
            {
                reactorTier++;
                skillPoints--;
                if (PlayerStats.Instance != null) PlayerStats.Instance.fireRate *= 1.18f;
                DamagePopup.CreateText(transform.position, "РЕАКТОР УР." + reactorTier, Color.yellow);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3) && elementTier < 5)
            {
                elementTier++;
                skillPoints--;
                if (PlayerStats.Instance != null)
                {
                    PlayerStats.Instance.critChance = Mathf.Min(75f, PlayerStats.Instance.critChance + 6f);
                    PlayerStats.Instance.critMultiplier += 0.25f;
                    PlayerStats.Instance.fireDamageBonus += 25f;
                    PlayerStats.Instance.cryoDamageBonus += 25f;
                    PlayerStats.Instance.toxicDamageBonus += 25f;
                    PlayerStats.Instance.lightningDamageBonus += 25f;
                }
                DamagePopup.CreateText(transform.position, "СТИХИЯ УР." + elementTier, new Color(1f, 0.4f, 0.9f));
            }
        }
    }

    public void AddXp(int amount)
    {
        currentXp += amount;
        while (currentXp >= xpToNextLevel)
        {
            currentXp -= xpToNextLevel;
            LevelUp();
        }
    }

    void LevelUp()
    {
        level++;
        skillPoints++;
        xpToNextLevel = Mathf.RoundToInt(xpToNextLevel * 1.35f);

        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.baseDamage = Mathf.RoundToInt(PlayerStats.Instance.baseDamage * 1.08f);
        }
        if (PlayerHealth.Instance != null)
        {
            PlayerHealth.Instance.maxHp += 15;
            PlayerHealth.Instance.currentHp = Mathf.Min(PlayerHealth.Instance.maxHp, PlayerHealth.Instance.currentHp + 25);
        }

        DamagePopup.CreateText(transform.position + Vector3.up * 0.5f, "LEVEL UP! (" + level + ")", new Color(1f, 0.85f, 0.1f));

        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (Vector3.Distance(transform.position, e.transform.position) <= 6f)
            {
                Vector3 push = (e.transform.position - transform.position).normalized;
                e.transform.position += push * 2.5f;
            }
        }
    }

    public int GetExtraProjectiles()
    {
        return barrelTier / 2;
    }

    void OnGUI()
    {
        if (PlayerHealth.Instance != null && PlayerHealth.Instance.isDead) return;
        if (OutpostBaseUI.isBaseOpen) return;

        float barW = 420f;
        float x = (Screen.width - barW) / 2f;

        GUI.Box(new Rect(x, 15f, barW, 24f), "");
        Color old = GUI.color;
        GUI.color = new Color(0.2f, 0.85f, 0.35f);
        GUI.Box(new Rect(x + 2f, 17f, (barW - 4f) * ((float)currentXp / xpToNextLevel), 20f), "");
        GUI.color = old;

        GUIStyle xpStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        xpStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(x, 15f, barW, 24f), "УРОВЕНЬ БОЯ: " + level + "   (" + currentXp + " / " + xpToNextLevel + " XP)", xpStyle);

        bool canUpgrade = barrelTier < 5 || reactorTier < 5 || elementTier < 5;
        if (skillPoints > 0 && canUpgrade)
        {
            GUIStyle upStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            upStyle.normal.textColor = Color.yellow;
            GUI.Label(new Rect(Screen.width / 2f - 380f, 44f, 760f, 26f), "ОЧКИ (" + skillPoints + "):  [1] Ствол (" + barrelTier + "/5)   [2] Реактор (" + reactorTier + "/5)   [3] Стихия (" + elementTier + "/5)", upStyle);
        }
    }
}

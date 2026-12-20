using UnityEngine;

public class CoreOverheatSystem : MonoBehaviour
{
    public static CoreOverheatSystem Instance;
    public float currentHeat = 0f;
    public float maxHeat = 100f;
    public int coreRank = 1;
    public int maxCoreRank = 6;
    public float blastRadius = 8f;
    private float coolDelayTimer = 0f;

    void Awake() => Instance = this;

    void Update()
    {
        if (PlayerHealth.Instance != null && PlayerHealth.Instance.isDead) return;

        if (coolDelayTimer > 0f) coolDelayTimer -= Time.deltaTime;
        else if (currentHeat > 0f) currentHeat = Mathf.Max(0f, currentHeat - 15f * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space) && currentHeat >= 80f)
        {
            TriggerThermalVent();
        }
    }

    public void AddHeat(float amount)
    {
        currentHeat = Mathf.Min(maxHeat, currentHeat + amount * 0.65f);
        coolDelayTimer = 1.2f;
    }

    public float GetDamageMultiplier()
    {
        float rankBonus = 1f + (coreRank - 1) * 0.2f;
        if (currentHeat >= 80f) return rankBonus * 1.45f;
        if (currentHeat >= 50f) return rankBonus * 1.2f;
        return rankBonus;
    }

    public bool IsElementalOverchargeActive() => currentHeat >= 50f;

    void TriggerThermalVent()
    {
        ElementType elem = PlayerStats.Instance != null ? PlayerStats.Instance.activeElement : ElementType.Fire;
        if (elem == ElementType.None) elem = ElementType.Fire;

        GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(ring.GetComponent(typeof(Collider)));
        ring.transform.position = new Vector3(transform.position.x, 0.1f, transform.position.z);
        ring.transform.localScale = new Vector3(blastRadius * 2f, 0.06f, blastRadius * 2f);
        Renderer r = (Renderer)ring.GetComponent(typeof(Renderer));
        if (r != null) r.material.color = elem == ElementType.Cryo ? Color.cyan : new Color(1f, 0.4f, 0f);
        Destroy(ring, 0.45f);

        int blastDamage = Mathf.RoundToInt((45 + coreRank * 20) * (currentHeat / 100f));
        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (Vector3.Distance(transform.position, e.transform.position) <= blastRadius)
            {
                BugEnemy bug = (BugEnemy)e.GetComponent(typeof(BugEnemy));
                if (bug != null)
                {
                    Vector3 pushDir = (e.transform.position - transform.position).normalized;
                    e.transform.position += pushDir * 3.5f;
                    bug.TakeHit(blastDamage, true, elem);
                }
            }
        }

        if (currentHeat >= 99f && coreRank < maxCoreRank)
        {
            coreRank++;
        }
        currentHeat = 0f;
    }

    void OnGUI()
    {
        if (PlayerHealth.Instance != null && PlayerHealth.Instance.isDead) return;

        int baseDmg = PlayerStats.Instance != null ? PlayerStats.Instance.baseDamage : 35;
        int actualDmg = Mathf.RoundToInt(baseDmg * GetDamageMultiplier());
        int arrows = 5 + (coreRank - 1) * 2;

        GUIStyle labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
        labelStyle.normal.textColor = currentHeat >= 80f ? Color.yellow : Color.cyan;

        string status = currentHeat >= 80f ? " -> ЖМИ SPACE!" : (currentHeat >= 50f ? " [СТИХИЯ]" : "");
        GUI.Label(new Rect(25, 92, 650, 30), "Ядро: " + coreRank + "/" + maxCoreRank + " (Урон: " + actualDmg + " | Веер: " + arrows + ")" + status, labelStyle);

        GUI.Box(new Rect(25, 125, 300, 20), "");
        Color oldColor = GUI.color;
        GUI.color = currentHeat >= 80f ? Color.red : (currentHeat >= 50f ? new Color(1f, 0.5f, 0f) : Color.cyan);
        GUI.Box(new Rect(27, 127, 296f * (currentHeat / maxHeat), 16), "");
        GUI.color = oldColor;
    }
}

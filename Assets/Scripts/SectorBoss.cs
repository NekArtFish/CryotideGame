using UnityEngine;

public class SectorBoss : MonoBehaviour
{
    public static SectorBoss Instance;
    public static bool isVictory = false;

    public string bossName = "МАСТОДОНТ УЛЬЯ";
    public int maxHp = 4500;
    private BugEnemy bugScript;

    void Awake()
    {
        Instance = this;
        isVictory = false;
    }

    void Start()
    {
        bugScript = (BugEnemy)GetComponent(typeof(BugEnemy));
        if (bugScript != null)
        {
            bugScript.hp = maxHp;
            bugScript.speed = 3.1f;
        }
    }

    void OnDestroy()
    {
        if (bugScript != null && bugScript.hp <= 0 && PlayerHealth.Instance != null && !PlayerHealth.Instance.isDead)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector3 offset = new Vector3(Random.Range(-2f, 2f), 0f, Random.Range(-2f, 2f));
                OreDrop.SpawnRandomOre(transform.position + offset, 10);
            }
            isVictory = true;
            Time.timeScale = 0f;
        }
        if (Instance == this) Instance = null;
    }

    void OnGUI()
    {
        if (bugScript == null || bugScript.hp <= 0) return;

        float barW = 520f;
        float x = (Screen.width - barW) / 2f;
        float y = 78f;

        GUI.Box(new Rect(x, y, barW, 28f), "");
        Color old = GUI.color;
        GUI.color = new Color(0.85f, 0.12f, 0.12f);
        float fill = Mathf.Clamp01((float)bugScript.hp / maxHp);
        GUI.Box(new Rect(x + 2f, y + 2f, (barW - 4f) * fill, 24f), "");
        GUI.color = old;

        GUIStyle bossStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        bossStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(x, y, barW, 28f), bossName + "   (" + Mathf.Max(0, bugScript.hp) + " / " + maxHp + ")", bossStyle);
    }
}

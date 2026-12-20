using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance;
    public int maxHp = 200;
    public int currentHp;
    public bool isDead = false;
    private float nextDamageTime;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        currentHp = maxHp;
    }

    void OnCollisionStay(Collision collision)
    {
        if (isDead || SectorBoss.isVictory) return;
        if (collision.gameObject.CompareTag("Enemy") && Time.time >= nextDamageTime)
        {
            TakeDamage(10);
            nextDamageTime = Time.time + 0.75f;
        }
    }

    public void TakeDamage(int dmg)
    {
        if (SectorBoss.isVictory) return;
        currentHp = Mathf.Max(0, currentHp - dmg);
        if (currentHp == 0 && !isDead)
        {
            isDead = true;
            Time.timeScale = 0f;
        }
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold };
        style.normal.textColor = Color.white;

        int kills = WaveSpawner.Instance != null ? WaveSpawner.Instance.bugsKilled : 0;
        int wave = WaveSpawner.Instance != null ? WaveSpawner.Instance.currentWave : 1;

        GUI.Label(new Rect(25, 20, 400, 40), "HP: " + currentHp + " / " + maxHp, style);
        GUI.Label(new Rect(25, 55, 400, 40), "Волна: " + wave + "  |  Убито жуков: " + kills, style);

        if (SectorBoss.isVictory)
        {
            GUI.Box(new Rect(Screen.width / 2f - 240f, Screen.height / 2f - 170f, 480f, 340f), "");

            GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 36, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            titleStyle.normal.textColor = new Color(0.25f, 1f, 0.45f);
            GUI.Label(new Rect(Screen.width / 2f - 220f, Screen.height / 2f - 150f, 440f, 50f), "СЕКТОР ЗАЧИЩЕН!", titleStyle);

            int ti = ResourceInventory.Instance != null ? ResourceInventory.Instance.titaniumOre : 0;
            int qu = ResourceInventory.Instance != null ? ResourceInventory.Instance.quartzRaw : 0;
            int et = ResourceInventory.Instance != null ? ResourceInventory.Instance.etheriumIsotope : 0;

            GUIStyle lootStyle = new GUIStyle(GUI.skin.label) { fontSize = 21, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            lootStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(Screen.width / 2f - 220f, Screen.height / 2f - 85f, 440f, 110f),
                "Добыча отправлена на базу:\nТитан: " + ti + "   |   Кварц: " + qu + "   |   Эфириум: " + et, lootStyle);

            GUIStyle btnStyle = new GUIStyle(GUI.skin.button) { fontSize = 22, fontStyle = FontStyle.Bold };
            if (GUI.Button(new Rect(Screen.width / 2f - 130f, Screen.height / 2f + 65f, 260f, 55f), "Новая вылазка", btnStyle))
            {
                SectorBoss.isVictory = false;
                Time.timeScale = 1f;
                UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            }
            return;
        }

        if (isDead)
        {
            GUIStyle deadStyle = new GUIStyle(GUI.skin.label) { fontSize = 42, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            deadStyle.normal.textColor = Color.red;
            GUI.Label(new Rect(Screen.width / 2f - 200f, Screen.height / 2f - 80f, 400f, 60f), "БОЕЦ ПОГИБ", deadStyle);

            GUIStyle btnStyle = new GUIStyle(GUI.skin.button) { fontSize = 24 };
            if (GUI.Button(new Rect(Screen.width / 2f - 110f, Screen.height / 2f, 220f, 55f), "Начать заново", btnStyle))
            {
                Time.timeScale = 1f;
                UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            }
        }
    }
}

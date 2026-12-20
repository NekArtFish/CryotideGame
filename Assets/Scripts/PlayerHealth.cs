using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance;
    public int maxHp = 200;
    public int currentHp;
    public bool isDead = false;
    private float nextDamageTime;
    private bool deathLootSaved = false;

    void Awake() => Instance = this;

    void Start() => currentHp = maxHp;

    void OnCollisionStay(Collision collision)
    {
        if (isDead || ExtractionPod.isExtracted || ExtractionPod.isMissedPod || OutpostBaseUI.isBaseOpen) return;
        if (collision.gameObject.CompareTag("Enemy") && Time.time >= nextDamageTime)
        {
            TakeDamage(10);
            nextDamageTime = Time.time + 0.75f;
        }
    }

    public void TakeDamage(int dmg)
    {
        if (ExtractionPod.isExtracted || ExtractionPod.isMissedPod || OutpostBaseUI.isBaseOpen) return;
        currentHp = Mathf.Max(0, currentHp - dmg);
        if (currentHp == 0 && !isDead)
        {
            isDead = true;
            if (!deathLootSaved && OutpostStorage.Instance != null && ResourceInventory.Instance != null)
            {
                deathLootSaved = true;
                OutpostStorage.Instance.DepositRunLoot(
                    ResourceInventory.Instance.titaniumOre,
                    ResourceInventory.Instance.quartzRaw,
                    ResourceInventory.Instance.etheriumIsotope,
                    false,
                    false
                );
            }
            Time.timeScale = 0f;
        }
    }

    void OnGUI()
    {
        if (OutpostBaseUI.isBaseOpen) return;

        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold };
        style.normal.textColor = Color.white;

        int kills = WaveSpawner.Instance != null ? WaveSpawner.Instance.bugsKilled : 0;
        int wave = WaveSpawner.Instance != null ? WaveSpawner.Instance.currentWave : 1;

        GUI.Label(new Rect(25, 20, 400, 40), "HP: " + currentHp + " / " + maxHp, style);
        GUI.Label(new Rect(25, 55, 400, 40), "Волна: " + wave + "  |  Убито жуков: " + kills, style);

        if (isDead)
        {
            GUIStyle deadStyle = new GUIStyle(GUI.skin.label) { fontSize = 42, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            deadStyle.normal.textColor = Color.red;
            GUI.Label(new Rect(Screen.width / 2f - 200f, Screen.height / 2f - 100f, 400f, 60f), "БОЕЦ ПОГИБ", deadStyle);

            float ratio = OutpostStorage.Instance != null ? OutpostStorage.Instance.GetEmergencySaveRatio() : 0.25f;
            GUIStyle infoStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            infoStyle.normal.textColor = Color.yellow;
            GUI.Label(new Rect(Screen.width / 2f - 240f, Screen.height / 2f - 35f, 480f, 35f), "Аварийный Контейнер спас " + Mathf.RoundToInt(ratio * 100f) + "% добычи!", infoStyle);

            GUIStyle btnStyle = new GUIStyle(GUI.skin.button) { fontSize = 22, fontStyle = FontStyle.Bold };
            if (GUI.Button(new Rect(Screen.width / 2f - 140f, Screen.height / 2f + 15f, 280f, 55f), "На Аванпост (База)", btnStyle))
            {
                OutpostBaseUI.OpenBase();
            }
        }
    }
}

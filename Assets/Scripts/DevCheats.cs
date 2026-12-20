using UnityEngine;

public class DevCheats : MonoBehaviour
{
    private bool showPanel = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void InitDev()
    {
        GameObject go = new GameObject("DevCheatsManager");
        go.AddComponent(typeof(DevCheats));
        DontDestroyOnLoad(go);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            showPanel = !showPanel;
        }
    }

    void OnGUI()
    {
        GUIStyle hintStyle = new GUIStyle(GUI.skin.label) { fontSize = 13 };
        hintStyle.normal.textColor = new Color(1f, 1f, 1f, 0.55f);
        GUI.Label(new Rect(25f, Screen.height - 28f, 250f, 24f), "[F1] Панель разработчика", hintStyle);

        if (!showPanel) return;

        float x = 25f;
        float y = 165f;
        GUI.Box(new Rect(x, y, 240f, 225f), "DEV-ПАНЕЛЬ (F1)");

        if (GUI.Button(new Rect(x + 15f, y + 30f, 210f, 32f), "+500 всех ресурсов"))
        {
            if (OutpostStorage.Instance != null)
            {
                OutpostStorage.Instance.totalTitanium += 500;
                OutpostStorage.Instance.totalQuartz += 500;
                OutpostStorage.Instance.totalEtherium += 500;
                OutpostStorage.Instance.SaveData();
            }
            if (ResourceInventory.Instance != null)
            {
                ResourceInventory.Instance.titaniumOre += 50;
                ResourceInventory.Instance.quartzRaw += 50;
                ResourceInventory.Instance.etheriumIsotope += 50;
            }
        }

        if (GUI.Button(new Rect(x + 15f, y + 68f, 210f, 32f), "Призвать Босса сейчас"))
        {
            if (WaveSpawner.Instance != null)
            {
                WaveSpawner.Instance.currentWave = 5;
                WaveSpawner.Instance.SendMessage("SpawnBoss", SendMessageOptions.DontRequireReceiver);
            }
        }

        if (GUI.Button(new Rect(x + 15f, y + 106f, 210f, 32f), "Взорвать всех врагов"))
        {
            foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
            {
                BugEnemy bug = (BugEnemy)e.GetComponent(typeof(BugEnemy));
                if (bug != null) bug.ApplyRawDamage(99999, true);
            }
        }

        if (GUI.Button(new Rect(x + 15f, y + 144f, 210f, 32f), "+3 Уровня в бою"))
        {
            if (CombatLevelSystem.Instance != null)
            {
                CombatLevelSystem.Instance.AddXp(5000);
            }
        }

        if (GUI.Button(new Rect(x + 15f, y + 182f, 210f, 32f), "Открыть / Закрыть Базу"))
        {
            if (OutpostBaseUI.isBaseOpen)
            {
                OutpostBaseUI.isBaseOpen = false;
                Time.timeScale = 1f;
            }
            else
            {
                OutpostBaseUI.OpenBase();
            }
        }
    }
}

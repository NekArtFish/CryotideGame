using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public static WaveSpawner Instance;
    public GameObject bugPrefab;
    public float spawnInterval = 1.3f;
    public float spawnRadius = 18f;
    public int bugsKilled = 0;
    public int currentWave = 1;

    private float waveTimer = 20f;
    private float spawnTimer;
    private bool bossSpawned = false;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (PlayerHealth.Instance != null && PlayerHealth.Instance.isDead) return;
        if (SectorBoss.isVictory) return;

        waveTimer -= Time.deltaTime;
        if (Mathf.Sign(waveTimer) == -1f)
        {
            currentWave++;
            waveTimer = 20f;
            spawnInterval = Mathf.Max(0.35f, spawnInterval * 0.85f);

            if (currentWave == 5 && !bossSpawned)
            {
                bossSpawned = true;
                SpawnBoss();
            }
        }

        spawnTimer -= Time.deltaTime;
        if (Mathf.Sign(spawnTimer) == -1f)
        {
            SpawnBug();
            spawnTimer = spawnInterval;
        }
    }

    void SpawnBug()
    {
        if (bugPrefab == null) return;
        Vector2 circle = Random.insideUnitCircle.normalized * spawnRadius;
        Vector3 pos = new Vector3(circle.x, 0.5f, circle.y);

        GameObject bug = Instantiate(bugPrefab, pos, Quaternion.identity);
        BugEnemy enemyScript = (BugEnemy)bug.GetComponent(typeof(BugEnemy));
        if (enemyScript != null)
        {
            float waveScale = Mathf.Pow(1.38f, currentWave - 1);
            enemyScript.hp = Mathf.RoundToInt(40 * waveScale);
            enemyScript.speed += (currentWave - 1) * 0.28f;

            int roll = Random.Range(0, 5);
            if (currentWave >= 3 && roll == 0)
            {
                enemyScript.isAcidBomber = true;
                enemyScript.speed *= 1.3f;
                bug.transform.localScale *= 1.25f;
                Renderer r = (Renderer)bug.GetComponent(typeof(Renderer));
                if (r != null) r.material.color = new Color(0.2f, 0.9f, 0.15f);
            }
            else if (currentWave >= 4 && roll == 1)
            {
                enemyScript.speed *= 1.65f;
                enemyScript.hp = Mathf.RoundToInt(enemyScript.hp * 1.4f);
                bug.transform.localScale = new Vector3(0.85f, 0.85f, 1.4f);
                Renderer r = (Renderer)bug.GetComponent(typeof(Renderer));
                if (r != null) r.material.color = new Color(0.65f, 0.1f, 0.85f);
            }
        }
    }

    void SpawnBoss()
    {
        if (bugPrefab == null) return;
        Vector3 pos = new Vector3(0f, 1.5f, 18f);
        GameObject bossObj = Instantiate(bugPrefab, pos, Quaternion.identity);
        bossObj.transform.localScale = new Vector3(3.2f, 3.2f, 3.2f);

        Renderer r = (Renderer)bossObj.GetComponent(typeof(Renderer));
        if (r != null) r.material.color = new Color(0.55f, 0.05f, 0.05f);

        bossObj.AddComponent(typeof(SectorBoss));
    }

    public void OnBugKilled()
    {
        bugsKilled++;
    }
}

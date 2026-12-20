using UnityEngine;
using System.Collections;

public class BugEnemy : MonoBehaviour
{
    public float speed = 2.0f;
    public int hp = 30;
    public bool isAcidBomber = false;

    private float baseSpeed;
    private Transform target;
    private Renderer rend;
    private Color originalColor;

    private float slowTimer = 0f;
    private float burnTimer = 0f;
    private float burnTickTimer = 0f;
    private int burnDamage = 0;
    private bool isPoisoned = false;

    void Start()
    {
        baseSpeed = speed;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) target = player.transform;

        rend = (Renderer)GetComponent(typeof(Renderer));
        if (rend != null) originalColor = rend.material.color;

        if (GetComponent(typeof(SectorBoss)) == null)
        {
            gameObject.AddComponent(typeof(EnemyHealthBar));
        }
    }

    void Update()
    {
        if (target == null) return;

        float currentSpeed = baseSpeed;
        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;
            currentSpeed = baseSpeed * 0.6f;
        }

        if (burnTimer > 0f)
        {
            burnTimer -= Time.deltaTime;
            burnTickTimer -= Time.deltaTime;
            if (burnTickTimer <= 0f)
            {
                burnTickTimer = 0.8f;
                ApplyRawDamage(burnDamage, false, ElementType.Fire);
            }
        }

        transform.position = Vector3.MoveTowards(transform.position, target.position, currentSpeed * Time.deltaTime);
        transform.LookAt(new Vector3(target.position.x, transform.position.y, target.position.z));
    }

    public void TakeHit(int damage, bool isCrit, ElementType element)
    {
        if (isPoisoned) damage = Mathf.RoundToInt(damage * 1.25f);

        if (element == ElementType.Fire)
        {
            burnTimer = 3.0f;
            burnDamage = Mathf.Max(5, damage / 4);
        }
        else if (element == ElementType.Cryo) slowTimer = 3.0f;
        else if (element == ElementType.Toxic) isPoisoned = true;
        else if (element == ElementType.Lightning) TriggerChainLightning(Mathf.Max(8, damage / 2));

        ApplyRawDamage(damage, isCrit, element);
    }

    void TriggerChainLightning(int chainDmg)
    {
        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (e == gameObject) continue;
            if (Vector3.Distance(transform.position, e.transform.position) <= 5f)
            {
                BugEnemy neighbor = (BugEnemy)e.GetComponent(typeof(BugEnemy));
                if (neighbor != null) neighbor.ApplyRawDamage(chainDmg, false, ElementType.Lightning);
                break;
            }
        }
    }

    public void ApplyRawDamage(int damage, bool isCrit, ElementType elem = ElementType.None)
    {
        hp -= damage;
        DamagePopup.Create(transform.position, damage, isCrit, elem);

        float knockback = isCrit ? 0.45f : 0.2f;
        transform.position -= transform.forward * knockback;
        StartCoroutine(HitFlash(isCrit));

        if (hp <= 0)
        {
            int wave = WaveSpawner.Instance != null ? WaveSpawner.Instance.currentWave : 1;
            OreDrop.SpawnRandomOre(transform.position, wave);

            if (CombatLevelSystem.Instance != null)
            {
                CombatLevelSystem.Instance.AddXp(isAcidBomber ? 35 : 15);
            }

            if (isAcidBomber)
            {
                SpawnAcidPool();
            }

            if (WaveSpawner.Instance != null) WaveSpawner.Instance.OnBugKilled();
            Destroy(gameObject);
        }
    }

    void SpawnAcidPool()
    {
        GameObject pool = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(pool.GetComponent(typeof(Collider)));
        pool.transform.position = new Vector3(transform.position.x, 0.05f, transform.position.z);
        pool.transform.localScale = new Vector3(5.5f, 0.04f, 5.5f);
        Renderer r = (Renderer)pool.GetComponent(typeof(Renderer));
        if (r != null) r.material.color = new Color(0.2f, 0.95f, 0.1f);

        AcidHazard hazard = (AcidHazard)pool.AddComponent(typeof(AcidHazard));
        hazard.radius = 2.75f;
        hazard.tickDamage = 15;

        Destroy(pool, 7f);
    }

    IEnumerator HitFlash(bool isCrit)
    {
        if (rend == null) yield break;
        rend.material.color = isCrit ? Color.yellow : Color.white;
        yield return new WaitForSeconds(0.08f);
        if (rend != null)
        {
            if (slowTimer > 0f) rend.material.color = Color.cyan;
            else if (isPoisoned) rend.material.color = Color.green;
            else rend.material.color = originalColor;
        }
    }
}

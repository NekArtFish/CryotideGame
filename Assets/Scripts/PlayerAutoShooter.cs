using UnityEngine;

public class PlayerAutoShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform modelRoot;
    private float nextFireTime;

    void Start()
    {
        if (modelRoot == null)
        {
            Animator anim = (Animator)GetComponentInChildren(typeof(Animator));
            if (anim != null) modelRoot = anim.transform;
        }
    }

    void Update()
    {
        if (PlayerHealth.Instance != null && PlayerHealth.Instance.isDead) return;
        if (SectorBoss.isVictory) return;
        if (PlayerStats.Instance == null) return;

        Transform nearest = FindNearestEnemy(PlayerStats.Instance.attackRange);
        if (nearest == null) return;

        Vector3 flatLook = nearest.position - transform.position;
        flatLook.y = 0f;

        if (flatLook.sqrMagnitude > 0.01f && modelRoot != null)
        {
            Quaternion targetRot = Quaternion.LookRotation(flatLook);
            modelRoot.rotation = Quaternion.Slerp(modelRoot.rotation, targetRot, 20f * Time.deltaTime);
        }

        if (Time.time >= nextFireTime && bulletPrefab != null)
        {
            Vector3 spawnPos = transform.position + Vector3.up * 0.2f + flatLook.normalized * 1.0f;
            Collider enemyCol = (Collider)nearest.GetComponent(typeof(Collider));
            Vector3 aimPoint = enemyCol != null ? enemyCol.bounds.center : nearest.position;

            Vector3 shootDir = (aimPoint - spawnPos).normalized;

            int extra = CombatLevelSystem.Instance != null ? CombatLevelSystem.Instance.GetExtraProjectiles() : 0;
            int totalShots = 1 + extra;

            for (int i = 0; i < totalShots; i++)
            {
                float angleOffset = 0f;
                if (i == 1) angleOffset = -7f;
                else if (i == 2) angleOffset = 7f;
                else if (i > 2) angleOffset = (i % 2 == 0 ? 1f : -1f) * (7f * ((i + 1) / 2));

                Vector3 finalDir = Quaternion.Euler(0f, angleOffset, 0f) * shootDir;

                GameObject bulletObj = Instantiate(bulletPrefab, spawnPos, Quaternion.LookRotation(finalDir));
                Bullet b = (Bullet)bulletObj.GetComponent(typeof(Bullet));
                if (b != null)
                {
                    bool crit;
                    int rawDmg = PlayerStats.Instance.CalculateShotDamage(out crit);
                    float heatMult = CoreOverheatSystem.Instance != null ? CoreOverheatSystem.Instance.GetDamageMultiplier() : 1f;

                    b.damage = Mathf.RoundToInt(rawDmg * heatMult);
                    b.isCrit = crit;
                    b.speed = PlayerStats.Instance.bulletSpeed;

                    bool overcharged = CoreOverheatSystem.Instance != null && CoreOverheatSystem.Instance.IsElementalOverchargeActive();
                    ElementType activeElem = PlayerStats.Instance.activeElement;
                    if (overcharged && activeElem == ElementType.None) activeElem = ElementType.Fire;
                    b.element = activeElem;
                }
            }

            if (CoreOverheatSystem.Instance != null)
            {
                CoreOverheatSystem.Instance.AddHeat(7f);
            }

            nextFireTime = Time.time + (1f / PlayerStats.Instance.fireRate);
        }
    }

    Transform FindNearestEnemy(float range)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform best = null;
        float minDist = range;

        foreach (GameObject e in enemies)
        {
            float d = Vector3.Distance(transform.position, e.transform.position);
            if (d < minDist) { minDist = d; best = e.transform; }
        }
        return best;
    }
}

using UnityEngine;

public class PlayerSkills : MonoBehaviour
{
    public static PlayerSkills Instance;
    public GameObject bulletPrefab;
    public float volleyCooldown = 4.0f;
    public float dashCooldown = 5.0f;
    public float ultimateCooldown = 12.0f;

    private float volleyTimer = 0f;
    private float dashTimer = 0f;
    private float ultimateTimer = 0f;

    private int aimingSkill = 0; // 0 = нет, 1 = Q (Веер), 3 = R (Орбита)
    private GameObject aimIndicator;

    void Awake() => Instance = this;

    void Update()
    {
        if (PlayerHealth.Instance != null && PlayerHealth.Instance.isDead)
        {
            CancelAiming();
            return;
        }

        if (volleyTimer > 0f) volleyTimer -= Time.deltaTime;
        if (dashTimer > 0f) dashTimer -= Time.deltaTime;
        if (ultimateTimer > 0f) ultimateTimer -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Q) && volleyTimer <= 0f)
        {
            StartAiming(1);
        }

        if (Input.GetKeyDown(KeyCode.E) && dashTimer <= 0f)
        {
            CancelAiming();
            CastDashNova();
            dashTimer = dashCooldown;
        }

        if (Input.GetKeyDown(KeyCode.R) && ultimateTimer <= 0f)
        {
            StartAiming(3);
        }

        if (aimingSkill != 0)
        {
            UpdateAimIndicator();

            if (Input.GetMouseButtonDown(0))
            {
                if (aimingSkill == 1)
                {
                    CastVolley();
                    volleyTimer = volleyCooldown;
                }
                else if (aimingSkill == 3)
                {
                    CastOrbitalStrike();
                    ultimateTimer = ultimateCooldown;
                }
                CancelAiming();
            }
            else if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            {
                CancelAiming();
            }
        }
    }

    void StartAiming(int skillId)
    {
        CancelAiming();
        aimingSkill = skillId;

        aimIndicator = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(aimIndicator.GetComponent(typeof(Collider)));
        Renderer r = (Renderer)aimIndicator.GetComponent(typeof(Renderer));

        if (skillId == 1)
        {
            aimIndicator.transform.localScale = new Vector3(1.2f, 0.04f, 12f);
            if (r != null) r.material.color = new Color(0.2f, 0.9f, 1f);
        }
        else if (skillId == 3)
        {
            aimIndicator.transform.localScale = new Vector3(16f, 0.04f, 16f);
            if (r != null) r.material.color = new Color(1f, 0.4f, 0.1f);
        }
    }

    void UpdateAimIndicator()
    {
        if (aimIndicator == null) return;
        Vector3 mousePos = GetMouseWorldPoint();

        if (aimingSkill == 1)
        {
            Vector3 dir = mousePos - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            dir.Normalize();

            aimIndicator.transform.position = new Vector3(transform.position.x, 0.08f, transform.position.z) + dir * 6f;
            aimIndicator.transform.rotation = Quaternion.LookRotation(dir);
        }
        else if (aimingSkill == 3)
        {
            mousePos.x = Mathf.Clamp(mousePos.x, -23f, 23f);
            mousePos.z = Mathf.Clamp(mousePos.z, -23f, 23f);
            aimIndicator.transform.position = new Vector3(mousePos.x, 0.08f, mousePos.z);
        }
    }

    void CancelAiming()
    {
        aimingSkill = 0;
        if (aimIndicator != null)
        {
            Destroy(aimIndicator);
            aimIndicator = null;
        }
    }

          Vector3 GetMouseWorldPoint()
    {
        if (Camera.main == null) return transform.position + transform.forward * 5f;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        RaycastHit[] hits = Physics.RaycastAll(ray, 100f);
        foreach (RaycastHit h in hits)
        {
            if (h.collider != null && h.collider.CompareTag("Enemy"))
            {
                return h.collider.bounds.center;
            }
        }

        Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, 0.5f, 0f));
        float enter;
        if (groundPlane.Raycast(ray, out enter))
        {
            Vector3 groundPt = ray.GetPoint(enter);
            Collider[] nearby = Physics.OverlapSphere(groundPt, 3.0f);
            foreach (Collider c in nearby)
            {
                if (c.CompareTag("Enemy"))
                {
                    return new Vector3(groundPt.x, c.bounds.center.y, groundPt.z);
                }
            }
            return new Vector3(groundPt.x, 0.5f, groundPt.z);
        }
        return new Vector3(transform.position.x, 0.5f, transform.position.z) + transform.forward * 5f;
    }




         void CastVolley()
    {
        if (bulletPrefab == null || PlayerStats.Instance == null) return;

        Vector3 targetPoint = GetMouseWorldPoint();
        Vector3 spawnOrigin = new Vector3(transform.position.x, targetPoint.y, transform.position.z);

        Vector3 baseFlatDir = targetPoint - spawnOrigin;
        baseFlatDir.y = 0f;
        if (baseFlatDir.sqrMagnitude < 0.01f) baseFlatDir = Vector3.forward;
        baseFlatDir.Normalize();

        int rank = CoreOverheatSystem.Instance != null ? CoreOverheatSystem.Instance.coreRank : 1;
        int count = 5 + (rank - 1) * 2;
        float spread = 26f;
        float startAngle = -spread / 2f;
        float step = spread / Mathf.Max(1, count - 1);

        for (int i = 0; i < count; i++)
        {
            float yaw = startAngle + step * i;
            Vector3 shotDir = Quaternion.Euler(0f, yaw, 0f) * baseFlatDir;
            Vector3 pos = spawnOrigin + shotDir * 1.1f;

            GameObject obj = Instantiate(bulletPrefab, pos, Quaternion.LookRotation(shotDir));
            obj.transform.localScale *= 1.5f;

            Bullet b = (Bullet)obj.GetComponent(typeof(Bullet));
            if (b != null)
            {
                bool crit;
                b.damage = PlayerStats.Instance.CalculateShotDamage(out crit);
                b.isCrit = crit;
                b.speed = PlayerStats.Instance.bulletSpeed;
                b.element = rank >= 2 ? (PlayerStats.Instance.activeElement == ElementType.None ? ElementType.Lightning : PlayerStats.Instance.activeElement) : PlayerStats.Instance.activeElement;
            }
        }
    }



    void CastDashNova()
    {
        Vector3 mousePoint = GetMouseWorldPoint();
        Vector3 dashDir = mousePoint - transform.position;
        dashDir.y = 0f;
        if (dashDir.sqrMagnitude < 0.01f) dashDir = Vector3.forward;
        dashDir.Normalize();

        Vector3 oldPos = transform.position;
        Vector3 newPos = oldPos + dashDir * 6.0f;
        newPos.x = Mathf.Clamp(newPos.x, -23f, 23f);
        newPos.z = Mathf.Clamp(newPos.z, -23f, 23f);
        transform.position = newPos;

        SpawnVisualRing(new Vector3(oldPos.x, 0.08f, oldPos.z), 12f, 0.05f, new Color(0f, 0.85f, 1f), 1.5f);

        int rank = CoreOverheatSystem.Instance != null ? CoreOverheatSystem.Instance.coreRank : 1;
        int dmg = 35 + rank * 15;
        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (Vector3.Distance(oldPos, e.transform.position) <= 6f)
            {
                BugEnemy bug = (BugEnemy)e.GetComponent(typeof(BugEnemy));
                if (bug != null) bug.TakeHit(dmg, false, ElementType.Cryo);
            }
        }
    }

    void CastOrbitalStrike()
    {
        Vector3 targetPos = GetMouseWorldPoint();
        targetPos.x = Mathf.Clamp(targetPos.x, -23f, 23f);
        targetPos.z = Mathf.Clamp(targetPos.z, -23f, 23f);

        SpawnVisualRing(new Vector3(targetPos.x, 0.08f, targetPos.z), 16f, 0.06f, new Color(1f, 0.35f, 0f), 1.0f);
        SpawnVisualRing(new Vector3(targetPos.x, 8f, targetPos.z), 2.5f, 8f, new Color(1f, 0.6f, 0.1f), 0.45f);

        int rank = CoreOverheatSystem.Instance != null ? CoreOverheatSystem.Instance.coreRank : 1;
        int dmg = 140 + rank * 50;

        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (Vector3.Distance(targetPos, e.transform.position) <= 8f)
            {
                BugEnemy bug = (BugEnemy)e.GetComponent(typeof(BugEnemy));
                if (bug != null) bug.TakeHit(dmg, true, ElementType.Fire);
            }
        }
    }

    void SpawnVisualRing(Vector3 pos, float diameter, float height, Color col, float lifeTime)
    {
        GameObject fx = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(fx.GetComponent(typeof(Collider)));
        fx.transform.position = pos;
        fx.transform.localScale = new Vector3(diameter, height, diameter);
        Renderer r = (Renderer)fx.GetComponent(typeof(Renderer));
        if (r != null) r.material.color = col;
        Destroy(fx, lifeTime);
    }

    void OnGUI()
    {
        if (PlayerHealth.Instance != null && PlayerHealth.Instance.isDead) return;
        float w = 155f, h = 55f;
        float x = (Screen.width - (w * 3 + 20f)) / 2f;
        float y = Screen.height - 75f;

        DrawSlot(new Rect(x, y, w, h), aimingSkill == 1 ? "[ЛКМ] ОГОНЬ!" : "[Q] Веер", volleyTimer, aimingSkill == 1);
        DrawSlot(new Rect(x + w + 10f, y, w, h), "[E] Рывок-Лёд", dashTimer, false);
        DrawSlot(new Rect(x + (w + 10f) * 2f, y, w, h), aimingSkill == 3 ? "[ЛКМ] УДАР!" : "[R] Орбита", ultimateTimer, aimingSkill == 3);

        if (aimingSkill != 0)
        {
            GUIStyle hintStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            hintStyle.normal.textColor = Color.yellow;
            GUI.Label(new Rect(Screen.width / 2f - 250f, y - 35f, 500f, 30f), "ЛКМ — применить навык   |   ПКМ / ESC — отмена", hintStyle);
        }
    }

    void DrawSlot(Rect rect, string title, float timer, bool isAiming)
    {
        Color old = GUI.color;
        if (isAiming) GUI.color = new Color(1f, 0.7f, 0.1f, 0.95f);
        else GUI.color = timer <= 0f ? new Color(0.1f, 0.7f, 0.9f, 0.9f) : new Color(0.2f, 0.2f, 0.2f, 0.8f);
        GUI.Box(rect, "");
        GUI.color = old;

        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        style.normal.textColor = (timer <= 0f || isAiming) ? Color.white : Color.gray;
        string status = isAiming ? "ПРИЦЕЛ" : (timer <= 0f ? "ГОТОВ" : timer.ToString("F1") + "с");
        GUI.Label(rect, title + "\n" + status, style);
    }
}

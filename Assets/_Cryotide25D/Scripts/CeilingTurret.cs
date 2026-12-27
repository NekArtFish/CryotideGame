using UnityEngine;

/// <summary>
/// Автономный модуль потолочной турели: проверяет касание красного луча от самой макушки до пяток Киры.
/// </summary>
public class CeilingTurret : MonoBehaviour
{
    public float scanAngle = 62f;
    public float scanSpeed = 1.4f;
    public float range = 8.5f;
    public bool IsDisabled { get; private set; }

    private HeroLocomotion25D hero;
    private LineRenderer laser, shotLine;
    private float shotTimer, fireCooldown;

    void Start()
    {
        hero = FindFirstObjectByType<HeroLocomotion25D>();
        Shader unlit = Shader.Find("Sprites/Default");

        laser = gameObject.AddComponent<LineRenderer>();
        laser.startWidth = 0.04f; laser.endWidth = 0.35f; laser.positionCount = 2;
        laser.material = new Material(unlit);
        laser.startColor = new Color(1f, 0.15f, 0.15f, 0.85f);
        laser.endColor = new Color(1f, 0.15f, 0.15f, 0.08f);

        GameObject sObj = new GameObject("Turret_Shot");
        sObj.transform.SetParent(transform);
        shotLine = sObj.AddComponent<LineRenderer>();
        shotLine.startWidth = 0.12f; shotLine.endWidth = 0.06f; shotLine.positionCount = 2;
        shotLine.material = new Material(unlit);
        shotLine.startColor = Color.yellow; shotLine.endColor = Color.red;
        shotLine.enabled = false;
    }

    public void DisableTurret()
    {
        IsDisabled = true;
        laser.enabled = shotLine.enabled = false;
        transform.localScale = new Vector3(0.7f, 0.25f, 0.7f);
    }

    void Update()
    {
        if (shotTimer > 0f && 0f >= (shotTimer -= Time.deltaTime)) shotLine.enabled = false;
        if (IsDisabled || hero == null) return;

        float angle = Mathf.Sin(Time.time * scanSpeed) * scanAngle;
        Vector3 dir = Quaternion.Euler(0f, 0f, angle) * Vector3.down;
        Vector3 origin = transform.position + Vector3.down * 0.25f;

        float blockedDist = range;
        RaycastHit[] hits = Physics.RaycastAll(origin, dir, range);
        for (int i = 0; hits.Length > i; i++)
        {
            string n = hits[i].transform.name;
            if ((n.Contains("Floor") || n.Contains("Wall") || n.Contains("Bulkhead") || n.Contains("Cover")) && blockedDist > hits[i].distance)
                blockedDist = hits[i].distance;
        }
        Vector3 endPt = origin + dir * blockedDist;
        laser.SetPosition(0, origin); laser.SetPosition(1, endPt);

        fireCooldown -= Time.deltaTime;
        if (!hero.IsHiddenInShadow && IsLaserTouchingHeroBody(origin, endPt) && 0f >= fireCooldown)
        {
            fireCooldown = 0.85f;
            shotLine.SetPosition(0, origin);
            shotLine.SetPosition(1, hero.transform.position + Vector3.up * (hero.IsCrouching ? 0.55f : 1.1f));
            shotLine.enabled = true;
            shotTimer = 0.14f;
            AegisHealthAndAlertHUD.ApplyDamage(20f);
        }
    }

    private bool IsLaserTouchingHeroBody(Vector3 segA, Vector3 segB)
    {
        Vector2 a = new Vector2(segA.x, segA.y), b = new Vector2(segB.x, segB.y), ab = b - a;
        float lenSq = ab.sqrMagnitude;
        if (0.001f >= lenSq) return false;

        float topY = hero.IsCrouching ? 0.96f : 1.82f;
        Vector3 basePos = hero.transform.position;

        // Проверяем всю вертикаль от самых пяток (0.02 м) до самой макушки волос (1.82 м)
        for (float h = 0.02f; topY >= h; h += 0.15f)
        {
            Vector2 p = new Vector2(basePos.x, basePos.y + h);
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
            if (0.28f >= Vector2.Distance(p, a + ab * t)) return true;
        }
        return false;
    }
}

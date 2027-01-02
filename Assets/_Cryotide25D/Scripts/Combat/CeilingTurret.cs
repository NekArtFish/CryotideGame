using UnityEngine;

public class CeilingTurret : MonoBehaviour
{
    public float scanAngle = 54f;
    public float scanSpeed = 0.72f;
    public float range = 14.5f;
    public bool IsDisabled { get; private set; }

    private enum TurretState { Patrol, LockOn, HoldLastSeen, AlertPatrol }
    private TurretState state = TurretState.Patrol;

    private HeroLocomotion25D hero;
    private LineRenderer laser, shotLine;
    private GameObject statusLamp;
    private Material lampMat;
    private ParticleSystem sparkParticles;

    private float scanPhase;
    private float currentAngle;
    private float lockOnTimer;
    private float holdTimer;
    private float shotVisualTimer;
    private float fireCooldown;
    private Vector3 lastKnownHeroPos;

    void Start()
    {
        hero = FindFirstObjectByType<HeroLocomotion25D>();
        Shader unlit = Shader.Find("Sprites/Default");
        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

        laser = gameObject.AddComponent<LineRenderer>();
        laser.startWidth = 0.06f;
        laser.endWidth = 1.25f;
        laser.positionCount = 2;
        laser.material = new Material(unlit);
        laser.startColor = new Color(1f, 0.14f, 0.14f, 0.78f);
        laser.endColor = new Color(1f, 0.14f, 0.14f, 0.06f);

        GameObject sObj = new GameObject("Turret_Shot");
        sObj.transform.SetParent(transform);
        shotLine = sObj.AddComponent<LineRenderer>();
        shotLine.startWidth = 0.12f;
        shotLine.endWidth = 0.06f;
        shotLine.positionCount = 2;
        shotLine.material = new Material(unlit);
        shotLine.startColor = Color.yellow;
        shotLine.endColor = Color.red;
        shotLine.enabled = false;

        statusLamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        statusLamp.name = "Turret_StatusLamp";
        statusLamp.transform.SetParent(transform);
        statusLamp.transform.localPosition = new Vector3(0f, -0.35f, -0.45f);
        statusLamp.transform.localScale = new Vector3(0.22f, 0.22f, 0.22f);
        Destroy(statusLamp.GetComponent<Collider>());
        lampMat = new Material(lit);
        lampMat.EnableKeyword("_EMISSION");
        statusLamp.GetComponent<Renderer>().sharedMaterial = lampMat;
        SetLampColor(new Color(1f, 0.15f, 0.15f), 2.5f);

        GameObject spObj = new GameObject("Turret_Sparks");
        spObj.transform.SetParent(transform);
        spObj.transform.localPosition = new Vector3(0f, -0.25f, 0f);
        sparkParticles = spObj.AddComponent<ParticleSystem>();
        var main = sparkParticles.main;
        main.playOnAwake = false;
        main.loop = true;
        main.startLifetime = 0.45f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 4.2f);
        main.startSize = 0.07f;
        main.startColor = new Color(1f, 0.65f, 0.15f);
        main.gravityModifier = 0.8f;
        var em = sparkParticles.emission;
        em.rateOverTime = 14f;
        var shape = sparkParticles.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.2f;
        var pr = spObj.GetComponent<ParticleSystemRenderer>();
        pr.sharedMaterial = new Material(unlit);
        sparkParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

    }

    private void SetLampColor(Color c, float emissionMult)
    {
        if (lampMat == null) return;
        lampMat.color = c;
        lampMat.SetColor("_EmissionColor", c * emissionMult);
    }

    public void DisableTurret()
    {
        IsDisabled = true;
        if (laser != null) { laser.positionCount = 0; laser.enabled = false; }
        if (shotLine != null) { shotLine.positionCount = 0; shotLine.enabled = false; }
        if (statusLamp != null) statusLamp.SetActive(false);

        transform.localScale = new Vector3(0.72f, 0.24f, 0.72f);
        transform.localRotation = Quaternion.Euler(0f, 0f, -14f);
        if (sparkParticles != null) sparkParticles.Play();
    }

    void Update()
    {
        if (shotVisualTimer > 0f && 0f >= (shotVisualTimer -= Time.deltaTime) && shotLine != null)
            shotLine.enabled = false;

        if (IsDisabled || hero == null) return;

        Vector3 origin = transform.position + Vector3.down * 0.28f;
        Vector3 dir = Vector3.down;

        if (state == TurretState.Patrol || state == TurretState.AlertPatrol)
        {
            float mult = (state == TurretState.AlertPatrol) ? 1.55f : 1.0f;
            scanPhase += Time.deltaTime * scanSpeed * mult;
            currentAngle = Mathf.Sin(scanPhase) * scanAngle;
            dir = Quaternion.Euler(0f, 0f, currentAngle) * Vector3.down;
        }
        else if (state == TurretState.LockOn)
        {
            Vector3 aimPt = hero.transform.position + Vector3.up * (hero.IsCrouching ? 0.55f : 1.15f);
            dir = (aimPt - origin).normalized;
            currentAngle = Vector3.SignedAngle(Vector3.down, dir, Vector3.forward);
        }
        else if (state == TurretState.HoldLastSeen)
        {
            dir = (lastKnownHeroPos - origin).normalized;
        }

        float blockedDist = range;
        RaycastHit[] hits = Physics.RaycastAll(origin, dir, range);
        for (int i = 0; hits.Length > i; i++)
        {
            string n = hits[i].transform.name;
            if ((n.Contains("Floor") || n.Contains("Wall") || n.Contains("Bulkhead") || n.Contains("Cover")) && blockedDist > hits[i].distance)
                blockedDist = hits[i].distance;
        }
        Vector3 endPt = origin + dir * blockedDist;
        laser.SetPosition(0, origin);
        laser.SetPosition(1, endPt);

        bool canSeeHero = CheckTurretLineOfSight(origin, endPt);

        switch (state)
        {
            case TurretState.Patrol:
            case TurretState.AlertPatrol:
                if (canSeeHero)
                {
                    state = TurretState.LockOn;
                    lockOnTimer = 0f;
                    lastKnownHeroPos = hero.transform.position + Vector3.up * 0.9f;
                    SetLampColor(new Color(1f, 0.08f, 0.08f), 5.5f);
                    laser.startColor = new Color(1f, 0.25f, 0.05f, 0.95f);
                }
                break;

            case TurretState.LockOn:
                if (canSeeHero)
                {
                    lastKnownHeroPos = hero.transform.position + Vector3.up * 0.9f;
                    lockOnTimer += Time.deltaTime;
                    if (lockOnTimer >= 2.5f)
                    {
                        fireCooldown -= Time.deltaTime;
                        if (fireCooldown <= 0f)
                        {
                            fireCooldown = 0.75f;
                            shotLine.SetPosition(0, origin);
                            shotLine.SetPosition(1, lastKnownHeroPos);
                            shotLine.enabled = true;
                            shotVisualTimer = 0.14f;
                            AegisHealthAndAlertHUD.ApplyDamage(22f);
                        }
                    }
                }
                else
                {
                    state = TurretState.HoldLastSeen;
                    holdTimer = 10.0f;
                    AlertNearbyDroids();
                    laser.startColor = new Color(1f, 0.55f, 0.1f, 0.85f);
                }
                break;

            case TurretState.HoldLastSeen:
                if (canSeeHero)
                {
                    state = TurretState.LockOn;
                    lockOnTimer = 1.2f;
                    SetLampColor(new Color(1f, 0.08f, 0.08f), 5.5f);
                }
                else
                {
                    holdTimer -= Time.deltaTime;
                    if (holdTimer <= 0f)
                    {
                        state = TurretState.AlertPatrol;
                        SetLampColor(new Color(1f, 0.82f, 0.12f), 4.0f);
                        laser.startColor = new Color(1f, 0.72f, 0.12f, 0.82f);
                    }
                }
                break;
        }
    }

    private bool CheckTurretLineOfSight(Vector3 origin, Vector3 endPt)
    {
        if (hero.IsHiddenInShadow) return false;

        float dx = Mathf.Abs(hero.transform.position.x - transform.position.x);
        float dy = transform.position.y - hero.transform.position.y;
        if (dx < 1.15f && dy > 0f && dy < 3.6f) return false;

        Vector3 targetPt = hero.transform.position + Vector3.up * (hero.IsCrouching ? 0.55f : 1.15f);
        Vector3 toHero = targetPt - origin;
        float dist = toHero.magnitude;
        if (dist > range) return false;

        if (state != TurretState.LockOn && !IsLaserTouchingHeroBody(origin, endPt))
            return false;

        RaycastHit[] hits = Physics.RaycastAll(origin, toHero.normalized, dist);
        for (int i = 0; hits.Length > i; i++)
        {
            string n = hits[i].transform.name;
            if (n.Contains("Floor") || n.Contains("Wall") || n.Contains("Bulkhead") || n.Contains("Cover"))
                return false;
        }
        return true;
    }

    private void AlertNearbyDroids()
    {
        foreach (var d in FindObjectsByType<AegisPatrolEnemy>(FindObjectsSortMode.None))
            if (d != null && !d.IsDowned) d.BoostPatrolAlert(2);
    }
    private bool IsLaserTouchingHeroBody(Vector3 segA, Vector3 segB)
    {
        Vector2 a = new Vector2(segA.x, segA.y), b = new Vector2(segB.x, segB.y), ab = b - a;
        float lenSq = ab.sqrMagnitude;
        if (0.001f >= lenSq) return false;

        float topY = hero.IsCrouching ? 0.96f : 1.82f;
        Vector3 basePos = hero.transform.position;

        for (float h = 0.02f; topY >= h; h += 0.15f)
        {
            Vector2 p = new Vector2(basePos.x, basePos.y + h);
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
            float coneRadius = Mathf.Lerp(0.18f, 0.65f, t);
            if (coneRadius >= Vector2.Distance(p, a + ab * t)) return true;
        }
        return false;
    }

    void OnGUI()
    {
        if (IsDisabled || Camera.main == null) return;
        if (state == TurretState.LockOn)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 0.45f);
            if (sp.z > 0f)
            {
                float left = Mathf.Max(0f, 2.5f - lockOnTimer);
                GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                st.normal.textColor = new Color(1f, 0.35f, 0.25f);
                GUI.Label(new Rect(sp.x - 95f, Screen.height - sp.y - 22f, 190f, 22f), $"🎯 ЗАХВАТ: {left:F1} с!", st);
            }
        }
        else if (state == TurretState.HoldLastSeen || state == TurretState.AlertPatrol)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 0.45f);
            if (sp.z > 0f)
            {
                GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                st.normal.textColor = new Color(1f, 0.85f, 0.15f);
                string tag = state == TurretState.HoldLastSeen ? $"⚠️ ПОИСК ({holdTimer:F0}с)" : "⚠️ ТРЕВОГА";
                GUI.Label(new Rect(sp.x - 80f, Screen.height - sp.y - 22f, 160f, 22f), tag, st);
            }
        }
    }
}

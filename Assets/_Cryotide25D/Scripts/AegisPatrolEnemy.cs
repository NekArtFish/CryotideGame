using UnityEngine;

/// <summary>
/// Модуль дроида «Эгида»: патруль, визуальный заряд перед выстрелом (0.85 с) и падение без провала в стены.
/// </summary>
public class AegisPatrolEnemy : MonoBehaviour
{
    public float patrolMinX = -2.5f;
    public float patrolMaxX = 6.5f;
    public float patrolRadius = 6.0f;
    public float patrolSpeed = 2.0f;
    public float visionRange = 6.5f;

    public bool IsDowned { get; private set; }
    public bool IsAlertedNow => isAlerted && !IsDowned;

    private float postCenterX, waitTimer, shotVisualTimer, fireCooldown;
    private int moveDir = 1;
    private LineRenderer visionBeam, enemyShotBeam, soundRipple, chargeRing;
    private Renderer bodyRenderer;
    private Color normalBodyColor;
    private HeroLocomotion25D hero;
    private bool isAlerted;

    void Awake() { if (GetComponent<AegisHealthAndAlertHUD>() == null) gameObject.AddComponent<AegisHealthAndAlertHUD>(); }

    void Start()
    {
        postCenterX = transform.position.x;
        hero = FindFirstObjectByType<HeroLocomotion25D>();
        bodyRenderer = GetComponent<Renderer>();
        if (bodyRenderer != null) normalBodyColor = bodyRenderer.material.color;
        Shader sh = Shader.Find("Sprites/Default");

        visionBeam = CreateLine(gameObject, 0.14f, 1.65f, 2, false, sh);
        SetBeamColor(new Color(0.95f, 0.18f, 0.14f, 0.34f));

        GameObject shotObj = new GameObject("Droid_PlasmaShot"); shotObj.transform.SetParent(transform);
        enemyShotBeam = CreateLine(shotObj, 0.14f, 0.08f, 2, false, sh);
        enemyShotBeam.startColor = new Color(1f, 0.35f, 0f, 1f); enemyShotBeam.endColor = Color.red; enemyShotBeam.enabled = false;

        GameObject ripObj = new GameObject("Droid_SoundRipple"); ripObj.transform.SetParent(transform); ripObj.transform.localPosition = new Vector3(0f, 0.2f, -0.35f);
        soundRipple = CreateLine(ripObj, 0.05f, 0.05f, 28, true, sh); soundRipple.useWorldSpace = false;

        GameObject chgObj = new GameObject("Droid_ChargeRing"); chgObj.transform.SetParent(transform); chgObj.transform.localPosition = new Vector3(0f, 0.45f, -0.45f);
        chargeRing = CreateLine(chgObj, 0.06f, 0.06f, 24, true, sh); chargeRing.useWorldSpace = false; chargeRing.enabled = false;
    }

    private LineRenderer CreateLine(GameObject host, float wS, float wE, int cnt, bool loop, Shader sh)
    {
        var lr = host.AddComponent<LineRenderer>();
        lr.startWidth = wS; lr.endWidth = wE; lr.positionCount = cnt; lr.loop = loop; lr.material = new Material(sh);
        return lr;
    }

    public void KnockOutDroid() => KnockOutDroid(moveDir);

    public void KnockOutDroid(float impactDirX)
    {
        if (IsDowned) return;
        IsDowned = true; isAlerted = false;
        visionBeam.enabled = enemyShotBeam.enabled = soundRipple.enabled = chargeRing.enabled = false;
        if (bodyRenderer != null) bodyRenderer.material.color = normalBodyColor;

        float fallSign = impactDirX >= 0f ? 1f : -1f;
        float targetX = transform.position.x + 0.35f * fallSign;

        // Проверяем, нет ли впереди стены или закрытой гермодвери, чтобы корпус не проваливался внутрь двери
        if (IsBlocked(transform.position, Vector3.right * fallSign, 1.35f, false, out float wallDist))
            targetX = transform.position.x + (wallDist - 1.05f) * fallSign;

        transform.rotation = Quaternion.Euler(0f, 0f, -90f * fallSign);
        transform.position = new Vector3(targetX, transform.position.y - 0.55f, transform.position.z);

        if (TryGetComponent<Collider>(out var col)) col.enabled = false;
        if (SectorParanoiaAndBodies.Instance != null) SectorParanoiaAndBodies.Instance.RegisterDownedDroid(this);
        AegisHealthAndAlertHUD.RefreshAlertState();
    }

    public void DisableByHack() => KnockOutDroid(moveDir);
    public void DamageHero(float dmg) => AegisHealthAndAlertHUD.ApplyDamage(dmg);

    public void BoostPatrolAlert(int lvl)
    {
        if (IsDowned) return;
        patrolSpeed = 2.0f + lvl * 0.45f; visionRange = 6.5f + lvl * 0.8f;
        SetBeamColor(new Color(1f, 0.45f, 0.08f, 0.42f));
    }

    public void TriggerAlarmFromTerminal()
    {
        if (IsDowned) return;
        if (!isAlerted) fireCooldown = 0.85f;
        isAlerted = true;
        AegisHealthAndAlertHUD.RefreshAlertState();
        SetBeamColor(new Color(1f, 0.55f, 0.05f, 0.48f));
    }

    private void SetBeamColor(Color c) { visionBeam.startColor = c; visionBeam.endColor = new Color(c.r, c.g, c.b, 0.03f); }

    private bool IsBlocked(Vector3 origin, Vector3 dir, float dist, bool cover, out float hitDist)
    {
        hitDist = dist;
        RaycastHit[] hits = Physics.RaycastAll(origin, dir, dist);
        for (int i = 0; hits.Length > i; i++)
        {
            Collider c = hits[i].collider;
            if (c == null || c.isTrigger || c.transform == transform) continue;
            string n = c.transform.name;
            if ((n.Contains("Wall") || n.Contains("Bulkhead") || (cover && n.Contains("Cover"))) && hitDist > hits[i].distance) hitDist = hits[i].distance;
        }
        return dist > hitDist;
    }

    void Update()
    {
        if (shotVisualTimer > 0f && 0f >= (shotVisualTimer -= Time.deltaTime)) enemyShotBeam.enabled = false;

        int vis = SectorB7AtmosphereRig.Instance == null ? 2 : SectorB7AtmosphereRig.Instance.GetVisibilityLevel(transform.position);
        if (bodyRenderer != null)
        {
            bodyRenderer.enabled = vis > 0;
            float d = hero != null ? Vector3.Distance(transform.position, hero.transform.position) : 0f;
            float fade = Mathf.Clamp01((d - 18f) / 8f);
            bodyRenderer.material.color = vis == 1 ? new Color(0.10f, 0.11f, 0.13f) : Color.Lerp(normalBodyColor, new Color(0.14f, 0.15f, 0.17f), fade);
        }
        if (visionBeam != null) visionBeam.enabled = !IsDowned && vis == 2;

        bool hear = !IsDowned && vis == 0 && hero != null && 34f > Vector3.Distance(transform.position, hero.transform.position);
        if (soundRipple != null && (soundRipple.enabled = hear)) DrawCircle(soundRipple, 0.25f + Mathf.Repeat(Time.time * 1.15f, 1f) * 1.15f, new Color(0.95f, 0.22f, 0.16f, 0.65f));
        if (IsDowned) return;

        UpdatePatrolAndCombat();
    }

    private void UpdatePatrolAndCombat()
    {
        Vector3 pos = transform.position;
        if (!isAlerted)
        {
            if (waitTimer > 0f) { if (0f >= (waitTimer -= Time.deltaTime)) moveDir = -moveDir; }
            else if (IsBlocked(pos, Vector3.right * moveDir, 0.75f, true, out _) ||
                     !Physics.Raycast(pos + new Vector3(moveDir * 0.65f, 0.1f, 0f), Vector3.down, 1.5f) ||
                     (moveDir > 0 && pos.x >= postCenterX + patrolRadius) || (0 > moveDir && postCenterX - patrolRadius >= pos.x))
            { postCenterX = pos.x - moveDir * patrolRadius; waitTimer = 1.1f; }
            else { pos.x += moveDir * patrolSpeed * Time.deltaTime; transform.position = pos; }
        }

        Vector3 eye = pos + new Vector3(moveDir * 0.35f, 0.45f, 0f);
        IsBlocked(eye, Vector3.right * moveDir, visionRange, false, out float scanDist);
        Vector3 beamEnd = eye + new Vector3(moveDir * scanDist, -0.42f, 0f);
        bool seesHero = false;

        if (!isAlerted && SectorParanoiaAndBodies.Instance != null && SectorParanoiaAndBodies.Instance.HasExposedBodyNear(eye, pos.y, scanDist))
            TriggerAlarmFromTerminal();

        if (hero != null && !hero.IsHiddenInShadow)
        {
            float headY = hero.transform.position.y + (hero.IsCrouching ? 0.55f : 1.35f);
            float dx = (hero.transform.position.x - eye.x) * moveDir;
            if (1.45f > Mathf.Abs(headY - eye.y) && dx > 0f && scanDist >= dx && !IsHeroBehindCover(eye, dx))
            {
                seesHero = true; beamEnd = new Vector3(hero.transform.position.x, headY - 0.15f, eye.z);
                TriggerAlarmFromTerminal();
            }
        }

        chargeRing.enabled = isAlerted && seesHero && fireCooldown > 0f;
        if (chargeRing.enabled)
        {
            float chargeRatio = Mathf.Clamp01(fireCooldown / 0.85f);
            DrawCircle(chargeRing, 0.15f + chargeRatio * 0.75f, Color.Lerp(Color.red, Color.yellow, chargeRatio));
        }

        if (isAlerted)
        {
            if (hero != null) moveDir = hero.transform.position.x >= pos.x ? 1 : -1;
            if (seesHero)
            {
                fireCooldown -= Time.deltaTime;
                if (0f >= fireCooldown && hero != null)
                {
                    fireCooldown = 1.25f;
                    enemyShotBeam.SetPosition(0, eye); enemyShotBeam.SetPosition(1, hero.transform.position + Vector3.up * 1.1f);
                    enemyShotBeam.enabled = true; shotVisualTimer = 0.18f;
                    DamageHero(25f);
                }
            }
            else fireCooldown = Mathf.Max(fireCooldown, 0.55f);
        }
        visionBeam.SetPosition(0, eye); visionBeam.SetPosition(1, beamEnd);
    }

    private void DrawCircle(LineRenderer lr, float r, Color c)
    {
        lr.startColor = lr.endColor = c;
        for (int i = 0; lr.positionCount > i; i++)
        {
            float a = i * Mathf.PI * 2f / lr.positionCount;
            lr.SetPosition(i, new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f));
        }
    }

    private bool IsHeroBehindCover(Vector3 eye, float dx)
    {
        if (!hero.IsCrouching) return false;
        RaycastHit[] hits = Physics.RaycastAll(new Vector3(eye.x, hero.transform.position.y + 0.55f, hero.transform.position.z), Vector3.right * moveDir, dx);
        for (int i = 0; hits.Length > i; i++) if (hits[i].transform.name.Contains("Cover")) return true;
        return false;
    }
}

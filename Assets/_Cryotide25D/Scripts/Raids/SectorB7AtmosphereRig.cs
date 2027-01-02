using UnityEngine;

/// <summary>
/// Атмосферный рендер-риг: архитектура бункера и честный 2.5D Line-of-Sight через пролёты (как в This War of Mine).
/// </summary>
public class SectorB7AtmosphereRig : MonoBehaviour
{
    public static SectorB7AtmosphereRig Instance { get; private set; }

    private HeroLocomotion25D hero;
    private Light heroLantern;
    private LineRenderer stealthRing;
    private float compassRevealTimer;
    private Material stormWindowMat;

    private WallBlindCamera[] _cameras;
    private CeilingTurret[] _turrets;
    private AegisPatrolEnemy[] _droids;
    private Light _upperLight;

    void Awake() => Instance = this;

    void Start()
    {
        hero = FindFirstObjectByType<HeroLocomotion25D>();
        var polisher = GetComponent<SectorB7VisualPolisher>();
        if (polisher != null) polisher.ApplyArcticAtmosphere();
        if (hero != null) hero.gameObject.SetActive(true);

        BuildBunkerArchitecture();
        AttachHeroLanternAndStealthRing();
        CacheTargets();
    }

    private void CacheTargets()
    {
        _cameras = FindObjectsByType<WallBlindCamera>(FindObjectsSortMode.None);
        _turrets = FindObjectsByType<CeilingTurret>(FindObjectsSortMode.None);
        _droids = FindObjectsByType<AegisPatrolEnemy>(FindObjectsSortMode.None);
        foreach (var l in GetComponentsInChildren<Light>(true))
            if (l.gameObject.name.Contains("Upper")) { _upperLight = l; break; }
    }

    public int GetVisibilityLevel(Vector3 targetPos, Transform ignoreRoot = null)
    {
        if (compassRevealTimer > 0f || hero == null) return 2;

        Vector3 headPos = new(hero.transform.position.x, hero.transform.position.y + 1.50f, 0.25f);
        Vector3[] probes = { new(targetPos.x, targetPos.y, 0.25f), new(targetPos.x, targetPos.y - 0.45f, 0.25f) };

        for (int p = 0; p < probes.Length; p++)
        {
            Vector3 end2D = probes[p];
            float dist = Vector3.Distance(headPos, end2D);
            if (dist > 34.0f) continue;

            RaycastHit[] hits = Physics.RaycastAll(headPos, (end2D - headPos).normalized, Mathf.Max(0.1f, dist - 0.15f));
            bool blocked = false;
            for (int i = 0; i < hits.Length; i++)
            {
                if (ignoreRoot != null && hits[i].transform.IsChildOf(ignoreRoot)) continue;
                string b = hits[i].transform.name;
                if (b.Contains("Floor") || b.Contains("Ceiling") || b.Contains("Wall_Left") || b.Contains("Wall_Right") || b.Contains("Bulkhead"))
                { blocked = true; break; }
            }
            if (!blocked) return dist > 24.0f ? 1 : 2;
        }
        return 0;
    }

    public bool IsPointRevealed(Vector3 targetPos) => GetVisibilityLevel(targetPos) > 0;

    private void UpdateLineOfSightVisibility()
    {
        if (hero == null) return;
        bool seesUpper = false;

        if (_cameras != null)
            for (int i = 0; i < _cameras.Length; i++)
            {
                var c = _cameras[i];
                if (c == null) continue;
                bool vis = GetVisibilityLevel(c.transform.position, c.transform) > 0;
                if (vis && c.transform.position.y > 3.6f) seesUpper = true;
                foreach (var r in c.GetComponentsInChildren<Renderer>(true)) r.enabled = vis;
            }

        if (_turrets != null)
            for (int i = 0; i < _turrets.Length; i++)
            {
                var t = _turrets[i];
                if (t == null) continue;
                bool vis = GetVisibilityLevel(t.transform.position, t.transform) > 0;
                if (vis && t.transform.position.y > 3.6f) seesUpper = true;
                foreach (var r in t.GetComponentsInChildren<Renderer>(true)) r.enabled = vis;
            }

        if (_droids != null)
            for (int i = 0; i < _droids.Length; i++)
            {
                var d = _droids[i];
                if (d == null) continue;
                bool vis = d.IsDowned || GetVisibilityLevel(d.transform.position + Vector3.up * 0.9f, d.transform) > 0;
                if (vis && d.transform.position.y > 3.6f) seesUpper = true;
                if (d.TryGetComponent<Renderer>(out var mainR)) mainR.enabled = vis;
            }

        if (_upperLight != null)
        {
            float targetInt = (seesUpper || hero.transform.position.y > 3.2f) ? 10.5f : 1.8f;
            _upperLight.intensity = Mathf.Lerp(_upperLight.intensity, targetInt, Time.deltaTime * 6f);
        }
    }

    private void BuildBunkerArchitecture()
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");

        Material beamMat = new Material(lit) { color = new Color(0.05f, 0.06f, 0.08f) };
        beamMat.SetFloat("_Metallic", 0.72f); beamMat.SetFloat("_Smoothness", 0.35f);

        Material pipeMat = new Material(lit) { color = new Color(0.13f, 0.15f, 0.18f) };
        pipeMat.SetFloat("_Metallic", 0.8f); pipeMat.SetFloat("_Smoothness", 0.45f);

        stormWindowMat = new Material(unlit) { color = new Color(0.12f, 0.22f, 0.30f, 1f) };
        Material lampGlowMat = new Material(unlit) { color = new Color(0.75f, 0.82f, 0.88f, 1f) };

        foreach (var l in GetComponentsInChildren<Light>())
        {
            if (l.gameObject.name.Contains("Hero_Lantern")) continue;
            l.intensity *= 0.65f;
            l.shadows = LightShadows.None;
        }

        for (float x = -11.5f; 32f >= x; x += 4.2f)
        {
            CreateDecor(new Vector3(x, 4.0f, 2.22f), new Vector3(0.42f, 8.2f, 0.42f), beamMat);
            CreateDecor(new Vector3(x + 2.1f, 4.0f, 2.34f), new Vector3(0.14f, 8.2f, 0.14f), pipeMat);
            if (x > 6.5f && 11.5f > x) continue;
            CreateDecor(new Vector3(x, 3.38f, 1.15f), new Vector3(0.22f, 0.22f, 2.2f), beamMat);
            CreateDecor(new Vector3(x + 1.5f, 3.52f, 0.25f), new Vector3(0.85f, 0.05f, 0.18f), lampGlowMat);
        }

        CreateDecor(new Vector3(10f, 2.85f, 2.18f), new Vector3(44f, 0.16f, 0.16f), pipeMat);
        CreateDecor(new Vector3(10f, 6.95f, 2.18f), new Vector3(44f, 0.18f, 0.18f), pipeMat);
        CreateDecor(new Vector3(-6.5f, 5.9f, 2.32f), new Vector3(5.6f, 2.3f, 0.06f), stormWindowMat);
        for (float wx = -8.9f; -4.1f >= wx; wx += 1.6f)
            CreateDecor(new Vector3(wx, 5.9f, 2.24f), new Vector3(0.15f, 2.35f, 0.16f), beamMat);
    }

    private void AttachHeroLanternAndStealthRing()
    {
        if (hero == null) return;
        GameObject lampObj = new GameObject("Hero_Lantern");
        lampObj.transform.SetParent(hero.transform);
        lampObj.transform.localPosition = new Vector3(0.22f, 1.45f, -0.45f);

        heroLantern = lampObj.AddComponent<Light>();
        heroLantern.type = LightType.Point;
        heroLantern.color = new Color(0.76f, 0.85f, 0.92f);
        heroLantern.range = 7.5f;
        heroLantern.intensity = 5.5f;
        heroLantern.shadows = LightShadows.Soft;

        GameObject ringObj = new GameObject("Hero_StealthIndicator");
        ringObj.transform.SetParent(hero.transform);
        ringObj.transform.localPosition = new Vector3(0f, 0.04f, 0f);
        stealthRing = ringObj.AddComponent<LineRenderer>();
        stealthRing.useWorldSpace = false; stealthRing.loop = true;
        stealthRing.startWidth = stealthRing.endWidth = 0.04f;
        stealthRing.material = new Material(Shader.Find("Sprites/Default"));
        stealthRing.startColor = stealthRing.endColor = new Color(0.35f, 0.78f, 0.95f, 0.65f);
        stealthRing.positionCount = 24;
        for (int i = 0; 24 > i; i++)
        {
            float a = i * Mathf.PI * 2f / 24f;
            stealthRing.SetPosition(i, new Vector3(Mathf.Cos(a) * 0.45f, 0f, Mathf.Sin(a) * 0.45f));
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab)) compassRevealTimer = 6.0f;
        if (compassRevealTimer > 0f) compassRevealTimer -= Time.deltaTime;

        UpdateLineOfSightVisibility();

        if (hero != null && heroLantern != null && stealthRing != null)
        {
            bool inShadow = hero.IsHiddenInShadow;
            heroLantern.intensity = Mathf.Lerp(heroLantern.intensity, inShadow ? 1.8f : 5.8f, Time.deltaTime * 8f);
            stealthRing.enabled = inShadow;
        }

        if (stormWindowMat != null)
            stormWindowMat.color = new Color(0.12f, 0.22f, 0.30f) * (0.88f + Mathf.PerlinNoise(Time.time * 1.2f, 0f) * 0.25f);
    }

    private void CreateDecor(Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b.name = "Bunker_Arch_Detail"; b.transform.SetParent(transform);
        b.transform.position = pos; b.transform.localScale = scale;
        Destroy(b.GetComponent<Collider>());
        b.GetComponent<Renderer>().material = mat;
    }
}

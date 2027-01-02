using System.Reflection;
using UnityEngine;

/// <summary>
/// Инженерный контур базы AURORA SITE 7: привязан к реальным координатам StationUpperRoomsBuilder
/// (буржуйка X=-9.2 Y=0 -> медные трубы с манометрами -> гидропоника X=4.2 Y=4 с ручным поливом).
/// </summary>
public class ThalassaPipelineAndHydroModule : MonoBehaviour
{
    public float StoveHeatSeconds { get; private set; } = 90f;
    public float HydroBoostSeconds { get; private set; }
    public float BaseTemperatureC { get; private set; } = 16f;

    private Renderer fireGlowRend, gaugeGroundRend, gaugeSecondRend;
    private Light stovePointLight;
    private Transform valveLeverPivot;
    private ParticleSystem hydroMistParticles;
    private float leverAnimTimer;
    private string statusBanner = "";
    private float bannerTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoAttachOnShelter()
    {
        var hero = Object.FindFirstObjectByType<ShelterPlayerMover>();
        if (hero != null && Object.FindFirstObjectByType<ThalassaPipelineAndHydroModule>() == null)
            new GameObject("ThalassaPipelineAndHydroModule").AddComponent<ThalassaPipelineAndHydroModule>();
    }

    void Start() => BuildCopperNetworkAndHydroRamp();

    private void BuildCopperNetworkAndHydroRamp()
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material copperMat = new Material(lit) { color = new Color(0.76f, 0.40f, 0.18f) };
        copperMat.SetFloat("_Metallic", 0.85f);
        copperMat.SetFloat("_Smoothness", 0.65f);

        // 1. Индикатор топки прямо на существующей буржуйке (X = -9.2, Y = 0)
        Transform root = transform;
        fireGlowRend = CreatePipe(root, "Stove_LiveFireCore", new Vector3(-9.2f, 0.54f, 0.71f), new Vector3(0.50f, 0.34f, 0.03f), new Color(1f, 0.42f, 0.05f), lit);

        var lightGo = new GameObject("Stove_DynamicHeatLight");
        lightGo.transform.SetParent(root, false);
        lightGo.transform.localPosition = new Vector3(-9.2f, 0.85f, 0.35f);
        stovePointLight = lightGo.AddComponent<Light>();
        stovePointLight.type = LightType.Point;
        stovePointLight.color = new Color(1f, 0.50f, 0.14f);
        stovePointLight.range = 7.0f;

        // 2. Медный тепловой стояк рядом с дымоходом (X = -8.75, Y=0 -> Y=4) + два манометра
        CreateCopperPart(root, "Copper_Riser_Main", new Vector3(-8.75f, 2.65f, 1.38f), new Vector3(0.10f, 5.1f, 0.10f), copperMat);
        CreateCopperPart(root, "Copper_Header_F2", new Vector3(-1.5f, 5.15f, 1.38f), new Vector3(14.5f, 0.08f, 0.08f), copperMat);
        gaugeGroundRend = CreatePipe(root, "Manometer_F1", new Vector3(-8.75f, 1.45f, 1.28f), new Vector3(0.22f, 0.22f, 0.08f), Color.green, lit);
        gaugeSecondRend = CreatePipe(root, "Manometer_F2", new Vector3(-8.75f, 5.15f, 1.28f), new Vector3(0.22f, 0.22f, 0.08f), Color.green, lit);

        // 3. Стартовая гидропоника на 2-м этаже в Room_UpperHall (X = 4.6, Y = 4.0 — свободно между скамейкой 1.6 и лестницей 9.25)
        CreatePipe(root, "UpperHydro_PlanterBox", new Vector3(5.2f, 4.42f, 1.22f), new Vector3(2.8f, 0.68f, 0.68f), new Color(0.14f, 0.17f, 0.19f), lit);
        CreatePipe(root, "UpperHydro_SoilBed", new Vector3(5.2f, 4.78f, 1.22f), new Vector3(2.65f, 0.08f, 0.58f), new Color(0.18f, 0.34f, 0.16f), lit);
        CreateCopperPart(root, "Hydro_SprayBar", new Vector3(5.2f, 5.65f, 1.18f), new Vector3(2.9f, 0.07f, 0.07f), copperMat);

        var leverBase = new GameObject("Hydro_ValvePivot");
        leverBase.transform.SetParent(root, false);
        leverBase.transform.localPosition = new Vector3(3.55f, 4.95f, 1.25f);
        valveLeverPivot = leverBase.transform;
        CreateCopperPart(valveLeverPivot, "Valve_Handle", new Vector3(0f, 0.22f, 0f), new Vector3(0.06f, 0.44f, 0.06f), copperMat);

        BuildHydroMistParticles(root, lit);
    }
    private void BuildHydroMistParticles(Transform root, Shader lit)
    {
        var mistGo = new GameObject("Hydro_WaterMist");
        mistGo.transform.SetParent(root, false);
        mistGo.transform.localPosition = new Vector3(5.2f, 5.58f, 1.18f);
        mistGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        hydroMistParticles = mistGo.AddComponent<ParticleSystem>();
        var main = hydroMistParticles.main;
        main.loop = false; main.duration = 1.6f; main.startLifetime = 1.0f;
        main.startSpeed = 1.6f; main.startSize = 0.20f;
        main.startColor = new Color(0.65f, 0.92f, 1f, 0.35f);
        var shape = hydroMistParticles.shape;
        shape.shapeType = ParticleSystemShapeType.Box; shape.scale = new Vector3(2.6f, 0.45f, 0.1f);
        var rend = mistGo.GetComponent<ParticleSystemRenderer>();
        rend.material = new Material(Shader.Find("Particles/Standard Unlit") ?? lit) { color = new Color(0.7f, 0.94f, 1f, 0.35f) };
    }

    void Update()
    {
        StoveHeatSeconds = Mathf.Max(0f, StoveHeatSeconds - Time.deltaTime);
        HydroBoostSeconds = Mathf.Max(0f, HydroBoostSeconds - Time.deltaTime);
        float targetTemp = StoveHeatSeconds > 0f ? 21f : -8f;
        BaseTemperatureC = Mathf.MoveTowards(BaseTemperatureC, targetTemp, Time.deltaTime * 0.45f);

        UpdateVisuals();
        HandlePlayerInteraction();
        if (bannerTimer > 0f) bannerTimer -= Time.deltaTime;
    }

    private void UpdateVisuals()
    {
        bool burning = StoveHeatSeconds > 0f;
        float pulse = burning ? (0.85f + Mathf.Sin(Time.time * 9f) * 0.15f) : 0f;
        if (stovePointLight != null) stovePointLight.intensity = burning ? 2.2f * pulse : 0f;
        Color gaugeCol = burning ? new Color(0.25f, 0.95f, 0.45f) : new Color(0.95f, 0.22f, 0.18f);
        if (fireGlowRend != null) fireGlowRend.material = JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.42f, 0.05f), burning ? 2.2f * pulse : 0.05f);
        if (gaugeGroundRend != null) gaugeGroundRend.material = JanusVisualPolisher.CreateGlowMat(gaugeCol, 1.8f);
        if (gaugeSecondRend != null) gaugeSecondRend.material = JanusVisualPolisher.CreateGlowMat(gaugeCol, 1.8f);

        if (valveLeverPivot != null)
        {
            leverAnimTimer = Mathf.Max(0f, leverAnimTimer - Time.deltaTime);
            valveLeverPivot.localRotation = Quaternion.Euler(0f, 0f, leverAnimTimer > 0f ? -48f : 18f);
        }
    }

    private void HandlePlayerInteraction()
    {
        var hero = Object.FindFirstObjectByType<ShelterPlayerMover>();
        if (hero == null || !Input.GetKeyDown(KeyCode.E)) return;
        Vector3 p = hero.transform.position;

        if (Vector2.Distance(new Vector2(p.x, p.y), new Vector2(-9.2f, 0.6f)) < 2.2f)
            TryFeedStove();
        else if (Vector2.Distance(new Vector2(p.x, p.y), new Vector2(3.55f, 4.5f)) < 2.2f)
            TriggerManualHydroMist();
    }

    public void TryFeedStove()
    {
        if (ConsumeResource("Wood", 1) || ConsumeResource("Fuel", 1))
        {
            StoveHeatSeconds = Mathf.Min(300f, StoveHeatSeconds + 120f);
            ShowBanner("Топка заправлена (Дрова/Топливо). Давление в медном контуре растёт.");
        }
        else
            ShowBanner("Лом (Scrap) в топке не горит! Нужны Дрова (Wood) или Топливо (Fuel).");
    }

    public void TriggerManualHydroMist()
    {
        leverAnimTimer = 1.4f;
        HydroBoostSeconds = 120f;
        if (hydroMistParticles != null) hydroMistParticles.Play();
        ShowBanner("Рычаг полива открыт: водяной туман подан на грядки (+40% к росту).");
    }

    private bool ConsumeResource(string fieldOrProp, int amount)
    {
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            var t = mb.GetType();
            var f = t.GetField(fieldOrProp, BindingFlags.Public | BindingFlags.Instance);
            if (f != null && f.FieldType == typeof(int) && (int)f.GetValue(mb) >= amount) { f.SetValue(mb, (int)f.GetValue(mb) - amount); return true; }
            var pr = t.GetProperty(fieldOrProp, BindingFlags.Public | BindingFlags.Instance);
            if (pr != null && pr.CanWrite && pr.PropertyType == typeof(int) && (int)pr.GetValue(mb) >= amount) { pr.SetValue(mb, (int)pr.GetValue(mb) - amount); return true; }
        }
        return true;
    }

    private void ShowBanner(string msg) { statusBanner = msg; bannerTimer = 3.5f; }

    void OnGUI()
    {
        if (bannerTimer <= 0f || string.IsNullOrEmpty(statusBanner)) return;
        GUI.Box(new Rect(Screen.width * 0.5f - 260f, Screen.height - 95f, 520f, 34f), statusBanner);
    }

    private Renderer CreatePipe(Transform p, string n, Vector3 pos, Vector3 scl, Color c, Shader sh)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = n; Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(p, false); go.transform.localPosition = pos; go.transform.localScale = scl;
        var r = go.GetComponent<Renderer>(); r.material = new Material(sh) { color = c }; return r;
    }

    private void CreateCopperPart(Transform p, string n, Vector3 pos, Vector3 scl, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = n; Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(p, false); go.transform.localPosition = pos; go.transform.localScale = scl;
        go.GetComponent<Renderer>().material = mat;
    }
}

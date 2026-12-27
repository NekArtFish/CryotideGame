using UnityEngine;

/// <summary>
/// Модуль обхода по матрице Deus Ex: узкий вентиляционный лаз в Sector_B7 (доступен только налегке <= 8 кг).
/// </summary>
public class VentBypassModule : MonoBehaviour
{
    public float maxAllowedWeight = 8.0f;

    private HeroLocomotion25D hero;
    private Transform ventEntry;
    private Transform ventExit;
    private string toastMsg = "";
    private float toastTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoSpawnInSectorB7()
    {
        var heroObj = Object.FindFirstObjectByType<HeroLocomotion25D>();
        if (heroObj == null) return;
        if (Object.FindFirstObjectByType<VentBypassModule>() != null) return;
        new GameObject("VentBypass_SectorB7").AddComponent<VentBypassModule>();
    }

    void Start()
    {
        hero = FindFirstObjectByType<HeroLocomotion25D>();
        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");

        // Вход в вентиляцию на 1-м этаже (X = 18.8) и выход в закрытый правый отсек (X = 25.4)
        ventEntry = CreateVentGrate("Vent_Grate_Entry", new Vector3(18.8f, 0.55f, 1.32f), new Material(unlit) { color = new Color(0.16f, 0.86f, 1f) });
        ventExit = CreateVentGrate("Vent_Grate_Exit", new Vector3(25.4f, 0.55f, 1.32f), new Material(unlit) { color = new Color(0.16f, 0.86f, 1f) });
    }

    private Transform CreateVentGrate(string objName, Vector3 pos, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = objName;
        go.transform.SetParent(transform);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(0.95f, 0.75f, 0.25f);
        go.GetComponent<Renderer>().material = mat;
        return go.transform;
    }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        if (hero == null || SectorB7InteractiveZones.IsLootWindowOpen || HackingTerminal.IsHackingNow) return;

        Vector3 hp = hero.transform.position;
        bool nearEntry = ventEntry != null && 1.8f > Vector3.Distance(hp, ventEntry.position);
        bool nearExit = ventExit != null && 1.8f > Vector3.Distance(hp, ventExit.position);

        if ((nearEntry || nearExit) && Input.GetKeyDown(KeyCode.E))
        {
            float curKg = ExpeditionBagData.HeroBagWeight;
            if (curKg > maxAllowedWeight + 0.05f)
            {
                toastMsg = $"⚠️ НЕ ПРОЛЕЗТЬ С ГРУЗОМ ({curKg:F1} / {maxAllowedWeight:F0} кг)! Оставьте лишнее в контейнере.";
                toastTimer = 2.8f;
            }
            else
            {
                Vector3 dest = nearEntry ? ventExit.position : ventEntry.position;
                hero.transform.position = new Vector3(dest.x, 0.05f, 0.85f);
                toastMsg = nearEntry
                    ? "🌬️ ВЫ ПРОПОЛЗЛИ ПО ВЕНТИЛЯЦИИ В ЗАКРЫТЫЙ ОТСЕК!"
                    : "🌬️ ВЫ ВЕРНУЛИСЬ ПО ВЕНТИЛЯЦИИ В ГЛАВНЫЙ КОРИДОР!";
                toastTimer = 2.5f;
            }
        }
    }

    void OnGUI()
    {
        if (hero == null || Camera.main == null || SectorB7InteractiveZones.IsLootWindowOpen) return;

        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        Vector3 hp = hero.transform.position;
        Transform activeGrate = null;
        if (ventEntry != null && 1.8f > Vector3.Distance(hp, ventEntry.position)) activeGrate = ventEntry;
        else if (ventExit != null && 1.8f > Vector3.Distance(hp, ventExit.position)) activeGrate = ventExit;

        if (activeGrate != null)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(activeGrate.position + Vector3.up * 0.85f);
            if (sp.z > 0f)
            {
                float curKg = ExpeditionBagData.HeroBagWeight;
                bool canFit = maxAllowedWeight + 0.05f >= curKg;
                float boxW = 390f;
                Rect r = new Rect(Mathf.Clamp(sp.x - boxW * 0.5f, 14f, Screen.width - boxW - 14f), Screen.height - sp.y - 16f, boxW, 28f);
                GUI.color = canFit ? new Color(0.08f, 0.36f, 0.46f, 0.96f) : new Color(0.55f, 0.16f, 0.12f, 0.96f);
                GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
                string hint = canFit
                    ? $"🌬️ ВЕНТИЛЯЦИЯ ({curKg:F1}/{maxAllowedWeight:F0} кг) — ПРОЛЕЗТЬ [E]"
                    : $"⚠️ ВЕНТИЛЯЦИЯ: ПЕРЕГРУЗ ({curKg:F1} > {maxAllowedWeight:F0} кг)";
                GUI.Label(r, hint, st);
            }
        }

        if (toastTimer > 0f)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(hp + Vector3.up * 2.15f);
            if (sp.z > 0f)
            {
                float boxW = 410f;
                Rect tr = new Rect(Mathf.Clamp(sp.x - boxW * 0.5f, 14f, Screen.width - boxW - 14f), Screen.height - sp.y - 16f, boxW, 28f);
                GUI.color = new Color(0.06f, 0.08f, 0.11f, 0.96f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
                GUI.Label(tr, toastMsg, st);
            }
        }
    }
}

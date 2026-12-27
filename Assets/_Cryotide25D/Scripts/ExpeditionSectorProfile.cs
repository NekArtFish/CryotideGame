using UnityEngine;

/// <summary>
/// Модификатор сектора вылазки: освещение, давление глубины, цели B7 / Abyssal Dock / Relay 04 и бонус наводки.
/// </summary>
public class ExpeditionSectorProfile : MonoBehaviour
{
    public static string SelectedNodeName = "SECTOR B7";
    public static bool Relay04NetworkRestored { get; private set; }

    private HeroLocomotion25D hero;
    private Transform relayConsole;
    private bool relayActivated;
    private string toastMsg = "";
    private float toastTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSectorState()
    {
        SelectedNodeName = "SECTOR B7";
        Relay04NetworkRestored = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoApplyProfileInRaid()
    {
        var heroObj = Object.FindFirstObjectByType<HeroLocomotion25D>();
        if (heroObj == null) return;
        if (Object.FindFirstObjectByType<ExpeditionSectorProfile>() != null) return;
        new GameObject("SectorProfile_Controller").AddComponent<ExpeditionSectorProfile>();
    }

    void Start()
    {
        hero = FindFirstObjectByType<HeroLocomotion25D>();
        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");

        if (SelectedNodeName == "ABYSSAL DOCK")
        {
            RenderSettings.ambientLight = new Color(0.03f, 0.14f, 0.24f);
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type != LightType.Spot) l.color = new Color(0.18f, 0.78f, 1f);

            AegisHealthAndAlertHUD.ApplyDamage(15f);

            GameObject dockPod = GameObject.CreatePrimitive(PrimitiveType.Cube);
            dockPod.name = "Abyssal_Reactor_Pod";
            dockPod.transform.position = new Vector3(14.5f, 0.65f, 1.32f);
            dockPod.transform.localScale = new Vector3(1.1f, 0.95f, 0.75f);
            dockPod.GetComponent<Renderer>().material = new Material(unlit) { color = new Color(0.10f, 0.90f, 1f) };
            relayConsole = dockPod.transform;
        }
        else if (SelectedNodeName == "RELAY 04")
        {
            RenderSettings.ambientLight = new Color(0.08f, 0.09f, 0.14f);
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type != LightType.Spot) l.color = new Color(1f, 0.68f, 0.28f);

            GameObject towerCore = GameObject.CreatePrimitive(PrimitiveType.Cube);
            towerCore.name = "Relay04_Comms_Core";
            towerCore.transform.position = new Vector3(15.2f, 0.85f, 1.32f);
            towerCore.transform.localScale = new Vector3(0.95f, 1.25f, 0.65f);
            towerCore.GetComponent<Renderer>().material = new Material(unlit) { color = new Color(1f, 0.55f, 0.10f) };
            relayConsole = towerCore.transform;
        }

        if (ShelterCrisisAndDictaphoneHUD.BoostedLootSector == SelectedNodeName)
        {
            GameObject bonusCrate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bonusCrate.name = "Aegis_Supply_Crate";
            bonusCrate.transform.position = new Vector3(-4.5f, 0.45f, 1.32f);
            bonusCrate.transform.localScale = new Vector3(0.95f, 0.75f, 0.65f);
            bonusCrate.GetComponent<Renderer>().material = new Material(unlit) { color = new Color(1f, 0.72f, 0.15f) };
            toastMsg = "📍 НАВОДКА ОТРЯДА ПОДТВЕРЖДЕНА: тайник с ресурсами найден в секторе!";
            toastTimer = 3.5f;
        }
    }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        if (hero == null || relayConsole == null || relayActivated) return;

        if (2.0f > Vector3.Distance(hero.transform.position, relayConsole.position) && Input.GetKeyDown(KeyCode.E))
        {
            relayActivated = true;
            relayConsole.GetComponent<Renderer>().material.color = new Color(0.2f, 0.95f, 0.45f);

            if (SelectedNodeName == "ABYSSAL DOCK")
            {
                var rareItems = new[]
                {
                    new ExpeditionBagData.ItemSlot { name = "🔋 Ядро Талассы +25%", thalassa = 25f, kg = 2.4f },
                    new ExpeditionBagData.ItemSlot { name = "💎 Сердечник бездны", kg = 1.5f },
                    new ExpeditionBagData.ItemSlot { name = "🔩 Титановый стержень", kg = 1.8f }
                };
                TwoPanelLootOverlay.OpenContainer("Abyssal_Dock_CorePod", "🌊 КАПСУЛА РЕАКТОРА ABYSSAL DOCK", 4, rareItems, relayConsole.GetComponent<Renderer>());
            }
            else if (SelectedNodeName == "RELAY 04")
            {
                Relay04NetworkRestored = true;
                SquadAndThreatState.SquadMorale = Mathf.Min(100f, SquadAndThreatState.SquadMorale + 8f);
                toastMsg = "📡 СЕТЬ RELAY 04 ВОССТАНОВЛЕНА! Усилен сигнал сканера и мораль отряда (+8%)!";
                toastTimer = 3.4f;
            }
        }
    }

    void OnGUI()
    {
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = new Color(0.85f, 0.96f, 1f);

        Rect tag = new Rect(Screen.width * 0.5f - 150f, 12f, 300f, 24f);
        GUI.color = new Color(0.05f, 0.08f, 0.12f, 0.92f); GUI.DrawTexture(tag, Texture2D.whiteTexture); GUI.color = Color.white;
        GUI.Label(tag, $"📍 СЕКТОР: {SelectedNodeName}", st);

        if (hero != null && relayConsole != null && !relayActivated && Camera.main != null && 2.0f > Vector3.Distance(hero.transform.position, relayConsole.position))
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(relayConsole.position + Vector3.up * 1.1f);
            if (sp.z > 0f)
            {
                Rect hr = new Rect(Mathf.Clamp(sp.x - 190f, 14f, Screen.width - 394f), Screen.height - sp.y - 16f, 380f, 28f);
                GUI.color = new Color(0.10f, 0.36f, 0.48f, 0.96f); GUI.DrawTexture(hr, Texture2D.whiteTexture); GUI.color = Color.white;
                string hint = SelectedNodeName == "ABYSSAL DOCK" ? "🌊 КАПСУЛА РЕАКТОРА — ВСКРЫТЬ [E]" : "📡 ЯДРО СВЯЗИ RELAY 04 — ЗАПУСТИТЬ [E]";
                GUI.Label(hr, hint, st);
            }
        }

        if (toastTimer > 0f && hero != null && Camera.main != null)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(hero.transform.position + Vector3.up * 2.2f);
            if (sp.z > 0f)
            {
                Rect tr = new Rect(Mathf.Clamp(sp.x - 220f, 14f, Screen.width - 454f), Screen.height - sp.y - 16f, 440f, 28f);
                GUI.color = new Color(0.08f, 0.38f, 0.24f, 0.96f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
                GUI.Label(tr, toastMsg, st);
            }
        }
    }
}

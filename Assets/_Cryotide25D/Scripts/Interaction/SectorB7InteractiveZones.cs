using UnityEngine;

/// <summary>
/// Интерактивные зоны Sector_B7: постоянный тайник, перки Медика/Инженера на мед-шкаф и резку гермодвери.
/// </summary>
public class SectorB7InteractiveZones : MonoBehaviour
{
    public static bool IsLootWindowOpen => TwoPanelLootOverlay.IsOpen;

    private HeroLocomotion25D hero;
    private AegisPatrolEnemy mainDroid;
    private Transform medCabinet, bowCache, upperBulkhead;
    private Renderer roomFogVeil, secretCrateRend, altExitRend;
    private float compassScanTimer, actionProgress, toastTimer;
    private bool medUsed, bulkheadOpen;
    private string statusToast = "", activeRingCaption = "";
    private Vector3 activeRingWorldPos;

    void Awake() => TwoPanelLootOverlay.Close();

    void Start()
    {
        hero = FindFirstObjectByType<HeroLocomotion25D>();
        mainDroid = FindFirstObjectByType<AegisPatrolEnemy>();
        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");
        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

        medCabinet = MakeProp("MedCabinet_B7", new Vector3(-8.2f, 1.15f, 1.35f), new Vector3(0.65f, 0.85f, 0.35f), new Material(unlit) { color = new Color(0.15f, 0.92f, 0.45f) });
        bowCache = MakeProp("BowPartsCache_B7", new Vector3(11.2f, 0.45f, 1.35f), new Vector3(0.85f, 0.7f, 0.65f), new Material(unlit) { color = new Color(1f, 0.62f, 0.1f) });
        upperBulkhead = MakeProp("Wall_UpperBulkhead_B7", new Vector3(23.0f, 5.95f, 0.25f), new Vector3(1.2f, 4.4f, 5.2f), new Material(lit) { color = new Color(0.22f, 0.14f, 0.12f) });

        Material fogMat = new Material(Shader.Find("Sprites/Default")) { color = new Color(0.02f, 0.024f, 0.03f, 0.94f) };
        Transform veil = MakeProp("FogOfWar_UpperRoom", new Vector3(28.6f, 5.95f, -1.45f), new Vector3(11.4f, 4.2f, 0.05f), fogMat);
        Destroy(veil.GetComponent<Collider>());
        roomFogVeil = veil.GetComponent<Renderer>();

        var crateObj = GameObject.Find("Aegis_Supply_Crate");
        if (crateObj != null) secretCrateRend = crateObj.GetComponent<Renderer>();
        var exitObj = GameObject.Find("Exit_Submersible_Alt");
        if (exitObj != null) altExitRend = exitObj.GetComponent<Renderer>();

        if (RaidSummaryOrchestrator.HasBlackMark)
        {
            Vector3 p = RaidSummaryOrchestrator.BlackMarkPos;
            Transform mark = MakeProp("BlackMark_DeathEcho", new Vector3(p.x, p.y + 0.03f, p.z), new Vector3(1.25f, 0.04f, 1.25f),
                new Material(Shader.Find("Sprites/Default")) { color = new Color(0.08f, 0.38f, 0.52f, 0.85f) });
            Destroy(mark.GetComponent<Collider>());
        }
    }

    private Transform MakeProp(string objName, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = objName; go.transform.SetParent(transform); go.transform.position = pos; go.transform.localScale = scale;
        go.GetComponent<Renderer>().material = mat;
        return go.transform;
    }

    void Update()
    {
        activeRingCaption = "";
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Tab)) compassScanTimer = 6.0f;
        if (compassScanTimer > 0f) compassScanTimer -= Time.deltaTime;

        bool revealed = bulkheadOpen || compassScanTimer > 0f;
        if (roomFogVeil != null && !bulkheadOpen)
            roomFogVeil.material.color = new Color(0.02f, 0.024f, 0.03f, compassScanTimer > 0f ? 0.25f : 0.94f);
        if (secretCrateRend != null) secretCrateRend.enabled = revealed;
        if (altExitRend != null) altExitRend.enabled = revealed;

        if (hero == null || TwoPanelLootOverlay.IsOpen) return;

        if (!bulkheadOpen && mainDroid != null && mainDroid.IsDowned && !HackingTerminal.IsHackingNow && Input.GetKeyDown(KeyCode.T))
            OpenBulkhead("🔓 Гермодверь 2-го этажа разблокирована!");

        Vector3 hp = hero.transform.position;
        bool ringShown = false;

        if (RaidSummaryOrchestrator.HasBlackMark && 1.6f > Vector3.Distance(hp, RaidSummaryOrchestrator.BlackMarkPos))
        {
            ShowRingWithCaption(RaidSummaryOrchestrator.BlackMarkPos + Vector3.up * 0.4f, 0f, "💀 СОБРАТЬ ЭХО ЧЁРНОЙ МЕТКИ", new Color(0.25f, 0.85f, 1f));
            ringShown = true;
            if (Input.GetKeyDown(KeyCode.E)) { RaidSummaryOrchestrator.CollectBlackMarkEcho(); var m = GameObject.Find("BlackMark_DeathEcho"); if (m != null) Destroy(m); ShowToast("💀 КОНДЕНСАТ МЕТКИ: +5% Талассы"); }
        }
        else if (!medUsed && medCabinet != null && 1.8f > Vector3.Distance(hp, medCabinet.position))
        {
            float healAmt = Mathf.Round(45f * (CrewRosterState.Active != null ? CrewRosterState.Active.MedHealMult : 1f));
            ShowRingWithCaption(medCabinet.position, 0f, $"💊 МЕД-ШКАФ: СТИМУЛЯТОР (+{healAmt}% HP)", new Color(0.2f, 1f, 0.55f));
            ringShown = true;
            if (Input.GetKeyDown(KeyCode.E)) { medUsed = true; AegisHealthAndAlertHUD.ApplyDamage(-healAmt); medCabinet.GetComponent<Renderer>().material.color = new Color(0.15f, 0.2f, 0.22f); ShowToast($"💊 СТИМУЛЯТОР ПРИМЕНЁН: +{healAmt}% HP"); }
        }
        else if (bowCache != null && 1.9f > Vector3.Distance(hp, bowCache.position))
        {
            ShowRingWithCaption(bowCache.position, 0f, "📦 ТАЙНИК ПОД ЛЕСТНИЦЕЙ", new Color(1f, 0.68f, 0.12f));
            ringShown = true;
            if (Input.GetKeyDown(KeyCode.E))
            {
                var startItems = new[]
                {
                    new ExpeditionBagData.ItemSlot { name = "🔋 Ячейка Талассы +10%", thalassa = 10f, kg = 1.2f },
                    new ExpeditionBagData.ItemSlot { name = "🔋 Ячейка Талассы +10%", thalassa = 10f, kg = 1.3f },
                    new ExpeditionBagData.ItemSlot { name = "💧 Гидро-капсула", kg = 0.3f, arrows = 1 }
                };
                TwoPanelLootOverlay.OpenContainer("Cache_UnderStairs_B7", "📦 ТАЙНИК ПОД ЛЕСТНИЦЕЙ", 6, startItems, bowCache.GetComponent<Renderer>());
            }
        }
        else if (!bulkheadOpen && upperBulkhead != null && 2.3f > Mathf.Abs(hp.x - upperBulkhead.position.x) && hp.y > 3.5f)
        {
            float torchMult = CrewRosterState.Active != null ? CrewRosterState.Active.TorchSpeedMult : 1f;
            actionProgress = Input.GetKey(KeyCode.E) ? actionProgress + Time.deltaTime * torchMult : Mathf.Max(0f, actionProgress - Time.deltaTime * 1.5f);
            float ratio = actionProgress / 2.5f;
            ShowRingWithCaption(new Vector3(upperBulkhead.position.x - 0.65f, hp.y + 0.65f, hp.z), ratio, "🔥 ГЕРМОДВЕРЬ ОТСЕКА (УДЕРЖИВАЙТЕ [E])", new Color(1f, 0.35f, 0.1f));
            ringShown = true;
            if (ratio >= 1.0f) { actionProgress = 0f; OpenBulkhead("⚡ ГЕРМОДВЕРЬ ВСКРЫТА РЕЗАКОМ!"); }
        }
        else actionProgress = 0f;

        if (!ringShown && !ExpeditionHeroHUD.IsLootRingActive) RadialActionRing.Hide();
    }

    private void ShowRingWithCaption(Vector3 pos, float prog, string caption, Color col)
    {
        RadialActionRing.Show(pos, prog, "[E]", col);
        activeRingCaption = caption;
        activeRingWorldPos = pos + Vector3.up * 0.92f;
    }

    private void OpenBulkhead(string msg) { bulkheadOpen = true; upperBulkhead?.gameObject.SetActive(false); roomFogVeil?.gameObject.SetActive(false); RadialActionRing.Hide(); ShowToast(msg); }
    private void ShowToast(string msg) { statusToast = msg; toastTimer = 2.4f; }

    void OnGUI()
    {
        TwoPanelLootOverlay.DrawIfOpen();
        if (Camera.main == null) return;

        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        if (!string.IsNullOrEmpty(activeRingCaption))
        {
            Vector3 cp = Camera.main.WorldToScreenPoint(activeRingWorldPos);
            if (cp.z > 0f)
            {
                float boxW = 340f;
                float clampedX = Mathf.Clamp(cp.x - boxW * 0.5f, 14f, Screen.width - boxW - 14f);
                Rect cr = new Rect(clampedX, Screen.height - cp.y - 16f, boxW, 26f);
                GUI.color = new Color(0.06f, 0.08f, 0.11f, 0.96f); GUI.DrawTexture(cr, Texture2D.whiteTexture); GUI.color = Color.white;
                GUI.Label(cr, activeRingCaption, st);
            }
        }

        if (toastTimer > 0f && hero != null)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(hero.transform.position + Vector3.up * 2.15f);
            if (sp.z > 0f)
            {
                float boxW = 350f;
                float clampedX = Mathf.Clamp(sp.x - boxW * 0.5f, 14f, Screen.width - boxW - 14f);
                Rect r = new Rect(clampedX, Screen.height - sp.y - 16f, boxW, 28f);
                GUI.color = new Color(0.06f, 0.08f, 0.11f, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
                GUI.Label(r, statusToast, st);
            }
        }
    }
}

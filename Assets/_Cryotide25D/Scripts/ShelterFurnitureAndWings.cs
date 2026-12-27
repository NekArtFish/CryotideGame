using UnityEngine;

/// <summary>
/// Живое убежище TWoM: тёмно-металлические станции с неоновыми индикаторами на 2-м этаже и разбор/починка шкафа.
/// </summary>
public class ShelterFurnitureAndWings : MonoBehaviour
{
    private Transform hero;
    private GameObject brokenLockerObj;
    private Transform medBayStation;
    private Transform greenhouseStation;

    private bool lockerResolved;
    private int lastHydroDay = -1;
    private int lastMedDay = -1;
    private string toastMsg = "";
    private float toastTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoSpawnOnBase()
    {
        if (Object.FindFirstObjectByType<ShelterPlayerMover>() == null) return;
        if (Object.FindFirstObjectByType<ShelterFurnitureAndWings>() != null) return;
        new GameObject("Shelter_FurnitureAndWings").AddComponent<ShelterFurnitureAndWings>();
    }

    void Start()
    {
        var mover = FindFirstObjectByType<ShelterPlayerMover>();
        if (mover != null) hero = mover.transform;
        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

        brokenLockerObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        brokenLockerObj.name = "Broken_CryoLocker";
        brokenLockerObj.transform.position = new Vector3(-5.85f, 0.75f, 0.72f);
        brokenLockerObj.transform.localScale = new Vector3(0.95f, 1.45f, 0.55f);
        brokenLockerObj.transform.rotation = Quaternion.Euler(0f, 8f, -6f);
        brokenLockerObj.GetComponent<Renderer>().material = new Material(lit) { color = new Color(0.24f, 0.17f, 0.12f) };

        // Тёмно-металлический корпус Медблока + тонкая бирюзовая полоса-индикатор
        medBayStation = BuildStyledStation("MedBay_UpperWing", new Vector3(-4.45f, 3.60f, 0.65f),
            new Vector3(1.15f, 0.72f, 0.55f), new Color(0.08f, 0.11f, 0.15f), new Color(0.14f, 0.85f, 0.68f), lit);

        // Тёмно-металлический каркас Гидропоники + мягкая изумрудная полоса подсветки
        greenhouseStation = BuildStyledStation("Hydroponics_UpperWing", new Vector3(-6.05f, 3.72f, 0.65f),
            new Vector3(1.05f, 0.96f, 0.50f), new Color(0.08f, 0.11f, 0.14f), new Color(0.18f, 0.82f, 0.36f), lit);
    }

    private Transform BuildStyledStation(string objName, Vector3 pos, Vector3 scale, Color bodyCol, Color stripeCol, Shader lit)
    {
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = objName;
        body.transform.position = pos;
        body.transform.localScale = scale;
        Material bodyMat = new Material(lit) { color = bodyCol };
        bodyMat.SetFloat("_Metallic", 0.75f);
        body.GetComponent<Renderer>().material = bodyMat;

        GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        stripe.transform.SetParent(body.transform);
        stripe.transform.localPosition = new Vector3(0f, 0.18f, -0.51f);
        stripe.transform.localScale = new Vector3(0.86f, 0.12f, 0.04f);
        Destroy(stripe.GetComponent<Collider>());
        stripe.GetComponent<Renderer>().material = JanusVisualPolisher.CreateGlowMat(stripeCol, 1.8f);
        return body.transform;
    }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        if (hero == null || ShelterChestStation.IsOpen || WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen) return;

        Vector3 hp = hero.transform.position;

        if (!lockerResolved && brokenLockerObj != null && 1.85f > Vector3.Distance(hp, brokenLockerObj.transform.position))
        {
            if (Input.GetKeyDown(KeyCode.E)) SalvageLocker();
            else if (Input.GetKeyDown(KeyCode.R)) RepairLocker();
        }

        if (medBayStation != null && 1.85f > Vector3.Distance(hp, medBayStation.position) && Input.GetKeyDown(KeyCode.E))
            UseMedBay();

        if (greenhouseStation != null && 1.85f > Vector3.Distance(hp, greenhouseStation.position) && Input.GetKeyDown(KeyCode.E))
            UseHydroponics();
    }

    private void SalvageLocker()
    {
        lockerResolved = true;
        ExpeditionBagData.BaseChest.Add(new ExpeditionBagData.ItemSlot { name = "🔩 Титановый лом (шкаф)", kg = 6.0f });
        brokenLockerObj.SetActive(false);
        ShowToast("🔨 Шкаф разобран на материалы: +6.0 кг титанового лома на склад!");
    }

    private void RepairLocker()
    {
        bool isEngineer = CrewRosterState.Active != null && CrewRosterState.Active.Id == "eng_kai";
        if (!isEngineer) { ShowToast("⚠️ Починить шкаф может только Инженер Кай!"); return; }
        if (!ExpeditionBagData.TryConsumeScrap(4f)) { ShowToast("⚠️ Для починки нужно 4.0 кг титанового лома на складе."); return; }

        lockerResolved = true;
        brokenLockerObj.transform.rotation = Quaternion.identity;
        brokenLockerObj.GetComponent<Renderer>().material.color = new Color(0.14f, 0.34f, 0.44f);
        ShelterState.Hull = Mathf.Min(100f, ShelterState.Hull + 10f);
        SquadAndThreatState.SquadMorale = Mathf.Min(100f, SquadAndThreatState.SquadMorale + 6f);
        ShowToast("🛠 Инженер Кай восстановил шкаф! Обшивка +10%, мораль отряда +6%!");
    }

    private void UseMedBay()
    {
        if (lastMedDay == ShelterState.Day) { ShowToast("💊 Медблок уже использован сегодня — приходите завтра."); return; }
        lastMedDay = ShelterState.Day;
        SquadAndThreatState.SquadMorale = Mathf.Min(100f, SquadAndThreatState.SquadMorale + 12f);
        ShelterCrisisAndDictaphoneHUD.AddEntry("ЕЛЕНА (МЕДИК)", "Провела осмотр и прогрев отряда в медблоке (+12% морали).", "", new Color(0.25f, 0.95f, 0.65f));
        ShowToast("💊 Медблок: отряд осмотрен и согрет (+12% морали)!");
    }

    private void UseHydroponics()
    {
        if (lastHydroDay == ShelterState.Day) { ShowToast("🌱 Урожай гидропоники на сегодня уже собран."); return; }
        lastHydroDay = ShelterState.Day;
        ShelterState.Temperature += 1.5f;
        SquadAndThreatState.SquadMorale = Mathf.Min(100f, SquadAndThreatState.SquadMorale + 8f);
        ShowToast("🌱 Гидропоника: свежая зелень и кислород (+1.5 °C в отсеке, +8% морали)!");
    }

    void OnGUI()
    {
        if (hero == null || Camera.main == null || ShelterChestStation.IsOpen || WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen) return;

        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;
        Vector3 hp = hero.transform.position;

        if (!lockerResolved && brokenLockerObj != null && 1.85f > Vector3.Distance(hp, brokenLockerObj.transform.position))
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(brokenLockerObj.transform.position + Vector3.up * 1.15f);
            if (sp.z > 0f)
            {
                Rect r = new Rect(Mathf.Clamp(sp.x - 195f, 14f, Screen.width - 404f), Screen.height - sp.y - 24f, 390f, 44f);
                GUI.color = new Color(0.14f, 0.22f, 0.30f, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
                GUI.Label(r, "🗄️ СЛОМАННЫЙ КРИО-ШКАФ\n[E] Разобрать (+6 кг лома)   |   [R] Починить Инженером (-4 кг)", st);
            }
        }
        else if (medBayStation != null && 1.85f > Vector3.Distance(hp, medBayStation.position))
            DrawStationHint(medBayStation.position + Vector3.up * 0.85f, "💊 МЕДБЛОК ЕЛЕНЫ — ПРОГРЕВ И ОСМОТР ОТРЯДА [E]", new Color(0.10f, 0.44f, 0.32f), st);
        else if (greenhouseStation != null && 1.85f > Vector3.Distance(hp, greenhouseStation.position))
            DrawStationHint(greenhouseStation.position + Vector3.up * 0.95f, "🌱 ГИДРОПОННАЯ ТЕПЛИЦА — СБОР УРОЖАЯ [E]", new Color(0.14f, 0.46f, 0.18f), st);

        if (toastTimer > 0f)
        {
            Rect tr = new Rect(Screen.width * 0.5f - 280f, 82f, 560f, 28f);
            GUI.color = new Color(0.08f, 0.35f, 0.24f, 0.96f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(tr, toastMsg, st);
        }
    }

    private void DrawStationHint(Vector3 worldPos, string text, Color bg, GUIStyle st)
    {
        Vector3 sp = Camera.main.WorldToScreenPoint(worldPos);
        if (0f >= sp.z) return;
        Rect r = new Rect(Mathf.Clamp(sp.x - 195f, 14f, Screen.width - 404f), Screen.height - sp.y - 16f, 390f, 28f);
        GUI.color = new Color(bg.r, bg.g, bg.b, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
        GUI.Label(r, text, st);
    }

    private void ShowToast(string msg) { toastMsg = msg; toastTimer = 3.2f; }
}

using UnityEngine;

/// <summary>
/// Инженерная сетка чертежей (They Are Billions), перестановка мебели и матрица Янтарного Реактора «Солярис».
/// </summary>
public class BlueprintGridAndSolarisModule : MonoBehaviour
{
    public static bool GridOpen;
    public static bool SolarisOpen;
    public static bool BunksRelocated;
    public static bool ChestRelocatedToSub2;
    public static bool JanusPrimeAwakened;

    public static readonly int[] BranchTiers = new int[7];
    public static readonly int[] SolarisNodes = new int[4];

    private static readonly string[] BranchNames =
    {
        "1. Жильё (Мешок -> Койки -> Крио-капсула)",
        "2. Камбуз (Плитка -> Верша -> Био-камбуз)",
        "3. Био/Мед (Аптечка -> Медблок -> Теплица)",
        "4. Склад (Рундук -> Перенос -> Стеллажи)",
        "5. Инструмент (Кирка -> Мостик -> Резак)",
        "6. Оружие (Гидро/ЭМИ -> Гарпун -> Конденсатор)",
        "7. Снаряжение (Снегоступы -> Термо -> Разгрузка)"
    };

    private static readonly Color AmberGold = new Color(0.961f, 0.557f, 0.078f, 1f);
    private static readonly Color IceCyan = new Color(0.141f, 0.784f, 1.0f, 1f);

    private Transform hero;
    private string toastMsg = "";
    private float toastTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetGrid()
    {
        GridOpen = false; SolarisOpen = false; BunksRelocated = false; ChestRelocatedToSub2 = false; JanusPrimeAwakened = false;
        for (int i = 0; 7 > i; i++) BranchTiers[i] = 0;
        for (int i = 0; 4 > i; i++) SolarisNodes[i] = 0;
    }

    void Start()
    {
        var mover = FindFirstObjectByType<ShelterPlayerMover>();
        if (mover != null) hero = mover.transform;
    }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.B)) GridOpen = !GridOpen;

        if (ShelterComplexExpander.SectorZeroOpened)
        {
            if (SolarisNodes[0] > 0) ShelterState.Temperature = Mathf.Min(24f, ShelterState.Temperature + SolarisNodes[0] * 0.12f * Time.deltaTime);
            if (SolarisNodes[1] > 0) ShelterState.Thalassa = Mathf.Min(100f, ShelterState.Thalassa + SolarisNodes[1] * 0.08f * Time.deltaTime);
        }

        if (hero != null && ShelterComplexExpander.SectorZeroOpened && -12.5f > hero.position.x && -5.5f > hero.position.y && Input.GetKeyDown(KeyCode.E))
            SolarisOpen = !SolarisOpen;
    }

    void OnGUI()
    {
        GUI.depth = -35;
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = new Color(0.95f, 0.98f, 1f);

        // Верхний слот правого верхнего HUD (строго над Диктофоном, без перекрытия)
        Rect btnRect = new Rect(Screen.width - 252f, 44f, 236f, 28f);
        Color accent = GridOpen ? AmberGold : IceCyan;
        GUI.color = new Color(accent.r, accent.g, accent.b, 0.55f);
        GUI.DrawTexture(new Rect(btnRect.x - 1f, btnRect.y - 1f, btnRect.width + 2f, btnRect.height + 2f), Texture2D.whiteTexture);
        GUI.color = new Color(0.025f, 0.04f, 0.065f, 0.96f);
        GUI.DrawTexture(btnRect, Texture2D.whiteTexture);
        GUI.color = accent;
        GUI.DrawTexture(new Rect(btnRect.x, btnRect.y, 3.5f, btnRect.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        if (GUI.Button(btnRect, GridOpen ? "✖ ЗАКРЫТЬ ЧЕРТЕЖИ [B]" : "📐 СЕТКА ЧЕРТЕЖЕЙ / БАЗА [B]", st))
            GridOpen = !GridOpen;

        if (hero != null && ShelterComplexExpander.SectorZeroOpened && -12.5f > hero.position.x && -5.5f > hero.position.y && !SolarisOpen)
        {
            Rect sr = new Rect(Screen.width * 0.5f - 195f, Screen.height - 135f, 390f, 30f);
            GUI.color = AmberGold;
            GUI.DrawTexture(new Rect(sr.x - 1f, sr.y - 1f, sr.width + 2f, sr.height + 2f), Texture2D.whiteTexture);
            GUI.color = new Color(0.05f, 0.035f, 0.02f, 0.96f);
            GUI.DrawTexture(sr, Texture2D.whiteTexture);
            GUI.color = Color.white;
            if (GUI.Button(sr, "☀️ МАТРИЦА ЯНТАРНОГО РЕАКТОРА «СОЛЯРИС» [E]", st)) SolarisOpen = true;
        }

        if (GridOpen) DrawBlueprintGridWindow(st);
        if (SolarisOpen) DrawSolarisWindow(st);

        if (toastTimer > 0f)
        {
            Rect tr = new Rect(Screen.width * 0.5f - 290f, 40f, 580f, 32f);
            GUI.color = AmberGold;
            GUI.DrawTexture(new Rect(tr.x - 1f, tr.y - 1f, tr.width + 2f, tr.height + 2f), Texture2D.whiteTexture);
            GUI.color = new Color(0.03f, 0.05f, 0.08f, 0.98f);
            GUI.DrawTexture(tr, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(tr, toastMsg, st);
        }
    }

    private void DrawBlueprintGridWindow(GUIStyle st)
    {
        Cursor.visible = true; Cursor.lockState = CursorLockMode.None;
        float w = 720f, h = 430f;
        Rect win = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
        GUI.color = new Color(IceCyan.r, IceCyan.g, IceCyan.b, 0.55f);
        GUI.DrawTexture(new Rect(win.x - 1f, win.y - 1f, win.width + 2f, win.height + 2f), Texture2D.whiteTexture);
        GUI.color = new Color(0.025f, 0.04f, 0.065f, 0.98f);
        GUI.DrawTexture(win, Texture2D.whiteTexture);
        GUI.color = AmberGold;
        GUI.DrawTexture(new Rect(win.x, win.y, 4f, win.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUI.Label(new Rect(win.x + 15, win.y + 8, w - 30, 24),
            $"📐 ИНЖЕНЕРНАЯ СЕТКА ЧЕРТЕЖЕЙ | Титановый лом: {ExpeditionBagData.StoredScrapKg:F1} кг", st);

        for (int i = 0; 7 > i; i++)
        {
            float y = win.y + 38f + i * 38f;
            GUI.Box(new Rect(win.x + 16, y, 420f, 32f), "");
            GUI.Label(new Rect(win.x + 22, y, 410f, 32f), $"{BranchNames[i]} — Тир {BranchTiers[i]}/2", st);

            string btn = BranchTiers[i] >= 2 ? "✅ МАКС." : $"Изучить Тир {BranchTiers[i] + 1} (6 кг)";
            if (GUI.Button(new Rect(win.x + 446, y, 256f, 32f), btn) && 2 > BranchTiers[i])
            {
                if (!ExpeditionBagData.TryConsumeScrap(6f)) ShowToast("⚠️ Недостаточно титанового лома (нужно 6 кг)!");
                else
                {
                    BranchTiers[i]++;
                    if (i == 4 && BranchTiers[i] == 2) SectorZeroBreachModule.HasPlasmaCutter = true;
                    if (i == 0 && SectorZeroBreachModule.BunksDestroyedByBlast) RebuildDestroyedBunks();
                    ShowToast($"📐 Открыт чертёж: {BranchNames[i]} (Тир {BranchTiers[i]})!");
                }
            }
        }

        float py = win.y + 312f;
        if (GUI.Button(new Rect(win.x + 16, py, 336f, 36f),
            BunksRelocated ? "✅ Койки перенесены в безопасный отсек" : "🛏️ Перенести койки от люка в подвал (-1)"))
        {
            if (!BunksRelocated)
            {
                BunksRelocated = true;
                for (int b = 0; 3 > b; b++) { var bk = GameObject.Find($"Crew_Bunk_{b}"); if (bk != null) bk.transform.position = new Vector3(-13.5f + b * 2.2f, -3.62f, 0.95f); }
                ShowToast("🛏️ Койки переставлены на безопасный ярус!");
            }
        }
        if (GUI.Button(new Rect(win.x + 366, py, 336f, 36f),
            ChestRelocatedToSub2 ? "✅ Сундук перенесён в склад подвала (-2)" : "📦 Перенести Сундук Склада в подвал (-2)"))
        {
            var chest = FindFirstObjectByType<ShelterChestStation>();
            if (chest != null && !ChestRelocatedToSub2)
            {
                ChestRelocatedToSub2 = true;
                chest.transform.position = new Vector3(11.5f, -7.55f, 0.65f);
                ShowToast("📦 Сундук Склада перенесён в подземный складской отсек (-2)!");
            }
        }

        if (GUI.Button(new Rect(win.x + w * 0.5f - 110f, win.y + h - 42f, 220f, 32f), "ЗАКРЫТЬ [B]")) GridOpen = false;
    }

    private void DrawSolarisWindow(GUIStyle st)
    {
        Cursor.visible = true; Cursor.lockState = CursorLockMode.None;
        float w = 560f, h = 320f;
        Rect win = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
        GUI.color = AmberGold;
        GUI.DrawTexture(new Rect(win.x - 1f, win.y - 1f, win.width + 2f, win.height + 2f), Texture2D.whiteTexture);
        GUI.color = new Color(0.04f, 0.03f, 0.02f, 0.98f);
        GUI.DrawTexture(win, Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUI.Label(new Rect(win.x + 15, win.y + 10, w - 30, 26), "☀️ ЯНТАРНЫЙ РЕАКТОР «СОЛЯРИС» (МАТРИЦА ЭНЕРГИИ)", st);
        string[] nodes = { "🔥 Термо-контур базы (Авто-обогрев)", "⚡ Регенерация Талассы (+Энергия)", "🏹 Синтез стрел «Сизигии»", "🛡️ Силовой каркас обшивки" };
        for (int i = 0; 4 > i; i++)
        {
            float y = win.y + 48f + i * 48f;
            if (GUI.Button(new Rect(win.x + 24, y, w - 48, 38f), $"{nodes[i]} — Ур.{SolarisNodes[i]}/3 (Улучшить: 10 кг лома)") && 3 > SolarisNodes[i])
            {
                if (ExpeditionBagData.TryConsumeScrap(10f)) { SolarisNodes[i]++; ShowToast($"☀️ Ячейка «{nodes[i]}» усилена до Ур.{SolarisNodes[i]}!"); }
                else ShowToast("⚠️ Нужно 10 кг титанового лома для улучшения матрицы!");
            }
        }
        if (GUI.Button(new Rect(win.x + w * 0.5f - 110f, win.y + h - 44f, 220f, 32f), "ЗАКРЫТЬ")) SolarisOpen = false;
    }

    private void RebuildDestroyedBunks()
    {
        SectorZeroBreachModule.BunksDestroyedByBlast = false;
        for (int b = 0; 3 > b; b++) { var bk = GameObject.Find($"Crew_Bunk_{b}"); if (bk != null) bk.SetActive(true); }
    }

    private void ShowToast(string msg) { toastMsg = msg; toastTimer = 3.2f; }
}


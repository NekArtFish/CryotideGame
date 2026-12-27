using UnityEngine;

/// <summary>
/// Полярный торговец у гермошлюза базы: общий пул всех ячеек отряда, бартер и доска «Особых заказов».
/// </summary>
public class PolarTraderStation : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    private Transform hero;
    private string wantedItemTag = "Титановый стержень";
    private string toastMsg = "";
    private float toastTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoSpawnTrader()
    {
        if (Object.FindFirstObjectByType<ShelterPlayerMover>() == null) return;
        if (Object.FindFirstObjectByType<PolarTraderStation>() != null) return;

        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        GameObject trader = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        trader.name = "Polar_Trader_NPC";
        trader.transform.position = new Vector3(5.65f, 0.9f, -0.55f);
        trader.transform.localScale = new Vector3(0.75f, 0.9f, 0.75f);
        trader.GetComponent<Renderer>().material = new Material(lit) { color = new Color(0.58f, 0.36f, 0.14f) };
        trader.AddComponent<PolarTraderStation>();
    }

    void Start()
    {
        IsOpen = false;
        var mover = FindFirstObjectByType<ShelterPlayerMover>();
        if (mover != null) hero = mover.transform;
    }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape)) { IsOpen = false; return; }
        if (ShelterChestStation.IsOpen || WorkbenchBowModule.IsOpen || ShelterInteractable.IsReadingArchive) return;

        if (hero != null && 1.9f > Vector3.Distance(hero.position, transform.position) && Input.GetKeyDown(KeyCode.E))
            IsOpen = !IsOpen;
    }

    void OnGUI()
    {
        if (Camera.main == null) return;

        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        if (!IsOpen && hero != null && 1.9f > Vector3.Distance(hero.position, transform.position))
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.25f);
            if (sp.z > 0f)
            {
                Rect hr = new Rect(sp.x - 185f, Screen.height - sp.y - 18f, 370f, 32f);
                GUI.color = new Color(0.62f, 0.36f, 0.10f, 0.98f); GUI.DrawTexture(hr, Texture2D.whiteTexture); GUI.color = Color.white;
                if (GUI.Button(hr, "🧭 ПОЛЯРНЫЙ СНАБЖЕНЕЦ — ОБМЕН [E / КЛИК]", st)) IsOpen = true;
            }
        }

        if (toastTimer > 0f)
        {
            Rect tr = new Rect(Screen.width * 0.5f - 280f, 56f, 560f, 30f);
            GUI.color = new Color(0.10f, 0.38f, 0.26f, 0.96f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(tr, toastMsg, st);
        }

        if (IsOpen) DrawBarterWindow(st);
    }

    private void DrawBarterWindow(GUIStyle st)
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        float totalPoolKg = ExpeditionBagData.StoredScrapKg + ExpeditionBagData.HeroBagWeight;
        float w = 740f, h = 415f;
        Rect win = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
        GUI.color = new Color(0.07f, 0.09f, 0.12f, 0.98f); GUI.DrawTexture(win, Texture2D.whiteTexture); GUI.color = Color.white;

        GUI.Label(new Rect(win.x + 15, win.y + 10, w - 30, 26),
            $"🧭 ПОЛЯРНЫЙ БАРТЕР | Общий пул ресурсов базы: {totalPoolKg:F1} кг | Таласса: {ShelterState.Thalassa:F0}%", st);

        // Левая панель: Доска особых заказов и обмен вещей из общего пула базы
        Rect orderBanner = new Rect(win.x + 20, win.y + 44, 340, 46);
        GUI.color = new Color(0.45f, 0.26f, 0.08f, 0.95f); GUI.DrawTexture(orderBanner, Texture2D.whiteTexture); GUI.color = Color.white;
        GUI.Label(orderBanner, $"📜 ОСОБЫЙ ЗАКАЗ ДНЯ: «{wantedItemTag}»\nДвойная цена при сдаче (+15% Талассы за шт.)!", st);

        GUI.Label(new Rect(win.x + 20, win.y + 96, 340, 22), "ОБЩИЙ ПУЛ БАЗЫ (Клик — сдать за Талассу):", st);
        int shown = 0;
        for (int i = 0; ExpeditionBagData.BaseChest.Count > i && 5 > shown; i++)
        {
            var item = ExpeditionBagData.BaseChest[i];
            bool isWanted = item.name.Contains(wantedItemTag);
            float reward = isWanted ? 15f : Mathf.Max(3f, Mathf.Round(item.kg * 3f));
            Rect ir = new Rect(win.x + 20, win.y + 122 + shown * 42, 340, 36);
            if (GUI.Button(ir, $"{(isWanted ? "★ " : "")}{item.name} ({item.kg:F1} кг) -> +{reward:F0}% Талассы"))
            {
                ExpeditionBagData.BaseChest.RemoveAt(i);
                ShelterState.Thalassa = Mathf.Min(100f, ShelterState.Thalassa + reward);
                ShowToast($"✅ Обменяно: {item.name} -> +{reward:F0}% Талассы!");
                break;
            }
            shown++;
        }
        if (shown == 0) GUI.Box(new Rect(win.x + 20, win.y + 122, 340, 50), "В общем пуле склада нет предметов для обмена");

        // Правая панель: Товары снабженца за титановый лом из общего пула
        GUI.Label(new Rect(win.x + 385, win.y + 44, 335, 24), "ТОВАРЫ СНАБЖЕНЦА (Оплата ломом со склада):", st);

        if (GUI.Button(new Rect(win.x + 385, win.y + 76, 335, 52),
            "🔋 КАНИСТРА ТАЛАССЫ (+20% энергии)\nЦена: 8.0 кг титанового лома"))
        {
            if (ExpeditionBagData.TryConsumeScrap(8f))
            { ShelterState.Thalassa = Mathf.Min(100f, ShelterState.Thalassa + 20f); ShowToast("🔋 Куплена канистра Талассы (+20%)!"); }
            else ShowMsgNotEnough(8f);
        }

        if (GUI.Button(new Rect(win.x + 385, win.y + 138, 335, 52),
            "⚡ БОЕКОМПЛЕКТ «СИЗИГИИ» (+1 ЭМИ, +1 Трос)\nЦена: 6.0 кг титанового лома"))
        {
            if (ExpeditionBagData.TryConsumeScrap(6f))
            { SyzygyArrowTypes.EmpCharges++; SyzygyArrowTypes.GrappleSpools++; ShowToast("⚡ Получены +1 ЭМИ-заряд и +1 Гарпун-катушка!"); }
            else ShowMsgNotEnough(6f);
        }

        if (GUI.Button(new Rect(win.x + 385, win.y + 200, 335, 52),
            "💊 АРКТИЧЕСКИЙ СТИМУЛЯТОР (Лечит бойца)\nЦена: 4.0 кг титанового лома"))
        {
            if (ExpeditionBagData.TryConsumeScrap(4f))
            {
                SquadAndThreatState.SquadMorale = Mathf.Min(100f, SquadAndThreatState.SquadMorale + 10f);
                ShowToast("💊 Стимулятор принят: мораль отряда +10% и запас медикаментов пополнен!");


            }
            else ShowMsgNotEnough(4f);
        }

        if (GUI.Button(new Rect(win.x + 385, win.y + 262, 335, 52),
            "🧱 РЕМОНТНЫЙ ПАКЕТ ОБШИВКИ (+25% Обшивка)\nЦена: 5.0 кг титанового лома"))
        {
            if (ExpeditionBagData.TryConsumeScrap(5f))
            { ShelterState.Hull = Mathf.Min(100f, ShelterState.Hull + 25f); ShowToast("🧱 Обшивка станции укреплена (+25%)!"); }
            else ShowMsgNotEnough(5f);
        }

        if (GUI.Button(new Rect(win.x + w * 0.5f - 130f, win.y + 352f, 260f, 42f), "ЗАКРЫТЬ ОБМЕН [ESC]")) IsOpen = false;
    }

    private void ShowMsgNotEnough(float need) => ShowToast($"⚠️ Недостаточно титанового лома на складе (нужно {need:F0} кг)!");
    private void ShowToast(string msg) { toastMsg = msg; toastTimer = 3.0f; }
}

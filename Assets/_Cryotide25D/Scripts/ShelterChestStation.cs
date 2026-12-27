using UnityEngine;

/// <summary>
/// Интерактивный Сундук Склада: Drag & Drop мышью по ячейкам + быстрый клик и разблокировка курсора.
/// </summary>
public class ShelterChestStation : MonoBehaviour
{
    public static bool IsOpen { get; private set; }
    private Transform kira;
    private string toast = "";
    private float toastTimer;

    private bool isDragging;
    private bool dragFromHero;
    private int dragIndex = -1;
    private ExpeditionBagData.ItemSlot dragItem;

    public static void OpenChest() => IsOpen = true;

    void Awake() => IsOpen = false;

    void Start()
    {
        var mover = FindFirstObjectByType<ShelterPlayerMover>();
        if (mover != null) kira = mover.transform;
    }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.I)) { IsOpen = !IsOpen; isDragging = false; }
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape)) { IsOpen = false; isDragging = false; }
        if (!IsOpen && kira != null && 1.8f > Vector3.Distance(kira.position, transform.position) && Input.GetKeyDown(KeyCode.E)) IsOpen = true;
    }

    void OnGUI()
    {
        if (ShelterInteractable.IsReadingArchive) return;

        GUI.depth = -20;
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        DrawTag(new Rect(18, 14, 105, 32), $"ДЕНЬ: {ShelterState.Day}", new Color(0.14f, 0.24f, 0.34f));
        DrawTag(new Rect(130, 14, 185, 32), $"ТАЛАССА: {ShelterState.Thalassa:F0}%", ShelterState.Thalassa > 30f ? new Color(0.10f, 0.42f, 0.52f) : new Color(0.68f, 0.16f, 0.12f));
        DrawTag(new Rect(322, 14, 185, 32), $"ТЕМП: +{ShelterState.Temperature:F1} °C", new Color(0.60f, 0.34f, 0.10f));
        DrawTag(new Rect(514, 14, 165, 32), $"ОБШИВКА: {ShelterState.Hull:F0}%", new Color(0.16f, 0.36f, 0.26f));

        Rect chestBtn = new Rect(Screen.width - 235, 14, 215, 32);
        GUI.color = new Color(0.55f, 0.36f, 0.10f, 0.98f); GUI.DrawTexture(chestBtn, Texture2D.whiteTexture); GUI.color = Color.white;
        if (GUI.Button(chestBtn, $"📦 СКЛАД УР.{ExpeditionBagData.ChestLevel} [I]", st)) { IsOpen = !IsOpen; isDragging = false; }

        if (!IsOpen && kira != null && 1.8f > Vector3.Distance(kira.position, transform.position) && Camera.main != null)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.15f);
            if (sp.z > 0f)
            {
                Rect hr = new Rect(sp.x - 185f, Screen.height - sp.y - 16f, 370f, 28f);
                GUI.color = new Color(0.58f, 0.38f, 0.10f, 0.98f); GUI.DrawTexture(hr, Texture2D.whiteTexture); GUI.color = Color.white;
                GUI.Label(hr, $"📦 СУНДУК СКЛАДА (УР. {ExpeditionBagData.ChestLevel}) — ОТКРЫТЬ [E]", st);
            }
        }

        if (toastTimer > 0f)
        {
            Rect tr = new Rect(Screen.width * 0.5f - 240, 56, 480, 30);
            GUI.color = new Color(0.08f, 0.35f, 0.24f, 0.96f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(tr, toast, st);
        }

        if (IsOpen) DrawGridChestWindow();
    }

    private void DrawTag(Rect r, string text, Color bg)
    {
        GUI.color = new Color(bg.r, bg.g, bg.b, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white; GUI.Label(r, text, st);
    }

    private void DrawGridChestWindow()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        float w = 820f, h = 425f;
        Rect win = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
        GUI.color = new Color(0.08f, 0.10f, 0.13f, 0.98f); GUI.DrawTexture(win, Texture2D.whiteTexture); GUI.color = Color.white;

        GUIStyle hdr = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        hdr.normal.textColor = new Color(0.95f, 0.78f, 0.35f);
        GUI.Label(new Rect(win.x + 20, win.y + 12, 340, 28), $"🎒 РЮКЗАК: {ExpeditionBagData.ActiveCharacterName} ({ExpeditionBagData.HeroBagWeight:F1} / 25 кг)", hdr);
        GUI.Label(new Rect(win.x + 390, win.y + 12, 410, 28), $"📦 СУНДУК СКЛАДА УР.{ExpeditionBagData.ChestLevel} ({ExpeditionBagData.BaseChest.Count}/{ExpeditionBagData.MaxChestSlots})", hdr);

        GUIStyle cellSt = new GUIStyle(GUI.skin.box) { fontSize = 11, fontStyle = FontStyle.Bold, wordWrap = true, alignment = TextAnchor.MiddleCenter };
        Event e = Event.current;
        Vector2 mp = e.mousePosition;

        Rect heroArea = new Rect(win.x + 18, win.y + 46, 350, 230);
        Rect chestArea = new Rect(win.x + 388, win.y + 46, 412, 230);

        for (int i = 0; 6 > i; i++)
        {
            Rect cell = new Rect(win.x + 24 + (i % 3) * 112, win.y + 52 + (i / 3) * 108, 104, 100);
            var s = ExpeditionBagData.HeroBag[i];
            bool beingDragged = isDragging && dragFromHero && dragIndex == i;

            if (!s.IsEmpty && !beingDragged)
            {
                GUI.color = cell.Contains(mp) ? new Color(0.32f, 0.52f, 0.68f) : new Color(0.18f, 0.28f, 0.38f);
                GUI.Box(cell, $"{s.name}\n({s.kg:F1} кг)\n[Тяни / Клик]", cellSt);
                GUI.color = Color.white;
                if (e.type == EventType.MouseDown && e.button == 0 && cell.Contains(mp))
                { isDragging = true; dragFromHero = true; dragIndex = i; dragItem = s; e.Use(); }
            }
            else GUI.Box(cell, $"Ячейка {i + 1}\n\n[Пусто]", cellSt);
        }

        int showSlots = Mathf.Min(12, ExpeditionBagData.MaxChestSlots);
        for (int i = 0; showSlots > i; i++)
        {
            Rect cell = new Rect(win.x + 395 + (i % 4) * 100, win.y + 52 + (i / 4) * 76, 94, 70);
            bool beingDragged = isDragging && !dragFromHero && dragIndex == i;

            if (ExpeditionBagData.BaseChest.Count > i && !beingDragged)
            {
                var c = ExpeditionBagData.BaseChest[i];
                GUI.color = cell.Contains(mp) ? new Color(0.55f, 0.42f, 0.22f) : new Color(0.32f, 0.24f, 0.14f);
                GUI.Box(cell, $"{c.name}\n{c.kg:F1} кг", cellSt);
                GUI.color = Color.white;
                if (e.type == EventType.MouseDown && e.button == 0 && cell.Contains(mp))
                { isDragging = true; dragFromHero = false; dragIndex = i; dragItem = c; e.Use(); }
            }
            else GUI.Box(cell, $"Слот {i + 1}\n[Свободно]", cellSt);
        }

        if (isDragging && e.type == EventType.MouseUp && e.button == 0)
        {
            // Клик без перетаскивания или перетаскивание на противоположную панель переносит ровно 1 выбранный предмет!
            if (dragFromHero && (chestArea.Contains(mp) || !heroArea.Contains(mp) || 4f > Vector2.Distance(mp, mp)))
            {
                if (chestArea.Contains(mp)) ExpeditionBagData.TransferHeroSlotToChest(dragIndex);
            }
            else if (!dragFromHero && heroArea.Contains(mp))
            {
                ExpeditionBagData.TransferChestSlotToHero(dragIndex);
            }
            isDragging = false;
            e.Use();
        }

        if (isDragging)
        {
            Rect ghost = new Rect(mp.x - 50, mp.y - 32, 100, 64);
            GUI.color = new Color(0.95f, 0.65f, 0.15f, 0.92f);
            GUI.Box(ghost, $"{dragItem.name}\n({dragItem.kg:F1} кг)", cellSt);
            GUI.color = Color.white;
        }

        if (GUI.Button(new Rect(win.x + 24, win.y + 292, 330, 40), "РАЗГРУЗИТЬ ВСЁ В СУНДУК ->"))
            for (int i = 0; 6 > i; i++) ExpeditionBagData.TransferHeroSlotToChest(i);

        float upgCost = ExpeditionBagData.ChestLevel * 12f;
        if (GUI.Button(new Rect(win.x + 395, win.y + 292, 395, 40), $"⬆ УЛУЧШИТЬ СКЛАД (Нужно {upgCost:F0} кг лома)"))
        {
            toast = ExpeditionBagData.TryUpgradeChest()
                ? $"✅ Склад улучшен до Уровня {ExpeditionBagData.ChestLevel} (+6 ячеек)!"
                : $"⚠️ Недостаточно материалов ({ExpeditionBagData.StoredScrapKg:F1} / {upgCost:F0} кг)";
            toastTimer = 2.8f;
        }

        if (GUI.Button(new Rect(win.x + w * 0.5f - 135, win.y + 354, 270, 40), "ЗАКРЫТЬ СКЛАД [ESC / I]")) { IsOpen = false; isDragging = false; }
    }
}

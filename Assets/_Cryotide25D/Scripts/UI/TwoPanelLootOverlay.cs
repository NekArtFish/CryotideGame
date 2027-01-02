using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Модульное окно обыска контейнеров TWoM: постоянные ячейки, Drag & Drop мышью и двусторонний обмен.
/// </summary>
public static class TwoPanelLootOverlay
{
    public static bool IsOpen { get; private set; }

    private static readonly Dictionary<string, ExpeditionBagData.ItemSlot[]> worldContainers =
        new Dictionary<string, ExpeditionBagData.ItemSlot[]>();

    private static string activeId = "";
    private static string title = "📦 КОНТЕЙНЕР";
    private static Renderer targetRenderer;

    private static bool isDragging;
    private static bool dragFromContainer;
    private static int dragIndex = -1;
    private static ExpeditionBagData.ItemSlot dragItem;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetContainers() { worldContainers.Clear(); IsOpen = false; isDragging = false; }

    public static void OpenContainer(string containerId, string boxTitle, int capacity, ExpeditionBagData.ItemSlot[] initialItems, Renderer visual)
    {
        activeId = containerId; title = boxTitle; targetRenderer = visual; isDragging = false;

        if (!worldContainers.TryGetValue(containerId, out var slots))
        {
            slots = new ExpeditionBagData.ItemSlot[Mathf.Clamp(capacity, 3, 6)];
            if (initialItems != null)
                for (int i = 0; initialItems.Length > i && slots.Length > i; i++) slots[i] = initialItems[i];
            worldContainers[containerId] = slots;
        }

        IsOpen = true;
        RadialActionRing.Hide();
    }

    public static void Close() { IsOpen = false; isDragging = false; }

    public static void DrawIfOpen()
    {
        if (!IsOpen || !worldContainers.TryGetValue(activeId, out var cSlots)) return;
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.I)) { Close(); return; }

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        float w = 720f, h = 385f;
        Rect win = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
        GUI.color = new Color(0.08f, 0.10f, 0.13f, 0.98f); GUI.DrawTexture(win, Texture2D.whiteTexture); GUI.color = Color.white;

        GUIStyle hdr = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        hdr.normal.textColor = new Color(0.95f, 0.78f, 0.35f);
        float curKg = StormAndWeightSystem.Instance != null ? StormAndWeightSystem.Instance.CurrentWeight : 0f;
        GUI.Label(new Rect(win.x + 15, win.y + 12, 320, 28), title, hdr);
        GUI.Label(new Rect(win.x + 375, win.y + 12, 320, 28), $"🎒 ЯЧЕЙКИ РЮКЗАКА ({curKg:F1} / 25 кг)", hdr);

        GUIStyle slotSt = new GUIStyle(GUI.skin.box) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        Event e = Event.current;
        Vector2 mp = e.mousePosition;

        Rect leftArea = new Rect(win.x + 20, win.y + 48, 315, 240);
        Rect rightArea = new Rect(win.x + 380, win.y + 48, 320, 240);

        for (int i = 0; cSlots.Length > i; i++)
        {
            Rect r = new Rect(win.x + 24, win.y + 52 + i * 38, 305, 34);
            bool dragged = isDragging && dragFromContainer && dragIndex == i;
            if (!cSlots[i].IsEmpty && !dragged)
            {
                GUI.color = r.Contains(mp) ? new Color(0.55f, 0.42f, 0.22f) : new Color(0.32f, 0.24f, 0.14f);
                GUI.Box(r, $"[{i + 1}] {cSlots[i].name} ({cSlots[i].kg:F1} кг)", slotSt);
                GUI.color = Color.white;
                if (e.type == EventType.MouseDown && e.button == 0 && r.Contains(mp))
                { isDragging = true; dragFromContainer = true; dragIndex = i; dragItem = cSlots[i]; e.Use(); }
            }
            else GUI.Box(r, $"[{i + 1}] — свободная ячейка сундука —", slotSt);
        }

        for (int i = 0; 6 > i; i++)
        {
            Rect r = new Rect(win.x + 385, win.y + 52 + i * 38, 310, 34);
            var s = ExpeditionBagData.HeroBag[i];
            bool dragged = isDragging && !dragFromContainer && dragIndex == i;
            if (!s.IsEmpty && !dragged)
            {
                GUI.color = r.Contains(mp) ? new Color(0.32f, 0.52f, 0.68f) : new Color(0.18f, 0.28f, 0.38f);
                GUI.Box(r, $"[{i + 1}] {s.name} ({s.kg:F1} кг)", slotSt);
                GUI.color = Color.white;
                if (e.type == EventType.MouseDown && e.button == 0 && r.Contains(mp))
                { isDragging = true; dragFromContainer = false; dragIndex = i; dragItem = s; e.Use(); }
            }
            else GUI.Box(r, $"[{i + 1}] — пустая ячейка —", slotSt);
        }

        if (isDragging && e.type == EventType.MouseUp && e.button == 0)
        {
            if (dragFromContainer && rightArea.Contains(mp) && ExpeditionBagData.TryAddToHeroBag(dragItem))
            { cSlots[dragIndex] = default; RefreshContainerTint(cSlots); }
            else if (!dragFromContainer && leftArea.Contains(mp) && TryPutInContainer(cSlots, dragItem))
            { ExpeditionBagData.RemoveFromHeroBag(dragIndex); RefreshContainerTint(cSlots); }
            isDragging = false;
            e.Use();
        }

        if (isDragging)
        {
            GUI.color = new Color(0.95f, 0.65f, 0.15f, 0.94f);
            GUI.Box(new Rect(mp.x - 110, mp.y - 16, 220, 32), $"{dragItem.name} ({dragItem.kg:F1} кг)", slotSt);
            GUI.color = Color.white;
        }

        bool takeAllKey = e.type == EventType.KeyDown && (e.keyCode == KeyCode.E || e.keyCode == KeyCode.Space);
        if (GUI.Button(new Rect(win.x + 24, win.y + 305, 305, 42), "ЗАБРАТЬ ВСЁ [E] ->") || takeAllKey)
        {
            if (takeAllKey) e.Use();
            for (int i = 0; cSlots.Length > i; i++)
                if (!cSlots[i].IsEmpty && ExpeditionBagData.TryAddToHeroBag(cSlots[i])) cSlots[i] = default;
            RefreshContainerTint(cSlots);
        }

        if (GUI.Button(new Rect(win.x + 385, win.y + 305, 310, 42), "ЗАКРЫТЬ [ESC]")) Close();
    }

    private static bool TryPutInContainer(ExpeditionBagData.ItemSlot[] cSlots, ExpeditionBagData.ItemSlot item)
    {
        for (int i = 0; cSlots.Length > i; i++)
            if (cSlots[i].IsEmpty) { cSlots[i] = item; return true; }
        return false;
    }

    private static void RefreshContainerTint(ExpeditionBagData.ItemSlot[] cSlots)
    {
        if (targetRenderer == null) return;
        for (int i = 0; cSlots.Length > i; i++) if (!cSlots[i].IsEmpty) return;
        targetRenderer.material.color = new Color(0.18f, 0.18f, 0.2f);
    }
}

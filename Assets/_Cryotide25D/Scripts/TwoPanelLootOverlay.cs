using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Модульное окно обыска контейнеров TWoM: постоянные ячейки у каждого сундука и двусторонний обмен.
/// </summary>
public static class TwoPanelLootOverlay
{
    public static bool IsOpen { get; private set; }

    private static readonly Dictionary<string, ExpeditionBagData.ItemSlot[]> worldContainers =
        new Dictionary<string, ExpeditionBagData.ItemSlot[]>();

    private static string activeId = "";
    private static string title = "📦 КОНТЕЙНЕР";
    private static Renderer targetRenderer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetContainers() { worldContainers.Clear(); IsOpen = false; }

    public static void OpenContainer(string containerId, string boxTitle, int capacity, ExpeditionBagData.ItemSlot[] initialItems, Renderer visual)
    {
        activeId = containerId;
        title = boxTitle;
        targetRenderer = visual;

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

    public static void Close() => IsOpen = false;

    public static void DrawIfOpen()
    {
        if (!IsOpen || !worldContainers.TryGetValue(activeId, out var cSlots)) return;
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.I)) { IsOpen = false; return; }

        float w = 720f, h = 385f;
        Rect win = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
        GUI.color = new Color(0.08f, 0.10f, 0.13f, 0.98f); GUI.DrawTexture(win, Texture2D.whiteTexture); GUI.color = Color.white;

        GUIStyle hdr = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        hdr.normal.textColor = new Color(0.95f, 0.78f, 0.35f);
        float curKg = StormAndWeightSystem.Instance != null ? StormAndWeightSystem.Instance.CurrentWeight : 0f;
        GUI.Label(new Rect(win.x + 15, win.y + 12, 320, 28), title, hdr);
        GUI.Label(new Rect(win.x + 375, win.y + 12, 320, 28), $"🎒 ЯЧЕЙКИ РЮКЗАКА ({curKg:F1} / 25 кг)", hdr);

        // Левая панель: постоянные ячейки контейнера (обычный сундук имеет свободные слоты для обмена!)
        for (int i = 0; cSlots.Length > i; i++)
        {
            Rect r = new Rect(win.x + 24, win.y + 52 + i * 38, 305, 34);
            if (!cSlots[i].IsEmpty)
            {
                if (GUI.Button(r, $"[{i + 1}] {cSlots[i].name} ({cSlots[i].kg:F1} кг) ->") && ExpeditionBagData.TryAddToHeroBag(cSlots[i]))
                { cSlots[i] = default; RefreshContainerTint(cSlots); }
            }
            else GUI.Box(r, $"[{i + 1}] — свободная ячейка сундука —");
        }

        // Правая панель: 6 ячеек рюкзака Киры (клик перекладывает вещь обратно в свободную ячейку сундука!)
        for (int i = 0; 6 > i; i++)
        {
            Rect r = new Rect(win.x + 385, win.y + 52 + i * 38, 310, 34);
            var s = ExpeditionBagData.HeroBag[i];
            if (!s.IsEmpty)
            {
                if (GUI.Button(r, $"<- [{i + 1}] {s.name} ({s.kg:F1} кг) [В сундук]") && TryPutInContainer(cSlots, s))
                { ExpeditionBagData.RemoveFromHeroBag(i); RefreshContainerTint(cSlots); }
            }
            else GUI.Box(r, $"[{i + 1}] — пустая ячейка —");
        }

        if (GUI.Button(new Rect(win.x + 24, win.y + 305, 305, 42), "ЗАБРАТЬ ВСЁ ->"))
        {
            for (int i = 0; cSlots.Length > i; i++)
                if (!cSlots[i].IsEmpty && ExpeditionBagData.TryAddToHeroBag(cSlots[i])) cSlots[i] = default;
            RefreshContainerTint(cSlots);
        }
        if (GUI.Button(new Rect(win.x + 385, win.y + 305, 310, 42), "ЗАКРЫТЬ [ESC]")) IsOpen = false;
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

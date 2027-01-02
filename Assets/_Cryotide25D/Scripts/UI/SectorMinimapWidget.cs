using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Контурная 2.5D мини-карта сектора вылазки в стиле Rogue Legacy 2 (SOLID: только радар геометрии и отрисовка карты).
/// </summary>
public class SectorMinimapWidget : MonoBehaviour
{
    private Transform heroTransform;
    private readonly List<Transform> sectorBlocks = new List<Transform>();
    private float scanTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Object.FindFirstObjectByType<ShelterPlayerMover>() == null && Object.FindFirstObjectByType<SectorMinimapWidget>() == null)
            new GameObject("SectorMinimapWidget").AddComponent<SectorMinimapWidget>();
    }

    void Update()
    {
        if (heroTransform == null)
        {
            foreach (var a in Object.FindObjectsByType<Animator>(FindObjectsSortMode.None))
                if (a.isHuman) { heroTransform = a.transform; break; }
        }

        if ((scanTimer -= Time.deltaTime) <= 0f)
        {
            scanTimer = 1.2f;
            sectorBlocks.Clear();
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
                if (r.bounds.size.x > 1.2f && r.bounds.size.y > 0.4f && r.bounds.size.x < 22f)
                    sectorBlocks.Add(r.transform);
        }
    }

    void OnGUI()
    {
        Rect mapRect = new Rect(Screen.width - 218f, 18f, 200f, 125f);
        GUI.Box(mapRect, "<b>СЕКТОР // КАРТА</b>");
        Vector2 center = new Vector2(mapRect.x + mapRect.width * 0.5f, mapRect.y + 68f);
        Vector2 heroPos = heroTransform != null ? (Vector2)heroTransform.position : Vector2.zero;

        foreach (var t in sectorBlocks)
        {
            if (t == null) continue;
            Vector2 rel = ((Vector2)t.position - heroPos) * 4.5f;
            if (Mathf.Abs(rel.x) > 88f || Mathf.Abs(rel.y) > 45f) continue;
            GUI.Box(new Rect(center.x + rel.x - 4f, center.y - rel.y - 2f, 8f, 4f), "");
        }

        GUI.Label(new Rect(center.x - 6f, center.y - 9f, 18f, 18f), "<color=#22eeff>◆</color>");
    }
}

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Автоматическая нарезка squad_sheet.png на 4 квадратных портрета с выравниванием лиц и визоров по центру.
/// </summary>
public static class OperativePortraitBank
{
    private static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();
    private static readonly string[] OrderIds = { "scout_kira", "eng_kai", "med_elena", "car_boris" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ClearCache() => cache.Clear();

    public static Texture2D GetPortrait(string classId, Color suitCol)
    {
        if (cache.TryGetValue(classId, out var tex) && tex != null) return tex;

        Texture2D sheet = Resources.Load<Texture2D>("Portraits/squad_sheet");
        int idx = System.Array.IndexOf(OrderIds, classId);

        if (sheet != null && sheet.isReadable && idx >= 0)
            tex = CropQuarterFromSheet(sheet, idx);
        else
            tex = Resources.Load<Texture2D>($"Portraits/{classId}") ?? GenerateVisorAvatar(classId, suitCol);

        cache[classId] = tex;
        return tex;
    }

    private static Texture2D CropQuarterFromSheet(Texture2D sheet, int slotIndex)
    {
        int sliceW = sheet.width / 4;
        int cropSize = Mathf.Min(sliceW, sheet.height);
        int startX = slotIndex * sliceW + (sliceW - cropSize) / 2;
        int startY = Mathf.Clamp((sheet.height - cropSize) / 2 + (int)(sheet.height * 0.08f), 0, sheet.height - cropSize);

        Color[] pixels = sheet.GetPixels(startX, startY, cropSize, cropSize);
        Texture2D portrait = new Texture2D(cropSize, cropSize, TextureFormat.RGBA32, false);
        portrait.SetPixels(pixels);
        portrait.Apply();
        return portrait;
    }

    private static Texture2D GenerateVisorAvatar(string id, Color suitCol)
    {
        int size = 64;
        Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color bg = new Color(0.05f, 0.08f, 0.12f, 1f);
        Color visor = id == "eng_kai" ? new Color(1f, 0.65f, 0.12f)
            : (id == "med_elena" ? new Color(0.20f, 0.95f, 0.72f)
            : (id == "car_boris" ? new Color(0.45f, 0.85f, 1f) : new Color(0.15f, 0.92f, 1f)));

        for (int y = 0; size > y; y++)
            for (int x = 0; size > x; x++)
            {
                Color c = bg;
                float dx = Mathf.Abs(x - 32f);
                if (22 > y && 26 - y * 0.4f > dx) c = suitCol * 1.4f;
                if (y >= 20 && 52 > y && 15 > dx) c = suitCol * 1.15f;
                if (y >= 34 && 41 > y && 12 > dx) c = visor;
                if (x == 0 || x == size - 1 || y == 0 || y == size - 1) c = new Color(0.18f, 0.34f, 0.46f);
                t.SetPixel(x, y, c);
            }
        t.Apply();
        return t;
    }
}

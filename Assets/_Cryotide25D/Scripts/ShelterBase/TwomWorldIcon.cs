using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Тактические ромбовидные маркеры визора Deus Ex с плотными контрастными силуэтами в духе This War of Mine.
/// </summary>
public static class TwomWorldIcon
{
    private static readonly Color AmberGold = new Color(0.961f, 0.557f, 0.078f, 1f);   // #F58E14
    private static readonly Color AmberBright = new Color(1.0f, 0.78f, 0.28f, 1f);
    private static readonly Color IceCyan = new Color(0.141f, 0.784f, 1.0f, 1f);      // #24C8FF
    private static readonly Color VisorBg = new Color(0.015f, 0.025f, 0.04f, 0.98f);

    private static Texture2D diamondBodyTex;
    private static Texture2D diamondFrameTex;
    private static Texture2D diamondBracketsTex;
    private static readonly Dictionary<string, Texture2D> glyphCache = new Dictionary<string, Texture2D>();
    private static GUIStyle tipTitleStyle;
    private static GUIStyle tipSubStyle;
    private static GUIStyle keyBadgeStyle;

    private static void EnsureAssets()
    {
        if (diamondBodyTex == null)
        {
            diamondBodyTex = BuildDiamondFillTex(128, 0.76f);
            diamondFrameTex = BuildDiamondFrameTex(128);
            diamondBracketsTex = BuildDiamondBracketsTex(128);
        }
        if (tipTitleStyle == null)
        {
            tipTitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };
            tipTitleStyle.normal.textColor = new Color(0.96f, 0.98f, 1f);

            tipSubStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 10,
                alignment = TextAnchor.MiddleLeft
            };
            tipSubStyle.normal.textColor = new Color(0.68f, 0.84f, 0.94f);

            keyBadgeStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 10,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            keyBadgeStyle.normal.textColor = new Color(0.02f, 0.03f, 0.05f, 1f);
        }
    }

    public static bool Draw(Vector3 worldPos, string iconKey, string title, string subtitle, bool isActiveOrOrange, bool inRange, float fill01 = 1f)
    {
        if (Camera.main == null) return false;
        Vector3 sp = Camera.main.WorldToScreenPoint(worldPos);
        if (0f >= sp.z) return false;

        EnsureAssets();

        float camDist = sp.z;
        float distFade = isActiveOrOrange || inRange ? 1f : Mathf.Clamp01(1.35f - camDist * 0.025f);
        if (0.18f > distFade) return false;

        float cx = Mathf.Clamp(sp.x, 34f, Screen.width - 34f);
        float cy = Mathf.Clamp(Screen.height - sp.y, 34f, Screen.height - 34f);

        float baseSize = 54f;
        Rect hitRect = new Rect(cx - baseSize * 0.5f, cy - baseSize * 0.5f, baseSize, baseSize);
        Vector2 mouseGui = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
        bool hovered = hitRect.Contains(mouseGui);
        bool amberMode = isActiveOrOrange || hovered || inRange;

        float pulse = (amberMode || hovered) ? (1f + 0.04f * Mathf.Sin(Time.unscaledTime * 5.2f)) : 1f;
        float size = baseSize * (hovered ? 1.10f : pulse);
        Rect iconRect = new Rect(cx - size * 0.5f, cy - size * 0.5f, size, size);

        Color primaryCol = amberMode ? AmberGold : IceCyan;
        Color glyphCol = amberMode ? AmberBright : Color.white;
        float alpha = hovered ? 1f : (amberMode ? 0.99f : 0.90f * distFade);

        // 1. Глухой угольно-чёрный ромб (максимальный контраст для белого/янтарного силуэта)
        GUI.color = new Color(VisorBg.r, VisorBg.g, VisorBg.b, VisorBg.a * alpha);
        GUI.DrawTexture(iconRect, diamondBodyTex);

        // 2. Внутренний тактический контур ромба
        GUI.color = new Color(primaryCol.r, primaryCol.g, primaryCol.b, alpha);
        GUI.DrawTexture(iconRect, diamondFrameTex);

        // 3. Внешние угловые брекеты Deus Ex
        float bracketScale = hovered ? 1.15f : (inRange ? 1.07f : 1.0f);
        float bSize = size * bracketScale;
        Rect bracketRect = new Rect(cx - bSize * 0.5f, cy - bSize * 0.5f, bSize, bSize);
        GUI.color = new Color(primaryCol.r, primaryCol.g, primaryCol.b, alpha * (amberMode ? 0.95f : 0.65f));
        GUI.DrawTexture(bracketRect, diamondBracketsTex);

        // 4. Полоска прогресса взаимодействия (если fill01 < 1)
        if (0.999f > fill01 && fill01 > 0.001f)
        {
            float barW = 38f;
            Rect barBg = new Rect(cx - barW * 0.5f, cy + size * 0.5f + 3f, barW, 4f);
            GUI.color = new Color(0.02f, 0.04f, 0.06f, 0.95f);
            GUI.DrawTexture(barBg, Texture2D.whiteTexture);
            GUI.color = AmberGold;
            GUI.DrawTexture(new Rect(barBg.x + 1f, barBg.y + 1f, (barW - 2f) * Mathf.Clamp01(fill01), 2f), Texture2D.whiteTexture);
        }

        // 5. Плотный контрастный силуэт с вырезами (как в референсе This War of Mine)
        Texture2D glyphTex = GetGlyphTexture(iconKey);
        float gSize = size * 0.54f;
        Rect gRect = new Rect(cx - gSize * 0.5f, cy - gSize * 0.5f, gSize, gSize);
        GUI.color = new Color(glyphCol.r, glyphCol.g, glyphCol.b, alpha);
        GUI.DrawTexture(gRect, glyphTex);
        GUI.color = Color.white;

        // 6. Тактическая карточка визора при наведении
        if (hovered)
        {
            DrawVisorTooltip(cx, cy, size, title, subtitle, inRange, primaryCol);
        }

        return GUI.Button(hitRect, GUIContent.none, GUIStyle.none);
    }

    private static void DrawVisorTooltip(float cx, float cy, float iconSize, string title, string subtitle, bool inRange, Color accent)
    {
        float badgeW = inRange ? 26f : 0f;
        float tipW = Mathf.Max(205f, Mathf.Max(title.Length, subtitle.Length) * 7.1f + 28f + badgeW);
        float tipH = 42f;
        float tipX = (cx + iconSize * 0.5f + 10f + tipW > Screen.width)
            ? (cx - iconSize * 0.5f - tipW - 10f)
            : (cx + iconSize * 0.5f + 10f);
        float tipY = Mathf.Clamp(cy - tipH * 0.5f, 8f, Screen.height - tipH - 8f);
        Rect tipRect = new Rect(tipX, tipY, tipW, tipH);

        GUI.color = new Color(accent.r, accent.g, accent.b, 0.55f);
        GUI.DrawTexture(new Rect(tipRect.x - 1f, tipRect.y - 1f, tipRect.width + 2f, tipRect.height + 2f), Texture2D.whiteTexture);

        GUI.color = new Color(0.025f, 0.04f, 0.065f, 0.96f);
        GUI.DrawTexture(tipRect, Texture2D.whiteTexture);

        GUI.color = accent;
        GUI.DrawTexture(new Rect(tipRect.x, tipRect.y, 3.5f, tipRect.height), Texture2D.whiteTexture);

        GUI.color = new Color(accent.r, accent.g, accent.b, 0.25f);
        GUI.DrawTexture(new Rect(tipRect.x + 8f, tipRect.y + 21f, tipRect.width - 14f, 1f), Texture2D.whiteTexture);

        GUI.color = Color.white;
        GUI.Label(new Rect(tipRect.x + 10f, tipRect.y + 2f, tipW - 18f - badgeW, 18f), title.ToUpperInvariant(), tipTitleStyle);
        GUI.Label(new Rect(tipRect.x + 10f, tipRect.y + 22f, tipW - 18f, 17f), subtitle, tipSubStyle);

        if (inRange)
        {
            Rect keyRect = new Rect(tipRect.xMax - 26f, tipRect.y + 4f, 20f, 15f);
            GUI.color = AmberGold;
            GUI.DrawTexture(keyRect, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(keyRect, "E", keyBadgeStyle);
        }
    }

    private static Texture2D GetGlyphTexture(string rawKey)
    {
        string key = string.IsNullOrEmpty(rawKey) ? "default" : rawKey.Replace("\uFE0F", "").Trim();
        if (glyphCache.TryGetValue(key, out var cached) && cached != null) return cached;

        int r = 64;
        Texture2D t = new Texture2D(r, r, TextureFormat.RGBA32, false, true)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        Color clear = new Color(1f, 1f, 1f, 0f);
        for (int y = 0; r > y; y++)
            for (int x = 0; r > x; x++)
                t.SetPixel(x, y, clear);

        if (key.Contains("🔥") || key == "fire")
        {
            // Монолитный силуэт буржуйки с трубой и вырезом топки (1-в-1 как на референсе)
            FillRect(t, 28, 38, 8, 22);                 // Дымоход
            FillRect(t, 16, 10, 32, 30);                // Корпус печи
            FillRect(t, 13, 38, 38, 4);                 // Верхняя плита
            FillRect(t, 18, 4, 5, 6);                   // Левая ножка
            FillRect(t, 41, 4, 5, 6);                   // Правая ножка
            CarveRect(t, 22, 15, 20, 14);               // Контрастный вырез топки
            FillEllipse(t, 32f, 20f, 5.5f, 6.5f, 1f);   // Язык пламени внутри топки
        }
        else if (key.Contains("⛏") || key == "pick")
        {
            // Плотная куча обломков завала с чётким вырезом расчистки (считывается мгновенно)
            FillRect(t, 8, 10, 48, 14);                 // Нижний пласт завала
            FillRect(t, 14, 24, 36, 12);                // Средний ярус обломков
            FillRect(t, 22, 36, 20, 10);                // Верхняя глыба
            CarveLine(t, new Vector2(18f, 16f), new Vector2(46f, 44f), 3.6f); // Диагональный разлом
            CarveLine(t, new Vector2(46f, 16f), new Vector2(18f, 44f), 3.6f); // Вторая линия разлома
        }
        else if (key.Contains("☢") || key == "hatch")
        {
            // Плотный гермолюк со стрелкой спуска вниз
            FillRect(t, 12, 12, 40, 40);
            CarveRect(t, 27, 26, 10, 20);
            CarveTriangleDown(t, 32, 16, 14, 12);
        }
        else if (key.Contains("🛏") || key == "bed")
        {
            // Монолитный силуэт кровати с высокой спинкой и вырезом подушки
            FillRect(t, 8, 10, 6, 42);                  // Левая высокая спинка
            FillRect(t, 50, 10, 6, 28);                 // Правая спинка
            FillRect(t, 8, 16, 48, 14);                 // Мощная рама + матрас
            FillRect(t, 16, 30, 14, 9);                 // Подушка
            CarveRect(t, 14, 29, 36, 2);                // Чёткий разделитель матраса и подушки
        }
        else
        {
            // Плотный ящик припасов с вырезом крышки (как на референсе слева внизу)
            FillRect(t, 12, 12, 40, 24);
            FillRect(t, 10, 38, 44, 8);
            CarveRect(t, 26, 26, 12, 5);
        }

        t.Apply();
        glyphCache[key] = t;
        return t;
    }

    private static Texture2D BuildDiamondFillTex(int res, float maxDiamond)
    {
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
        float half = (res - 1) * 0.5f;
        for (int y = 0; res > y; y++)
            for (int x = 0; res > x; x++)
            {
                float d = (Mathf.Abs(x - half) + Mathf.Abs(y - half)) / half;
                float a = maxDiamond >= d ? 1f : (maxDiamond + 0.03f > d ? 1f - (d - maxDiamond) / 0.03f : 0f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        return tex;
    }

    private static Texture2D BuildDiamondFrameTex(int res)
    {
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
        float half = (res - 1) * 0.5f;
        for (int y = 0; res > y; y++)
            for (int x = 0; res > x; x++)
            {
                float d = (Mathf.Abs(x - half) + Mathf.Abs(y - half)) / half;
                float a = (d >= 0.72f && 0.79f >= d) ? 1f : 0f;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        return tex;
    }

    private static Texture2D BuildDiamondBracketsTex(int res)
    {
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
        float half = (res - 1) * 0.5f;
        for (int y = 0; res > y; y++)
            for (int x = 0; res > x; x++)
            {
                float dx = Mathf.Abs(x - half) / half;
                float dy = Mathf.Abs(y - half) / half;
                float d = dx + dy;
                bool isCornerTip = (dx > 0.52f && 0.34f > dy) || (dy > 0.52f && 0.34f > dx);
                bool ring = d >= 0.87f && 0.94f >= d;
                float a = (ring && isCornerTip) ? 1f : 0f;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        return tex;
    }

    private static void FillEllipse(Texture2D t, float cx, float cy, float rx, float ry, float alpha)
    {
        for (int y = 0; t.height > y; y++)
            for (int x = 0; t.width > x; x++)
            {
                float nx = (x - cx) / rx, ny = (y - cy) / ry;
                if (1.0f >= nx * nx + ny * ny)
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
    }

    private static void FillRect(Texture2D t, int x0, int y0, int w, int h)
    {
        for (int y = y0; y0 + h > y; y++)
            for (int x = x0; x0 + w > x; x++)
                if (x >= 0 && t.width > x && y >= 0 && t.height > y)
                    t.SetPixel(x, y, Color.white);
    }

    private static void CarveRect(Texture2D t, int x0, int y0, int w, int h)
    {
        Color clear = new Color(1f, 1f, 1f, 0f);
        for (int y = y0; y0 + h > y; y++)
            for (int x = x0; x0 + w > x; x++)
                if (x >= 0 && t.width > x && y >= 0 && t.height > y)
                    t.SetPixel(x, y, clear);
    }

    private static void CarveLine(Texture2D t, Vector2 a, Vector2 b, float radius)
    {
        Color clear = new Color(1f, 1f, 1f, 0f);
        for (int y = 0; t.height > y; y++)
            for (int x = 0; t.width > x; x++)
            {
                Vector2 p = new Vector2(x, y);
                Vector2 ab = b - a;
                float h = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(0.001f, ab.sqrMagnitude));
                if (radius >= Vector2.Distance(p, a + ab * h))
                    t.SetPixel(x, y, clear);
            }
    }

    private static void CarveTriangleDown(Texture2D t, int cx, int tipY, int halfW, int height)
    {
        Color clear = new Color(1f, 1f, 1f, 0f);
        for (int dy = 0; height > dy; dy++)
        {
            int span = Mathf.RoundToInt(halfW * (dy / (float)Mathf.Max(1, height)));
            for (int x = cx - span; cx + span >= x; x++)
                if (x >= 0 && t.width > x && tipY + dy >= 0 && t.height > tipY + dy)
                    t.SetPixel(x, tipY + dy, clear);
        }
    }
}


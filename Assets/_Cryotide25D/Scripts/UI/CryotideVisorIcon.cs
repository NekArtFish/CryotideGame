using UnityEngine;
using Cryotide25D.UI;

public enum VisorTooltipSide { Auto, Left, Right }

public static class CryotideVisorIcon
{
    public static bool IsPointerOverVisor => _lastHoverFrame >= Time.frameCount - 1;
    private static int _lastHoverFrame = -10;

    private static readonly Color AmberGold = new(0.961f, 0.557f, 0.078f, 1f);
    private static readonly Color AmberBright = new(1f, 0.78f, 0.28f, 1f);
    private static readonly Color IceCyan = new(0.141f, 0.784f, 1f, 1f);
    private static readonly Color VisorBg = new(0.015f, 0.025f, 0.04f, 0.98f);

    private static Texture2D _bodyTex, _frameTex, _bracketsTex;
    private static GUIStyle _titleSt, _subSt, _keySt;

    private static void EnsureAssets()
    {
        if (_bodyTex == null)
        {
            _bodyTex = BuildDiamond(128, 0f, 0.76f, false);
            _frameTex = BuildDiamond(128, 0.72f, 0.79f, false);
            _bracketsTex = BuildDiamond(128, 0.87f, 0.94f, true);
        }
        _titleSt ??= new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        _titleSt.normal.textColor = new Color(0.96f, 0.98f, 1f);
        _subSt ??= new GUIStyle(GUI.skin.label) { fontSize = 10, alignment = TextAnchor.MiddleLeft };
        _subSt.normal.textColor = new Color(0.68f, 0.84f, 0.94f);
        _keySt ??= new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        _keySt.normal.textColor = new Color(0.02f, 0.03f, 0.05f, 1f);
    }

    public static bool Draw(Vector3 worldPos, string iconKey, string title, string subtitle, bool isActiveOrOrange, bool inRange, float fill01 = 1f)
    {
        if (Camera.main == null) return false;
        Vector3 sp = Camera.main.WorldToScreenPoint(worldPos);
        if (sp.z <= 0f) return false;
        float fade = (isActiveOrOrange || inRange) ? 1f : Mathf.Clamp01(1.35f - sp.z * 0.025f);
        if (fade < 0.18f) return false;

        Vector2 c = new(Mathf.Round(Mathf.Clamp(sp.x, 34f, Screen.width - 34f)), Mathf.Round(Mathf.Clamp(Screen.height - sp.y, 34f, Screen.height - 34f)));
        bool showBar = fill01 > 0.001f && fill01 < 0.999f;
        return DrawScreen(c, 54f, iconKey, title, subtitle, isActiveOrOrange, inRange, true, fill01, 1, fade, showBar);
    }

    public static bool DrawScreen(Vector2 center, float baseSize, string iconKey, string title, string subtitle,
        bool isActive, bool inRange, bool available, float fill01, int segments, float alphaMult = 1f,
        bool showBar = false, VisorTooltipSide side = VisorTooltipSide.Auto)
    {
        EnsureAssets();
        center = new Vector2(Mathf.Round(center.x), Mathf.Round(center.y));
        Rect hit = new(center.x - baseSize * 0.5f, center.y - baseSize * 0.5f, baseSize, baseSize);
        bool pointerInside = hit.Contains(Event.current.mousePosition);
        if (pointerInside && alphaMult > 0.25f) _lastHoverFrame = Time.frameCount;

        bool hovered = available && pointerInside;
        bool amber = available && (isActive || hovered || inRange);

        float pulse = (!inRange && available) ? (1f + 0.035f * Mathf.Sin(Time.unscaledTime * 4.5f)) : 1f;
        float size = Mathf.Round(baseSize * (hovered ? 1.08f : pulse));
        Rect r = new(center.x - size * 0.5f, center.y - size * 0.5f, size, size);

        Color prim = !available ? new Color(0.45f, 0.50f, 0.55f, 1f) : (amber ? AmberGold : IceCyan);
        Color glyphCol = !available ? new Color(0.60f, 0.65f, 0.70f, 1f) : (amber ? AmberBright : Color.white);
        float a = (hovered ? 1f : (amber ? 0.99f : 0.90f)) * alphaMult;

        GUI.color = new Color(VisorBg.r, VisorBg.g, VisorBg.b, VisorBg.a * a);
        GUI.DrawTexture(r, _bodyTex);
        GUI.color = new Color(prim.r, prim.g, prim.b, a);
        GUI.DrawTexture(r, _frameTex);

        float bSize = Mathf.Round(size * (hovered ? 1.13f : (inRange ? 1.05f : 1.0f)));
        GUI.color = new Color(prim.r, prim.g, prim.b, a * (amber ? 0.95f : 0.65f));
        GUI.DrawTexture(new Rect(center.x - bSize * 0.5f, center.y - bSize * 0.5f, bSize, bSize), _bracketsTex);

        if (showBar && alphaMult > 0.5f)
            DrawSegmentedBar(center.x, center.y + size * 0.5f + 4f, Mathf.Max(1, segments), fill01);

        float gSize = Mathf.Round(size * 0.54f);
        GUI.color = new Color(glyphCol.r, glyphCol.g, glyphCol.b, a);
        GUI.DrawTexture(new Rect(center.x - gSize * 0.5f, center.y - gSize * 0.5f, gSize, gSize), TacticalIconLibrary.GetGlyph(iconKey));
        GUI.color = Color.white;

        if (hovered) DrawTooltip(center.x, center.y, size, title, subtitle, inRange && available, prim, side);
        return available && GUI.Button(hit, GUIContent.none, GUIStyle.none);
    }

    private static void DrawSegmentedBar(float cx, float y, int segs, float fill01)
    {
        float totalW = 46f, gap = segs > 1 ? 2f : 0f;
        float segW = (totalW - gap * (segs - 1)) / segs;
        for (int i = 0; i < segs; i++)
        {
            float sx = cx - totalW * 0.5f + i * (segW + gap);
            GUI.color = new Color(0.02f, 0.04f, 0.06f, 0.95f);
            GUI.DrawTexture(new Rect(sx, y, segW, 5f), Texture2D.whiteTexture);
            float localFill = Mathf.Clamp01(fill01 * segs - i);
            if (localFill > 0.01f)
            {
                GUI.color = AmberGold;
                GUI.DrawTexture(new Rect(sx + 0.5f, y + 0.5f, (segW - 1f) * localFill, 4f), Texture2D.whiteTexture);
            }
        }
    }

    private static void DrawTooltip(float cx, float cy, float size, string title, string sub, bool showE, Color accent, VisorTooltipSide side)
    {
        float badgeW = showE ? 26f : 0f;
        float w = Mathf.Max(205f, Mathf.Max(title.Length, sub.Length) * 7.1f + 28f + badgeW);
        bool goLeft = side == VisorTooltipSide.Left || (side == VisorTooltipSide.Auto && cx + size * 0.5f + 10f + w > Screen.width);
        float x = goLeft ? (cx - size * 0.5f - w - 10f) : (cx + size * 0.5f + 10f);
        Rect r = new(Mathf.Clamp(x, 8f, Screen.width - w - 8f), Mathf.Clamp(cy - 21f, 8f, Screen.height - 50f), w, 42f);

        GUI.color = new Color(accent.r, accent.g, accent.b, 0.55f);
        GUI.DrawTexture(new Rect(r.x - 1f, r.y - 1f, r.width + 2f, r.height + 2f), Texture2D.whiteTexture);
        GUI.color = new Color(0.025f, 0.04f, 0.065f, 0.96f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = accent;
        GUI.DrawTexture(new Rect(goLeft ? r.xMax - 3.5f : r.x, r.y, 3.5f, r.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(r.x + 10f, r.y + 2f, w - 18f - badgeW, 18f), title.ToUpperInvariant(), _titleSt);
        GUI.Label(new Rect(r.x + 10f, r.y + 22f, w - 18f, 17f), sub, _subSt);

        if (showE)
        {
            Rect kr = new(r.xMax - 26f, r.y + 4f, 20f, 15f);
            GUI.color = AmberGold; GUI.DrawTexture(kr, Texture2D.whiteTexture);
            GUI.color = Color.white; GUI.Label(kr, "E", _keySt);
        }
    }

    private static Texture2D BuildDiamond(int res, float minD, float maxD, bool cornersOnly)
    {
        var tex = new Texture2D(res, res, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
        float h = (res - 1) * 0.5f;
        for (int y = 0; y < res; y++)
            for (int x = 0; x < res; x++)
            {
                float dx = Mathf.Abs(x - h) / h, dy = Mathf.Abs(y - h) / h, d = dx + dy;
                bool ok = d >= minD && d <= maxD && (!cornersOnly || (dx > 0.52f && dy < 0.34f) || (dy > 0.52f && dx < 0.34f));
                tex.SetPixel(x, y, ok ? Color.white : Color.clear);
            }
        tex.Apply();
        return tex;
    }
}

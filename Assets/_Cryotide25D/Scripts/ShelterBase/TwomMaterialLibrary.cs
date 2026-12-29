using UnityEngine;

/// <summary>
/// Реестр PBR-материалов 3D-разреза станции с процедурными текстурами, картами рельефа (Normal Map)
/// и авто-вырезкой белого фона / чёрных полос для 2.5D-спрайтов (Alpha Clipping).
/// </summary>
public class TwomMaterialLibrary
{
    public readonly Shader LitShader;
    public readonly Material ConcreteWall;
    public readonly Material ConcreteFloor;
    public readonly Material CutawayBlack;
    public readonly Material DarkSteel;
    public readonly Material CastIron;
    public readonly Material WarmWood;
    public readonly Material Blanket;
    public readonly Material Pillow;
    public readonly Material SnowDrift;
    public readonly Material FrostedGlass;
    public readonly Material SoftParticle;

    public readonly Material AmberGlow;
    public readonly Material FireCoreGlow;
    public readonly Material CyanGlow;
    public readonly Material RadarGlow;
    public readonly Material MedGlow;

    public TwomMaterialLibrary(Shader lit)
    {
        LitShader = lit;
        Texture2D concreteTex = BuildNoiseTex(new Color(0.26f, 0.28f, 0.30f), new Color(0.14f, 0.16f, 0.18f), 11, true);
        Texture2D concreteBump = BuildNormalTex(11, 2.4f);
        Texture2D metalBump = BuildNormalTex(27, 1.1f);
        Texture2D fabricBump = BuildNormalTex(43, 1.8f);
        Texture2D woodTex = BuildNoiseTex(new Color(0.36f, 0.24f, 0.14f), new Color(0.22f, 0.14f, 0.08f), 59, false);

        ConcreteWall = MakePbr(new Color(0.78f, 0.80f, 0.82f), 0.05f, 0.24f, concreteTex, concreteBump, 0.85f);
        ConcreteFloor = MakePbr(new Color(0.62f, 0.65f, 0.68f), 0.12f, 0.36f, concreteTex, concreteBump, 0.65f);
        CutawayBlack = MakePbr(new Color(0.035f, 0.04f, 0.05f), 0.25f, 0.45f, null, null, 0f);
        DarkSteel = MakePbr(new Color(0.18f, 0.21f, 0.25f), 0.78f, 0.48f, null, metalBump, 0.45f);
        CastIron = MakePbr(new Color(0.12f, 0.13f, 0.15f), 0.85f, 0.35f, null, metalBump, 0.70f);
        WarmWood = MakePbr(new Color(0.85f, 0.78f, 0.70f), 0.04f, 0.32f, woodTex, metalBump, 0.55f);
        Blanket = MakePbr(new Color(0.34f, 0.32f, 0.28f), 0.0f, 0.16f, null, fabricBump, 0.95f);
        Pillow = MakePbr(new Color(0.56f, 0.54f, 0.49f), 0.0f, 0.14f, null, fabricBump, 0.85f);
        SnowDrift = MakePbr(new Color(0.80f, 0.88f, 0.95f), 0.02f, 0.42f, null, fabricBump, 0.40f);
        FrostedGlass = MakePbr(new Color(0.36f, 0.56f, 0.72f), 0.15f, 0.82f, null, null, 0f);

        Shader partShader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit") ?? lit;
        SoftParticle = new Material(partShader) { color = new Color(1f, 0.72f, 0.35f, 0.85f) };

        AmberGlow = JanusVisualPolisher.CreateGlowMat(new Color(1.0f, 0.58f, 0.12f), 2.1f);
        FireCoreGlow = JanusVisualPolisher.CreateGlowMat(new Color(1.0f, 0.36f, 0.04f), 2.8f);
        CyanGlow = JanusVisualPolisher.CreateGlowMat(new Color(0.16f, 0.82f, 1.0f), 2.2f);
        RadarGlow = JanusVisualPolisher.CreateGlowMat(new Color(0.18f, 0.92f, 0.68f), 2.0f);
        MedGlow = JanusVisualPolisher.CreateGlowMat(new Color(0.95f, 0.22f, 0.22f), 2.0f);
    }
    public Material CreateCutoutArtMaterial(Texture2D src, Color tint)
    {
        Texture2D clean = StripLetterboxAndWhiteBg(src);
        Material m = new Material(LitShader) { color = tint, mainTexture = clean };
        m.SetFloat("_AlphaClip", 1f);
        m.SetFloat("_Cutoff", 0.42f);
        m.SetFloat("_Smoothness", 0.22f);
        m.EnableKeyword("_ALPHATEST_ON");
        return m;
    }

    private static Texture2D StripLetterboxAndWhiteBg(Texture2D src)
    {
        if (src == null || !src.isReadable) { if (src != null) src.wrapMode = TextureWrapMode.Clamp; return src; }
        int w = src.width, h = src.height;
        Color[] raw = src.GetPixels();
        int yMin = 0, yMax = h - 1;
        while (yMin < h / 4 && IsDarkRow(raw, w, yMin)) yMin++;
        while (yMax > h * 3 / 4 && IsDarkRow(raw, w, yMax)) yMax--;

        int newH = Mathf.Max(8, yMax - yMin + 1);
        Texture2D dst = new Texture2D(w, newH, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp };
        Color[] outPx = new Color[w * newH];
        for (int y = 0; y < newH; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = raw[(y + yMin) * w + x];
                float lum = c.r * 0.3f + c.g * 0.59f + c.b * 0.11f;
                float sat = Mathf.Max(c.r, Mathf.Max(c.g, c.b)) - Mathf.Min(c.r, Mathf.Min(c.g, c.b));
                bool isWhiteOrShadow = c.a < 0.2f || (lum > 0.70f && sat < 0.09f) || (y < newH * 0.175f && lum > 0.48f && sat < 0.08f);
                outPx[y * w + x] = isWhiteOrShadow ? Color.clear : new Color(c.r, c.g, c.b, 1f);
            }
        dst.SetPixels(outPx); dst.Apply();
        return dst;
    }

    private static bool IsDarkRow(Color[] px, int w, int y)
    {
        float sum = 0f;
        for (int x = 0; x < w; x += 4) { Color c = px[y * w + x]; sum += (c.r + c.g + c.b) * 0.33f; }
        return (sum / Mathf.Max(1, w / 4)) < 0.08f;
    }

    private Material MakePbr(Color col, float metallic, float smoothness, Texture2D mainTex, Texture2D bump, float bumpScale)
    {
        Material m = new Material(LitShader) { color = col };
        if (mainTex != null) m.mainTexture = mainTex;
        m.SetFloat("_Metallic", metallic);
        m.SetFloat("_Smoothness", smoothness);
        if (bump != null) { m.SetTexture("_BumpMap", bump); m.SetFloat("_BumpScale", bumpScale); m.EnableKeyword("_NORMALMAP"); }
        return m;
    }

    private static Texture2D BuildNoiseTex(Color cA, Color cB, int seed, bool cornerAo)
    {
        int sz = 128;
        Texture2D t = new Texture2D(sz, sz, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat };
        Color[] px = new Color[sz * sz];
        for (int y = 0; y < sz; y++)
            for (int x = 0; x < sz; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.09f + seed, y * 0.09f + seed) * 0.65f + Mathf.PerlinNoise(x * 0.28f - seed, y * 0.28f - seed) * 0.35f;
                Color c = Color.Lerp(cB, cA, n);
                if (cornerAo) { float edge = Mathf.Min(Mathf.Min(x, sz - 1 - x), Mathf.Min(y, sz - 1 - y)) / 18f; c *= Mathf.Lerp(0.48f, 1.0f, Mathf.Clamp01(edge)); }
                px[y * sz + x] = c;
            }
        t.SetPixels(px); t.Apply();
        return t;
    }

    private static Texture2D BuildNormalTex(int seed, float strength)
    {
        int sz = 128;
        Texture2D t = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
        float[,] h = new float[sz, sz];
        for (int y = 0; y < sz; y++)
            for (int x = 0; x < sz; x++)
                h[x, y] = Mathf.PerlinNoise(x * 0.14f + seed, y * 0.14f + seed) * 0.7f + Mathf.PerlinNoise(x * 0.42f - seed, y * 0.42f - seed) * 0.3f;
        Color[] px = new Color[sz * sz];
        for (int y = 0; y < sz; y++)
            for (int x = 0; x < sz; x++)
            {
                float dx = (h[(x + 1) % sz, y] - h[(x + sz - 1) % sz, y]) * strength;
                float dy = (h[x, (y + 1) % sz] - h[x, (y + sz - 1) % sz]) * strength;
                Vector3 n = new Vector3(-dx, -dy, 1f).normalized;
                px[y * sz + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
            }
        t.SetPixels(px); t.Apply();
        return t;
    }
}

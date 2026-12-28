using UnityEngine;

/// <summary>
/// Единая библиотека PBR-материалов Cryotide в стиле This War of Mine × Deus Ex / SOMA.
/// </summary>
public sealed class TwomMaterialLibrary
{
    public readonly Shader Lit;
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

    public TwomMaterialLibrary(Shader litShader)
    {
        Lit = litShader;
        ConcreteWall = CreatePbrConcreteMat(Lit);
        ConcreteFloor = CreatePbrFloorMat(Lit);
        CutawayBlack = CreateBrushedMetalMat(Lit, new Color(0.035f, 0.045f, 0.06f), 0.75f, 0.32f);
        DarkSteel = CreateBrushedMetalMat(Lit, new Color(0.14f, 0.17f, 0.21f), 0.82f, 0.42f);
        CastIron = CreateBrushedMetalMat(Lit, new Color(0.07f, 0.08f, 0.095f), 0.78f, 0.28f);

        WarmWood = new Material(Lit) { color = new Color(0.24f, 0.14f, 0.075f) };
        WarmWood.SetFloat("_Smoothness", 0.28f);
        Blanket = new Material(Lit) { color = new Color(0.14f, 0.19f, 0.23f) };
        Pillow = new Material(Lit) { color = new Color(0.58f, 0.62f, 0.66f) };

        SnowDrift = CreateSnowDriftMat(Lit);
        FrostedGlass = CreateFrostedWindowMat(Lit);
        SoftParticle = CreateSoftParticleMat();

        AmberGlow = JanusVisualPolisher.CreateGlowMat(new Color(1.0f, 0.56f, 0.10f), 2.4f);
        FireCoreGlow = JanusVisualPolisher.CreateGlowMat(new Color(1.0f, 0.36f, 0.04f), 3.4f);
        CyanGlow = JanusVisualPolisher.CreateGlowMat(new Color(0.14f, 0.80f, 1.0f), 1.8f);
        RadarGlow = JanusVisualPolisher.CreateGlowMat(new Color(0.18f, 0.92f, 0.52f), 1.6f);
        MedGlow = JanusVisualPolisher.CreateGlowMat(new Color(0.95f, 0.24f, 0.18f), 1.5f);
    }

    private static Material CreateSoftParticleMat()
    {
        int res = 32;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        float c = (res - 1) * 0.5f;
        for (int y = 0; res > y; y++)
            for (int x = 0; res > x; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / c;
                float a = Mathf.Clamp01(1f - d * d);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
            }
        tex.Apply();

        Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default");
        Material mat = new Material(sh) { mainTexture = tex, color = Color.white };
        mat.SetFloat("_Surface", 1f);
        return mat;
    }

    private static Material CreatePbrConcreteMat(Shader lit)
    {
        int res = 256;
        Texture2D albedo = new Texture2D(res, res, TextureFormat.RGBA32, true);
        Texture2D bump = new Texture2D(res, res, TextureFormat.RGBA32, true, true);
        for (int y = 0; res > y; y++)
            for (int x = 0; res > x; x++)
            {
                float u = x / (float)res, v = y / (float)res;
                float n1 = Mathf.PerlinNoise(u * 12f, v * 12f);
                float n2 = Mathf.PerlinNoise(u * 38f + 4.2f, v * 38f + 1.9f);
                float drip = Mathf.PerlinNoise(u * 24f, v * 2.2f);
                float seam = (4 > (x % 64) || 3 > (y % 64)) ? 0.68f : 1.0f;
                float shade = (0.16f + n1 * 0.10f + n2 * 0.05f - drip * 0.05f) * seam;
                albedo.SetPixel(x, y, new Color(shade * 0.86f, shade * 0.95f, shade * 1.08f, 1f));

                float h = Mathf.Clamp01((n1 * 0.55f + n2 * 0.45f) * seam);
                bump.SetPixel(x, y, new Color(h, h, 1f, h));
            }
        albedo.Apply();
        bump.Apply();

        Material mat = new Material(lit) { mainTexture = albedo, color = Color.white };
        mat.SetTexture("_BumpMap", bump);
        mat.SetFloat("_BumpScale", 0.75f);
        mat.SetFloat("_Smoothness", 0.20f);
        mat.EnableKeyword("_NORMALMAP");
        mat.mainTextureScale = new Vector2(8f, 1.5f);
        return mat;
    }
    private static Material CreatePbrFloorMat(Shader lit)
    {
        int res = 128;
        Texture2D albedo = new Texture2D(res, res, TextureFormat.RGBA32, true);
        for (int y = 0; res > y; y++)
            for (int x = 0; res > x; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.14f, y * 0.14f);
                float grid = (3 > (x % 32) || 3 > (y % 32)) ? 0.72f : 1.0f;
                float v = (0.12f + n * 0.07f) * grid;
                albedo.SetPixel(x, y, new Color(v * 0.90f, v * 0.96f, v * 1.05f, 1f));
            }
        albedo.Apply();
        Material mat = new Material(lit) { mainTexture = albedo, color = Color.white };
        mat.SetFloat("_Metallic", 0.25f);
        mat.SetFloat("_Smoothness", 0.34f);
        mat.mainTextureScale = new Vector2(16f, 2f);
        return mat;
    }

    private static Material CreateBrushedMetalMat(Shader lit, Color baseCol, float metallic, float smooth)
    {
        int res = 128;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, true);
        for (int y = 0; res > y; y++)
            for (int x = 0; res > x; x++)
            {
                float u = x / (float)res, v = y / (float)res;
                float scratch = Mathf.PerlinNoise(u * 48f, v * 6f);
                float grain = Mathf.PerlinNoise(u * 24f, v * 24f);
                float k = 0.82f + scratch * 0.22f + grain * 0.14f;
                tex.SetPixel(x, y, new Color(baseCol.r * k, baseCol.g * k, baseCol.b * k, 1f));
            }
        tex.Apply();

        Material mat = new Material(lit) { mainTexture = tex, color = Color.white };
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Smoothness", smooth);
        return mat;
    }

    private static Material CreateFrostedWindowMat(Shader lit)
    {
        int res = 128;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, true);
        for (int y = 0; res > y; y++)
            for (int x = 0; res > x; x++)
            {
                float nx = Mathf.Abs(x / (res - 1f) * 2f - 1f);
                float ny = Mathf.Abs(y / (res - 1f) * 2f - 1f);
                float edge = Mathf.Max(nx, ny);
                float frostNoise = Mathf.PerlinNoise(x * 0.16f, y * 0.16f);
                float blizzard = Mathf.PerlinNoise(x * 0.08f + y * 0.05f, y * 0.22f);
                float frostMask = Mathf.SmoothStep(0.45f, 0.96f, edge + frostNoise * 0.25f);

                Color deepIce = new Color(0.14f, 0.28f, 0.42f, 1f);
                Color snowFrost = new Color(0.74f, 0.86f, 0.95f, 1f);
                tex.SetPixel(x, y, Color.Lerp(deepIce, snowFrost, Mathf.Clamp01(frostMask * 0.85f + blizzard * 0.25f)));
            }
        tex.Apply();

        Material mat = new Material(lit) { mainTexture = tex, color = Color.white };
        mat.SetFloat("_Smoothness", 0.65f);
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", new Color(0.20f, 0.44f, 0.64f) * 0.70f);
        return mat;
    }

    private static Material CreateSnowDriftMat(Shader lit)
    {
        int res = 128;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, true);
        for (int y = 0; res > y; y++)
            for (int x = 0; res > x; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.12f, y * 0.18f);
                float v = 0.78f + n * 0.20f;
                tex.SetPixel(x, y, new Color(v * 0.92f, v * 0.97f, v * 1.04f, 1f));
            }
        tex.Apply();
        Material mat = new Material(lit) { mainTexture = tex, color = Color.white };
        mat.SetFloat("_Smoothness", 0.22f);
        return mat;
    }
}

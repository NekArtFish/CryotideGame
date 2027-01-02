using System.Collections.Generic;
using UnityEngine;

namespace Cryotide25D.UI
{
    public static class TacticalIconLibrary
    {
        private static readonly Dictionary<string, Texture2D> Cache = new();

        public static Texture2D GetGlyph(string rawKey)
        {
            string key = string.IsNullOrEmpty(rawKey) ? "box" : rawKey.Replace("\uFE0F", "").Trim().ToLowerInvariant();
            if (Cache.TryGetValue(key, out var cached) && cached != null) return cached;

            var t = new Texture2D(64, 64, TextureFormat.RGBA32, false, true)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                    t.SetPixel(x, y, Color.clear);

            DrawSilhouette(t, key);
            t.Apply();
            Cache[key] = t;
            return t;
        }

        private static void DrawSilhouette(Texture2D t, string k)
        {
            if (k.Contains("🔥") || k == "fire")
            {
                FillRect(t, 28, 38, 8, 22); FillRect(t, 16, 10, 32, 30); FillRect(t, 13, 38, 38, 4);
                FillRect(t, 18, 4, 5, 6); FillRect(t, 41, 4, 5, 6); CarveRect(t, 22, 15, 20, 14);
            }
            else if (k.Contains("🛏") || k == "bed")
            {
                FillRect(t, 8, 10, 6, 42); FillRect(t, 50, 10, 6, 28);
                FillRect(t, 8, 16, 48, 14); FillRect(t, 16, 30, 14, 9); CarveRect(t, 14, 29, 36, 2);
            }
            else if (k.Contains("⛏") || k == "pick")
            {
                FillRect(t, 8, 10, 48, 14); FillRect(t, 14, 24, 36, 12); FillRect(t, 22, 36, 20, 10);
                CarveDiag(t, 18, 16, 46, 44, 3.6f); CarveDiag(t, 46, 16, 18, 44, 3.6f);
            }
            else if (k.Contains("☢") || k == "hatch")
            {
                FillRect(t, 12, 12, 40, 40); CarveRect(t, 27, 26, 10, 20); CarveRect(t, 22, 16, 20, 10);
            }
            else if (k == "inspect")
            {
                FillRing(t, 28, 36, 9f, 15f);
                FillDiag(t, 36, 28, 50, 14, 3.4f);
            }
            else if (k == "screwdriver")
            {
                FillDiag(t, 14, 14, 30, 30, 5.2f);
                FillDiag(t, 30, 30, 50, 50, 2.2f);
                CarveDiag(t, 18, 22, 26, 30, 1.4f);
            }
            else if (k == "blade")
            {
                FillDiag(t, 14, 14, 26, 26, 3.8f);
                FillDiag(t, 26, 26, 52, 52, 4.4f);
                CarveDiag(t, 30, 34, 48, 52, 1.5f);
            }
            else if (k == "force")
            {
                FillDiag(t, 16, 14, 44, 42, 3.6f);
                FillRect(t, 36, 42, 16, 6);
                CarveRect(t, 44, 44, 8, 2);
            }
            else if (k == "vent")
            {
                FillRect(t, 10, 12, 44, 40);
                CarveRect(t, 16, 38, 32, 4); CarveRect(t, 16, 30, 32, 4);
                CarveRect(t, 16, 22, 18, 4); CarveRect(t, 36, 16, 12, 14);
            }
            else if (k == "radio")
            {
                FillRect(t, 29, 14, 6, 30);
                FillRing(t, 32, 44, 6f, 10f);
                FillRing(t, 32, 44, 14f, 18f);
            }
            else if (k == "arrow")
            {
                FillDiag(t, 16, 16, 48, 48, 2.5f);
                FillDiag(t, 36, 48, 48, 48, 3.2f);
                FillDiag(t, 48, 36, 48, 48, 3.2f);
            }
            else
            {
                FillRect(t, 12, 12, 40, 24); FillRect(t, 10, 38, 44, 8); CarveRect(t, 26, 26, 12, 5);
            }
        }

        private static void FillRect(Texture2D t, int x0, int y0, int w, int h)
        {
            for (int y = y0; y < y0 + h; y++)
                for (int x = x0; x < x0 + w; x++)
                    if (x >= 0 && x < 64 && y >= 0 && y < 64) t.SetPixel(x, y, Color.white);
        }

        private static void CarveRect(Texture2D t, int x0, int y0, int w, int h)
        {
            for (int y = y0; y < y0 + h; y++)
                for (int x = x0; x < x0 + w; x++)
                    if (x >= 0 && x < 64 && y >= 0 && y < 64) t.SetPixel(x, y, Color.clear);
        }

        private static void FillRing(Texture2D t, float cx, float cy, float rIn, float rOut)
        {
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    if (d >= rIn && d <= rOut) t.SetPixel(x, y, Color.white);
                }
        }

        private static void FillDiag(Texture2D t, float x1, float y1, float x2, float y2, float rad)
        {
            Vector2 a = new(x1, y1), b = new(x2, y2), ab = b - a;
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    Vector2 p = new(x, y);
                    float h = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(0.001f, ab.sqrMagnitude));
                    if (Vector2.Distance(p, a + ab * h) <= rad) t.SetPixel(x, y, Color.white);
                }
        }

        private static void CarveDiag(Texture2D t, float x1, float y1, float x2, float y2, float rad)
        {
            Vector2 a = new(x1, y1), b = new(x2, y2), ab = b - a;
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    Vector2 p = new(x, y);
                    float h = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(0.001f, ab.sqrMagnitude));
                    if (Vector2.Distance(p, a + ab * h) <= rad) t.SetPixel(x, y, Color.clear);
                }
        }
    }
}

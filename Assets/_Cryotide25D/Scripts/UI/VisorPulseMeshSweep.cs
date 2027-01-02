using System.Collections.Generic;
using UnityEngine;

namespace Cryotide25D.UI
{
    public class VisorPulseMeshSweep
    {
        private readonly Texture2D _gridTex;
        private readonly Shader _shader;
        private readonly Dictionary<MeshRenderer, Entry> _entries = new();
        private readonly List<MeshRenderer> _activeList = new();

        private class Entry
        {
            public Material[] OrigMats;
            public Material HoloMat;
        }

        public VisorPulseMeshSweep()
        {
            _gridTex = BuildTopoGridTexture();
            _shader = Shader.Find("Sprites/Default");
        }

        public void UpdateSurface(MeshRenderer mr, bool visibleInWave, float distToFront, float fade)
        {
            if (mr == null) return;
            if (!visibleInWave)
            {
                Restore(mr);
                return;
            }

            if (!_entries.TryGetValue(mr, out var entry))
            {
                Vector3 sz = mr.bounds.size;
                float tile = Mathf.Clamp(Mathf.Max(sz.x, Mathf.Max(sz.y, sz.z)) * 0.65f, 1.5f, 28f);
                var mat = new Material(_shader)
                {
                    name = "VisorPulse_SurfaceGrid",
                    mainTexture = _gridTex,
                    mainTextureScale = new Vector2(tile, tile)
                };

                var src = mr.sharedMaterials;
                var replaced = new Material[src.Length];
                for (int i = 0; i < replaced.Length; i++) replaced[i] = mat;

                entry = new Entry { OrigMats = src, HoloMat = mat };
                _entries[mr] = entry;
                _activeList.Add(mr);
                mr.sharedMaterials = replaced;
            }

            // Яркая вспышка на переднем фронте волны (в пределах 2.5 м от края импульса)
            float frontBoost = 1f - Mathf.Clamp01(distToFront / 2.6f);
            Color baseCol = new(0.16f, 0.88f, 1f, 0.72f * fade);
            Color frontCol = new(0.88f, 0.99f, 1f, 0.98f * fade);
            entry.HoloMat.color = Color.Lerp(baseCol, frontCol, frontBoost);
            entry.HoloMat.mainTextureOffset = new Vector2(Time.time * 0.14f, Time.time * 0.08f);
        }

        public void Restore(MeshRenderer mr)
        {
            if (mr != null && _entries.TryGetValue(mr, out var entry))
            {
                mr.sharedMaterials = entry.OrigMats;
                if (entry.HoloMat != null) Object.Destroy(entry.HoloMat);
                _entries.Remove(mr);
            }
        }

        public void ClearAll()
        {
            for (int i = 0; i < _activeList.Count; i++) Restore(_activeList[i]);
            _entries.Clear();
            _activeList.Clear();
        }

        private static Texture2D BuildTopoGridTexture()
        {
            var tex = new Texture2D(128, 128, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
            for (int y = 0; y < 128; y++)
                for (int x = 0; x < 128; x++)
                {
                    bool grid = (x % 32 == 0) || (y % 32 == 0);
                    float wave = Mathf.Sin(x * 0.15f + Mathf.Cos(y * 0.13f) * 2.2f);
                    bool contour = Mathf.Abs(wave) < 0.10f;
                    float a = contour ? 0.92f : (grid ? 0.52f : 0.14f);
                    tex.SetPixel(x, y, contour ? new Color(0.92f, 1f, 1f, a) : new Color(0.18f, 0.90f, 1f, a));
                }
            tex.Apply();
            return tex;
        }
    }
}

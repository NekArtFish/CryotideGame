using UnityEngine;

namespace Cryotide25D.UI
{
    public static class VisorHoloTagsHUD
    {
        private static GUIStyle _tagSt;
        private static GUIStyle _dbgSt;

        public static void DrawDebugRays(Vector3 origin, float maxR, float clipY, Vector4 stairWin)
        {
            for (int i = 0; i < 72; i++)
            {
                float ang = (i / 72f) * Mathf.PI * 2f;
                Vector3 dir = new(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
                Vector3 end = origin + dir * maxR;
                bool clipped = false;

                if (900f > clipY && dir.y > 0.05f)
                {
                    float t = (clipY - origin.y) / dir.y;
                    if (maxR > t && t > 0f)
                    {
                        float hitX = origin.x + dir.x * t;
                        if (Mathf.Abs(hitX - stairWin.x) > stairWin.y)
                        {
                            end = new Vector3(hitX, clipY, origin.z);
                            clipped = true;
                        }
                    }
                }
                Debug.DrawLine(origin, end, clipped ? Color.red : Color.green);
            }
        }

        public static void DrawHUD(HeroLocomotion25D hero, int tier, float waveR, float clipY, Vector4 stairWin)
        {
            if (hero == null || Camera.main == null || UltraCompassScanner.ActiveTimer <= 0f) return;

            _tagSt ??= new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            _tagSt.normal.textColor = new Color(0.86f, 0.98f, 1f);

            _dbgSt ??= new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            _dbgSt.normal.textColor = new Color(1f, 0.9f, 0.25f);

            string info = 900f > clipY
                ? $"[DEBUG] Архитектура: {VisorOcclusionSolver.LastFoundArchCount} | Потолок Y={clipY:F2}м | Пролёт X={stairWin.x:F1}м (±{stairWin.y:F1})"
                : $"[DEBUG] Архитектура: {VisorOcclusionSolver.LastFoundArchCount} | Герой Y={hero.transform.position.y:F2}м | Потолок НЕ НАЙДЕН";
            GUI.Label(new Rect(Screen.width * 0.5f - 280f, 58f, 560f, 22f), info, _dbgSt);

            Vector3 origin = hero.transform.position + Vector3.up * 1.25f;
            Transform heroTr = hero.transform;

            if (tier >= 2)
            {
                var droids = Object.FindObjectsByType(typeof(AegisPatrolEnemy), FindObjectsSortMode.None);
                for (int i = 0; i < droids.Length; i++)
                {
                    var d = droids[i] as AegisPatrolEnemy;
                    if (d != null && !d.IsDowned && VisorOcclusionSolver.CanReachTarget(origin, d.transform.position + Vector3.up, waveR, tier, heroTr))
                        DrawHoloTag(d.transform.position + Vector3.up * 1.9f, "ПАТРУЛЬ ЭГИДЫ");
                }
            }

            if (tier >= 3)
            {
                var cams = Object.FindObjectsByType(typeof(WallBlindCamera), FindObjectsSortMode.None);
                for (int i = 0; i < cams.Length; i++)
                {
                    var c = cams[i] as WallBlindCamera;
                    if (c != null && VisorOcclusionSolver.CanReachTarget(origin, c.transform.position, waveR, tier, heroTr))
                        DrawHoloTag(c.transform.position + Vector3.down * 0.45f, "КАМЕРА СЛЕЖЕНИЯ");
                }

                var turrets = Object.FindObjectsByType(typeof(CeilingTurret), FindObjectsSortMode.None);
                for (int i = 0; i < turrets.Length; i++)
                {
                    var t = turrets[i] as CeilingTurret;
                    if (t != null && VisorOcclusionSolver.CanReachTarget(origin, t.transform.position, waveR, tier, heroTr))
                        DrawHoloTag(t.transform.position + Vector3.down * 0.45f, "ТУРЕЛЬ ЭГИДЫ");
                }
            }
        }

        private static void DrawHoloTag(Vector3 worldPos, string label)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(worldPos);
            if (sp.z <= 0f) return;
            Rect r = new(Mathf.Round(sp.x - 68f), Mathf.Round(Screen.height - sp.y - 11f), 136f, 22f);
            GUI.color = new Color(0.04f, 0.16f, 0.24f, 0.90f); GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = new Color(0.22f, 0.92f, 1f, 0.85f); GUI.DrawTexture(new Rect(r.x, r.y, r.width, 1.5f), Texture2D.whiteTexture);
            GUI.color = Color.white; GUI.Label(r, label, _tagSt);
        }
    }
}

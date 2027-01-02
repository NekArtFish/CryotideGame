using UnityEngine;

/// <summary>
/// Модуль 2.1: Баллистика лука «Сизигия» — дальний радиус (34 м) без зацепа об марш лестницы.
/// </summary>
public static class BowBallistics
{
    public struct TrajectoryResult
    {
        public Vector3[] Points;
        public int PointCount;
        public AegisPatrolEnemy TargetDroid;
        public WallBlindCamera TargetCamera;
        public CeilingTurret TargetTurret;
        public WaterPipeHazard TargetPipe;
        public bool HasAnyTarget => TargetDroid != null || TargetCamera != null || TargetTurret != null || TargetPipe != null;
    }

    private static bool IsVisible(Vector3 pos) =>
        SectorB7AtmosphereRig.Instance == null || SectorB7AtmosphereRig.Instance.IsPointRevealed(pos);

    public static TrajectoryResult CalculateTrajectory(Vector3 origin, Vector3 mouseWorld, Camera cam)
    {
        TrajectoryResult res = new TrajectoryResult { Points = new Vector3[3], PointCount = 2 };
        res.Points[0] = origin;

        Vector3 toMouse = mouseWorld - origin;
        Vector3 dir = toMouse.sqrMagnitude > 0.01f ? toMouse.normalized : Vector3.right;

        float wallRange1 = RaycastWallOnly(origin, dir, 34f, out RaycastHit h1);
        Vector3 farEnd1 = origin + dir * wallRange1;

        Vector3 hitPos1 = FindTargetUnderCursor(origin, wallRange1 + 1.2f, cam, ref res);
        if (!res.HasAnyTarget) hitPos1 = ScanSegmentHit(origin, farEnd1 + dir * 0.5f, cam, 22f, ref res);

        if (res.HasAnyTarget) { res.Points[1] = hitPos1; return res; }

        if (34f > wallRange1)
        {
            res.Points[1] = h1.point;
            Vector3 refl = Vector3.Reflect(dir, h1.normal);
            res.PointCount = 3;

            Vector3 reflStart = h1.point + h1.normal * 0.05f;
            float wallRange2 = RaycastWallOnly(reflStart, refl, 34f, out _);
            Vector3 farEnd2 = reflStart + refl * Mathf.Min(32f, wallRange2);

            Vector3 reflHitPos = ScanSegmentHit(reflStart, farEnd2 + refl * 0.5f, cam, 24f, ref res);
            res.Points[2] = res.HasAnyTarget ? reflHitPos : farEnd2;
        }
        else res.Points[1] = farEnd1;

        return res;
    }

    private static float RaycastWallOnly(Vector3 start, Vector3 dir, float maxDist, out RaycastHit wallHit)
    {
        wallHit = default;
        RaycastHit[] hits = Physics.RaycastAll(start, dir, maxDist);
        float best = maxDist;
        for (int i = 0; hits.Length > i; i++)
        {
            string n = hits[i].transform.name;
            if (n.Contains("Stairs") ||
                hits[i].transform.GetComponent<AegisPatrolEnemy>() != null ||
                hits[i].transform.GetComponent<WallBlindCamera>() != null ||
                hits[i].transform.GetComponent<CeilingTurret>() != null ||
                hits[i].transform.GetComponent<WaterPipeHazard>() != null ||
                hits[i].transform.GetComponent<HeroLocomotion25D>() != null) continue;

            if (best > hits[i].distance) { best = hits[i].distance; wallHit = hits[i]; }
        }
        return best;
    }

    private static Vector3 FindTargetUnderCursor(Vector3 origin, float maxRange, Camera cam, ref TrajectoryResult res)
    {
        if (cam == null) return origin;
        Vector2 cursor = Input.mousePosition;
        float bestPix = 34f;
        Vector3 bestPos = origin;

        var droids = Object.FindObjectsByType<AegisPatrolEnemy>(FindObjectsSortMode.None);
        for (int i = 0; droids.Length > i; i++)
        {
            if (droids[i] == null || droids[i].IsDowned || !IsVisible(droids[i].transform.position)) continue;
            Vector3 pHead = droids[i].transform.position + Vector3.up * 0.55f, pMid = droids[i].transform.position;
            if (maxRange >= Vector2.Distance(origin, pMid))
            {
                float d = Mathf.Min(ScreenDist(cam, pHead, cursor), ScreenDist(cam, pMid, cursor));
                if (bestPix > d)
                {
                    bestPix = d;
                    bestPos = ScreenDist(cam, pHead, cursor) <= ScreenDist(cam, pMid, cursor) ? pHead : pMid;
                    ClearTargets(ref res); res.TargetDroid = droids[i];
                }
            }
        }

        var cams = Object.FindObjectsByType<WallBlindCamera>(FindObjectsSortMode.None);
        for (int i = 0; cams.Length > i; i++)
        {
            if (cams[i] == null || cams[i].IsDisabled || !IsVisible(cams[i].transform.position)) continue;
            if (maxRange >= Vector2.Distance(origin, cams[i].transform.position))
            {
                float d = ScreenDist(cam, cams[i].transform.position, cursor);
                if (bestPix > d) { bestPix = d; bestPos = cams[i].transform.position; ClearTargets(ref res); res.TargetCamera = cams[i]; }
            }
        }

        var turrets = Object.FindObjectsByType<CeilingTurret>(FindObjectsSortMode.None);
        for (int i = 0; turrets.Length > i; i++)
        {
            if (turrets[i] == null || turrets[i].IsDisabled || !IsVisible(turrets[i].transform.position)) continue;
            if (maxRange >= Vector2.Distance(origin, turrets[i].transform.position))
            {
                float d = ScreenDist(cam, turrets[i].transform.position, cursor);
                if (bestPix > d) { bestPix = d; bestPos = turrets[i].transform.position; ClearTargets(ref res); res.TargetTurret = turrets[i]; }
            }
        }
        return bestPos;
    }

    private static Vector3 ScanSegmentHit(Vector3 worldA, Vector3 worldB, Camera cam, float radius, ref TrajectoryResult res)
    {
        if (cam == null) return worldB;
        Vector2 sA = cam.WorldToScreenPoint(worldA), sB = cam.WorldToScreenPoint(worldB);

        var droids = Object.FindObjectsByType<AegisPatrolEnemy>(FindObjectsSortMode.None);
        for (int i = 0; droids.Length > i; i++)
        {
            if (droids[i] == null || droids[i].IsDowned || !IsVisible(droids[i].transform.position)) continue;
            Vector3 pHead = droids[i].transform.position + Vector3.up * 0.55f, pMid = droids[i].transform.position;
            if (SegmentHitsPoint(sA, sB, cam, pHead, radius, out float tH)) { res.TargetDroid = droids[i]; return Vector3.Lerp(worldA, worldB, tH); }
            if (SegmentHitsPoint(sA, sB, cam, pMid, radius, out float tM)) { res.TargetDroid = droids[i]; return Vector3.Lerp(worldA, worldB, tM); }
        }

        var cams = Object.FindObjectsByType<WallBlindCamera>(FindObjectsSortMode.None);
        for (int i = 0; cams.Length > i; i++)
            if (cams[i] != null && !cams[i].IsDisabled && IsVisible(cams[i].transform.position) && SegmentHitsPoint(sA, sB, cam, cams[i].transform.position, radius + 6f, out float tC))
            { res.TargetCamera = cams[i]; return Vector3.Lerp(worldA, worldB, tC); }

        var turrets = Object.FindObjectsByType<CeilingTurret>(FindObjectsSortMode.None);
        for (int i = 0; turrets.Length > i; i++)
            if (turrets[i] != null && !turrets[i].IsDisabled && IsVisible(turrets[i].transform.position) && SegmentHitsPoint(sA, sB, cam, turrets[i].transform.position, radius, out float tT))
            { res.TargetTurret = turrets[i]; return Vector3.Lerp(worldA, worldB, tT); }

        var pipes = Object.FindObjectsByType<WaterPipeHazard>(FindObjectsSortMode.None);
        for (int i = 0; pipes.Length > i; i++)
        {
            if (pipes[i] == null || !IsVisible(pipes[i].transform.position)) continue;
            Vector3 c = pipes[i].transform.position;
            if (SegmentHitsPoint(sA, sB, cam, c, radius, out float tP1)) { res.TargetPipe = pipes[i]; return Vector3.Lerp(worldA, worldB, tP1); }
            if (SegmentHitsPoint(sA, sB, cam, c + Vector3.left * 1.1f, radius, out float tP2)) { res.TargetPipe = pipes[i]; return Vector3.Lerp(worldA, worldB, tP2); }
            if (SegmentHitsPoint(sA, sB, cam, c + Vector3.right * 1.1f, radius, out float tP3)) { res.TargetPipe = pipes[i]; return Vector3.Lerp(worldA, worldB, tP3); }
        }
        return worldB;
    }

    private static void ClearTargets(ref TrajectoryResult res) { res.TargetDroid = null; res.TargetCamera = null; res.TargetTurret = null; res.TargetPipe = null; }
    private static float ScreenDist(Camera cam, Vector3 worldPt, Vector2 cursor) { Vector3 sp = cam.WorldToScreenPoint(worldPt); return 0f > sp.z ? float.MaxValue : Vector2.Distance(new Vector2(sp.x, sp.y), cursor); }

    private static bool SegmentHitsPoint(Vector2 a, Vector2 b, Camera cam, Vector3 worldPt, float radius, out float hitT)
    {
        hitT = 1f;
        Vector3 sp3 = cam.WorldToScreenPoint(worldPt);
        if (0f > sp3.z) return false;
        Vector2 p = new Vector2(sp3.x, sp3.y), ab = b - a;
        float lenSq = ab.sqrMagnitude;
        hitT = lenSq > 0.001f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq) : 0f;
        return radius >= Vector2.Distance(p, a + ab * hitT);
    }
}

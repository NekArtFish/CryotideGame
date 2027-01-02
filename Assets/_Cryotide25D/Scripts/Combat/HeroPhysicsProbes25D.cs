using UnityEngine;

/// <summary>
/// Модуль 1.1: Физические сенсоры 2.5D-передвижения — поиск опоры, потолка, уступов и честный wall-slide.
/// </summary>
public static class HeroPhysicsProbes25D
{
    public static float DetectGroundY(Transform self, Vector3 pos)
    {
        Vector3 rayOrigin = new Vector3(pos.x, pos.y + 0.85f, pos.z);
        RaycastHit[] hits = Physics.RaycastAll(rayOrigin, Vector3.down, 25f);
        float highestGround = -100f;

        for (int i = 0; hits.Length > i; i++)
        {
            if (hits[i].transform == self || hits[i].transform.IsChildOf(self)) continue;
            string n = hits[i].transform.name;
            if (n.Contains("Tripwire") || n.Contains("Droid")) continue;

            if (hits[i].point.y > highestGround)
                highestGround = hits[i].point.y;
        }
        return highestGround > -50f ? highestGround : 0f;
    }

    public static bool HasCeilingAbove(Transform self, Vector3 pos, bool isCrouching)
    {
        float headH = isCrouching ? 1.0f : 1.8f;
        Vector3 headOrigin = pos + Vector3.up * (headH - 0.1f);
        RaycastHit[] hits = Physics.RaycastAll(headOrigin, Vector3.up, 0.22f);
        for (int i = 0; hits.Length > i; i++)
        {
            if (hits[i].transform != self && !hits[i].transform.IsChildOf(self))
                return true;
        }
        return false;
    }

    public static bool TryDetectLedge(Transform self, Vector3 pos, float faceDir, bool isCrouching, out Vector3 landPos)
    {
        landPos = Vector3.zero;
        Vector3 chestForward = pos + new Vector3(faceDir * 0.45f, 1.35f, 0f);
        if (Physics.Raycast(chestForward + Vector3.up * 0.55f, Vector3.down, out RaycastHit topHit, 0.65f))
        {
            if (topHit.transform.name.Contains("Floor"))
            {
                Vector3 candidate = new Vector3(pos.x + faceDir * 0.65f, topHit.point.y, pos.z);
                if (!IsBlockedAt(self, candidate, isCrouching))
                {
                    landPos = candidate;
                    return true;
                }
            }
        }
        return false;
    }

    public static Vector3 ResolvePlanarMove(Transform self, Vector3 fromPos, Vector3 toPos, bool isCrouching)
    {
        Vector3 res = fromPos;
        Vector3 tryX = new(toPos.x, toPos.y, res.z);
        if (!IsBlockedAt(self, tryX, isCrouching)) res.x = toPos.x;

        Vector3 tryZ = new(res.x, toPos.y, toPos.z);
        if (!IsBlockedAt(self, tryZ, isCrouching)) res.z = toPos.z;
        else if (Mathf.Abs(toPos.x - fromPos.x) > 0.001f)
        {
            float slideSign = res.z > 0.4f ? -1f : 1f;
            Vector3 edgeSlip = new(toPos.x, toPos.y, res.z + slideSign * 0.14f);
            if (!IsBlockedAt(self, edgeSlip, isCrouching)) res = edgeSlip;
        }

        if (self.TryGetComponent<CapsuleCollider>(out var cap))
        {
            float h = isCrouching ? 0.95f : 1.75f;
            Collider[] cols = Physics.OverlapCapsule(res + Vector3.up * 0.45f, res + Vector3.up * (h - 0.15f), 0.22f);
            for (int i = 0; i < cols.Length; i++)
            {
                if (cols[i].transform == self || cols[i].transform.IsChildOf(self)) continue;
                if (!cols[i].name.Contains("Cover")) continue;
                if (Physics.ComputePenetration(cap, res, self.rotation, cols[i], cols[i].transform.position, cols[i].transform.rotation, out Vector3 dir, out float dist))
                    res += new Vector3(dir.x, 0f, dir.z) * (dist + 0.02f);
            }
        }
        return res;
    }

    public static bool IsBlockedAt(Transform self, Vector3 testPos, bool crouchState)
    {
        float h = crouchState ? 0.95f : 1.75f;
        Vector3 p1 = testPos + Vector3.up * 0.45f;
        Vector3 p2 = testPos + Vector3.up * (h - 0.15f);
        Collider[] cols = Physics.OverlapCapsule(p1, p2, 0.22f);

        for (int i = 0; cols.Length > i; i++)
        {
            if (cols[i].transform == self || cols[i].transform.IsChildOf(self)) continue;
            string n = cols[i].name;
            if (n.Contains("Cover") || n.Contains("Tripwire") || n.Contains("Wall_") || n.Contains("Ceiling"))
                return true;
            if (n.Contains("Stairs") && cols[i].ClosestPoint(p2).y > testPos.y + 0.85f)
                return true;
        }
        return false;
    }
}

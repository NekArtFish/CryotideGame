using UnityEngine;

/// <summary>
/// Модуль 1.1: Физические сенсоры 2.5D-передвижения — поиск опоры (включая крышки ящиков), потолка, уступов и стен.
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
            // Игнорируем только сенсоры ИК-барьера и врагов; полы, лестницы и крышки ящиков Cover — твёрдая опора!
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

    public static bool IsBlockedAt(Transform self, Vector3 testPos, bool crouchState)
    {
        float h = crouchState ? 0.95f : 1.75f;
        // Нижняя точка капсулы на высоте 0.45f от стоп, чтобы стоя на крышке ящика не задевать сам ящик сбоку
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

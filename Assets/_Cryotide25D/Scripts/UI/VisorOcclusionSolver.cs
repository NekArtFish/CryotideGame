using System.Collections.Generic;
using UnityEngine;

namespace Cryotide25D.UI
{
    public static class VisorOcclusionSolver
    {
        public static int LastFoundArchCount { get; private set; }

        public static List<Bounds> CollectArchitectureBounds(Transform heroTransform)
        {
            var list = new List<Bounds>();
            var allObjs = Object.FindObjectsByType(typeof(Transform), FindObjectsSortMode.None);
            for (int i = 0; i < allObjs.Length; i++)
            {
                var tr = allObjs[i] as Transform;
                if (tr == null || !tr.gameObject.activeInHierarchy) continue;
                if (heroTransform != null && (tr == heroTransform || tr.IsChildOf(heroTransform))) continue;
                if (tr.GetComponentInParent(typeof(AegisPatrolEnemy)) != null) continue;

                string n = tr.name;
                if (n.Contains("Floor") || n.Contains("Ceiling") || n.Contains("Roof") ||
                    n.Contains("Wall") || n.Contains("Bulkhead") || n.Contains("Slab"))
                {
                    if (tr.TryGetComponent(typeof(Renderer), out var rComp) && ((Renderer)rComp).enabled)
                    {
                        list.Add(((Renderer)rComp).bounds);
                        continue;
                    }
                    if (tr.TryGetComponent(typeof(Collider), out var cComp) && ((Collider)cComp).enabled && !((Collider)cComp).isTrigger)
                    {
                        list.Add(((Collider)cComp).bounds);
                        continue;
                    }
                    Vector3 s = tr.lossyScale;
                    list.Add(new Bounds(tr.position, new Vector3(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z))));
                }
            }
            LastFoundArchCount = list.Count;
            return list;
        }

        public static void ComputeCeilingAndStairOpening(Vector3 origin, Transform heroTransform, out float clipAboveY, out Vector4 stairWindow)
        {
            clipAboveY = 999f;
            stairWindow = new Vector4(999f, 0f, 0f, 0f);
            var arch = CollectArchitectureBounds(heroTransform);

            for (int i = 0; i < arch.Count; i++)
            {
                Bounds b = arch[i];
                bool aboveHeroX = origin.x >= b.min.x - 0.5f && b.max.x + 0.5f >= origin.x;
                bool isHorizontalSlab = b.size.x > 2.5f && 2.0f > b.size.y;
                if (aboveHeroX && isHorizontalSlab && b.min.y > origin.y + 0.3f && clipAboveY > b.min.y)
                    clipAboveY = b.min.y + 0.12f;
            }

            if (clipAboveY >= 900f) return;

            float minX = origin.x - 15f;
            float maxX = origin.x + 15f;
            for (int i = 0; i < arch.Count; i++)
            {
                Bounds b = arch[i];
                bool verticalWall = b.size.y > 2.2f && 3.0f > b.size.x;
                bool overlapsHeroY = b.max.y > origin.y && origin.y + 1.0f > b.min.y;
                if (verticalWall && overlapsHeroY)
                {
                    if (origin.x > b.max.x && b.max.x > minX) minX = b.max.x;
                    if (b.min.x > origin.x && maxX > b.min.x) maxX = b.min.x;
                }
            }

            float openSumX = 0f;
            int openCount = 0;
            for (float x = minX + 0.5f; maxX - 0.5f >= x; x += 0.5f)
            {
                bool hasSlab = false;
                for (int i = 0; i < arch.Count; i++)
                {
                    Bounds b = arch[i];
                    if (b.size.x > 2.5f && 2.0f > b.size.y && x >= b.min.x && b.max.x >= x &&
                        1.0f > Mathf.Abs(b.min.y - (clipAboveY - 0.12f)))
                    {
                        hasSlab = true;
                        break;
                    }
                }
                if (!hasSlab) { openSumX += x; openCount++; }
            }

            if (openCount > 0)
                stairWindow = new Vector4(openSumX / openCount, openCount * 0.25f + 0.35f, 0f, 0f);
        }

        public static bool CanReachTarget(Vector3 origin, Vector3 targetPos, float waveR, int tier, Transform heroTransform)
        {
            if (Vector3.Distance(origin, targetPos) > waveR) return false;
            if (tier >= 2) return true;

            ComputeCeilingAndStairOpening(origin, heroTransform, out float clipY, out Vector4 stairWin);
            return !(targetPos.y > clipY && Mathf.Abs(targetPos.x - stairWin.x) > stairWin.y);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Снаряд лука «Сизигия»: поддержка Гидро, ЭМИ-импульса (радиус 3.8м) и Гарпун-троса для подъёма на ярусы.
/// </summary>
public class SyzygyArrowProjectile : MonoBehaviour
{
    public struct PersistedArrow { public Vector3 pos; public Quaternion rot; }
    public static readonly List<PersistedArrow> SavedRaidArrows = new List<PersistedArrow>(12);

    private Vector3[] waypoints;
    private int currentTargetIdx = 1;
    private float speed = 42f;
    private bool hasHit;
    private float lastShotDirX = 1f;
    private int savedIndex = -1;
    private SyzygyArrowTypes.ArrowKind arrowKind = SyzygyArrowTypes.ArrowKind.Hydro;
    private GameObject grappleRope;

    private AegisPatrolEnemy hitDroid;
    private WallBlindCamera hitCamera;
    private CeilingTurret hitTurret;
    private WaterPipeHazard hitPipe;
    private SyzygyBowCombat ownerCombat;
    private HeroLocomotion25D hero;
    private string pendingMessage;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void RestorePastRaidArrows()
    {
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Sector_B7") return;
        for (int i = 0; SavedRaidArrows.Count > i; i++)
            SpawnVisualRod(SavedRaidArrows[i].pos, SavedRaidArrows[i].rot, true, i, Color.gray);
    }

    public static void Spawn(BowBallistics.TrajectoryResult traj, bool isSyzygy, SyzygyBowCombat combat, string msg, SyzygyArrowTypes.ArrowKind kind)
    {
        Color col = SyzygyArrowTypes.GetActiveColor();
        GameObject arrowObj = SpawnVisualRod(traj.Points[0], Quaternion.identity, false, -1, col);
        var trail = arrowObj.AddComponent<TrailRenderer>();
        trail.time = 0.14f; trail.startWidth = 0.08f; trail.endWidth = 0f;
        trail.material = arrowObj.GetComponent<Renderer>().material;

        var proj = arrowObj.GetComponent<SyzygyArrowProjectile>();
        proj.arrowKind = kind;
        proj.waypoints = new Vector3[traj.PointCount];
        for (int i = 0; traj.PointCount > i; i++) proj.waypoints[i] = traj.Points[i];
        if (traj.PointCount >= 2)
            proj.lastShotDirX = Mathf.Sign(traj.Points[traj.PointCount - 1].x - traj.Points[traj.PointCount - 2].x);

        proj.hitDroid = traj.TargetDroid; proj.hitCamera = traj.TargetCamera;
        proj.hitTurret = traj.TargetTurret; proj.hitPipe = traj.TargetPipe;
        proj.ownerCombat = combat; proj.pendingMessage = msg;
        proj.speed = isSyzygy ? 48f : 34f;
    }

    private static GameObject SpawnVisualRod(Vector3 pos, Quaternion rot, bool discharged, int idx, Color activeCol)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = "Discharged_Titanium_Bolt";
        Destroy(obj.GetComponent<Collider>());
        obj.transform.SetPositionAndRotation(pos, rot);
        obj.transform.localScale = new Vector3(0.055f, 0.055f, 0.92f);

        Shader sh = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");
        obj.GetComponent<Renderer>().material = new Material(sh) { color = discharged ? new Color(0.45f, 0.52f, 0.58f) : activeCol };

        var proj = obj.AddComponent<SyzygyArrowProjectile>();
        proj.hasHit = discharged; proj.savedIndex = idx;
        proj.hero = FindFirstObjectByType<HeroLocomotion25D>();
        return obj;
    }

    void Update()
    {
        if (hasHit)
        {
            if (ownerCombat == null && hero != null) ownerCombat = hero.GetComponent<SyzygyBowCombat>();
            if (hitDroid != null && !gameObject.activeSelf && hitDroid.gameObject.activeInHierarchy) gameObject.SetActive(true);

            // Подъём по натянутому Гарпун-тросу на верхний ярус
            if (grappleRope != null && hero != null && 2.2f > Mathf.Abs(hero.transform.position.x - transform.position.x) && Input.GetKeyDown(KeyCode.E))
            {
                hero.transform.position = new Vector3(transform.position.x, 4.05f, 0.5f);
                ownerCombat?.NotifyArrowImpact("🪝 Вы поднялись по гарпун-тросу на верхний ярус!");
                Destroy(grappleRope); grappleRope = null;
                return;
            }

            Vector3 checkPos = hitDroid != null ? hitDroid.transform.position : transform.position;
            if (hero != null && 2.0f > Vector3.Distance(hero.transform.position + Vector3.up * 0.8f, checkPos) && Input.GetKeyDown(KeyCode.E))
            {
                if (ExpeditionBagData.TryAddToHeroBag(new ExpeditionBagData.ItemSlot { name = "🔩 Титановый стержень", kg = 0.3f }))
                {
                    ownerCombat?.NotifyArrowImpact("🔩 Разряженный стержень собран как титановый лом (0.3 кг)");
                    RemoveFromSaved(); Destroy(gameObject);
                }
                else ownerCombat?.NotifyArrowImpact("⚠️ Рюкзак полон!");
            }
            return;
        }

        if (waypoints == null || currentTargetIdx >= waypoints.Length) { ImpactTarget(); return; }

        Vector3 target = waypoints[currentTargetIdx];
        Vector3 toTarget = target - transform.position;
        if (toTarget.magnitude > 0.01f) transform.rotation = Quaternion.LookRotation(toTarget.normalized);

        float step = speed * Time.deltaTime;
        if (step >= toTarget.magnitude) { transform.position = target; if (++currentTargetIdx >= waypoints.Length) ImpactTarget(); }
        else transform.position += toTarget.normalized * step;
    }

    private void ImpactTarget()
    {
        hasHit = true;
        if (TryGetComponent<Renderer>(out var rend)) rend.material.color = new Color(0.45f, 0.52f, 0.58f);

        if (arrowKind == SyzygyArrowTypes.ArrowKind.Emp)
        {
            TriggerEmpBlast(transform.position);
        }
        else if (arrowKind == SyzygyArrowTypes.ArrowKind.Grapple && transform.position.y > 2.4f)
        {
            CreateGrappleLine(transform.position);
            ownerCombat?.NotifyArrowImpact("🪝 Гарпун закреплён! Подойдите под трос и нажмите [E] для подъёма");
        }
        else
        {
            if (hitDroid != null)
            {
                float hitHeightLocal = Mathf.Clamp(transform.position.y - hitDroid.transform.position.y, -0.45f, 0.65f);
                if (!hitDroid.IsDowned) hitDroid.KnockOutDroid(lastShotDirX);
                float fallSign = lastShotDirX >= 0f ? 1f : -1f;
                transform.SetParent(hitDroid.transform, true);
                transform.position = hitDroid.transform.position + new Vector3(hitHeightLocal * fallSign, 0.42f, 0f);
                transform.rotation = Quaternion.Euler(-72f, 25f * fallSign, 0f);
            }
            if (hitCamera != null) hitCamera.DisableCamera();
            if (hitTurret != null) hitTurret.DisableTurret();
            if (hitPipe != null) hitPipe.BreakPipeByArrow();
            if (ownerCombat != null && !string.IsNullOrEmpty(pendingMessage)) ownerCombat.NotifyArrowImpact(pendingMessage);
        }

        if (SavedRaidArrows.Count >= 12) SavedRaidArrows.RemoveAt(0);
        savedIndex = SavedRaidArrows.Count;
        SavedRaidArrows.Add(new PersistedArrow { pos = transform.position, rot = transform.rotation });
    }

    private void TriggerEmpBlast(Vector3 center)
    {
        int disabledCount = 0;
        foreach (var d in FindObjectsByType<AegisPatrolEnemy>(FindObjectsSortMode.None))
            if (!d.IsDowned && 3.8f >= Vector3.Distance(d.transform.position, center)) { d.DisableByHack(); disabledCount++; }
        foreach (var c in FindObjectsByType<WallBlindCamera>(FindObjectsSortMode.None))
            if (3.8f >= Vector3.Distance(c.transform.position, center)) { c.DisableCamera(); disabledCount++; }
        foreach (var t in FindObjectsByType<CeilingTurret>(FindObjectsSortMode.None))
            if (3.8f >= Vector3.Distance(t.transform.position, center)) { t.DisableTurret(); disabledCount++; }

        ownerCombat?.NotifyArrowImpact($"⚡ ЭМИ-ИМПУЛЬС: обесточено устройств в радиусе 3.8м — {disabledCount}!");
    }

    private void CreateGrappleLine(Vector3 anchorPos)
    {
        grappleRope = GameObject.CreatePrimitive(PrimitiveType.Cube);
        grappleRope.name = "Syzygy_Grapple_Cable";
        Destroy(grappleRope.GetComponent<Collider>());
        float height = Mathf.Max(1.5f, anchorPos.y);
        grappleRope.transform.position = new Vector3(anchorPos.x, height * 0.5f, anchorPos.z);
        grappleRope.transform.localScale = new Vector3(0.03f, height, 0.03f);
        Shader sh = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");
        grappleRope.GetComponent<Renderer>().material = new Material(sh) { color = new Color(1f, 0.68f, 0.14f) };
    }

    private void RemoveFromSaved()
    {
        if (savedIndex >= 0 && SavedRaidArrows.Count > savedIndex) SavedRaidArrows.RemoveAt(savedIndex);
    }
}

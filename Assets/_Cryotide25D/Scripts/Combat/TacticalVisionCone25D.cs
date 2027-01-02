using UnityEngine;

public class TacticalVisionCone25D : MonoBehaviour
{
    private Light visionSpotLight;
    private float scanEnemiesTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoAttachOnRaid()
    {
        var hero = FindFirstObjectByType<HeroLocomotion25D>();
        if (hero != null && hero.GetComponent<TacticalVisionCone25D>() == null)
            hero.gameObject.AddComponent<TacticalVisionCone25D>();
    }

    void Start()
    {
        GameObject lightObj = new GameObject("Hero_TacticalBeam");
        lightObj.transform.SetParent(transform);
        lightObj.transform.localPosition = new Vector3(0.15f, 1.48f, -0.15f);

        visionSpotLight = lightObj.AddComponent<Light>();
        visionSpotLight.type = LightType.Spot;
        visionSpotLight.color = new Color(0.88f, 0.96f, 1.0f);
        visionSpotLight.intensity = 42.0f;
        visionSpotLight.range = 15.0f;
        visionSpotLight.spotAngle = 62f;
        visionSpotLight.innerSpotAngle = 28f;
        visionSpotLight.shadows = LightShadows.None;
    }

    void LateUpdate()
    {
        UpdateTacticalLight();

        scanEnemiesTimer -= Time.deltaTime;
        if (scanEnemiesTimer <= 0f)
        {
            scanEnemiesTimer = 0.08f;
            UpdateEnemyVisibility();
        }
    }

    private void UpdateTacticalLight()
    {
        if (visionSpotLight == null) return;

        bool aiming = SyzygyBowCombat.IsAimingNow;
        visionSpotLight.range = Mathf.Lerp(visionSpotLight.range, aiming ? 19.0f : 15.0f, Time.unscaledDeltaTime * 8f);
        visionSpotLight.spotAngle = Mathf.Lerp(visionSpotLight.spotAngle, aiming ? 40f : 62f, Time.unscaledDeltaTime * 8f);
        visionSpotLight.intensity = Mathf.Lerp(visionSpotLight.intensity, aiming ? 65.0f : 42.0f, Time.unscaledDeltaTime * 8f);
        visionSpotLight.color = aiming ? new Color(0.35f, 0.95f, 1.0f) : new Color(0.90f, 0.96f, 1.0f);

        float face = transform.forward.x >= 0f ? 1f : -1f;
        Vector3 dir = new Vector3(face, -0.14f, 0.25f).normalized;
        if (aiming && SyzygyBowCombat.AimDirection.sqrMagnitude > 0.01f)
            dir = new Vector3(SyzygyBowCombat.AimDirection.x, SyzygyBowCombat.AimDirection.y, 0.20f).normalized;

        visionSpotLight.transform.rotation = Quaternion.Slerp(
            visionSpotLight.transform.rotation,
            Quaternion.LookRotation(dir),
            Time.unscaledDeltaTime * 18f
        );
    }

    private void UpdateEnemyVisibility()
    {
        Vector3 eyeWorld = new Vector3(transform.position.x, transform.position.y + 1.48f, transform.position.z);

        foreach (var droid in FindObjectsByType<AegisPatrolEnemy>(FindObjectsSortMode.None))
        {
            if (droid == null) continue;
            bool sameFloor = Mathf.Abs(droid.transform.position.y - transform.position.y) < 2.2f;
            bool visible = sameFloor && HasDirectLineOfSight(eyeWorld, droid.transform.position + Vector3.up * 0.8f, droid.transform);
            SetRenderersVisible(droid.gameObject, visible);
        }

        foreach (var turret in FindObjectsByType<CeilingTurret>(FindObjectsSortMode.None))
        {
            if (turret == null) continue;
            bool visible = (transform.position.y >= 1.2f || transform.position.x > 6.5f) &&
                           HasDirectLineOfSight(eyeWorld, turret.transform.position + Vector3.down * 0.2f, turret.transform);
            SetRenderersVisible(turret.gameObject, visible);
        }
    }

    private bool HasDirectLineOfSight(Vector3 eye, Vector3 targetPos, Transform targetRoot)
    {
        Vector3 dir = targetPos - eye;
        float dist = dir.magnitude;
        RaycastHit[] hits = Physics.RaycastAll(eye, dir.normalized, dist);
        for (int i = 0; i < hits.Length; i++)
        {
            var col = hits[i].collider;
            if (col == null) continue;
            if (col.transform.IsChildOf(targetRoot) || col.transform == targetRoot || col.transform.root == transform.root)
                continue;
            string n = col.name;
            if (n.Contains("Floor") || n.Contains("Wall") || n.Contains("Bulkhead") || n.Contains("Cover"))
                return false;
        }
        return true;
    }

    private void SetRenderersVisible(GameObject go, bool visible)
    {
        foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            if (r != null) r.enabled = visible;
    }
}
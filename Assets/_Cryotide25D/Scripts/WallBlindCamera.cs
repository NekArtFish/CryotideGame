using UnityEngine;

/// <summary>
/// Ќастенна€ камера ЂЁгидыї: луч обрезаетс€ об бетонный пол, стены и наклонную лестницу.
/// </summary>
public class WallBlindCamera : MonoBehaviour
{
    public float blindZoneX = 1.2f;
    public float reachX = 5.2f;
    public int lookDir = 1;

    public bool IsDisabled { get; private set; }

    private LineRenderer coneBeam;
    private HeroLocomotion25D hero;
    private AegisPatrolEnemy droid;
    private float alertCooldown;

    void Start()
    {
        hero = FindFirstObjectByType<HeroLocomotion25D>();
        droid = FindFirstObjectByType<AegisPatrolEnemy>();
        if (TryGetComponent<BoxCollider>(out var bc)) bc.size = new Vector3(1.1f, 0.9f, 2.2f);

        coneBeam = gameObject.AddComponent<LineRenderer>();
        coneBeam.startWidth = 0.08f; coneBeam.endWidth = 1.4f; coneBeam.positionCount = 2;
        coneBeam.material = new Material(Shader.Find("Sprites/Default"));
        coneBeam.startColor = new Color(1f, 0.12f, 0.12f, 0.82f);
        coneBeam.endColor = new Color(1f, 0.12f, 0.12f, 0.12f);
    }

    public void DisableCamera()
    {
        if (IsDisabled) return;
        IsDisabled = true;
        if (coneBeam != null) { coneBeam.positionCount = 0; coneBeam.enabled = false; Destroy(coneBeam); }
        if (TryGetComponent<Renderer>(out var rend)) rend.material.color = new Color(0.12f, 0.12f, 0.15f);
    }

    void Update()
    {
        if (IsDisabled || coneBeam == null) return;

        Vector3 lensPos = transform.position + new Vector3(lookDir * 0.25f, -0.15f, 0f);
        Vector3 idealEnd = new Vector3(transform.position.x + lookDir * reachX, transform.position.y - 2.6f, lensPos.z);
        Vector3 beamDir = (idealEnd - lensPos).normalized;
        float beamLen = Vector3.Distance(lensPos, idealEnd);

        RaycastHit[] hits = Physics.RaycastAll(lensPos, beamDir, beamLen);
        float blockedDist = beamLen;
        for (int i = 0; hits.Length > i; i++)
        {
            string n = hits[i].transform.name;
            if ((n.Contains("Floor") || n.Contains("Ceiling") || n.Contains("Wall") || n.Contains("Stairs")) && blockedDist > hits[i].distance)
                blockedDist = hits[i].distance;
        }
        Vector3 actualEnd = lensPos + beamDir * blockedDist;

        coneBeam.SetPosition(0, lensPos); coneBeam.SetPosition(1, actualEnd);
        if (alertCooldown > 0f) { alertCooldown -= Time.deltaTime; return; }
        if (hero == null || hero.IsHiddenInShadow) return;

        bool sameFloor = 1.6f > Mathf.Abs(hero.transform.position.y - actualEnd.y);
        float dx = (hero.transform.position.x - transform.position.x) * lookDir;
        if (sameFloor && dx >= blindZoneX && reachX >= dx)
        {
            alertCooldown = 1.2f;
            if (droid != null) droid.TriggerAlarmFromTerminal();
            AegisHealthAndAlertHUD.ApplyDamage(12f);
        }
    }
}

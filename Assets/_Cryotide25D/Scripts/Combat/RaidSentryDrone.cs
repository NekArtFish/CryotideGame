using UnityEngine;

/// <summary>
/// Патрульный дрон «Януса» в вылазке (SOLID: только патруль, конус сканирования, огонь по зонам и замыкание от стрел).
/// </summary>
public class RaidSentryDrone : MonoBehaviour
{
    public float PatrolSpan = 4.5f;
    public float DetectRange = 8.5f;
    public bool IsShortCircuited { get; private set; }

    private Vector3 startPos;
    private Transform heroTarget;
    private Light scanLight;
    private float fireCooldown, stunTimer;

    void Start()
    {
        startPos = transform.position;
        scanLight = GetComponentInChildren<Light>();
    }

    void Update()
    {
        if (heroTarget == null)
            foreach (var a in Object.FindObjectsByType<Animator>(FindObjectsSortMode.None))
                if (a.isHuman) { heroTarget = a.transform; break; }

        if (IsShortCircuited)
        {
            if ((stunTimer -= Time.deltaTime) <= 0f) { IsShortCircuited = false; if (scanLight != null) scanLight.color = Color.red; }
            return;
        }

        float offset = Mathf.Sin(Time.time * 1.1f) * PatrolSpan;
        transform.position = new Vector3(startPos.x + offset, startPos.y + Mathf.Sin(Time.time * 2.6f) * 0.12f, startPos.z);

        if (heroTarget == null) return;
        float dist = Vector2.Distance(transform.position, heroTarget.position);
        bool spotted = dist < DetectRange && Mathf.Abs(heroTarget.position.y - transform.position.y) < 3.2f;

        if (scanLight != null) scanLight.color = spotted ? new Color(1f, 0.25f, 0.05f) : new Color(0.95f, 0.12f, 0.18f);
        if (spotted && (fireCooldown -= Time.deltaTime) <= 0f)
        {
            fireCooldown = 1.6f;
            string id = CrewRosterState.Active != null ? CrewRosterState.Active.Id : "snp_kira";
            var zone = Random.value < 0.25f ? OperativeHealthState.BodyZone.Head : (Random.value < 0.6f ? OperativeHealthState.BodyZone.Torso : OperativeHealthState.BodyZone.Legs);
            OperativeHealthState.ApplyHit(id, zone, 14f, 0.12f);
        }
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.name.Contains("Arrow") || col.gameObject.name.Contains("Bolt") || col.gameObject.name.Contains("Thalassa"))
        {
            IsShortCircuited = true;
            stunTimer = 7.0f;
            if (scanLight != null) scanLight.color = Color.cyan;
        }
    }
}

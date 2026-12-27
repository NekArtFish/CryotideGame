using UnityEngine;

/// <summary>
/// Узкополосный ИК-барьер между двумя тумбами с ярким красным лучом в URP.
/// </summary>
public class LaneLaserTripwire : MonoBehaviour
{
    public float beamLength = 5.5f;
    public float laneToleranceZ = 0.45f;

    private LineRenderer laser;
    private HeroLocomotion25D hero;
    private AegisPatrolEnemy droid;
    private float tripCooldown;

    void Start()
    {
        hero = FindFirstObjectByType<HeroLocomotion25D>();
        droid = FindFirstObjectByType<AegisPatrolEnemy>();

        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");
        Material beamMat = new Material(unlit);
        beamMat.color = Color.red;

        laser = gameObject.AddComponent<LineRenderer>();
        laser.startWidth = 0.045f;
        laser.endWidth = 0.045f;
        laser.positionCount = 2;
        laser.material = beamMat;
        laser.startColor = Color.red;
        laser.endColor = Color.red;
    }

    void Update()
    {
        Vector3 startPt = transform.position + new Vector3(0.25f, 0.25f, 0f);
        Vector3 endPt = startPt + Vector3.right * beamLength;
        laser.SetPosition(0, startPt);
        laser.SetPosition(1, endPt);

        if (tripCooldown > 0f) { tripCooldown -= Time.deltaTime; return; }
        if (hero == null) return;

        bool sameLaneZ = laneToleranceZ >= Mathf.Abs(hero.transform.position.z - transform.position.z);
        bool withinX = hero.transform.position.x >= startPt.x && endPt.x >= hero.transform.position.x;
        bool lowEnough = 0.85f >= Mathf.Abs(hero.transform.position.y - transform.position.y);

        if (sameLaneZ && withinX && lowEnough)
        {
            tripCooldown = 1.2f;
            if (droid != null) { droid.TriggerAlarmFromTerminal(); droid.DamageHero(18f); }
        }
    }
}

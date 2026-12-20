using UnityEngine;

public class AcidHazard : MonoBehaviour
{
    public float radius = 2.75f;
    public int tickDamage = 15;
    private float nextTickTime = 0f;
    private Transform player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null || PlayerHealth.Instance == null || PlayerHealth.Instance.isDead) return;

        float dist = Vector3.Distance(new Vector3(transform.position.x, 0f, transform.position.z), new Vector3(player.position.x, 0f, player.position.z));
        if (dist <= radius && Time.time >= nextTickTime)
        {
            PlayerHealth.Instance.TakeDamage(tickDamage);
            DamagePopup.CreateText(player.position, "-" + tickDamage + " КИСЛОТА!", new Color(0.2f, 1f, 0.1f));
            nextTickTime = Time.time + 0.5f;
        }
    }
}

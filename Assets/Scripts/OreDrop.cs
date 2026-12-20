using UnityEngine;

public enum OreType
{
    Titanium,
    Quartz,
    Etherium
}

public class OreDrop : MonoBehaviour
{
    public OreType oreType = OreType.Titanium;
    public int amount = 1;
    private Transform player;
    private bool isMagnetized = false;
    private float currentSpeed = 4f;

    public static void SpawnRandomOre(Vector3 pos, int currentWave)
    {
        float roll = Random.Range(0f, 100f);
        if (roll > 75f) return; // 75% шанс дропа руды с каждого жука

        OreType chosen = OreType.Titanium;
        Color col = new Color(0.2f, 0.7f, 1f);
        int qty = 1;

        float rareRoll = Random.Range(0f, 100f);
        if (rareRoll < 12f + currentWave * 2f)
        {
            chosen = OreType.Etherium;
            col = new Color(0.85f, 0.25f, 1f);
        }
        else if (rareRoll < 40f)
        {
            chosen = OreType.Quartz;
            col = new Color(1f, 0.8f, 0.15f);
        }

        GameObject crystal = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(crystal.GetComponent(typeof(Collider)));
        crystal.transform.position = new Vector3(pos.x, 0.4f, pos.z);
        crystal.transform.localScale = new Vector3(0.42f, 0.42f, 0.42f);
        crystal.transform.rotation = Quaternion.Euler(45f, 45f, 0f);

        Renderer r = (Renderer)crystal.GetComponent(typeof(Renderer));
        if (r != null) r.material.color = col;

        OreDrop drop = (OreDrop)crystal.AddComponent(typeof(OreDrop));
        drop.oreType = chosen;
        drop.amount = qty;
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        Destroy(gameObject, 45f);
    }

    void Update()
    {
        transform.Rotate(0f, 140f * Time.deltaTime, 0f, Space.World);
        if (player == null) return;

        float radius = ResourceInventory.Instance != null ? ResourceInventory.Instance.magnetRadius : 6.5f;
        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= radius) isMagnetized = true;

        if (isMagnetized)
        {
            currentSpeed += 28f * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, player.position + Vector3.up * 0.5f, currentSpeed * Time.deltaTime);

            if (dist <= 1.1f)
            {
                if (ResourceInventory.Instance != null)
                {
                    ResourceInventory.Instance.AddResource(oreType, amount, player.position);
                }
                Destroy(gameObject);
            }
        }
    }
}

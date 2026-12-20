using UnityEngine;

public class ExtractionPod : MonoBehaviour
{
    public static ExtractionPod Instance;
    public static bool isExtracted = false;
    public static bool isMissedPod = false;

    public float timeLeft = 15f;
    public float podRadius = 4.5f;
    private float insideTimer = 0f;
    private Transform player;
    private bool lootDeposited = false;

    public static void SpawnPod(Vector3 pos)
    {
        if (Instance != null) return;
        GameObject podObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(podObj.GetComponent(typeof(Collider)));
        podObj.name = "ExtractionPod";
        podObj.transform.position = new Vector3(pos.x, 0.12f, pos.z);
        podObj.transform.localScale = new Vector3(9f, 0.08f, 9f);

        Renderer r = (Renderer)podObj.GetComponent(typeof(Renderer));
        if (r != null) r.material.color = new Color(0.1f, 0.75f, 1f);

        podObj.AddComponent(typeof(ExtractionPod));
    }

    void Awake()
    {
        Instance = this;
        isExtracted = false;
        isMissedPod = false;
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (isExtracted || isMissedPod) return;
        if (PlayerHealth.Instance != null && PlayerHealth.Instance.isDead) return;

        timeLeft -= Time.deltaTime;

        if (player != null)
        {
            float dist = Vector3.Distance(new Vector3(transform.position.x, 0f, transform.position.z), new Vector3(player.position.x, 0f, player.position.z));
            if (dist <= podRadius)
            {
                insideTimer += Time.deltaTime;
                if (insideTimer >= 2.0f)
                {
                    CompleteExtraction(true);
                    return;
                }
            }
            else
            {
                insideTimer = 0f;
            }
        }

        if (timeLeft <= 0f)
        {
            bool inZone = player != null && Vector3.Distance(new Vector3(transform.position.x, 0f, transform.position.z), new Vector3(player.position.x, 0f, player.position.z)) <= podRadius;
            CompleteExtraction(inZone);
        }
    }

    void CompleteExtraction(bool success)
    {
        if (success) isExtracted = true;
        else isMissedPod = true;

        if (!lootDeposited && OutpostStorage.Instance != null && ResourceInventory.Instance != null)
        {
            lootDeposited = true;
            OutpostStorage.Instance.DepositRunLoot(
                ResourceInventory.Instance.titaniumOre,
                ResourceInventory.Instance.quartzRaw,
                ResourceInventory.Instance.etheriumIsotope,
                success,
                true
            );
        }
        Time.timeScale = 0f;
    }

    void OnGUI()
    {
        if (OutpostBaseUI.isBaseOpen) return;

        if (isExtracted || isMissedPod)
        {
            DrawFinishScreen(isExtracted);
            return;
        }

        GUIStyle topStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        topStyle.normal.textColor = new Color(0.2f, 0.9f, 1f);
        GUI.Label(new Rect(Screen.width / 2f - 360f, 82f, 720f, 35f), "БОСС УНИЧТОЖЕН! СОБЕРИ ЛУТ И ЗАЙДИ В КАПСУЛУ: " + Mathf.Max(0f, timeLeft).ToString("F1") + "с", topStyle);

        if (insideTimer > 0f)
        {
            GUIStyle barStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            barStyle.normal.textColor = Color.green;
            GUI.Label(new Rect(Screen.width / 2f - 200f, 118f, 400f, 30f), "ПОСАДКА В ЧЕЛНОК: " + Mathf.RoundToInt((insideTimer / 2.0f) * 100f) + "%", barStyle);
        }
    }

    void DrawFinishScreen(bool success)
    {
        GUI.Box(new Rect(Screen.width / 2f - 250f, Screen.height / 2f - 175f, 500f, 350f), "");

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        titleStyle.normal.textColor = success ? new Color(0.25f, 1f, 0.45f) : new Color(1f, 0.65f, 0.1f);
        GUI.Label(new Rect(Screen.width / 2f - 230f, Screen.height / 2f - 155f, 460f, 50f), success ? "ЭВАКУАЦИЯ УСПЕШНА!" : "ЧЕЛНОК УЛЕТЕЛ БЕЗ ВАС!", titleStyle);

        float ratio = success ? 1f : (OutpostStorage.Instance != null ? OutpostStorage.Instance.GetEmergencySaveRatio() : 0.25f);
        int ti = ResourceInventory.Instance != null ? Mathf.RoundToInt(ResourceInventory.Instance.titaniumOre * ratio) : 0;
        int qu = ResourceInventory.Instance != null ? Mathf.RoundToInt(ResourceInventory.Instance.quartzRaw * ratio) : 0;
        int et = ResourceInventory.Instance != null ? Mathf.RoundToInt(ResourceInventory.Instance.etheriumIsotope * ratio) : 0;

        string sub = success ? "Весь лут отправлен на склад базы:" : "Аварийный Контейнер спас (" + Mathf.RoundToInt(ratio * 100f) + "%):";
        GUIStyle lootStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        lootStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(Screen.width / 2f - 230f, Screen.height / 2f - 90f, 460f, 110f),
            sub + "\nТитан: " + ti + "   |   Кварц: " + qu + "   |   Эфириум: " + et, lootStyle);

        GUIStyle btnStyle = new GUIStyle(GUI.skin.button) { fontSize = 22, fontStyle = FontStyle.Bold };
        if (GUI.Button(new Rect(Screen.width / 2f - 140f, Screen.height / 2f + 65f, 280f, 55f), "На Аванпост (База)", btnStyle))
        {
            OutpostBaseUI.OpenBase();
        }
    }
}

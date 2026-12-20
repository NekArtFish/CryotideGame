using UnityEngine;
using UnityEngine.SceneManagement;

public class OutpostWorldController : MonoBehaviour
{
    public static int openedTerminal = 0; // 0=закрыто, 1=Оружейная, 2=Инженерия, 3=Карта Секторов

    private Transform player;
    private CharacterController charCtrl;
    private Vector3 camOffset = new Vector3(0f, 13f, -11f);

    private Vector3 armoryPos = new Vector3(-8f, 0f, 5f);
    private Vector3 engineeringPos = new Vector3(8f, 0f, 5f);
    private Vector3 mapTablePos = new Vector3(-8f, 0f, -5f);
    private Vector3 shuttlePos = new Vector3(8f, 0f, -5f);

    private int nearbyZone = 0;

    void Start()
    {
        Time.timeScale = 1f;
        openedTerminal = 0;
        BuildOutpostEnvironment();
        SpawnBasePlayer();
    }

    void BuildOutpostEnvironment()
    {
        if (Camera.main != null)
        {
            Camera.main.backgroundColor = new Color(0.08f, 0.13f, 0.20f);
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
        }

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.transform.position = new Vector3(0f, -0.25f, 0f);
        floor.transform.localScale = new Vector3(32f, 0.5f, 26f);
        Renderer fr = (Renderer)floor.GetComponent(typeof(Renderer));
        if (fr != null) fr.material.color = new Color(0.16f, 0.21f, 0.28f);

        CreateWall(new Vector3(0f, 1.2f, 13f), new Vector3(32f, 2.4f, 0.8f));
        CreateWall(new Vector3(0f, 1.2f, -13f), new Vector3(32f, 2.4f, 0.8f));
        CreateWall(new Vector3(-16f, 1.2f, 0f), new Vector3(0.8f, 2.4f, 26f));
        CreateWall(new Vector3(16f, 1.2f, 0f), new Vector3(0.8f, 2.4f, 26f));

        CreateStation("ОРУЖЕЙНАЯ", armoryPos, new Color(1f, 0.5f, 0.1f), new Vector3(3.2f, 2.2f, 2.4f));
        CreateStation("ИНЖЕНЕРНЫЙ БЛОК", engineeringPos, new Color(0.2f, 0.8f, 1f), new Vector3(3.2f, 2.4f, 2.4f));
        CreateStation("КАРТА СЕКТОРОВ", mapTablePos, new Color(1f, 0.85f, 0.15f), new Vector3(2.8f, 1.3f, 2.8f));
        CreateShuttlePad(shuttlePos);
    }

    void CreateWall(Vector3 pos, Vector3 scale)
    {
        GameObject w = GameObject.CreatePrimitive(PrimitiveType.Cube);
        w.transform.position = pos;
        w.transform.localScale = scale;
        Renderer r = (Renderer)w.GetComponent(typeof(Renderer));
        if (r != null) r.material.color = new Color(0.10f, 0.14f, 0.19f);
    }

    void CreateStation(string label, Vector3 pos, Color col, Vector3 boxScale)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = label;
        obj.transform.position = new Vector3(pos.x, boxScale.y / 2f, pos.z);
        obj.transform.localScale = boxScale;
        Renderer r = (Renderer)obj.GetComponent(typeof(Renderer));
        if (r != null) r.material.color = col;

        GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(ring.GetComponent(typeof(Collider)));
        ring.transform.position = new Vector3(pos.x, 0.05f, pos.z);
        ring.transform.localScale = new Vector3(5.5f, 0.04f, 5.5f);
        Renderer rr = (Renderer)ring.GetComponent(typeof(Renderer));
        if (rr != null) rr.material.color = new Color(col.r * 0.5f, col.g * 0.5f, col.b * 0.5f);
    }

    void CreateShuttlePad(Vector3 pos)
    {
        GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(pad.GetComponent(typeof(Collider)));
        pad.transform.position = new Vector3(pos.x, 0.08f, pos.z);
        pad.transform.localScale = new Vector3(7.5f, 0.08f, 7.5f);
        Renderer pr = (Renderer)pad.GetComponent(typeof(Renderer));
        if (pr != null) pr.material.color = new Color(0.15f, 0.75f, 1f);

        GameObject ship = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        ship.transform.position = new Vector3(pos.x, 1.5f, pos.z);
        ship.transform.rotation = Quaternion.Euler(90f, -35f, 0f);
        ship.transform.localScale = new Vector3(2.2f, 3.0f, 1.8f);
        Renderer sr = (Renderer)ship.GetComponent(typeof(Renderer));
        if (sr != null) sr.material.color = new Color(0.82f, 0.86f, 0.92f);
    }

    void SpawnBasePlayer()
    {
        GameObject pObj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        pObj.name = "BaseCommander";
        pObj.transform.position = new Vector3(0f, 1f, 0f);
        Renderer r = (Renderer)pObj.GetComponent(typeof(Renderer));
        if (r != null) r.material.color = new Color(0.2f, 0.95f, 0.55f);

        charCtrl = (CharacterController)pObj.AddComponent(typeof(CharacterController));
        player = pObj.transform;
    }

    void Update()
    {
        if (player == null) return;

        if (openedTerminal != 0)
        {
            if (Input.GetKeyDown(KeyCode.Escape)) openedTerminal = 0;
            return;
        }

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 move = new Vector3(h, 0f, v).normalized;

        if (move.sqrMagnitude > 0.01f)
        {
            charCtrl.Move(move * 8.5f * Time.deltaTime);
            player.rotation = Quaternion.Slerp(player.rotation, Quaternion.LookRotation(move), 15f * Time.deltaTime);
        }

        Vector3 clamped = player.position;
        clamped.x = Mathf.Clamp(clamped.x, -14.5f, 14.5f);
        clamped.z = Mathf.Clamp(clamped.z, -11.5f, 11.5f);
        clamped.y = 1f;
        player.position = clamped;

        if (Camera.main != null)
        {
            Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, player.position + camOffset, 8f * Time.deltaTime);
            Camera.main.transform.LookAt(player.position + Vector3.up * 0.8f);
        }

        nearbyZone = 0;
        if (Vector3.Distance(player.position, armoryPos) <= 3.6f) nearbyZone = 1;
        else if (Vector3.Distance(player.position, engineeringPos) <= 3.6f) nearbyZone = 2;
        else if (Vector3.Distance(player.position, mapTablePos) <= 3.6f) nearbyZone = 3;
        else if (Vector3.Distance(player.position, shuttlePos) <= 4.2f) nearbyZone = 4;

        if (nearbyZone != 0 && Input.GetKeyDown(KeyCode.E))
        {
            if (nearbyZone == 4)
            {
                ExtractionPod.isExtracted = false;
                ExtractionPod.isMissedPod = false;
                SectorBoss.isVictory = false;
                Time.timeScale = 1f;
                SceneManager.LoadScene("SampleScene");
            }
            else
            {
                openedTerminal = nearbyZone;
            }
        }
    }

    void OnGUI()
    {
        OutpostStorage st = OutpostStorage.Instance;
        if (st == null) return;

        GUI.Box(new Rect(20f, 15f, 680f, 44f), "");
        GUIStyle resStyle = new GUIStyle(GUI.skin.label) { fontSize = 17, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        resStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(35f, 15f, 650f, 44f),
            "АВАНПОСТ КРИОТАЙД   |   Титан: " + st.totalTitanium + "   •   Кварц: " + st.totalQuartz + "   •   Эфириум: " + st.totalEtherium, resStyle);

        if (GUI.Button(new Rect(Screen.width - 185f, 15f, 160f, 40f), "В Главное Меню"))
        {
            SceneManager.LoadScene("MainMenu");
        }

        DrawWorldLabel(armoryPos + Vector3.up * 2.8f, "ОРУЖЕЙНАЯ", new Color(1f, 0.65f, 0.2f));
        DrawWorldLabel(engineeringPos + Vector3.up * 3.0f, "ИНЖЕНЕРНЫЙ БЛОК", new Color(0.3f, 0.9f, 1f));
        DrawWorldLabel(mapTablePos + Vector3.up * 2.0f, "КАРТА СЕКТОРОВ", new Color(1f, 0.9f, 0.25f));
        DrawWorldLabel(shuttlePos + Vector3.up * 3.2f, "ДЕСАНТНЫЙ ЧЕЛНОК (СЕКТОР " + st.selectedSector + ")", new Color(0.3f, 1f, 0.6f));

        if (nearbyZone != 0 && openedTerminal == 0)
        {
            string hint = "";
            if (nearbyZone == 1) hint = "[E] Открыть Оружейный Верстак";
            else if (nearbyZone == 2) hint = "[E] Открыть Инженерный Терминал";
            else if (nearbyZone == 3) hint = "[E] Выбрать Сектор Вылазки";
            else if (nearbyZone == 4) hint = "[E] СЕСТЬ В ЧЕЛНОК И ВЫЛЕТЕТЬ В БОЙ (СЕКТОР " + st.selectedSector + ")";

            GUIStyle hintStyle = new GUIStyle(GUI.skin.label) { fontSize = 21, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            hintStyle.normal.textColor = Color.yellow;
            GUI.Label(new Rect(Screen.width / 2f - 350f, Screen.height - 75f, 700f, 40f), hint, hintStyle);
        }
    }

    void DrawWorldLabel(Vector3 worldPos, string text, Color col)
    {
        if (Camera.main == null) return;
        Vector3 sp = Camera.main.WorldToScreenPoint(worldPos);
        if (sp.z < 0f) return;
        GUIStyle s = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        s.normal.textColor = col;
        GUI.Label(new Rect(sp.x - 160f, Screen.height - sp.y - 15f, 320f, 30f), text, s);
    }
}

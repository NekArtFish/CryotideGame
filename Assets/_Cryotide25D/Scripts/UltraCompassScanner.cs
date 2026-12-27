using UnityEngine;

/// <summary>
/// Модуль «Ультра-компас» [TAB]: импульсное сканирование секторов с контрастным бейджем.
/// </summary>
public class UltraCompassScanner : MonoBehaviour
{
    public float scanDuration = 6f;
    public float scanCooldown = 10f;

    private float activeTimer, cooldownTimer;
    private Transform exitMain, exitAlt, supplyCrate;
    private AegisPatrolEnemy[] droids;

    void Start()
    {
        var e1 = GameObject.Find("Exit_Airlock_Main"); if (e1 != null) exitMain = e1.transform;
        var e2 = GameObject.Find("Exit_Submersible_Alt"); if (e2 != null) exitAlt = e2.transform;
        var loot = GameObject.Find("Aegis_Supply_Crate"); if (loot != null) supplyCrate = loot.transform;
        droids = FindObjectsByType<AegisPatrolEnemy>(FindObjectsSortMode.None);
    }

    void Update()
    {
        if (activeTimer > 0f) activeTimer -= Time.deltaTime;
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        if (0f >= cooldownTimer && Input.GetKeyDown(KeyCode.Tab))
        { activeTimer = scanDuration; cooldownTimer = scanCooldown; }
    }

    void OnGUI()
    {
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        Rect btn = new Rect(18, 94, 265, 30);
        GUI.color = activeTimer > 0f ? new Color(0.12f, 0.48f, 0.58f, 0.96f) : (0f >= cooldownTimer ? new Color(0.16f, 0.34f, 0.45f, 0.96f) : new Color(0.16f, 0.18f, 0.21f, 0.95f));
        GUI.DrawTexture(btn, Texture2D.whiteTexture);
        GUI.color = Color.white;

        string hint = activeTimer > 0f ? $"🧭 КОМПАС АКТИВЕН ({activeTimer:F1}с)" : (0f >= cooldownTimer ? "🧭 [TAB] ИМПУЛЬС УЛЬТРА-КОМПАСА" : $"🧭 ПЕРЕЗАРЯДКА КОМПАСА: {cooldownTimer:F0}с");
        GUI.Label(btn, hint, st);

        if (0f >= activeTimer || Camera.main == null) return;

        DrawMarker(exitMain, "🚪 ГЕРМОШЛЮЗ БАЗЫ", new Color(0.10f, 0.48f, 0.62f));
        DrawMarker(exitAlt, "🤿 БАТИСКАФ ЭВАКУАЦИИ", new Color(0.12f, 0.52f, 0.35f));
        if (supplyCrate != null && supplyCrate.gameObject.activeInHierarchy)
            DrawMarker(supplyCrate, "📦 ПРИПАСЫ ЭГИДЫ (+8.5 кг)", new Color(0.68f, 0.42f, 0.08f));

        if (droids != null)
            for (int i = 0; droids.Length > i; i++)
                if (droids[i] != null && droids[i].gameObject.activeInHierarchy)
                    DrawMarker(droids[i].transform, "⚠️ ПАТРУЛЬ ЭГИДЫ", new Color(0.68f, 0.16f, 0.12f));
    }

    private void DrawMarker(Transform target, string title, Color col)
    {
        if (target == null) return;
        float dist = Vector3.Distance(transform.position, target.position);
        Vector3 sp = Camera.main.WorldToScreenPoint(target.position + Vector3.up * 1.3f);
        if (0f > sp.z) return;

        Rect r = new Rect(Mathf.Clamp(sp.x - 95f, 15f, Screen.width - 205f), Mathf.Clamp(Screen.height - sp.y - 24f, 55f, Screen.height - 65f), 190, 38);
        GUI.color = new Color(col.r, col.g, col.b, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;
        GUI.Label(r, $"{title}\nДИСТАНЦИЯ: {dist:F0} м", st);
    }
}

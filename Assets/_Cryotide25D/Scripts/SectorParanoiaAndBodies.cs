using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Система стелс-последствий рейда: отключённые корпуса врагов, оттаскивание в тень [F] и перекличка по рации.
/// </summary>
public class SectorParanoiaAndBodies : MonoBehaviour
{
    public static SectorParanoiaAndBodies Instance { get; private set; }
    public static bool IsDraggingBody => Instance != null && Instance.draggedDroid != null;

    public int ParanoiaLevel { get; private set; }
    private readonly List<AegisPatrolEnemy> downedDroids = new List<AegisPatrolEnemy>();
    private AegisPatrolEnemy draggedDroid;
    private HeroLocomotion25D hero;

    private float radioCheckTimer = 22f;
    private string radioMessage = "";
    private float radioMsgTimer;

    void Awake() => Instance = this;
    void Start() => hero = FindFirstObjectByType<HeroLocomotion25D>();

    public void RegisterDownedDroid(AegisPatrolEnemy droid)
    {
        if (!downedDroids.Contains(droid)) downedDroids.Add(droid);
    }

    public bool HasExposedBodyNear(Vector3 scannerPos, float floorY, float maxRange)
    {
        for (int i = 0; downedDroids.Count > i; i++)
        {
            var d = downedDroids[i];
            if (d == null || d.transform.position.z > 0.65f) continue;
            if (1.5f > Mathf.Abs(d.transform.position.y - floorY) && maxRange >= Mathf.Abs(d.transform.position.x - scannerPos.x))
                return true;
        }
        return false;
    }

    private bool IsBodyReachableOnSameFloor(AegisPatrolEnemy d) =>
        d != null && 1.4f > Mathf.Abs(hero.transform.position.y - d.transform.position.y) &&
        1.5f > Mathf.Abs(hero.transform.position.x - d.transform.position.x);

    void Update()
    {
        if (hero == null) return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (draggedDroid != null) draggedDroid = null;
            else
            {
                for (int i = 0; downedDroids.Count > i; i++)
                    if (IsBodyReachableOnSameFloor(downedDroids[i])) { draggedDroid = downedDroids[i]; break; }
            }
        }

        if (draggedDroid != null)
        {
            Vector3 targetPos = hero.transform.position + new Vector3(-0.45f, 0.32f, 0.1f);
            draggedDroid.transform.position = Vector3.Lerp(draggedDroid.transform.position, targetPos, Time.deltaTime * 12f);
        }

        if (downedDroids.Count > 0)
        {
            radioCheckTimer -= Time.deltaTime;
            if (0f >= radioCheckTimer)
            {
                radioCheckTimer = 25f;
                ParanoiaLevel = Mathf.Min(3, ParanoiaLevel + 1);
                radioMessage = $"📻 РАЦИЯ ЭГИДЫ: Юнит не вышел на связь! Паранойя: {ParanoiaLevel}/3";
                radioMsgTimer = 4.5f;

                var activeDroids = FindObjectsByType<AegisPatrolEnemy>(FindObjectsSortMode.None);
                for (int i = 0; activeDroids.Length > i; i++)
                    if (activeDroids[i] != null && !activeDroids[i].IsDowned) activeDroids[i].BoostPatrolAlert(ParanoiaLevel);
            }
        }

        if (radioMsgTimer > 0f) radioMsgTimer -= Time.deltaTime;
    }

    void OnGUI()
    {
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        if (hero != null)
        {
            if (draggedDroid != null)
            {
                Rect r = new Rect(Screen.width * 0.5f - 260, Screen.height - 92, 520, 34);
                GUI.color = new Color(0.10f, 0.45f, 0.32f, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
                GUI.Label(r, "📦 ТАЩИТЕ КОРПУС В ТЕНЬ [W] (ПРЫЖКИ ЗАБЛОКИРОВАНЫ) | [F] ОТПУСТИТЬ", st);
            }
            else
            {
                for (int i = 0; downedDroids.Count > i; i++)
                {
                    if (IsBodyReachableOnSameFloor(downedDroids[i]))
                    {
                        Rect r = new Rect(Screen.width * 0.5f - 235, Screen.height - 92, 470, 34);
                        GUI.color = new Color(0.10f, 0.36f, 0.48f, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
                        GUI.Label(r, "[F] ОТТАЩИТЬ КОРПУС В ТЕНЬ (ЧТОБЫ НЕ ЗАМЕТИЛИ)", st);
                        break;
                    }
                }
            }
        }

        if (radioMsgTimer > 0f)
        {
            Rect rr = new Rect(Screen.width * 0.5f - 260, 54, 520, 32);
            GUI.color = new Color(0.75f, 0.30f, 0.05f, 0.96f); GUI.DrawTexture(rr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(rr, radioMessage, st);
        }
    }
}

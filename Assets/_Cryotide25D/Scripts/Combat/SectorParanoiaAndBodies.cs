using System.Collections.Generic;
using UnityEngine;
using Cryotide25D.Interaction;
using Cryotide25D.UI;

public class SectorParanoiaAndBodies : MonoBehaviour
{
    public static SectorParanoiaAndBodies Instance { get; private set; }
    public static bool IsDraggingBody => Instance != null && Instance.draggedDroid != null;

    public int ParanoiaLevel { get; private set; }
    private readonly List<AegisPatrolEnemy> downedDroids = new();
    private AegisPatrolEnemy draggedDroid;
    private HeroLocomotion25D hero;

    private float globalRollCallTimer = 65f;
    private string radioMessage = "";
    private float radioMsgTimer;
    private GUIStyle _hudStyle;

    void Awake() => Instance = this;
    void Start() => hero = FindFirstObjectByType<HeroLocomotion25D>();

    public void RegisterDownedDroid(AegisPatrolEnemy droid)
    {
        if (droid == null || downedDroids.Contains(droid)) return;
        downedDroids.Add(droid);
        var inter = droid.GetComponent<DownedDroidInteractable>() ?? droid.gameObject.AddComponent<DownedDroidInteractable>();
        inter.HasRecoverableArrow = true;
    }

    public bool HasExposedBodyNear(Vector3 scannerPos, float floorY, float maxRange)
    {
        for (int i = 0; i < downedDroids.Count; i++)
        {
            var d = downedDroids[i];
            if (d == null || d.transform.position.z > 0.65f) continue;
            if (1.5f > Mathf.Abs(d.transform.position.y - floorY) && maxRange >= Mathf.Abs(d.transform.position.x - scannerPos.x))
                return true;
        }
        return false;
    }

    private bool IsBodyReachable(AegisPatrolEnemy d) =>
        d != null && 1.4f > Mathf.Abs(hero.transform.position.y - d.transform.position.y) &&
        1.75f > Mathf.Abs(hero.transform.position.x - d.transform.position.x);

    void Update()
    {
        if (hero == null) return;
        if (radioMsgTimer > 0f) radioMsgTimer -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (draggedDroid != null) draggedDroid = null;
            else
                for (int i = 0; i < downedDroids.Count; i++)
                    if (IsBodyReachable(downedDroids[i])) { draggedDroid = downedDroids[i]; break; }
        }

        if (draggedDroid != null)
        {
            float behind = hero.transform.forward.x >= 0f ? -1f : 1f;
            Vector3 target = new(hero.transform.position.x + behind * 0.95f, hero.transform.position.y + 0.28f, hero.transform.position.z + 0.08f);
            draggedDroid.transform.position = Vector3.Lerp(draggedDroid.transform.position, target, Time.deltaTime * 10f);
        }

        UpdateGlobalRollCall();
    }

    private void UpdateGlobalRollCall()
    {
        if (downedDroids.Count == 0) return;
        globalRollCallTimer -= Time.deltaTime;
        bool rollCallNow = globalRollCallTimer <= 0f;
        if (rollCallNow) globalRollCallTimer = 65f;

        for (int i = 0; i < downedDroids.Count; i++)
        {
            var d = downedDroids[i];
            if (d == null) continue;
            var inter = d.GetComponent<DownedDroidInteractable>();
            if (inter == null || inter.RadioState == DroidRadioState.SpoofedLoop) continue;

            if (inter.JammedCycleTriggered)
            {
                inter.RepeatCheckTimer -= Time.deltaTime;
                if (inter.RepeatCheckTimer <= 0f) { inter.JammedCycleTriggered = false; RaiseParanoia("ПОВТОРНЫЙ ЗАПРОС ШТАБА ПРОВАЛЕН!"); }
            }
            else if (rollCallNow)
            {
                if (inter.RadioState == DroidRadioState.JammedOneCycle)
                {
                    inter.JammedCycleTriggered = true;
                    inter.RepeatCheckTimer = 60f;
                    ShowBanner("📡 ПОМЕХИ НА ЛИНИИ ЮНИТА: Повторный запрос штаба через 60 сек!");
                }
                else RaiseParanoia("Юнит не ответил на плановый опрос!");
            }
        }
    }

    private void RaiseParanoia(string reason)
    {
        ParanoiaLevel = Mathf.Min(3, ParanoiaLevel + 1);
        ShowBanner($"📻 РАЦИЯ ЭГИДЫ: {reason} Паранойя: {ParanoiaLevel}/3");
        foreach (var enemy in FindObjectsByType<AegisPatrolEnemy>(FindObjectsSortMode.None))
            if (enemy != null && !enemy.IsDowned) enemy.BoostPatrolAlert(ParanoiaLevel);
    }

    private void ShowBanner(string msg) { radioMessage = msg; radioMsgTimer = 4.5f; }

    void OnGUI()
    {
        _hudStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        _hudStyle.normal.textColor = Color.white;

        if (hero != null)
        {
            string opId = hero.gameObject.name.Contains("Kai") ? "Kai" : "Kira";
            if (draggedDroid != null)
                DownedDroidVisorUI.DrawForDroid(draggedDroid.GetComponent<DownedDroidInteractable>(), opId, true, true, () => draggedDroid = null, ShowBanner);
            else
            {
                for (int i = 0; i < downedDroids.Count; i++)
                    if (IsBodyReachable(downedDroids[i]))
                    {
                        var target = downedDroids[i];
                        DownedDroidVisorUI.DrawForDroid(target.GetComponent<DownedDroidInteractable>(), opId, true, false, () => draggedDroid = target, ShowBanner);
                        break;
                    }
            }
        }

        if (downedDroids.Count > 0)
        {
            Rect tr = new(Screen.width * 0.5f - 145f, 14f, 290f, 24f);
            GUI.color = new Color(0.05f, 0.08f, 0.12f, 0.92f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(tr, $"📡 ПЛАНОВЫЙ ОПРОС ЭГИДЫ: {Mathf.CeilToInt(globalRollCallTimer)} СЕК", _hudStyle);
        }

        if (radioMsgTimer > 0f)
        {
            Rect rr = new(Screen.width * 0.5f - 260f, 44f, 520f, 30f);
            GUI.color = new Color(0.75f, 0.30f, 0.05f, 0.96f); GUI.DrawTexture(rr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(rr, radioMessage, _hudStyle);
        }

        TwoPanelLootOverlay.DrawIfOpen();
    }


    

}

using UnityEngine;

/// <summary>
/// Модуль 2: Контроллер лука «Сизигия» [ЛКМ] — колчан гидро-стрел (5 шт.), отмена по [ПКМ] и контрастный HUD.
/// </summary>
[RequireComponent(typeof(BowAimVisualizer))]
public class SyzygyBowCombat : MonoBehaviour
{
    public Transform enemyTarget;
    public float maxChargeTime = 1.3f;
    public float slowMoScale = 0.25f;
    public int maxArrows = 5;

    public static int CurrentArrows { get; set; } = 5;
    public string LastShotMessage { get; private set; } = "";
    public float MessageTimer { get; private set; }

    private Camera cam;
    private BowAimVisualizer visualizer;
    private BowBallistics.TrajectoryResult lastTraj;
    private float chargeTimer;
    private bool isCharging;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticStateOnPlay()
    {
        CurrentArrows = 5;
        SyzygyArrowProjectile.SavedRaidArrows.Clear();
    }

    void Start()
    {
        maxChargeTime = SyzygyBowState.GetChargeTime();
        if (0 >= CurrentArrows) CurrentArrows = maxArrows;
        CurrentArrows = Mathf.Clamp(CurrentArrows, 0, maxArrows);
        cam = Camera.main;
        visualizer = GetComponent<BowAimVisualizer>();
    }

    public void NotifyArrowImpact(string msg) { LastShotMessage = msg; MessageTimer = 2.6f; }

    public bool TryPickUpArrow()
    {
        if (CurrentArrows >= maxArrows) { NotifyArrowImpact("⚠️ Колчан полон (5/5 гидро-стрел)!"); return false; }
        CurrentArrows++;
        NotifyArrowImpact($"💧 Гидро-стрела в колчане ({CurrentArrows}/{maxArrows})");
        return true;
    }

    void Update()
    {
        if (HackingTerminal.IsHackingNow || SectorB7InteractiveZones.IsLootWindowOpen || StormAndWeightSystem.IsInventoryOpen) return;

        if (Input.GetMouseButtonDown(0) && !SectorParanoiaAndBodies.IsDraggingBody)
        {
            if (0 >= CurrentArrows) { NotifyArrowImpact("⚠️ Колчан пуст (0/5)! Подберите стрелы [E]"); return; }
            isCharging = true; chargeTimer = 0f;
            Time.timeScale = slowMoScale; Time.fixedDeltaTime = 0.02f * Time.timeScale;
        }

        if (isCharging)
        {
            if (Input.GetMouseButtonDown(1)) { CancelAiming(); return; }
            chargeTimer = Mathf.Min(maxChargeTime, chargeTimer + Time.unscaledDeltaTime);
            float ratio = chargeTimer / maxChargeTime;
            UpdateAim(ratio);
            if (Input.GetMouseButtonUp(0)) { Fire(ratio); CancelAiming(); }
        }

        if (MessageTimer > 0f) MessageTimer -= Time.unscaledDeltaTime;
    }

    private void CancelAiming() { visualizer.HideAim(); isCharging = false; Time.timeScale = 1f; Time.fixedDeltaTime = 0.02f; }

    private void UpdateAim(float ratio)
    {
        if (cam == null) return;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.forward, new Vector3(0f, 0f, transform.position.z));
        Vector3 mouseW = plane.Raycast(ray, out float d) ? ray.GetPoint(d) : transform.position + Vector3.right * 5f;

        float face = (mouseW.x >= transform.position.x) ? 1f : -1f;
        transform.rotation = Quaternion.Euler(0f, face > 0f ? 90f : -90f, 0f);

        Vector3 origin = new Vector3(transform.position.x + 0.45f * face, transform.position.y + 1.15f, transform.position.z);
        lastTraj = BowBallistics.CalculateTrajectory(origin, mouseW, cam);
        visualizer.DrawAim(lastTraj.Points, lastTraj.PointCount, ratio, lastTraj.HasAnyTarget);
    }

    private void Fire(float ratio)
    {
        if (0 >= CurrentArrows) return;
        CurrentArrows--;
        bool syzygy = (ratio >= 0.85f) || lastTraj.HasAnyTarget;
        string msg = "";
        if (lastTraj.TargetDroid != null && !lastTraj.TargetDroid.IsDowned) msg = "⚡ ДРОИД ОБЕСТОЧЕН! Спрячьте корпус [F]!";
        else if (lastTraj.TargetCamera != null) msg = "📹 КАМЕРА РАЗБИТА!";
        else if (lastTraj.TargetTurret != null) msg = "⚡ ТУРЕЛЬ ВЫВЕДЕНА ИЗ СТРОЯ!";
        else if (lastTraj.TargetPipe != null) msg = "💧 ТРУБА ПРОБИТА — ПОЛ ЗАМКНУТ!";
        SyzygyArrowProjectile.Spawn(lastTraj, syzygy, this, msg);
    }

    void OnGUI()
    {
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = CurrentArrows > 0 ? new Color(0.28f, 0.96f, 1f) : new Color(1f, 0.38f, 0.38f);
        Rect r = new Rect(18, 134, 265, 28);
        GUI.color = new Color(0.08f, 0.11f, 0.15f, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
        GUI.Label(r, $"💧 ГИДРО-СТРЕЛЫ: {CurrentArrows} / {maxArrows}", st);

        if (MessageTimer > 0f && !string.IsNullOrEmpty(LastShotMessage) && cam != null)
        {
            Vector3 sp = cam.WorldToScreenPoint(transform.position + Vector3.up * 2.45f);
            if (sp.z > 0f)
            {
                Rect mr = new Rect(sp.x - 190f, Screen.height - sp.y - 16f, 380f, 28f);
                GUI.color = new Color(0.06f, 0.08f, 0.11f, 0.96f); GUI.DrawTexture(mr, Texture2D.whiteTexture); GUI.color = Color.white;
                st.normal.textColor = new Color(1f, 0.88f, 0.25f);
                GUI.Label(mr, LastShotMessage, st);
            }
        }
    }
}

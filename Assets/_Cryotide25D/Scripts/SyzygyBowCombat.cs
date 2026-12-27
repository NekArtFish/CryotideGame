using UnityEngine;

/// <summary>
/// Модуль 2: Контроллер лука «Сизигия» — прицеливание на [ПКМ] (или через переключатель в HUD) без конфликта с ходьбой ЛКМ.
/// </summary>
[RequireComponent(typeof(BowAimVisualizer))]
public class SyzygyBowCombat : MonoBehaviour
{
    public Transform enemyTarget;
    public float maxChargeTime = 1.3f;
    public float slowMoScale = 0.25f;
    public int maxArrows = 5;

    public static int CurrentArrows { get; set; } = 5;
    public static bool BowModeToggled { get; private set; }
    public string LastShotMessage { get; private set; } = "";
    public float MessageTimer { get; private set; }

    private Camera cam;
    private BowAimVisualizer visualizer;
    private BowBallistics.TrajectoryResult lastTraj;
    private float chargeTimer;
    private bool isCharging;
    private int activeMouseBtn = 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticStateOnPlay()
    {
        CurrentArrows = 5;
        BowModeToggled = false;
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

    void Update()
    {
        if (HackingTerminal.IsHackingNow || SectorB7InteractiveZones.IsLootWindowOpen || StormAndWeightSystem.IsInventoryOpen) return;

        if (Input.GetKeyDown(KeyCode.R)) BowModeToggled = !BowModeToggled;

        int aimBtn = BowModeToggled ? 0 : 1;
        int cancelBtn = BowModeToggled ? 1 : 0;

        if (!isCharging && Input.GetMouseButtonDown(aimBtn) && !SectorParanoiaAndBodies.IsDraggingBody)
        {
            // Игнорируем клик по самой кнопке HUD в левом верхнем углу
            if (aimBtn == 0 && 300f > Input.mousePosition.x && Input.mousePosition.y > Screen.height - 210f) return;
            if (0 >= CurrentArrows) { NotifyArrowImpact("⚠️ Колчан пуст (0/5)! Скрафтите стрелы на базе"); return; }
            isCharging = true; activeMouseBtn = aimBtn; chargeTimer = 0f;
            Time.timeScale = slowMoScale; Time.fixedDeltaTime = 0.02f * Time.timeScale;
        }

        if (isCharging)
        {
            if (Input.GetMouseButtonDown(cancelBtn) || Input.GetKeyDown(KeyCode.Escape)) { CancelAiming(); return; }
            chargeTimer = Mathf.Min(maxChargeTime, chargeTimer + Time.unscaledDeltaTime);
            float ratio = chargeTimer / maxChargeTime;
            UpdateAim(ratio);
            if (Input.GetMouseButtonUp(activeMouseBtn)) { Fire(ratio); CancelAiming(); }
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
        GUI.color = BowModeToggled ? new Color(0.55f, 0.24f, 0.06f, 0.98f) : new Color(0.08f, 0.11f, 0.15f, 0.96f);
        GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
        string modeTag = BowModeToggled ? "🏹 ЛУК [ЛКМ] (ВКЛ)" : $"💧 СТРЕЛЫ: {CurrentArrows}/{maxArrows} [ПКМ]";
        if (GUI.Button(r, modeTag, st)) BowModeToggled = !BowModeToggled;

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

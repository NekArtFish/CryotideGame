using UnityEngine;

/// <summary>
/// Модуль 2: Контроллер лука «Сизигия» — прицеливание на [ПКМ] (или HUD), 3D-оптика «Таласса» и 3 типа наконечников [1/2/3].
/// </summary>
[RequireComponent(typeof(BowAimVisualizer))]
public class SyzygyBowCombat : MonoBehaviour
{
    public Transform enemyTarget;
    public float maxChargeTime = 1.65f;
    public float slowMoScale = 0.25f;
    public int maxArrows = 5;

    public static int CurrentArrows { get; set; } = 5;
    public static bool BowModeToggled { get; private set; }
    public static bool IsAimingNow { get; private set; }
    public static Vector3 AimDirection { get; private set; } = Vector3.right;

    public string LastShotMessage { get; private set; } = "";
    public float MessageTimer { get; private set; }

    private Camera cam;
    private BowAimVisualizer visualizer;
    private ThalassaBowOpticsModule optics;
    private BowBallistics.TrajectoryResult lastTraj;
    private float chargeTimer;
    private bool isCharging;
    private int activeMouseBtn = 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticStateOnPlay()
    {
        CurrentArrows = 5;
        BowModeToggled = false;
        IsAimingNow = false;
        AimDirection = Vector3.right;
        SyzygyArrowProjectile.SavedRaidArrows.Clear();
    }

    void Start()
    {
        maxChargeTime = Mathf.Max(1.65f, SyzygyBowState.GetChargeTime());
        if (0 >= CurrentArrows) CurrentArrows = maxArrows;
        CurrentArrows = Mathf.Clamp(CurrentArrows, 0, maxArrows);
        cam = Camera.main;
        visualizer = GetComponent<BowAimVisualizer>();
        optics = GetComponent<ThalassaBowOpticsModule>() ?? gameObject.AddComponent<ThalassaBowOpticsModule>();
        IsAimingNow = false;
    }

    public void NotifyArrowImpact(string msg) { LastShotMessage = msg; MessageTimer = 2.6f; }

    void Update()
    {
        if (HackingTerminal.IsHackingNow || SectorB7InteractiveZones.IsLootWindowOpen || StormAndWeightSystem.IsInventoryOpen) return;

        if (Input.GetKeyDown(KeyCode.R)) BowModeToggled = !BowModeToggled;
        if (Input.GetKeyDown(KeyCode.Alpha1)) SyzygyArrowTypes.Select(SyzygyArrowTypes.ArrowKind.Hydro);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SyzygyArrowTypes.Select(SyzygyArrowTypes.ArrowKind.Emp);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SyzygyArrowTypes.Select(SyzygyArrowTypes.ArrowKind.Grapple);

        int aimBtn = BowModeToggled ? 0 : 1;
        int cancelBtn = BowModeToggled ? 1 : 0;

        if (!isCharging && Input.GetMouseButtonDown(aimBtn) && !SectorParanoiaAndBodies.IsDraggingBody)
        {
            if (aimBtn == 0 && 300f > Input.mousePosition.x && Input.mousePosition.y > Screen.height - 245f) return;
            if (!CanFireCurrentKind()) return;
            isCharging = true;
            IsAimingNow = true;
            activeMouseBtn = aimBtn;
            chargeTimer = 0f;
            Time.timeScale = slowMoScale;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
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

    private bool CanFireCurrentKind()
    {
        if (0 >= CurrentArrows) { NotifyArrowImpact("⚠️ Колчан пуст (0/5)! Скрафтите стрелы на базе"); return false; }
        if (SyzygyArrowTypes.CurrentKind == SyzygyArrowTypes.ArrowKind.Emp && 0 >= SyzygyArrowTypes.EmpCharges)
        { NotifyArrowImpact("⚠️ Нет ЭМИ-зарядов! Скрафтите на верстаке базы"); return false; }
        if (SyzygyArrowTypes.CurrentKind == SyzygyArrowTypes.ArrowKind.Grapple && 0 >= SyzygyArrowTypes.GrappleSpools)
        { NotifyArrowImpact("⚠️ Нет Гарпун-катушек! Скрафтите на верстаке базы"); return false; }
        return true;
    }

    private void CancelAiming()
    {
        visualizer.HideAim();
        if (optics != null) optics.HideOptics();
        isCharging = false;
        IsAimingNow = false;
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
    }
    private void UpdateAim(float ratio)
    {
        if (cam == null) return;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.forward, new Vector3(0f, 0f, transform.position.z));
        Vector3 mouseW = plane.Raycast(ray, out float d) ? ray.GetPoint(d) : transform.position + Vector3.right * 5f;

        float face = (mouseW.x >= transform.position.x) ? 1f : -1f;
        transform.rotation = Quaternion.Euler(0f, face > 0f ? 90f : -90f, 0f);

        Vector3 origin = new Vector3(transform.position.x + 0.45f * face, transform.position.y + 1.15f, transform.position.z);
        Vector3 rawDir = mouseW - origin;
        if (rawDir.sqrMagnitude > 0.001f) AimDirection = rawDir.normalized;

        lastTraj = BowBallistics.CalculateTrajectory(origin, mouseW, cam);
        visualizer.DrawAim(lastTraj.Points, lastTraj.PointCount, ratio, lastTraj.HasAnyTarget);
        if (optics != null) optics.UpdateOptics(origin, mouseW, ratio);
    }

    private void Fire(float ratio)
    {
        if (!CanFireCurrentKind()) return;
        CurrentArrows--;
        var kind = SyzygyArrowTypes.CurrentKind;
        if (kind == SyzygyArrowTypes.ArrowKind.Emp) SyzygyArrowTypes.EmpCharges--;
        else if (kind == SyzygyArrowTypes.ArrowKind.Grapple) SyzygyArrowTypes.GrappleSpools--;

        bool syzygy = (ratio >= 0.85f) || lastTraj.HasAnyTarget;
        string msg = "";
        if (kind == SyzygyArrowTypes.ArrowKind.Hydro)
        {
            if (lastTraj.TargetDroid != null && !lastTraj.TargetDroid.IsDowned) msg = "⚡ ДРОИД ОБЕСТОЧЕН! Спрячьте корпус [F]!";
            else if (lastTraj.TargetCamera != null) msg = "📹 КАМЕРА РАЗБИТА!";
            else if (lastTraj.TargetTurret != null) msg = "⚡ ТУРЕЛЬ ВЫВЕДЕНА ИЗ СТРОЯ!";
            else if (lastTraj.TargetPipe != null) msg = "💧 ТРУБА ПРОБИТА — ПОЛ ЗАМКНУТ!";
        }
        SyzygyArrowProjectile.Spawn(lastTraj, syzygy, this, msg, kind);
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

        GUIStyle tabSt = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        string[] names = { "[1] 💧 ГИДРО", $"[2] ⚡ ЭМИ ({SyzygyArrowTypes.EmpCharges})", $"[3] 🪝 ТРОС ({SyzygyArrowTypes.GrappleSpools})" };
        float tw = 86f;
        for (int i = 0; 3 > i; i++)
        {
            bool sel = ((int)SyzygyArrowTypes.CurrentKind == i);
            Rect tr = new Rect(18 + i * (tw + 3.5f), 166, tw, 24);
            GUI.color = sel ? new Color(0.16f, 0.55f, 0.78f, 0.98f) : new Color(0.08f, 0.11f, 0.15f, 0.94f);
            GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            tabSt.normal.textColor = sel ? Color.white : new Color(0.75f, 0.88f, 0.95f);
            if (GUI.Button(tr, names[i], tabSt)) SyzygyArrowTypes.Select((SyzygyArrowTypes.ArrowKind)i);
        }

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

using UnityEngine;

/// <summary>
/// Модуль навигации одной мышкой (Point & Click в стиле TWoM): защита от кликов сквозь все окна и HUD.
/// </summary>
public class PointAndClickNavigator : MonoBehaviour
{
    public bool HasMoveTarget { get; private set; }
    public Vector3 MoveTarget { get; private set; }
    public bool WantSprint { get; private set; }
    public bool WantBackLaneCrouch { get; private set; }
    public Transform AutoInteractTarget { get; private set; }

    private float mouseDownTime;
    private Vector2 mouseDownPos;
    private float lastClickTime;
    private GameObject ringMarker;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoAttach()
    {
        var shelterHero = Object.FindFirstObjectByType<ShelterPlayerMover>();
        if (shelterHero != null && shelterHero.GetComponent<PointAndClickNavigator>() == null)
            shelterHero.gameObject.AddComponent<PointAndClickNavigator>();

        var raidHero = Object.FindFirstObjectByType<HeroLocomotion25D>();
        if (raidHero != null && raidHero.GetComponent<PointAndClickNavigator>() == null)
            raidHero.gameObject.AddComponent<PointAndClickNavigator>();
    }

    void Start()
    {
        ringMarker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ringMarker.name = "MouseMove_TargetMarker";
        Destroy(ringMarker.GetComponent<Collider>());
        ringMarker.transform.localScale = new Vector3(0.45f, 0.015f, 0.45f);
        ringMarker.GetComponent<Renderer>().material = new Material(Shader.Find("Sprites/Default")) { color = new Color(0.20f, 0.92f, 1f, 0.85f) };
        ringMarker.SetActive(false);
    }

    public void CancelNavigation()
    {
        HasMoveTarget = false;
        WantSprint = false;
        WantBackLaneCrouch = false;
        AutoInteractTarget = null;
        if (ringMarker != null) ringMarker.SetActive(false);
    }

    void Update()
    {
        if (ShelterChestStation.IsOpen || ShelterInteractable.IsReadingArchive ||
            WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen ||
            HackingTerminal.IsHackingNow || SectorB7InteractiveZones.IsLootWindowOpen || StormAndWeightSystem.IsInventoryOpen)
        { CancelNavigation(); return; }

        if (SyzygyBowCombat.BowModeToggled) { CancelNavigation(); return; }

        if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f)
        { CancelNavigation(); return; }

        if (Input.GetMouseButtonDown(0))
        {
            mouseDownTime = Time.unscaledTime;
            mouseDownPos = Input.mousePosition;
        }
        if (Input.GetMouseButtonUp(0) && Camera.main != null)
        {
            Vector2 mp = Input.mousePosition;
            if (mp.y > Screen.height - 110f) return;
            if (mp.x > Screen.width - 380f && mp.y > Screen.height - 275f) return;
            if (540f > mp.x && 95f > mp.y) return;

            float holdTime = Time.unscaledTime - mouseDownTime;
            float dragDist = Vector2.Distance(mouseDownPos, mp);
            if (0.25f >= holdTime && 15f >= dragDist)
            {
                bool isDoubleClick = (0.34f >= Time.unscaledTime - lastClickTime);
                lastClickTime = Time.unscaledTime;
                ProcessClick(isDoubleClick);
            }
        }

        if (ringMarker != null && ringMarker.activeSelf)
        {
            float pulse = 0.42f + Mathf.Sin(Time.time * 8f) * 0.06f;
            ringMarker.transform.localScale = new Vector3(pulse, 0.015f, pulse);
        }
    }

    private void ProcessClick(bool doubleClick)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 60f))
        {
            Transform t = hit.transform;
            AutoInteractTarget = null;
            WantBackLaneCrouch = false;

            if (t.GetComponent<ShelterInteractable>() != null || t.GetComponent<ShelterChestStation>() != null || t.GetComponent<WorkbenchCore>() != null)
            {
                AutoInteractTarget = t;
                SetTarget(new Vector3(t.position.x, t.position.y, transform.position.z), doubleClick);
                return;
            }

            if (t.name.Contains("MedCabinet") || t.name.Contains("BowPartsCache") || t.name.Contains("Aegis_Supply_Crate") || t.name.Contains("Bulkhead"))
            {
                AutoInteractTarget = t;
                WantBackLaneCrouch = t.position.z > 0.4f;
                SetTarget(new Vector3(t.position.x, t.position.y, t.position.z), doubleClick);
                return;
            }

            if (t.name.Contains("Floor") || t.name.Contains("Stairs") || t.name.Contains("Cover"))
            {
                Vector3 pt = hit.point;
                if (t.name.Contains("Cover")) pt.y += 0.6f;
                WantBackLaneCrouch = pt.z > 0.25f;
                SetTarget(pt, doubleClick);
                return;
            }
        }

        Plane p = new Plane(Vector3.forward, new Vector3(0f, 0f, transform.position.z));
        if (p.Raycast(ray, out float dist))
        {
            AutoInteractTarget = null;
            WantBackLaneCrouch = false;
            SetTarget(ray.GetPoint(dist), doubleClick);
        }
    }

    private void SetTarget(Vector3 worldPt, bool sprint)
    {
        MoveTarget = worldPt;
        HasMoveTarget = true;
        WantSprint = sprint;
        if (ringMarker != null)
        {
            ringMarker.SetActive(true);
            ringMarker.transform.position = new Vector3(worldPt.x, worldPt.y + 0.03f, worldPt.z);
        }
    }
}

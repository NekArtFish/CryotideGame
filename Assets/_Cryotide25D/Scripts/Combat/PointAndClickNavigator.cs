using UnityEngine;

/// <summary>
/// Навигатор по клику мышкой для базы (проекция на 5 ярусов с выбором глубины Z) и рейдов.
/// </summary>
public class PointAndClickNavigator : MonoBehaviour
{
    public bool HasMoveTarget { get; private set; }
    public Vector3 MoveTarget { get; private set; }
    public bool WantSprint { get; private set; }
    public bool WantBackLaneCrouch { get; private set; }
    public Transform AutoInteractTarget { get; private set; }

    private float lastClickTime;
    private bool isShelter;
    private static readonly Plane BasePlane = new Plane(Vector3.forward, Vector3.zero);

    void Start()
    {
        isShelter = FindFirstObjectByType<ShelterComplexExpander>() != null;
    }

    public void CancelNavigation()
    {
        HasMoveTarget = false;
        AutoInteractTarget = null;
        WantBackLaneCrouch = false;
    }

    void Update()
    {
        bool anyUiOpen = ShelterInteractable.IsReadingArchive || ShelterChestStation.IsOpen ||
    WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen || DevCheatOverlay.IsOpen ||
    SectorZeroBreachModule.IsMenuOpen || BlueprintGridAndSolarisModule.GridOpen ||
    BlueprintGridAndSolarisModule.SolarisOpen || FrostpunkReconModule.ReconWindowOpen ||
    JanusTacticalUI.IsOpen || TwoPanelLootOverlay.IsOpen;

        if (anyUiOpen) { CancelNavigation(); return; }
        if (CryotideVisorIcon.IsPointerOverVisor) return;


        if (Input.GetMouseButtonDown(0) && Camera.main != null)
        {
            Vector3 mp = Input.mousePosition;
            if (mp.y > Screen.height - 80f || 88f > mp.y || (370f > mp.x && 215f > mp.y)) return;

            Ray ray = Camera.main.ScreenPointToRay(mp);

            if (isShelter)
            {
                WantSprint = (0.32f > Time.unscaledTime - lastClickTime);
                lastClickTime = Time.unscaledTime;

                if (Physics.Raycast(ray, out RaycastHit hit, 120f))
                {
                    var chest = hit.collider.GetComponentInParent<ShelterChestStation>();
                    var janus = hit.collider.GetComponentInParent<JanusTacticalUI>();
                    var fieldUnit = hit.collider.GetComponentInParent<JanusFieldUnitModule>();
                    if (chest != null || janus != null || fieldUnit != null)
                    {
                        AutoInteractTarget = chest != null ? chest.transform : (janus != null ? janus.transform : hit.transform);
                        float stFloorY = Mathf.Floor((AutoInteractTarget.position.y + 0.5f) / 4.0f) * 4.0f;
                        MoveTarget = new Vector3(AutoInteractTarget.position.x, stFloorY, Mathf.Clamp(AutoInteractTarget.position.z - 0.55f, -0.75f, 0.65f));
                        WantBackLaneCrouch = MoveTarget.z > 0.45f;
                        HasMoveTarget = true;
                        return;
                    }
                }

                if (BasePlane.Raycast(ray, out float enter))
                {
                    Vector3 pt = ray.GetPoint(enter);
                    float clampedY = Mathf.Clamp(pt.y, -12.0f, 7.95f);
                    float floorY = Mathf.Floor(clampedY / 4.0f) * 4.0f;
                    float localH = Mathf.Repeat(clampedY, 4.0f) / 4.0f;

                    float minX = floorY > -2.0f ? -15.3f : -18.8f;
                    float targetX = Mathf.Clamp(pt.x, minX, 15.3f);
                    float targetZ = Mathf.Lerp(-0.65f, 0.75f, localH);

                    AutoInteractTarget = null;
                    MoveTarget = new Vector3(targetX, floorY, targetZ);
                    WantBackLaneCrouch = targetZ > 0.45f;
                    HasMoveTarget = true;
                }
            }
            else if (Physics.Raycast(ray, out RaycastHit raidHit, 120f))
            {
                WantSprint = (0.32f > Time.unscaledTime - lastClickTime);
                lastClickTime = Time.unscaledTime;
                AutoInteractTarget = null;
                MoveTarget = raidHit.point;
                WantBackLaneCrouch = raidHit.point.z > 0.45f;
                HasMoveTarget = true;
            }
        }
    }
}

using UnityEngine;

/// <summary>
/// Навигатор по клику мышкой для базы и рейдов: блокирует клики сквозь открытые окна интерфейса.
/// </summary>
public class PointAndClickNavigator : MonoBehaviour
{
    public bool HasMoveTarget { get; private set; }
    public Vector3 MoveTarget { get; private set; }
    public bool WantSprint { get; private set; }
    public bool WantBackLaneCrouch { get; private set; }
    public Transform AutoInteractTarget { get; private set; }

    private float lastClickTime;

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
            BlueprintGridAndSolarisModule.SolarisOpen || FrostpunkReconModule.ReconWindowOpen;

        if (anyUiOpen) { CancelNavigation(); return; }

        if (Input.GetMouseButtonDown(0) && Camera.main != null)
        {
            if (Input.mousePosition.y > Screen.height - 80f || 145f > Input.mousePosition.y) return;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 120f))
            {
                WantSprint = (0.32f > Time.unscaledTime - lastClickTime);
                lastClickTime = Time.unscaledTime;

                var chest = hit.collider.GetComponentInParent<ShelterChestStation>();
                var janus = hit.collider.GetComponentInParent<JanusTacticalUI>();
                AutoInteractTarget = chest != null ? chest.transform : (janus != null ? janus.transform : null);

                MoveTarget = hit.point;
                WantBackLaneCrouch = hit.point.z > 0.45f;
                HasMoveTarget = true;
            }
        }
    }
}

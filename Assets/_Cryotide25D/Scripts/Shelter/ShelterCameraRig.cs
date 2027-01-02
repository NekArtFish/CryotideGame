using UnityEngine;

/// <summary>
/// Тактическая 2.5D-камера базы: плавный логарифмический зум от лица бойца (-1.15) до панорамы всего комплекса (-85.0),
/// свободный обзор зажатой ПКМ и автовозврат фокуса на бойца при движении с клавиатуры.
/// </summary>
public class ShelterCameraRig : MonoBehaviour
{
    public Transform target;
    public float cameraDistanceZ = -15.5f;
    public float minDistanceZ = -1.15f;
    public float maxDistanceZ = -85.0f;
    public float baseHeightY = 1.85f;
    public float headHeightY = 1.56f;
    public float followSmooth = 8.5f;
    public float zoomSmooth = 8.0f;

    private float targetDistanceZ;
    private bool focusTable;
    private Vector3 tableCamPos;
    private Vector3 tableLookAt;
    private Vector2 panOffset;
    private Vector3 lastMousePos;
    private bool isDraggingRmb;

    void Start()
    {
        minDistanceZ = -1.15f;
        maxDistanceZ = -85.0f;
        targetDistanceZ = Mathf.Clamp(cameraDistanceZ, maxDistanceZ, minDistanceZ);
        if (target == null)
        {
            var mover = FindFirstObjectByType<ShelterPlayerMover>();
            if (mover != null) target = mover.transform;
        }
    }

    public void FocusOnTable(Vector3 camPos, Vector3 lookAt) { focusTable = true; tableCamPos = camPos; tableLookAt = lookAt; }
    public void ClearTableFocus() => focusTable = false;
    void LateUpdate()
    {
        if (focusTable)
        {
            transform.position = Vector3.Lerp(transform.position, tableCamPos, Time.unscaledDeltaTime * zoomSmooth);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(tableLookAt - transform.position), Time.unscaledDeltaTime * zoomSmooth);
            return;
        }

        if (target == null)
        {
            var mover = FindFirstObjectByType<ShelterPlayerMover>();
            if (mover != null) target = mover.transform;
            if (target == null) return;
        }

        bool uiBlocking = ShelterChestStation.IsOpen || WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen || JanusTacticalUI.IsOpen;

        float scroll = uiBlocking ? 0f : Input.GetAxis("Mouse ScrollWheel");
        if (!uiBlocking && (Input.GetKey(KeyCode.Equals) || Input.GetKey(KeyCode.KeypadPlus))) scroll += Time.deltaTime * 0.75f;
        if (!uiBlocking && (Input.GetKey(KeyCode.Minus) || Input.GetKey(KeyCode.KeypadMinus))) scroll -= Time.deltaTime * 0.75f;
        if (Mathf.Abs(scroll) > 0.0005f)
            targetDistanceZ = Mathf.Clamp(targetDistanceZ * Mathf.Pow(0.38f, scroll), maxDistanceZ, minDistanceZ);

        // При движении с клавиатуры (A/D или стрелки влево/вправо) возвращаем камеру к бойцу
        float moveKey = uiBlocking ? 0f : Input.GetAxisRaw("Horizontal");
        if (Mathf.Abs(moveKey) > 0.1f)
        {
            panOffset = Vector2.Lerp(panOffset, Vector2.zero, Time.deltaTime * 7.5f);
            if (targetDistanceZ < -26.0f)
                targetDistanceZ = Mathf.Lerp(targetDistanceZ, -16.5f, Time.deltaTime * 4.5f);
        }
        else if (!uiBlocking && Input.GetKeyDown(KeyCode.C))
        {
            panOffset = Vector2.zero;
        }

        cameraDistanceZ = Mathf.Lerp(cameraDistanceZ, targetDistanceZ, Time.deltaTime * zoomSmooth);

        if (Input.GetMouseButtonDown(1) && !uiBlocking) { isDraggingRmb = true; lastMousePos = Input.mousePosition; }
        if (Input.GetMouseButtonUp(1)) isDraggingRmb = false;
        if (isDraggingRmb && Input.GetMouseButton(1))
        {
            Vector3 delta = Input.mousePosition - lastMousePos;
            lastMousePos = Input.mousePosition;
            float dragScale = Mathf.Abs(cameraDistanceZ) * 0.00145f;
            panOffset -= new Vector2(delta.x * dragScale, delta.y * dragScale);
        }

        panOffset.x = Mathf.Clamp(panOffset.x, -34f, 34f);
        panOffset.y = Mathf.Clamp(panOffset.y, -28f, 28f);

        float closeT = Mathf.InverseLerp(-4.5f, minDistanceZ, cameraDistanceZ);
        float farT = Mathf.InverseLerp(-28.0f, maxDistanceZ, cameraDistanceZ);
        float focusY = Mathf.Lerp(baseHeightY, headHeightY, closeT);

        float heroX = Mathf.Clamp(target.position.x + panOffset.x, -22.0f, 18.0f);
        float heroY = Mathf.Clamp(target.position.y + focusY + panOffset.y, -13.0f, 9.0f);
        float cx = Mathf.Lerp(heroX, -1.8f + panOffset.x * 0.6f, farT);
        float cy = Mathf.Lerp(heroY, -1.8f + panOffset.y * 0.6f, farT);

        transform.position = Vector3.Lerp(transform.position, new Vector3(cx, cy, cameraDistanceZ), Time.deltaTime * followSmooth);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(Mathf.Lerp(2.0f, 0f, closeT), 0f, 0f), Time.deltaTime * followSmooth);
    }
}

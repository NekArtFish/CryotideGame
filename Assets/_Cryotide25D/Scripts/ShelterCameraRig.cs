using UnityEngine;

/// <summary>
/// Тактическая 2.5D-камера базы: перетаскивание зажатой ПКМ (Right Mouse Drag) и точечный зум колёсиком.
/// </summary>
public class ShelterCameraRig : MonoBehaviour
{
    public Transform target;
    public float cameraDistanceZ = -15.5f;
    public float baseHeightY = 1.95f;
    public float followSmooth = 7.5f;
    public float zoomSmooth = 5.5f;

    private bool focusTable;
    private Vector3 tableCamPos;
    private Vector3 tableLookAt;
    private Vector2 panOffset;
    private Vector3 lastMousePos;
    private bool isDraggingRmb;

    void Start()
    {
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

        // 1. Зум колёсиком мыши
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
            cameraDistanceZ = Mathf.Clamp(cameraDistanceZ + scroll * 16f, -36.5f, -5.5f);

        // 2. Перетаскивание камеры зажатой ПКМ (потянул вниз — камера поехала вверх!)
        if (Input.GetMouseButtonDown(1)) { isDraggingRmb = true; lastMousePos = Input.mousePosition; }
        if (Input.GetMouseButtonUp(1)) isDraggingRmb = false;
        if (isDraggingRmb && Input.GetMouseButton(1))
        {
            Vector3 delta = Input.mousePosition - lastMousePos;
            lastMousePos = Input.mousePosition;
            float dragScale = Mathf.Abs(cameraDistanceZ) * 0.00145f;
            panOffset -= new Vector2(delta.x * dragScale, delta.y * dragScale);
        }

        // Мягкий возврат к герою только при движении клавиатурой WASD (клики мышкой не сбрасывают обзор ПКМ!)
        if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f)
            panOffset = Vector2.Lerp(panOffset, Vector2.zero, Time.deltaTime * 4f);

        panOffset.x = Mathf.Clamp(panOffset.x, -18f, 18f);
        panOffset.y = Mathf.Clamp(panOffset.y, -15f, 15f);

        float cx = Mathf.Clamp(target.position.x + panOffset.x, -16.5f, 14.0f);
        float cy = Mathf.Clamp(target.position.y + baseHeightY + panOffset.y, -10.8f, 6.2f);
        transform.position = Vector3.Lerp(transform.position, new Vector3(cx, cy, cameraDistanceZ), Time.deltaTime * followSmooth);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(2.0f, 0f, 0f), Time.deltaTime * followSmooth);
    }
}

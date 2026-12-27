using UnityEngine;

/// <summary>
/// Модуль камеры базы: общий план станции + кинематографический наезд из-за плеча на тактический стол «Янус».
/// </summary>
public class ShelterCameraRig : MonoBehaviour
{
    public Transform target;
    public float followSpeed = 5f;
    public float baseHeightY = 2.6f;
    public float cameraDistanceZ = -20.37f;

    private bool isTableFocused;
    private Vector3 tableCamPos;
    private Vector3 tableLookAt;

    void Start()
    {
        if (target == null)
        {
            var mover = FindFirstObjectByType<ShelterPlayerMover>();
            if (mover != null) target = mover.transform;
        }
    }

    public void FocusOnTable(Vector3 camPos, Vector3 lookAt)
    {
        isTableFocused = true;
        tableCamPos = camPos;
        tableLookAt = lookAt;
    }

    public void ClearTableFocus()
    {
        isTableFocused = false;
    }

    void LateUpdate()
    {
        if (isTableFocused)
        {
            transform.position = Vector3.Lerp(transform.position, tableCamPos, Time.unscaledDeltaTime * 5.5f);
            Quaternion targetRot = Quaternion.LookRotation(tableLookAt - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.unscaledDeltaTime * 5.5f);
            return;
        }

        if (target == null) return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
            cameraDistanceZ = Mathf.Clamp(cameraDistanceZ + scroll * 10f, -22f, -8f);

        float followWeight = Mathf.InverseLerp(-20.37f, -8f, cameraDistanceZ);
        float targetX = Mathf.Lerp(target.position.x * 0.25f, target.position.x * 0.85f, followWeight);
        float targetY = Mathf.Lerp(baseHeightY, target.position.y + 1.2f, followWeight);

        Vector3 goal = new Vector3(targetX, targetY, cameraDistanceZ);
        transform.position = Vector3.Lerp(transform.position, goal, Time.deltaTime * followSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.identity, Time.deltaTime * 6f);
    }
}

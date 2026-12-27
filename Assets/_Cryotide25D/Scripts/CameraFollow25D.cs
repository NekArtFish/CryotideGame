using UnityEngine;

/// <summary>
/// Модуль 3: Кинематографическая 2.5D-камера с обзором двух этажей сразу и плавным смещением на ПКМ.
/// </summary>
public class CameraFollow25D : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 6.0f;
    public Vector3 baseOffset = new Vector3(2.4f, 3.6f, -15.5f);
    public float zoomMin = -20f;
    public float zoomMax = -8.5f;

    private float lookAheadX;
    private float lookAheadY;

    void Start()
    {
        if (target == null)
        {
            var hero = FindFirstObjectByType<HeroLocomotion25D>();
            if (hero != null) target = hero.transform;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
            baseOffset.z = Mathf.Clamp(baseOffset.z + scroll * 6.0f, zoomMin, zoomMax);

        if (Input.GetMouseButton(1))
        {
            lookAheadX = Mathf.Clamp(lookAheadX + Input.GetAxis("Mouse X") * 0.65f, -8.0f, 10.0f);
            lookAheadY = Mathf.Clamp(lookAheadY + Input.GetAxis("Mouse Y") * 0.55f, -4.0f, 5.5f);
        }
        else if (!Input.GetMouseButton(0))
        {
            // При отпускании ПКМ возвращается очень плавно и медленно, а при прицеливании [ЛКМ] — замирает!
            lookAheadX = Mathf.Lerp(lookAheadX, 0f, Time.unscaledDeltaTime * 0.85f);
            lookAheadY = Mathf.Lerp(lookAheadY, 0f, Time.unscaledDeltaTime * 0.85f);
        }

        Vector3 goal = new Vector3(target.position.x + baseOffset.x + lookAheadX, target.position.y + baseOffset.y + lookAheadY, baseOffset.z);
        transform.position = Vector3.Lerp(transform.position, goal, Time.unscaledDeltaTime * smoothSpeed);
        transform.rotation = Quaternion.Euler(3.5f, 0f, 0f);
    }
}

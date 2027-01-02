using UnityEngine;

public class CameraFollow25D : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 6.5f;
    public Vector3 baseOffset = new Vector3(1.8f, 3.8f, -18.5f);
    public float zoomMin = -24.0f;
    public float zoomMax = -11.0f;

    public static bool IsFocusBreathActive { get; private set; }

    private float lookAheadX;
    private float lookAheadY;
    private float aimZoomOffset;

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

        if (SyzygyBowCombat.IsAimingNow)
        {
            Vector3 dir = SyzygyBowCombat.AimDirection;
            float facingSign = dir.x >= 0f ? 1f : -1f;
            IsFocusBreathActive = Input.GetKey(KeyCode.LeftShift);

            // Жёсткий якорь: герой всегда остаётся в трети экрана, камера не бегает за курсором
            float anchorX = facingSign * (IsFocusBreathActive ? 4.2f : 2.6f) - baseOffset.x;
            float desiredY = Mathf.Clamp(dir.y * 0.9f, -0.6f, 1.1f);

            Vector3 eye = new Vector3(target.position.x, target.position.y + 1.45f, target.position.z);
            Vector3 rayDir = new Vector3(anchorX + baseOffset.x, desiredY, 0f);
            if (rayDir.sqrMagnitude > 0.01f && Physics.Raycast(eye, rayDir.normalized, out RaycastHit hit, rayDir.magnitude))
            {
                if (hit.collider != null && hit.collider.transform.root != target.root &&
                    hit.collider.GetComponentInParent<AegisPatrolEnemy>() == null)
                {
                    float allowed = Mathf.Max(0f, hit.distance - 1.2f);
                    anchorX = rayDir.normalized.x * allowed - baseOffset.x;
                }
            }

            lookAheadX = Mathf.Lerp(lookAheadX, anchorX, Time.unscaledDeltaTime * 5.0f);
            lookAheadY = Mathf.Lerp(lookAheadY, desiredY, Time.unscaledDeltaTime * 4.0f);
            aimZoomOffset = Mathf.Lerp(aimZoomOffset, IsFocusBreathActive ? -2.4f : -1.4f, Time.unscaledDeltaTime * 4.0f);

            float targetScale = IsFocusBreathActive ? 0.72f : 1f;
            Time.timeScale = Mathf.Lerp(Time.timeScale, targetScale, Time.unscaledDeltaTime * 8f);
        }
        else
        {
            IsFocusBreathActive = false;
            if (Time.timeScale < 0.99f)
                Time.timeScale = Mathf.Lerp(Time.timeScale, 1f, Time.unscaledDeltaTime * 10f);

            lookAheadX = Mathf.Lerp(lookAheadX, 0f, Time.unscaledDeltaTime * 3.5f);
            lookAheadY = Mathf.Lerp(lookAheadY, 0f, Time.unscaledDeltaTime * 3.5f);
            aimZoomOffset = Mathf.Lerp(aimZoomOffset, 0f, Time.unscaledDeltaTime * 3.5f);
        }

        Vector3 goal = new Vector3(
            target.position.x + baseOffset.x + lookAheadX,
            target.position.y + baseOffset.y + lookAheadY,
            baseOffset.z + aimZoomOffset
        );

        transform.position = Vector3.Lerp(transform.position, goal, Time.unscaledDeltaTime * smoothSpeed);
        transform.rotation = Quaternion.Euler(3.5f, 0f, 0f);
    }

    void OnDisable() { Time.timeScale = 1f; IsFocusBreathActive = false; }
}

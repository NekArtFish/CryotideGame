using UnityEngine;

public class ShelterCameraAndPlayer : MonoBehaviour
{
    [Header("Модель и Аниматор (X Bot)")]
    public Transform visualModel;
    public Animator characterAnimator;

    [Header("Движение героя")]
    public float moveSpeed = 4.5f;
    public float minX = -6.8f;
    public float maxX = 6.2f;

    [Header("Этажи и Наклонная Лестница (45°)")]
    public float floorB2_Y = 0.3f;
    public float floorB1_Y = 3.55f;
    public float stairsBottomX = -3.55f;
    public float stairsTopX = -0.3f;
    public float climbSpeed = 3.8f;

    [Header("2.5D Камера и Зум колесиком")]
    public Camera mainCam;
    public float zoomSpeed = 12f;
    public float maxZoomInOffset = 18f;

    private Vector3 initialCamPos;
    private float currentZoomOffset = 0f;
    private bool hasDestination;
    private float finalTargetX;
    private float finalTargetY;

    void Start()
    {
        if (mainCam == null) mainCam = Camera.main;
        if (mainCam != null) initialCamPos = mainCam.transform.position;
        if (characterAnimator == null && visualModel != null)
            characterAnimator = visualModel.GetComponent<Animator>();

        if (characterAnimator != null)
            characterAnimator.applyRootMotion = false;
    }

    void Update()
    {
        Vector3 pos = transform.position;
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");

        if (Mathf.Abs(inputX) > 0.01f || Mathf.Abs(inputY) > 0.01f)
        {
            hasDestination = false;
            HandleKeyboardMovement(ref pos, inputX, inputY);
        }

        if (Input.GetMouseButtonDown(0) && mainCam != null)
        {
            Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                finalTargetX = Mathf.Clamp(hit.point.x, minX, maxX);
                finalTargetY = (hit.point.y > 1.8f) ? floorB1_Y : floorB2_Y;
                hasDestination = true;
            }
        }

        if (hasDestination)
        {
            HandleClickNavigation(ref pos);
        }

        if (visualModel != null)
            visualModel.localPosition = new Vector3(0f, -0.9f, 0f);

        float moveDeltaX = pos.x - transform.position.x;
        if (visualModel != null && Mathf.Abs(moveDeltaX) > 0.0005f)
        {
            float targetYaw = (moveDeltaX > 0f) ? 90f : -90f;
            Quaternion targetRot = Quaternion.Euler(0f, targetYaw, 0f);
            visualModel.localRotation = Quaternion.Slerp(visualModel.localRotation, targetRot, Time.deltaTime * 15f);
        }

        if (characterAnimator != null)
        {
            float currentSpeed = Vector3.Distance(pos, transform.position) / Mathf.Max(Time.deltaTime, 0.0001f);
            characterAnimator.SetFloat("Speed", currentSpeed);
        }

        transform.position = pos;
        UpdateCamera(pos);
    }

    private void HandleKeyboardMovement(ref Vector3 pos, float inputX, float inputY)
    {
        bool onB2 = Mathf.Abs(pos.y - floorB2_Y) < 0.12f;
        bool onB1 = Mathf.Abs(pos.y - floorB1_Y) < 0.12f;
        bool onStairs = !onB2 && !onB1;

        // 1. Подъем вверх по W (строго от точки начала лестницы)
        if (inputY > 0.01f)
        {
            if (onStairs)
            {
                MoveAlongStairs(ref pos, true);
                return;
            }
            if (onB2 && Mathf.Abs(pos.x - stairsBottomX) < 1.0f)
            {
                if (Mathf.Abs(pos.x - stairsBottomX) > 0.04f)
                    pos.x = Mathf.MoveTowards(pos.x, stairsBottomX, moveSpeed * Time.deltaTime);
                else
                    MoveAlongStairs(ref pos, true);
                return;
            }
        }

        // 2. Спуск вниз по S (строго от верхней точки лестницы)
        if (inputY < -0.01f)
        {
            if (onStairs)
            {
                MoveAlongStairs(ref pos, false);
                return;
            }
            if (onB1 && Mathf.Abs(pos.x - stairsTopX) < 1.0f)
            {
                if (Mathf.Abs(pos.x - stairsTopX) > 0.04f)
                    pos.x = Mathf.MoveTowards(pos.x, stairsTopX, moveSpeed * Time.deltaTime);
                else
                    MoveAlongStairs(ref pos, false);
                return;
            }
        }

        // 3. Обычная ходьба A / D (железно выравнивает ноги по полу)
        if (Mathf.Abs(inputX) > 0.01f && !onStairs)
        {
            pos.y = onB1 ? floorB1_Y : floorB2_Y;
            pos.x = Mathf.Clamp(pos.x + inputX * moveSpeed * Time.deltaTime, minX, maxX);
        }
    }

    private void HandleClickNavigation(ref Vector3 pos)
    {
        bool onB2 = Mathf.Abs(pos.y - floorB2_Y) < 0.05f;
        bool onB1 = Mathf.Abs(pos.y - floorB1_Y) < 0.05f;
        bool wantB1 = Mathf.Abs(finalTargetY - floorB1_Y) < 0.05f;

        if ((onB2 && !wantB1) || (onB1 && wantB1))
        {
            pos.y = wantB1 ? floorB1_Y : floorB2_Y;
            pos.x = Mathf.MoveTowards(pos.x, finalTargetX, moveSpeed * Time.deltaTime);
            if (Mathf.Abs(pos.x - finalTargetX) < 0.04f) hasDestination = false;
            return;
        }

        if (onB2 && wantB1)
        {
            if (Mathf.Abs(pos.x - stairsBottomX) > 0.04f)
                pos.x = Mathf.MoveTowards(pos.x, stairsBottomX, moveSpeed * Time.deltaTime);
            else
                MoveAlongStairs(ref pos, true);
            return;
        }

        if (onB1 && !wantB1)
        {
            if (Mathf.Abs(pos.x - stairsTopX) > 0.04f)
                pos.x = Mathf.MoveTowards(pos.x, stairsTopX, moveSpeed * Time.deltaTime);
            else
                MoveAlongStairs(ref pos, false);
            return;
        }

        MoveAlongStairs(ref pos, wantB1);
    }

    private void MoveAlongStairs(ref Vector3 pos, bool goingUp)
    {
        Vector3 bottom = new Vector3(stairsBottomX, floorB2_Y, pos.z);
        Vector3 top = new Vector3(stairsTopX, floorB1_Y, pos.z);
        pos = Vector3.MoveTowards(pos, goingUp ? top : bottom, climbSpeed * Time.deltaTime);
    }

    private void UpdateCamera(Vector3 heroPos)
    {
        if (mainCam == null) return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
            currentZoomOffset = Mathf.Clamp(currentZoomOffset + scroll * zoomSpeed, 0f, maxZoomInOffset);

        float zoomFactor = Mathf.InverseLerp(0f, maxZoomInOffset, currentZoomOffset);
        Vector3 zoomedInPos = new Vector3(heroPos.x, heroPos.y + 0.8f, initialCamPos.z + maxZoomInOffset);
        Vector3 desiredCamPos = Vector3.Lerp(initialCamPos, zoomedInPos, zoomFactor);
        mainCam.transform.position = Vector3.Lerp(mainCam.transform.position, desiredCamPos, Time.deltaTime * 8f);
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class ExpeditionHeroController : MonoBehaviour
{
    [Header("Движение и Стелс")]
    public float runSpeed = 5.2f;
    public float crouchSpeed = 2.2f;
    public float minX = -10.5f;
    public float maxX = 11f;
    public bool isCrouching;

    [Header("Разведка камерой (ПКМ)")]
    public float lookAheadMaxDistance = 8.5f;
    public float lookDragSensitivity = 0.03f;
    private float cameraLookOffset = 1.5f;
    private Vector3 lastMousePos;

    [Header("Гидро-лук «СИЗИГИЯ» (3D-Кольца и Луч)")]
    public float maxChargeTime = 1.4f;
    public float slowMoScale = 0.25f;
    private float chargeTimer;
    private bool isCharging;
    private string combatMessage = "";
    private float msgTimer;

    private LineRenderer beamRenderer;
    private float beamFadeTimer;
    private LineRenderer[] holoRings = new LineRenderer[3];

    [Header("Точки Сектора B7 и Добыча")]
    public float exitAirlockX = -10.2f;
    public Transform enemyTarget;
    public Transform lootContainer;
    private bool enemyAlive = true;
    private bool lootCollected = false;

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        SetupBeamRenderer();
        SetupHoloRings();
    }

    private void SetupBeamRenderer()
    {
        beamRenderer = gameObject.AddComponent<LineRenderer>();
        beamRenderer.startWidth = 0.14f;
        beamRenderer.endWidth = 0.05f;
        beamRenderer.positionCount = 2;
        beamRenderer.material = new Material(Shader.Find("Sprites/Default"));
        beamRenderer.enabled = false;
    }

    private void SetupHoloRings()
    {
        Shader unlitShader = Shader.Find("Sprites/Default");
        for (int i = 0; i < 3; i++)
        {
            GameObject ringObj = new GameObject($"Syzygy_HoloRing_{i + 1}");
            ringObj.transform.SetParent(transform);
            LineRenderer lr = ringObj.AddComponent<LineRenderer>();
            lr.useWorldSpace = false;
            lr.loop = true;
            lr.positionCount = 36;
            lr.startWidth = 0.035f;
            lr.endWidth = 0.035f;
            lr.material = new Material(unlitShader);
            lr.enabled = false;
            holoRings[i] = lr;
        }
    }

    private void UpdateHoloRingsVisual(float chargeRatio)
    {
        bool isSyzygy = chargeRatio >= 0.85f;
        Color ringColor = isSyzygy ? new Color(1f, 0.72f, 0f, 1f) : new Color(0f, 0.92f, 1f, 0.9f);

        for (int i = 0; i < 3; i++)
        {
            float unlockThreshold = i * 0.3f;
            if (chargeRatio < unlockThreshold)
            {
                holoRings[i].enabled = false;
                continue;
            }

            holoRings[i].enabled = true;
            holoRings[i].startColor = ringColor;
            holoRings[i].endColor = ringColor;

            float distForward = 0.85f + i * Mathf.Lerp(0.55f, 0.32f, chargeRatio);
            float baseRadius = (0.48f - i * 0.11f) * Mathf.Lerp(1.25f, 0.55f, chargeRatio);
            holoRings[i].transform.localPosition = new Vector3(distForward, 0.25f, 0f);

            int segments = holoRings[i].positionCount;
            float spinOffset = Time.unscaledTime * (i % 2 == 0 ? 3f : -3f);

            for (int s = 0; s < segments; s++)
            {
                float angle = (float)s / segments * Mathf.PI * 2f + spinOffset;
                float x = Mathf.Cos(angle) * baseRadius * 0.32f;
                float y = Mathf.Sin(angle) * baseRadius;
                float z = Mathf.Cos(angle) * baseRadius;
                holoRings[i].SetPosition(s, new Vector3(x, y, z));
            }
        }
    }

    private void HideHoloRings()
    {
        for (int i = 0; i < 3; i++)
            if (holoRings[i] != null) holoRings[i].enabled = false;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            isCrouching = !isCrouching;
            Vector3 scale = transform.localScale;
            scale.y = isCrouching ? 0.55f : 0.9f;
            transform.localScale = scale;
        }

        float inputX = Input.GetAxisRaw("Horizontal");
        float currentMoveSpeed = isCrouching ? crouchSpeed : runSpeed;
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + inputX * currentMoveSpeed * Time.unscaledDeltaTime, minX, maxX);
        pos.y = isCrouching ? 0.55f : 0.9f;
        transform.position = pos;

        if (Input.GetMouseButtonDown(1)) lastMousePos = Input.mousePosition;
        if (Input.GetMouseButton(1))
        {
            float deltaMouseX = Input.mousePosition.x - lastMousePos.x;
            cameraLookOffset = Mathf.Clamp(cameraLookOffset - deltaMouseX * lookDragSensitivity, -4f, lookAheadMaxDistance);
            lastMousePos = Input.mousePosition;
        }
        else if (Mathf.Abs(inputX) > 0.01f)
        {
            cameraLookOffset = Mathf.Lerp(cameraLookOffset, inputX >= 0 ? 2.5f : -2.5f, Time.unscaledDeltaTime * 4f);
        }

        if (Input.GetMouseButtonDown(0))
        {
            isCharging = true;
            chargeTimer = 0f;
            Time.timeScale = slowMoScale;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
        }

        if (isCharging)
        {
            chargeTimer = Mathf.Min(maxChargeTime, chargeTimer + Time.unscaledDeltaTime);
            UpdateHoloRingsVisual(chargeTimer / maxChargeTime);

            if (Input.GetMouseButtonUp(0))
            {
                FireSyzygyBow();
                HideHoloRings();
                isCharging = false;
                Time.timeScale = 1f;
                Time.fixedDeltaTime = 0.02f;
            }
        }

        if (beamFadeTimer > 0f)
        {
            beamFadeTimer -= Time.unscaledDeltaTime;
            if (beamFadeTimer <= 0f) beamRenderer.enabled = false;
        }

        if (!lootCollected && lootContainer != null && Mathf.Abs(pos.x - lootContainer.position.x) < 1.5f)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                lootCollected = true;
                lootContainer.gameObject.SetActive(false);
                combatMessage = "📦 ДОБЫЧА СОБРАНА: +25% Талассы и детали реактора! Возвращайтесь к шлюзу.";
                msgTimer = 5f;
            }
        }

        if (Mathf.Abs(pos.x - exitAirlockX) < 1.5f && Input.GetKeyDown(KeyCode.E))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Shelter_25D");
        }

        if (cam != null)
        {
            Vector3 targetCam = new Vector3(pos.x + cameraLookOffset, 2.2f, -11.5f);
            cam.transform.position = Vector3.Lerp(cam.transform.position, targetCam, Time.unscaledDeltaTime * 7f);
        }

        if (msgTimer > 0f) msgTimer -= Time.unscaledDeltaTime;
    }

    private void FireSyzygyBow()
    {
        float chargeRatio = chargeTimer / maxChargeTime;
        bool isSyzygyPoint = chargeRatio >= 0.85f;

        Vector3 startPoint = transform.position + new Vector3(0.4f, 0.25f, 0f);
        Vector3 endPoint = startPoint + Vector3.right * 16f;

        if (enemyAlive && enemyTarget != null)
        {
            float dist = enemyTarget.position.x - transform.position.x;
            if (dist > 0f && dist < 16f)
            {
                endPoint = enemyTarget.position + Vector3.up * 0.2f;
                enemyAlive = false;
                enemyTarget.gameObject.SetActive(false);
                combatMessage = isSyzygyPoint
                    ? "⚡ ТОЧКА СИЗИГИИ (ЯНТАРЬ): Броня пробита насквозь! Путь к контейнеру открыт."
                    : "💧 ИМПУЛЬС ТАЛАССЫ (ЦИАН): Дроид выведен из строя.";
                msgTimer = 4f;
                ShowWaterBeam(startPoint, endPoint, isSyzygyPoint);
                return;
            }
        }

        ShowWaterBeam(startPoint, endPoint, isSyzygyPoint);
        combatMessage = isSyzygyPoint
            ? "⚡ ВЫСТРЕЛ В ТОЧКЕ СИЗИГИИ (100% ДАВЛЕНИЕ)"
            : "💧 Выстрел Талассой (задержи ЛКМ дольше для сведения 3 колец)";
        msgTimer = 3f;
    }

    private void ShowWaterBeam(Vector3 start, Vector3 end, bool isSyzygy)
    {
        Color beamColor = isSyzygy ? new Color(1f, 0.72f, 0f) : Color.cyan;
        beamRenderer.startColor = beamColor;
        beamRenderer.endColor = beamColor;
        beamRenderer.startWidth = isSyzygy ? 0.22f : 0.12f;
        beamRenderer.SetPosition(0, start);
        beamRenderer.SetPosition(1, end);
        beamRenderer.enabled = true;
        beamFadeTimer = 0.28f;
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 14;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;

        GUI.color = new Color(0.15f, 0.65f, 0.85f, 1f);
        string mode = isCrouching ? "СКРЫТНОСТЬ [C]" : "ПОЛНЫЙ РОСТ [C]";
        string bag = lootCollected ? "РЮКЗАК: ПОЛОН (+25% Талассы)" : "РЮКЗАК: ПУСТ";
        GUI.Box(new Rect(18, 18, 860, 36), $"СЕКТОР B7  |  {mode}  |  {bag}  |  ПКМ — Осмотр  |  ЛКМ — Лук", style);

        if (!lootCollected && lootContainer != null && Mathf.Abs(transform.position.x - lootContainer.position.x) < 1.5f)
        {
            GUI.color = new Color(1f, 0.75f, 0f);
            GUI.Box(new Rect(Screen.width * 0.5f - 180, Screen.height - 90, 360, 44), "КОНТЕЙНЕР КОРПОРАЦИИ «ЭГИДА»\n[E] Забрать припасы Талассы", style);
        }

        if (Mathf.Abs(transform.position.x - exitAirlockX) < 1.5f)
        {
            GUI.color = new Color(0.2f, 1f, 0.6f);
            string lootInfo = lootCollected ? " (Сдать добычу на базу!)" : "";
            GUI.Box(new Rect(Screen.width * 0.5f - 200, Screen.height - 90, 400, 44), $"ШЛЮЗ ЭВАКУАЦИИ\n[E] Вернуться на AURORA SITE 7{lootInfo}", style);
        }

        if (isCharging)
        {
            float ratio = Mathf.Clamp01(chargeTimer / maxChargeTime);
            bool syzygy = ratio >= 0.85f;
            GUI.color = syzygy ? new Color(1f, 0.72f, 0f) : Color.cyan;
            string rings = ratio < 0.4f ? "( O . . ) КОЛЬЦО 1" : (ratio < 0.85f ? "( ( O ) . ) КОЛЬЦО 2" : "((( ◈ ))) ТОЧКА СИЗИГИИ [ЯНТАРЬ]");
            GUI.Box(new Rect(Screen.width * 0.5f - 180, Screen.height * 0.5f - 80, 360, 48), $"{rings}\nДАВЛЕНИЕ: {Mathf.RoundToInt(ratio * 100)}%", style);
        }

        if (msgTimer > 0f)
        {
            GUI.color = Color.cyan;
            GUI.Box(new Rect(Screen.width * 0.5f - 310, 68, 620, 42), combatMessage, style);
        }
    }
}

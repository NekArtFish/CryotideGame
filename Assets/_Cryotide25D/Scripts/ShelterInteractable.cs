using UnityEngine;
using UnityEngine.SceneManagement;

public class ShelterInteractable : MonoBehaviour
{
    [Header("Настройки отсека")]
    public string stationTitle = "РЕАКТОР ТАЛАССЫ";
    public string actionHint = "[E] Стабилизировать давление (3 сек)";
    public float workDuration = 3f;
    public Color accentColor = new Color(1f, 0.45f, 0f);

    [TextArea(2, 4)]
    public string resultMessage = "Давление Талассы в норме. Температура на базе +18°C.";

    private Transform player;
    private bool isPlayerNear;
    private bool isWorking;
    private float workTimer;
    private string statusText = "";
    private float statusShowTimer;

    void Start()
    {
        var hero = FindFirstObjectByType<ShelterCameraAndPlayer>();
        if (hero != null) player = hero.transform;
    }

    void Update()
    {
        if (player == null) return;

        float distX = Mathf.Abs(player.position.x - transform.position.x);
        float distY = Mathf.Abs(player.position.y - transform.position.y);
        isPlayerNear = (distX < 1.6f && distY < 1.6f);

        if (isPlayerNear && !isWorking && Input.GetKeyDown(KeyCode.E))
        {
            isWorking = true;
            workTimer = 0f;
        }

        if (isWorking)
        {
            if (!isPlayerNear)
            {
                isWorking = false;
                workTimer = 0f;
                return;
            }

            workTimer += Time.deltaTime;
            if (workTimer >= workDuration)
            {
                if (stationTitle.Contains("ШЛЮЗ"))
                {
                    SceneManager.LoadScene("Sector_B7");
                    return;
                }

                if (ShelterManager.Instance != null)
                {
                    if (stationTitle.Contains("РЕАКТОР")) ShelterManager.Instance.AddTemperature(6f);
                    if (stationTitle.Contains("ЯНУС")) ShelterManager.Instance.AddThalassa(15f);
                }

                isWorking = false;
                workTimer = 0f;
                statusText = resultMessage;
                statusShowTimer = 4f;
            }
        }

        if (statusShowTimer > 0f) statusShowTimer -= Time.deltaTime;
    }

    void OnGUI()
    {
        if (Camera.main == null) return;

        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.4f);
        if (screenPos.z < 0) return;
        float guiY = Screen.height - screenPos.y;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 14;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;

        if (isWorking)
        {
            float progress = Mathf.Clamp01(workTimer / workDuration);
            int percent = Mathf.RoundToInt(progress * 100f);
            GUI.color = accentColor;
            GUI.Box(new Rect(screenPos.x - 130, guiY - 30, 260, 44), $"{stationTitle}\nРАБОТА: {percent}%", style);
        }
        else if (isPlayerNear)
        {
            GUI.color = accentColor;
            GUI.Box(new Rect(screenPos.x - 150, guiY - 30, 300, 44), $"{stationTitle}\n{actionHint}", style);
        }

        if (statusShowTimer > 0f)
        {
            GUI.color = Color.cyan;
            GUI.Box(new Rect(Screen.width * 0.5f - 320, 65, 640, 44), statusText, style);
        }
    }
}

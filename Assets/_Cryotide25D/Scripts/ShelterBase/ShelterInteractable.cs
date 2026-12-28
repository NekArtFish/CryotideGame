using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Интерактивные станции базы AURORA SITE 7: Реактор, Шлюз (точный путь Sector_B7), Завал и стол «Янус».
/// </summary>
public class ShelterInteractable : MonoBehaviour
{
    public static bool IsReadingArchive = false;
    public static bool IsAnyStationWorking = false;

    public string stationTitle = "РЕАКТОР ТАЛАССЫ";
    public string actionHint = "[E] Стабилизировать давление (3 сек)";
    public float workDuration = 3f;
    public Color accentColor = new Color(1f, 0.45f, 0f);
    [TextArea(2, 4)] public string resultMessage = "Давление Талассы в норме. Температура на базе +18°C.";

    private Transform player;
    private bool isPlayerNear, isWorking;
    private float workTimer, statusShowTimer;
    private string statusText = "";

    void Start()
    {
        IsReadingArchive = false;
        IsAnyStationWorking = false;
        var hero = FindFirstObjectByType<ShelterPlayerMover>();
        if (hero != null) player = hero.transform;

        if (stationTitle.Contains("ЗАВАЛ") && ShelterState.RubbleCleared)
            gameObject.SetActive(false);
    }

    void Update()
    {
        if (statusShowTimer > 0f) statusShowTimer -= Time.deltaTime;
        if (player == null || ShelterChestStation.IsOpen) return;

        isPlayerNear = (1.15f > Mathf.Abs(player.position.x - transform.position.x) && 1.4f > Mathf.Abs(player.position.y - transform.position.y));

        if (isPlayerNear && !isWorking && !IsReadingArchive && !IsAnyStationWorking && Input.GetKeyDown(KeyCode.E))
        {
            if (stationTitle.Contains("ЯНУС"))
            {
                var tactical = GetComponent<JanusTacticalUI>() ?? gameObject.AddComponent<JanusTacticalUI>();
                tactical.OpenTable();
                if (ShelterManager.Instance != null) ShelterManager.Instance.AddThalassa(5f);
                return;
            }
            if (stationTitle.Contains("ЗАВАЛ") && 30f > ShelterState.Thalassa)
            {
                statusText = "⚠️ Недостаточно давления Талассы (нужно 30%) для резака завала!";
                statusShowTimer = 3.0f;
                return;
            }
            isWorking = true;
            IsAnyStationWorking = true;
            workTimer = 0f;
        }

        if (isWorking)
        {
            if (!isPlayerNear)
            {
                isWorking = false;
                IsAnyStationWorking = false;
                workTimer = 0f;
                return;
            }
            workTimer += Time.deltaTime;
            if (workTimer >= workDuration)
            {
                IsAnyStationWorking = false;
                if (stationTitle.Contains("ШЛЮЗ")) { LoadActualSectorB7(); return; }
                if (stationTitle.Contains("ЗАВАЛ"))
                {
                    if (ShelterManager.Instance != null) ShelterManager.Instance.AddThalassa(-30f);
                    ShelterState.RubbleCleared = true;
                    isWorking = false;
                    gameObject.SetActive(false);
                    return;
                }
                if (ShelterManager.Instance != null && stationTitle.Contains("РЕАКТОР")) ShelterManager.Instance.AddTemperature(6f);
                isWorking = false;
                workTimer = 0f;
                statusText = resultMessage;
                statusShowTimer = 3.2f;
            }
        }
    }

    private void LoadActualSectorB7()
    {
        const string exactPath = "Assets/_Cryotide25D/Scenes/Sector_B7.unity";
        if (SceneUtility.GetBuildIndexByScenePath(exactPath) >= 0) SceneManager.LoadScene(exactPath);
        else SceneManager.LoadScene("Sector_B7");
    }

    void OnGUI()
    {
        if (Camera.main == null || IsReadingArchive || ShelterChestStation.IsOpen) return;

        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true };
        style.normal.textColor = Color.white;

        Vector3 sp = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.45f);
        if (sp.z > 0f)
        {
            float guiY = Screen.height - sp.y;
            if (isWorking)
            {
                float ratio = Mathf.Clamp01(workTimer / workDuration);
                Rect r = new Rect(sp.x - 145, guiY - 32, 290, 48);
                GUI.color = new Color(0.07f, 0.09f, 0.12f, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture);
                GUI.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0.95f);
                GUI.DrawTexture(new Rect(r.x + 6, r.y + r.height - 10, (r.width - 12) * ratio, 5), Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUI.Label(r, $"{stationTitle} — {Mathf.RoundToInt(ratio * 100f)}%", style);
            }
            else if (isPlayerNear && !IsAnyStationWorking)
            {
                Rect r = new Rect(sp.x - 175, guiY - 32, 350, 48);
                GUI.color = new Color(0.07f, 0.09f, 0.12f, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture);
                GUI.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0.95f);
                GUI.DrawTexture(new Rect(r.x, r.y, 4, r.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUI.Label(r, $"{stationTitle}\n{actionHint}", style);
            }
        }

        if (statusShowTimer > 0f)
        {
            Rect sr = new Rect(Screen.width * 0.5f - 320, 56, 640, 34);
            GUI.color = new Color(0.08f, 0.28f, 0.38f, 0.96f); GUI.DrawTexture(sr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(sr, statusText, style);
        }
    }
}

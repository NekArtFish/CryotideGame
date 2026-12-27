using UnityEngine;

/// <summary>
/// Управляет ресурсами убежища (День, Температура, Таласса, Мораль, Угроза) и верхним HUD базы.
/// </summary>
public class ShelterManager : MonoBehaviour
{
    public static ShelterManager Instance { get; private set; }

    [Header("Параметры убежища")]
    public float temperature = 14.0f;
    public float thalassaPressure = 65.0f;
    public float squadMorale = 75.0f;
    public int aegisThreat = 1;

    private float dayDurationSeconds = 120f;
    private float dayTimer = 0f;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        temperature = ShelterState.Temperature;
        thalassaPressure = ShelterState.Thalassa;
    }

    void Update()
    {
        dayTimer += Time.deltaTime;
        temperature = Mathf.Max(-40f, temperature - Time.deltaTime * 0.12f);
        thalassaPressure = Mathf.Clamp(thalassaPressure + Time.deltaTime * 0.15f, 0f, 100f);

        ShelterState.Temperature = temperature;
        ShelterState.Thalassa = thalassaPressure;

        if (dayTimer >= dayDurationSeconds)
        {
            dayTimer = 0f;
            ShelterState.Day++;
            aegisThreat = Mathf.Min(10, aegisThreat + 1);
            if (0f > temperature) squadMorale = Mathf.Max(0f, squadMorale - 15f);
        }
    }

    public void AddTemperature(float amount)
    {
        temperature = Mathf.Clamp(temperature + amount, -40f, 24f);
        ShelterState.Temperature = temperature;
    }

    public void AddThalassa(float amount)
    {
        thalassaPressure = Mathf.Clamp(thalassaPressure + amount, 0f, 100f);
        ShelterState.Thalassa = thalassaPressure;
    }

    void OnGUI()
    {
        if (ShelterInteractable.IsReadingArchive) return;

        GUIStyle barStyle = new GUIStyle(GUI.skin.box);
        barStyle.fontSize = 14;
        barStyle.fontStyle = FontStyle.Bold;
        barStyle.normal.textColor = Color.white;

        GUI.color = temperature > 5f ? new Color(0.1f, 0.6f, 0.85f) : new Color(0.85f, 0.2f, 0.15f);
        string hud = $"AURORA SITE 7  |  ДЕНЬ {ShelterState.Day}  |  ТЕПЛО: {temperature:F1}°C  |  ТАЛАССА: {thalassaPressure:F0}%  |  МОРАЛЬ ОТРЯДА: {squadMorale:F0}%  |  УГРОЗА ЭГИДЫ: {aegisThreat}/10";
        GUI.Box(new Rect(15, 12, Screen.width - 30, 32), hud, barStyle);
    }
}

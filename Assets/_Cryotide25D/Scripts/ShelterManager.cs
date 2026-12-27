using UnityEngine;

/// <summary>
/// Управляет временем, температурой, давлением Талассы и моралью убежища (без дублирования верхнего HUD).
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
}

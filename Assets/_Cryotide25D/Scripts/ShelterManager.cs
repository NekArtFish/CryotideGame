using UnityEngine;

public class ShelterManager : MonoBehaviour
{
    public static ShelterManager Instance;

    [Header("Состояние базы AURORA SITE 7")]
    public int dayNumber = 1;
    public float temperature = 14f;
    public float thalassaReserve = 65f;
    public float hullIntegrity = 90f;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        temperature = Mathf.Max(-10f, temperature - Time.deltaTime * 0.15f);
    }

    public void AddTemperature(float amount)
    {
        temperature = Mathf.Min(24f, temperature + amount);
    }

    public void AddThalassa(float amount)
    {
        thalassaReserve = Mathf.Min(100f, thalassaReserve + amount);
    }

    void OnGUI()
    {
        GUIStyle panelStyle = new GUIStyle(GUI.skin.box);
        panelStyle.fontSize = 14;
        panelStyle.fontStyle = FontStyle.Bold;
        panelStyle.alignment = TextAnchor.MiddleLeft;
        panelStyle.normal.textColor = Color.white;

        GUI.color = new Color(0.02f, 0.06f, 0.12f, 0.95f);
        string status = $"  ДЕНЬ {dayNumber}  |  ТЕПЛО: {temperature:F1}°C  |  ТАЛАССА: {thalassaReserve:F0}%  |  КОРПУС: {hullIntegrity:F0}%";
        GUI.Box(new Rect(18, 18, 680, 36), status, panelStyle);
    }
}

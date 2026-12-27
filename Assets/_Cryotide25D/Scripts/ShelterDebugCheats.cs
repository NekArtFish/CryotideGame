using UnityEngine;

/// <summary>
/// Скрытая панель отладки базы: открывается по клавише [F1], не засоряя экран в обычном режиме.
/// </summary>
public class ShelterDebugCheats : MonoBehaviour
{
    private bool showPanel;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
            showPanel = !showPanel;
    }

    void OnGUI()
    {
        if (!showPanel) return;

        GUIStyle style = new GUIStyle(GUI.skin.box) { fontSize = 13, fontStyle = FontStyle.Bold };
        style.normal.textColor = Color.white;

        float x = 14f;
        float y = Screen.height - 200f;
        GUI.color = new Color(0.08f, 0.1f, 0.14f, 0.95f);
        GUI.Box(new Rect(x, y, 240, 145), "DEV ЧИТЫ БАЗЫ [F1]", style);

        if (GUI.Button(new Rect(x + 12, y + 32, 216, 26), "+25% Талассы (для завала)"))
            if (ShelterManager.Instance != null) ShelterManager.Instance.AddThalassa(25f);

        if (GUI.Button(new Rect(x + 12, y + 62, 216, 26), "+10°C Температуры"))
            if (ShelterManager.Instance != null) ShelterManager.Instance.AddTemperature(10f);

        if (GUI.Button(new Rect(x + 12, y + 92, 216, 26), "Сбросить ледяной завал"))
            ShelterState.RubbleCleared = false;
    }
}

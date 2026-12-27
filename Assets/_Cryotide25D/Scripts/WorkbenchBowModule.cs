using UnityEngine;

/// <summary>
/// Подключаемый модуль Верстака: работает только после расчистки завала сектора.
/// </summary>
[RequireComponent(typeof(WorkbenchCore))]
public class WorkbenchBowModule : MonoBehaviour
{
    public float upgradeCost = 25f;
    public int maxLevel = 5;

    private WorkbenchCore core;
    private string feedbackText = "";
    private float feedbackTimer;

    void Start() => core = GetComponent<WorkbenchCore>();

    void Update()
    {
        if (!ShelterState.RubbleCleared) return;

        if (core != null && core.IsPlayerNear && Input.GetKeyDown(KeyCode.E))
            TryUpgradePump();

        if (feedbackTimer > 0f) feedbackTimer -= Time.deltaTime;
    }

    private void TryUpgradePump()
    {
        if (SyzygyBowState.PumpLevel >= maxLevel)
            feedbackText = "⚡ Насос «Сизигии» уже улучшен до максимума (Ур. 5)!";
        else if (ShelterState.Thalassa < upgradeCost)
            feedbackText = $"⚠️ Недостаточно Талассы (нужно {upgradeCost:F0}%). Сходите в ночной рейд!";
        else
        {
            ShelterState.Thalassa -= upgradeCost;
            SyzygyBowState.PumpLevel++;
            feedbackText = $"🔧 Насос «Сизигии» -> Ур. {SyzygyBowState.PumpLevel}! Скорость натяжения: {SyzygyBowState.GetChargeTime():F1} сек.";
        }
        feedbackTimer = 4f;
    }

    void OnGUI()
    {
        if (!ShelterState.RubbleCleared || Camera.main == null || core == null) return;

        GUIStyle style = new GUIStyle(GUI.skin.box) { fontSize = 14, fontStyle = FontStyle.Bold };
        style.normal.textColor = Color.white;

        if (core.IsPlayerNear)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.3f);
            if (sp.z > 0)
            {
                GUI.color = new Color(1f, 0.65f, 0f);
                string hint = SyzygyBowState.PumpLevel < maxLevel
                    ? $"ВЕРСТАК: ЛУК «СИЗИГИЯ» (Ур. {SyzygyBowState.PumpLevel}/{maxLevel})\n[E] Улучшить насос (-{upgradeCost:F0}% Талассы)"
                    : $"ВЕРСТАК: ЛУК «СИЗИГИЯ» (МАКС. УР. {maxLevel})";
                GUI.Box(new Rect(sp.x - 185, Screen.height - sp.y - 30, 370, 46), hint, style);
            }
        }

        if (feedbackTimer > 0f)
        {
            GUI.color = new Color(1f, 0.75f, 0f);
            GUI.Box(new Rect(Screen.width * 0.5f - 340, 65, 680, 44), feedbackText, style);
        }
    }
}

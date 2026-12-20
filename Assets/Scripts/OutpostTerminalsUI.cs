using UnityEngine;

public class OutpostTerminalsUI : MonoBehaviour
{
    void OnGUI()
    {
        int term = OutpostWorldController.openedTerminal;
        if (term == 0) return;

        OutpostStorage st = OutpostStorage.Instance;
        if (st == null) return;

        if (term == 1) DrawArmoryTerminal(st);
        else if (term == 2) DrawEngineeringTerminal(st);
        else if (term == 3) DrawMapTerminal(st);
    }

    void DrawArmoryTerminal(OutpostStorage st)
    {
        float w = 700f, h = 340f;
        float x = (Screen.width - w) / 2f, y = (Screen.height - h) / 2f;
        GUI.Box(new Rect(x, y, w, h), "");

        GUIStyle hStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        hStyle.normal.textColor = new Color(1f, 0.65f, 0.2f);
        GUI.Label(new Rect(x, y + 15f, w, 36f), "ОРУЖЕЙНЫЙ ВЕРСТАК", hStyle);

        int armoryCostTi = st.armoryTier * 20;
        int armoryCostQu = st.armoryTier * 5;
        DrawRow(new Rect(x + 25f, y + 70f, w - 50f, 75f),
            "Калибр Оружия (Ур. " + st.armoryTier + "/10) — Базовый урон +" + ((st.armoryTier - 1) * 15) + "%",
            st.armoryTier >= 10 ? "МАКС. УРОВЕНЬ" : "Цена: " + armoryCostTi + " Титан, " + armoryCostQu + " Кварц",
            st.armoryTier < 10 && st.totalTitanium >= armoryCostTi && st.totalQuartz >= armoryCostQu,
            () => { st.totalTitanium -= armoryCostTi; st.totalQuartz -= armoryCostQu; st.armoryTier++; st.SaveData(); });

        int armorCostTi = st.armorTier * 18;
        int armorCostEt = st.armorTier * 2;
        DrawRow(new Rect(x + 25f, y + 160f, w - 50f, 75f),
            "Экзоброня (Ур. " + st.armorTier + "/10) — Здоровье: " + (200 + (st.armorTier - 1) * 40) + " HP",
            st.armorTier >= 10 ? "МАКС. УРОВЕНЬ" : "Цена: " + armorCostTi + " Титан, " + armorCostEt + " Эфириум",
            st.armorTier < 10 && st.totalTitanium >= armorCostTi && st.totalEtherium >= armorCostEt,
            () => { st.totalTitanium -= armorCostTi; st.totalEtherium -= armorCostEt; st.armorTier++; st.SaveData(); });

        if (GUI.Button(new Rect(x + w / 2f - 100f, y + h - 65f, 200f, 45f), "Закрыть [ESC]"))
        {
            OutpostWorldController.openedTerminal = 0;
        }
    }

    void DrawEngineeringTerminal(OutpostStorage st)
    {
        float w = 720f, h = 340f;
        float x = (Screen.width - w) / 2f, y = (Screen.height - h) / 2f;
        GUI.Box(new Rect(x, y, w, h), "");

        GUIStyle hStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        hStyle.normal.textColor = new Color(0.3f, 0.9f, 1f);
        GUI.Label(new Rect(x, y + 15f, w, 36f), "ИНЖЕНЕРНЫЙ БЛОК И РУДНИКИ", hStyle);

        int podCostTi = st.emergencyPodTier * 25;
        int podCostQu = st.emergencyPodTier * 10;
        DrawRow(new Rect(x + 25f, y + 70f, w - 50f, 75f),
            "Аварийный Контейнер (Ур. " + st.emergencyPodTier + "/5) — Спасение при смерти: " + Mathf.RoundToInt(st.GetEmergencySaveRatio() * 100f) + "%",
            st.emergencyPodTier >= 5 ? "МАКС. УРОВЕНЬ" : "Цена: " + podCostTi + " Титан, " + podCostQu + " Кварц",
            st.emergencyPodTier < 5 && st.totalTitanium >= podCostTi && st.totalQuartz >= podCostQu,
            () => { st.totalTitanium -= podCostTi; st.totalQuartz -= podCostQu; st.emergencyPodTier++; st.SaveData(); });

        int mineCostTi = (st.sector1MineTier + 1) * 30;
        int mineCostEt = (st.sector1MineTier + 1) * 4;
        string mineTitle = !st.sector1Cleared
            ? "Рудник Сектора 1 [ЗАБЛОКИРОВАНО — убей Босса 5 волны]"
            : "Рудник Сектора 1 (Ур. " + st.sector1MineTier + "/5) — +" + (st.sector1MineTier * 12) + " Титан, +" + (st.sector1MineTier * 4) + " Кварц / бой";
        DrawRow(new Rect(x + 25f, y + 160f, w - 50f, 75f),
            mineTitle,
            st.sector1MineTier >= 5 ? "МАКС. УРОВЕНЬ" : "Цена: " + mineCostTi + " Титан, " + mineCostEt + " Эфириум",
            st.sector1Cleared && st.sector1MineTier < 5 && st.totalTitanium >= mineCostTi && st.totalEtherium >= mineCostEt,
            () => { st.totalTitanium -= mineCostTi; st.totalEtherium -= mineCostEt; st.sector1MineTier++; st.SaveData(); });

        if (GUI.Button(new Rect(x + w / 2f - 100f, y + h - 65f, 200f, 45f), "Закрыть [ESC]"))
        {
            OutpostWorldController.openedTerminal = 0;
        }
    }

    void DrawMapTerminal(OutpostStorage st)
    {
        float w = 680f, h = 320f;
        float x = (Screen.width - w) / 2f, y = (Screen.height - h) / 2f;
        GUI.Box(new Rect(x, y, w, h), "");

        GUIStyle hStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        hStyle.normal.textColor = new Color(1f, 0.85f, 0.2f);
        GUI.Label(new Rect(x, y + 15f, w, 36f), "ГОЛОГРАММА КАРТЫ СЕКТОРОВ", hStyle);

        Color oldCol = GUI.color;
        GUI.color = st.selectedSector == 1 ? new Color(0.3f, 0.9f, 1f) : Color.white;
        if (GUI.Button(new Rect(x + 40f, y + 80f, 285f, 95f), "Сектор 1: Ледяной Каньон\n(Обычная сложность | Титан)"))
        {
            st.selectedSector = 1;
            st.SaveData();
        }

        GUI.enabled = st.sector1Cleared;
        GUI.color = st.selectedSector == 2 ? new Color(1f, 0.55f, 0.2f) : Color.white;
        string sec2Text = st.sector1Cleared
            ? "Сектор 2: Кварцевый Разлом\n(Хардкор x1.85 | Двойной Кварц и Эфириум)"
            : "Сектор 2: ЗАБЛОКИРОВАНО\n(Зачисти Сектор 1)";
        if (GUI.Button(new Rect(x + 355f, y + 80f, 285f, 95f), sec2Text))
        {
            st.selectedSector = 2;
            st.SaveData();
        }
        GUI.enabled = true;
        GUI.color = oldCol;

        if (GUI.Button(new Rect(x + w / 2f - 100f, y + h - 65f, 200f, 45f), "Закрыть [ESC]"))
        {
            OutpostWorldController.openedTerminal = 0;
        }
    }

    void DrawRow(Rect rect, string title, string costText, bool canAfford, System.Action onBuy)
    {
        GUI.Box(rect, "");
        GUIStyle tStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold };
        tStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(rect.x + 14f, rect.y + 10f, rect.width - 165f, 26f), title, tStyle);

        GUIStyle cStyle = new GUIStyle(GUI.skin.label) { fontSize = 14 };
        cStyle.normal.textColor = canAfford ? new Color(0.4f, 1f, 0.5f) : Color.gray;
        GUI.Label(new Rect(rect.x + 14f, rect.y + 40f, rect.width - 165f, 24f), costText, cStyle);

        GUI.enabled = canAfford;
        if (GUI.Button(new Rect(rect.x + rect.width - 140f, rect.y + 16f, 125f, 42f), "Улучшить"))
        {
            onBuy.Invoke();
        }
        GUI.enabled = true;
    }
}

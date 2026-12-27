using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Контроллер кульминации кампании: проверяет дедлайн Большого Циклона и выводит одну из 3 концовок.
/// </summary>
public class ShelterFinaleController : MonoBehaviour
{
    private bool finaleTriggered;
    private int endingIndex;

    void Update()
    {
        if (!finaleTriggered && ShelterState.Day >= ShelterCrisisAndDictaphoneHUD.CycloneDeadlineDay)
        {
            finaleTriggered = true;
            bool survived = ShelterState.Thalassa >= 75f && ShelterState.Hull >= 80f;
            if (!survived) endingIndex = 3;
            else endingIndex = SquadAndThreatState.SquadMorale >= 70f ? 1 : 2;
        }
    }

    void OnGUI()
    {
        if (!finaleTriggered) return;

        GUI.depth = -50;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        GUI.color = new Color(0.02f, 0.04f, 0.07f, 0.96f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float w = 640f, h = 340f;
        Rect box = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
        GUI.color = new Color(0.07f, 0.11f, 0.16f, 1f); GUI.DrawTexture(box, Texture2D.whiteTexture); GUI.color = Color.white;

        GUIStyle titleSt = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        GUIStyle bodySt = new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true, alignment = TextAnchor.MiddleCenter, padding = new RectOffset(24, 24, 10, 10) };

        string title = endingIndex == 1 ? "🌅 КОНЦОВКА I: ТИХАЯ НАДЕЖДА"
            : (endingIndex == 2 ? "❄️ КОНЦОВКА II: ЦЕНА ВЫЖИВАНИЯ" : "💀 КОНЦОВКА III: ЛЕДЯНОЙ САРКОФАГ");
        titleSt.normal.textColor = endingIndex == 1 ? new Color(0.35f, 0.98f, 0.72f)
            : (endingIndex == 2 ? new Color(1f, 0.80f, 0.28f) : new Color(1f, 0.35f, 0.35f));

        string desc = endingIndex == 1
            ? "Большой Арктический Циклон обрушился на ледник, но укреплённая обшивка и полный контур Талассы выдержали удар. Отряд сохранил человечность, запустил маяк спасения и вышел на связь с большой землёй."
            : (endingIndex == 2
                ? "Станция AURORA SITE 7 устояла под натиском ледяного шторма, но суровые решения оставили глубокий след на морали отряда. Вы выжили — и теперь Арктика принадлежит вам."
                : "Запасов Талассы и прочности обшивки не хватило, чтобы сдержать Большой Циклон. Крио-шторм пробил гермошлюзы и погрузил отсек в вечную мерзлоту.");

        GUI.Label(new Rect(box.x, box.y + 24, w, 40), title, titleSt);
        GUI.Label(new Rect(box.x, box.y + 74, w, 140),
            $"{desc}\n\nИтоги смены: Таласса {ShelterState.Thalassa:F0}% | Обшивка {ShelterState.Hull:F0}% | Мораль {SquadAndThreatState.SquadMorale:F0}%", bodySt);

        if (GUI.Button(new Rect(box.x + w * 0.5f - 140f, box.y + 245f, 280f, 44f), "🔄 НАЧАТЬ НОВУЮ КАМПАНИЮ"))
        {
            ShelterState.Day = 1; ShelterState.Thalassa = 65f; ShelterState.Hull = 90f;
            SceneManager.LoadScene("Shelter_25D");
        }
    }
}

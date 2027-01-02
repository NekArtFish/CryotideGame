using UnityEngine;

/// <summary>
/// Модуль автоматизации базы: Авто-регулятор реактора и Конденсатор стрел (без наезда на верхний HUD).
/// </summary>
public class ShelterAutomationModule : MonoBehaviour
{
    public static bool AutoReactorBuilt { get; private set; }
    public static bool ArrowCondenserBuilt { get; private set; }

    private float condenserTimer;
    private string toastMsg = "";
    private float toastTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetAuto() { AutoReactorBuilt = false; ArrowCondenserBuilt = false; }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        if (AutoReactorBuilt && 36f > ShelterState.Thalassa && ExpeditionBagData.TryConsumeScrap(3.0f))
        {
            ShelterState.Thalassa = Mathf.Min(100f, ShelterState.Thalassa + 18f);
            toastMsg = "🤖 Авто-регулятор реактора подал топливный стержень (+18% Талассы)!";
            toastTimer = 3.0f;
        }
        if (ArrowCondenserBuilt && 5 > SyzygyBowCombat.CurrentArrows)
        {
            condenserTimer += Time.deltaTime;
            if (condenserTimer >= 12f)
            {
                condenserTimer = 0f;
                SyzygyBowCombat.CurrentArrows++;
                toastMsg = $"🏹 Конденсатор синтезировал стрелу ({SyzygyBowCombat.CurrentArrows}/5)!";
                toastTimer = 2.4f;
            }
        }
        else condenserTimer = 0f;
    }
    void OnGUI()
    {
        if (ShelterInteractable.IsReadingArchive || ShelterChestStation.IsOpen ||
            WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen) return;

        GUI.depth = -12;
        GUIStyle btnSt = new GUIStyle(GUI.skin.button) { fontSize = 10, fontStyle = FontStyle.Bold };
        btnSt.normal.textColor = Color.white;

        Rect r1 = new Rect(16f, 42f, 175f, 26f);
        GUI.color = AutoReactorBuilt ? new Color(0.10f, 0.45f, 0.28f, 0.95f) : new Color(0.14f, 0.22f, 0.30f, 0.95f);
        GUI.DrawTexture(r1, Texture2D.whiteTexture); GUI.color = Color.white;
        if (GUI.Button(r1, AutoReactorBuilt ? "⚙️ АВТО-РЕАКТОР: ВКЛ" : "⚙️ АВТО-РЕАКТОР (10 кг)", btnSt) &&
            !AutoReactorBuilt && ExpeditionBagData.TryConsumeScrap(10f))
        { AutoReactorBuilt = true; toastMsg = "⚙️ Авто-регулятор реактора установлен!"; toastTimer = 3.0f; }

        Rect r2 = new Rect(198f, 42f, 185f, 26f);
        GUI.color = ArrowCondenserBuilt ? new Color(0.10f, 0.45f, 0.28f, 0.95f) : new Color(0.14f, 0.22f, 0.30f, 0.95f);
        GUI.DrawTexture(r2, Texture2D.whiteTexture); GUI.color = Color.white;
        if (GUI.Button(r2, ArrowCondenserBuilt ? "🏹 КОНДЕНСАТОР: ВКЛ" : "🏹 КОНДЕНСАТОР (8 кг)", btnSt) &&
            !ArrowCondenserBuilt && ExpeditionBagData.TryConsumeScrap(8f))
        { ArrowCondenserBuilt = true; toastMsg = "🏹 Конденсатор стрел собран!"; toastTimer = 3.0f; }

        if (toastTimer > 0f)
        {
            Rect tr = new Rect(Screen.width * 0.5f - 280f, 74f, 560f, 28f);
            GUI.color = new Color(0.08f, 0.42f, 0.28f, 0.99f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(tr, toastMsg, btnSt);
        }
    }
}

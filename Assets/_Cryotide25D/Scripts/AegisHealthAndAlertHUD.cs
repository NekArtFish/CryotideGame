using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Единый модуль здоровья Киры [0..100%] и индикации тревоги дроидов «Эгида».
/// </summary>
public class AegisHealthAndAlertHUD : MonoBehaviour
{
    public static AegisHealthAndAlertHUD Instance { get; private set; }
    public static float HeroHP { get; private set; } = 100f;
    public static bool AnyDroidAlerted { get; set; }

    void Awake()
    {
        if (Instance == null) { Instance = this; HeroHP = 100f; AnyDroidAlerted = false; }
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    public static void RefreshAlertState()
    {
        var droids = FindObjectsByType<AegisPatrolEnemy>(FindObjectsSortMode.None);
        for (int i = 0; droids.Length > i; i++)
            if (droids[i] != null && !droids[i].IsDowned && droids[i].IsAlertedNow) { AnyDroidAlerted = true; return; }
        AnyDroidAlerted = false;
    }

    public static void ApplyDamage(float dmg)
    {
        HeroHP = Mathf.Clamp(HeroHP - dmg, 0f, 100f);
        if (0f >= HeroHP)
        {
            Time.timeScale = 1f;
            RenderSettings.fog = false;
            RaidSummaryOrchestrator.ProcessRaidCompletion(false);
            SceneManager.LoadScene("Shelter_25D");
        }
    }

    void OnGUI()
    {
        if (Instance != this) return;

        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        Rect hpRect = new Rect(18, 56, 220, 30);
        GUI.color = HeroHP > 40f ? new Color(0.10f, 0.42f, 0.25f, 0.96f) : new Color(0.65f, 0.12f, 0.12f, 0.96f);
        GUI.DrawTexture(hpRect, Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(hpRect, $"ЗДОРОВЬЕ КИРЫ: {HeroHP:F0}%", st);

        if (AnyDroidAlerted)
        {
            Rect alRect = new Rect(Screen.width * 0.5f - 210, 56, 420, 32);
            GUI.color = new Color(0.75f, 0.16f, 0.05f, 0.96f);
            GUI.DrawTexture(alRect, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(alRect, "⚠️ ТРЕВОГА! ДРОИД НАВОДИТ ОРУЖИЕ — В УКРЫТИЕ [C]!", st);
        }
    }
}

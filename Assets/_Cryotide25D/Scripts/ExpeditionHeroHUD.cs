using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Модуль 4: Светлый HUD вылазки и постоянный контейнер припасов «Эгиды» с 6 ячейками.
/// </summary>
public class ExpeditionHeroHUD : MonoBehaviour
{
    public static bool IsLootRingActive { get; private set; }
    public Transform lootContainer;

    private HeroLocomotion25D hero;

    void Start() => hero = GetComponent<HeroLocomotion25D>();

    void Update()
    {
        IsLootRingActive = false;
        if (SectorB7InteractiveZones.IsLootWindowOpen || StormAndWeightSystem.IsInventoryOpen) return;

        if (lootContainer != null && 2.0f > Vector3.Distance(transform.position, lootContainer.position))
        {
            IsLootRingActive = true;
            RadialActionRing.Show(lootContainer.position, 0f, "[E]", new Color(0.2f, 0.95f, 1f));
            if (Input.GetKeyDown(KeyCode.E))
            {
                var startItems = new[]
                {
                    new ExpeditionBagData.ItemSlot { name = "🔋 Ячейка Талассы +15%", thalassa = 15f, kg = 3.5f },
                    new ExpeditionBagData.ItemSlot { name = "🔩 Сплав Эгиды", kg = 4.2f },
                    new ExpeditionBagData.ItemSlot { name = "💧 Гидро-капсула", kg = 0.3f, arrows = 1 }
                };
                TwoPanelLootOverlay.OpenContainer("Crate_Aegis_Upper", "📦 КОНТЕЙНЕР «ЭГИДЫ»", 6, startItems, lootContainer.GetComponent<Renderer>());
            }
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if ((-11.8f > transform.position.x && 2.0f > transform.position.y) || (transform.position.x > 31.8f && transform.position.y > 3.5f))
            {
                Time.timeScale = 1f; RenderSettings.fog = false;
                RaidSummaryOrchestrator.ProcessRaidCompletion(true);
                SceneManager.LoadScene("Shelter_25D");
            }
        }
    }

    void OnGUI()
    {
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        bool stealth = (hero != null && hero.IsHiddenInShadow);
        Rect topBar = new Rect(18, 14, Screen.width - 410, 32);
        GUI.color = stealth ? new Color(0.12f, 0.45f, 0.34f, 0.96f) : new Color(0.14f, 0.24f, 0.34f, 0.96f);
        GUI.DrawTexture(topBar, Texture2D.whiteTexture); GUI.color = Color.white;

        string status = stealth ? "СКРЫТ В ТЕНИ [C]" : (hero != null && hero.IsCrouching ? "ПРИСЕД [C]" : "ПОЛНЫЙ РОСТ [C]");
        GUI.Label(topBar, $"{status}  |  [Shift] Бег  |  [W/S] Линия  |  [ЛКМ/ПКМ] Лук  |  [I] Рюкзак", st);

        if (IsLootRingActive && lootContainer != null && Camera.main != null)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(lootContainer.position + Vector3.up * 0.95f);
            if (sp.z > 0f)
            {
                Rect cr = new Rect(sp.x - 150f, Screen.height - sp.y - 14f, 300f, 26f);
                GUI.color = new Color(0.06f, 0.08f, 0.11f, 0.96f); GUI.DrawTexture(cr, Texture2D.whiteTexture); GUI.color = Color.white;
                GUI.Label(cr, "📦 КОНТЕЙНЕР «ЭГИДЫ» [E]", st);
            }
        }

        if ((-11.8f > transform.position.x && 2.0f > transform.position.y) || (transform.position.x > 31.8f && transform.position.y > 3.5f))
        {
            Rect ex = new Rect(Screen.width * 0.5f - 200, Screen.height - 82, 400, 38);
            GUI.color = new Color(0.10f, 0.42f, 0.48f, 0.98f); GUI.DrawTexture(ex, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(ex, "Нажмите [E] — эвакуироваться на базу с добычей", st);
        }
    }
}

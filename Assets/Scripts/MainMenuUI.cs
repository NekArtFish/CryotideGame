using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    private int activeTab = 0;
    private float masterVolume = 0.8f;
    private int qualityLevel = 2;
    private Transform cameraPivot;

    void Start()
    {
        Time.timeScale = 1f;
        masterVolume = PlayerPrefs.GetFloat("masterVolume", 0.8f);
        AudioListener.volume = masterVolume;
        qualityLevel = QualitySettings.GetQualityLevel();

        BuildAtmosphericBackdrop();
    }

    void BuildAtmosphericBackdrop()
    {
        if (Camera.main != null)
        {
            Camera.main.backgroundColor = new Color(0.06f, 0.10f, 0.16f);
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            GameObject pivot = new GameObject("MenuCameraPivot");
            cameraPivot = pivot.transform;
            Camera.main.transform.SetParent(cameraPivot);
            Camera.main.transform.localPosition = new Vector3(0f, 6.5f, -14f);
            Camera.main.transform.LookAt(Vector3.up * 1.5f);
        }

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(26f, 0.2f, 26f);
        Renderer gr = (Renderer)ground.GetComponent(typeof(Renderer));
        if (gr != null) gr.material.color = new Color(0.14f, 0.19f, 0.26f);

        GameObject core = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        core.transform.position = new Vector3(3.5f, 2.2f, 2f);
        core.transform.localScale = new Vector3(1.6f, 2.2f, 1.6f);
        Renderer cr = (Renderer)core.GetComponent(typeof(Renderer));
        if (cr != null) cr.material.color = new Color(1f, 0.62f, 0.08f);

        for (int i = 0; i < 6; i++)
        {
            float angle = i * 60f * Mathf.Deg2Rad;
            GameObject pylon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pylon.transform.position = new Vector3(Mathf.Cos(angle) * 9f, 1.8f, Mathf.Sin(angle) * 9f);
            pylon.transform.localScale = new Vector3(1.2f, 3.6f, 1.2f);
            pylon.transform.LookAt(new Vector3(0f, 1.8f, 0f));
            Renderer pr = (Renderer)pylon.GetComponent(typeof(Renderer));
            if (pr != null) pr.material.color = new Color(0.22f, 0.30f, 0.40f);
        }
    }

    void Update()
    {
        if (cameraPivot != null)
        {
            cameraPivot.Rotate(0f, 6f * Time.deltaTime, 0f);
        }
    }

    void OnGUI()
    {
        OutpostStorage st = OutpostStorage.Instance;
        int aurex = st != null ? st.aurexBalance : 0;
        int lumex = st != null ? st.lumexBalance : 0;

        float topW = 460f;
        GUI.Box(new Rect(Screen.width - topW - 25f, 20f, topW, 44f), "");
        GUIStyle curStyle = new GUIStyle(GUI.skin.label) { fontSize = 17, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        curStyle.normal.textColor = new Color(1f, 0.72f, 0.15f);
        GUI.Label(new Rect(Screen.width - topW - 20f, 20f, 220f, 44f), "АУРЕКСЫ: " + aurex, curStyle);

        curStyle.normal.textColor = new Color(0.3f, 0.9f, 1f);
        GUI.Label(new Rect(Screen.width - 245f, 20f, 220f, 44f), "ЛЮМЕКСЫ: " + lumex, curStyle);

        if (activeTab == 0) DrawMainButtons();
        else if (activeTab == 1) DrawShopWindow(st);
        else if (activeTab == 2) DrawSettingsWindow();
    }

    void DrawMainButtons()
    {
        float leftX = 70f;
        float topY = Screen.height / 2f - 210f;

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 54, fontStyle = FontStyle.Bold };
        titleStyle.normal.textColor = new Color(0.3f, 0.88f, 1f);
        GUI.Label(new Rect(leftX, topY, 550f, 65f), "CRYOTIDE", titleStyle);

        GUIStyle subStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
        subStyle.normal.textColor = new Color(0.75f, 0.85f, 0.95f);
        GUI.Label(new Rect(leftX + 4f, topY + 62f, 550f, 30f), "АВАНПОСТ ВЫЖИВАНИЯ  •  ВЕРСИЯ 0.2", subStyle);

        GUIStyle btnStyle = new GUIStyle(GUI.skin.button) { fontSize = 22, fontStyle = FontStyle.Bold };

                if (GUI.Button(new Rect(leftX, topY + 120f, 320f, 58f), "ИГРАТЬ (НА АВАНПОСТ)", btnStyle))
        {
            SceneManager.LoadScene("OutpostBase");
        }


        if (GUI.Button(new Rect(leftX, topY + 190f, 320f, 54f), "СНАБЖЕНИЕ (МАГАЗИН)", btnStyle))
        {
            activeTab = 1;
        }

        if (GUI.Button(new Rect(leftX, topY + 256f, 320f, 54f), "НАСТРОЙКИ", btnStyle))
        {
            activeTab = 2;
        }

        if (GUI.Button(new Rect(leftX, topY + 322f, 320f, 54f), "ВЫХОД", btnStyle))
        {
            Application.Quit();
        }
    }

    void DrawShopWindow(OutpostStorage st)
    {
        float w = 760f;
        float h = 480f;
        float x = (Screen.width - w) / 2f;
        float y = (Screen.height - h) / 2f;

        GUI.Box(new Rect(x, y, w, h), "");

        GUIStyle hStyle = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        hStyle.normal.textColor = new Color(1f, 0.72f, 0.15f);
        GUI.Label(new Rect(x, y + 15f, w, 40f), "ОРБИТАЛЬНОЕ СНАБЖЕНИЕ — АУРЕКСЫ И ЛЮМЕКСЫ", hStyle);

        DrawShopItem(new Rect(x + 30f, y + 75f, w - 60f, 70f),
            "Капсула Стартового Снабжения: +300 Аурексов",
            "Тестовое пополнение баланса (бесплатно в бета-версии)",
            "Получить", true, () => {
                if (st != null) { st.aurexBalance += 300; st.SaveData(); }
            });

        DrawShopItem(new Rect(x + 30f, y + 155f, w - 60f, 70f),
            "Конвертация: 100 Аурексов  ->  300 Люмексов",
            "Жетоны Люмексы для будущей вербовки отряда и ускорения заводов",
            "Обменять", st != null && st.aurexBalance >= 100, () => {
                st.aurexBalance -= 100;
                st.lumexBalance += 300;
                st.SaveData();
            });

        DrawShopItem(new Rect(x + 30f, y + 235f, w - 60f, 70f),
            "Экспедиционный Груз: +150 Титан, +60 Кварц, +20 Эфириум",
            "Цена: 150 Аурексов (мгновенная доставка ресурсов на склад базы)",
            "Купить", st != null && st.aurexBalance >= 150, () => {
                st.aurexBalance -= 150;
                st.totalTitanium += 150;
                st.totalQuartz += 60;
                st.totalEtherium += 20;
                st.SaveData();
            });

        GUIStyle backStyle = new GUIStyle(GUI.skin.button) { fontSize = 20, fontStyle = FontStyle.Bold };
        if (GUI.Button(new Rect(x + w / 2f - 120f, y + h - 70f, 240f, 50f), "Назад в меню", backStyle))
        {
            activeTab = 0;
        }
    }

    void DrawShopItem(Rect rect, string title, string desc, string btnText, bool enabled, System.Action onClick)
    {
        GUI.Box(rect, "");
        GUIStyle tStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
        tStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(rect.x + 15f, rect.y + 10f, rect.width - 170f, 26f), title, tStyle);

        GUIStyle dStyle = new GUIStyle(GUI.skin.label) { fontSize = 14 };
        dStyle.normal.textColor = new Color(0.75f, 0.85f, 0.9f);
        GUI.Label(new Rect(rect.x + 15f, rect.y + 36f, rect.width - 170f, 24f), desc, dStyle);

        GUI.enabled = enabled;
        if (GUI.Button(new Rect(rect.x + rect.width - 145f, rect.y + 14f, 130f, 42f), btnText))
        {
            onClick.Invoke();
        }
        GUI.enabled = true;
    }

    void DrawSettingsWindow()
    {
        float w = 560f;
        float h = 360f;
        float x = (Screen.width - w) / 2f;
        float y = (Screen.height - h) / 2f;

        GUI.Box(new Rect(x, y, w, h), "");

        GUIStyle hStyle = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        hStyle.normal.textColor = new Color(0.3f, 0.88f, 1f);
        GUI.Label(new Rect(x, y + 15f, w, 40f), "НАСТРОЙКИ ИГРЫ", hStyle);

        GUIStyle lbl = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
        lbl.normal.textColor = Color.white;
        GUI.Label(new Rect(x + 40f, y + 85f, 250f, 30f), "Общая громкость: " + Mathf.RoundToInt(masterVolume * 100f) + "%", lbl);
        masterVolume = GUI.HorizontalSlider(new Rect(x + 300f, y + 95f, 210f, 25f), masterVolume, 0f, 1f);
        AudioListener.volume = masterVolume;

        GUI.Label(new Rect(x + 40f, y + 145f, 250f, 30f), "Качество графики:", lbl);
        string[] names = QualitySettings.names;
        if (names != null && names.Length > 0)
        {
            if (GUI.Button(new Rect(x + 300f, y + 142f, 210f, 35f), names[Mathf.Clamp(qualityLevel, 0, names.Length - 1)]))
            {
                qualityLevel = (qualityLevel + 1) % names.Length;
                QualitySettings.SetQualityLevel(qualityLevel);
            }
        }

        GUIStyle backStyle = new GUIStyle(GUI.skin.button) { fontSize = 20, fontStyle = FontStyle.Bold };
        if (GUI.Button(new Rect(x + w / 2f - 120f, y + h - 75f, 240f, 50f), "Сохранить и выйти", backStyle))
        {
            PlayerPrefs.SetFloat("masterVolume", masterVolume);
            PlayerPrefs.Save();
            activeTab = 0;
        }
    }
}

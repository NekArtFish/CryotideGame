using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Тактический голографический стол «Янус»: объёмная 3D-голограмма, статус разведки и выбор рейда.
/// </summary>
public class JanusTacticalUI : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    private Transform hero;
    private ShelterCameraRig camRig;
    private JanusHoloTable holoTable;
    private GUIStyle cachedStyle;
    private bool openedFromFieldUnit;
    private int selectedSector;

    // Порядок синхронизирован с JanusHoloTable.Nodes: 0 = Sector_B7, 1 = Abyssal_Dock, 2 = Relay_04
    private readonly string[] sectorIds = { "Sector_B7", "Abyssal_Dock", "Relay_04" };
    private readonly string[] sectorTitles =
    {
        "SECTOR B7 — Внешний периметр (Угроза: Низкая | Лом, Кирка)",
        "ABYSSAL DOCK — Подлёдный док (Угроза: Высокая | Резак, Полыньи)",
        "RELAY 04 — Вышка связи (Угроза: Средняя | Дешифратор, Схемы)"
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetJanus() => IsOpen = false;

    void Start()
    {
        IsOpen = false;
        var mover = FindFirstObjectByType<ShelterPlayerMover>();
        if (mover != null) hero = mover.transform;
        camRig = FindFirstObjectByType<ShelterCameraRig>();
        EnsureHoloTable();
    }

    private void EnsureHoloTable()
    {
        if (holoTable != null) return;
        holoTable = GetComponent<JanusHoloTable>() ?? FindFirstObjectByType<JanusHoloTable>(FindObjectsInactive.Include);
        if (holoTable == null) holoTable = gameObject.AddComponent<JanusHoloTable>();
        holoTable.OnNodeClicked += idx => selectedSector = idx;
    }

    public void OpenTable(bool isFieldUnit = false)
    {
        IsOpen = true;
        openedFromFieldUnit = isFieldUnit;
        EnsureHoloTable();

        Vector3 basePos = isFieldUnit ? new Vector3(3.5f, 4.45f, 1.15f) : transform.position;
        Vector3 holoCenter = basePos + new Vector3(0f, isFieldUnit ? 0.95f : 1.10f, isFieldUnit ? -0.35f : 0f);

        holoTable.SetAnchor(holoCenter);
        holoTable.SelectNode(selectedSector);
        holoTable.SetVisible(true);

        if (camRig == null) camRig = FindFirstObjectByType<ShelterCameraRig>();
        if (camRig != null)
            camRig.FocusOnTable(holoCenter + new Vector3(0f, 1.25f, -2.55f), holoCenter + new Vector3(0f, -0.15f, 0f));
    }

    public void CloseTable()
    {
        IsOpen = false;
        openedFromFieldUnit = false;
        if (holoTable != null) holoTable.SetVisible(false);
        if (camRig != null) camRig.ClearTableFocus();
    }

    void Update()
    {
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape)) { CloseTable(); return; }
        if (hero == null || ShelterChestStation.IsOpen || WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen) return;

        if (!IsOpen && 2.2f > Vector3.Distance(hero.position, transform.position) && Input.GetKeyDown(KeyCode.E))
            OpenTable(false);
    }

    void OnGUI()
    {
        if (Camera.main == null) return;
        GUI.depth = -30;
        if (cachedStyle == null)
        {
            cachedStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            cachedStyle.normal.textColor = Color.white;
        }

        if (!IsOpen && hero != null && 2.2f > Vector3.Distance(hero.position, transform.position))
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.45f);
            if (sp.z > 0f)
            {
                Rect hr = new Rect(Mathf.Clamp(sp.x - 185f, 14f, Screen.width - 384f), Screen.height - sp.y - 16f, 370f, 28f);
                GUI.color = new Color(0.10f, 0.36f, 0.56f, 0.96f); GUI.DrawTexture(hr, Texture2D.whiteTexture); GUI.color = Color.white;
                if (GUI.Button(hr, "🌐 ТАКТИЧЕСКИЙ СТОЛ «ЯНУС» — КАРТА [E / КЛИК]", cachedStyle)) OpenTable(false);
            }
        }

        if (!IsOpen) return;
        Cursor.visible = true; Cursor.lockState = CursorLockMode.None;

        float w = 680f, h = 290f;
        Rect win = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height - h - 18f, w, h);
        GUI.color = new Color(0.05f, 0.08f, 0.13f, 0.94f); GUI.DrawTexture(win, Texture2D.whiteTexture); GUI.color = Color.white;

        string primeTag = openedFromFieldUnit
            ? "ПОЛЕВОЙ ПУЛЬТ «ЯНУС-М1» (БЕТА-КОНТУР)"
            : (JanusPrimeMainframeModule.IsPrimeOnline ? "МЕЙНФРЕЙМ «ЯНУС-ПРАЙМ» АКТИВЕН" : "ТАКТИЧЕСКИЙ СТОЛ «ЯНУС»");
        GUI.Label(new Rect(win.x + 15, win.y + 6, w - 30, 22), $"🌐 {primeTag} — ВЫБОР СЕКТОРА ЭКСПЕДИЦИИ", cachedStyle);

        for (int i = 0; 3 > i; i++)
        {
            float y = win.y + 34f + i * 38f;
            bool scanned = FrostpunkReconModule.SectorScanned[i];
            GUI.color = selectedSector == i ? new Color(0.14f, 0.48f, 0.72f, 1f) : new Color(0.10f, 0.15f, 0.22f, 1f);
            GUI.DrawTexture(new Rect(win.x + 20, y, w - 40, 32f), Texture2D.whiteTexture); GUI.color = Color.white;

            string reconBadge = scanned ? "[РАЗВЕДАНО ✅]" : "[ТУМАН ВОЙНЫ ⬛]";
            if (GUI.Button(new Rect(win.x + 20, y, w - 40, 32f), $"{sectorTitles[i]}  {reconBadge}", cachedStyle))
            {
                selectedSector = i;
                if (holoTable != null) holoTable.SelectNode(i);
            }
        }

        Rect infoBox = new Rect(win.x + 20, win.y + 154f, w - 40, 72f);
        GUI.Box(infoBox, "");
        string hint = FrostpunkReconModule.SectorScanned[selectedSector]
            ? "🔷 Голо-схема верхних ярусов загружена: патрули дронов, камеры и лазы (<=8 кг) отмечены!"
            : "⬛ Разведданных нет: вылазка вслепую (отправьте Киру на разведку [M], чтобы открыть схему).";
        GUI.Label(infoBox, $"Выбран: {sectorIds[selectedSector]}\n{hint}", cachedStyle);

        if (GUI.Button(new Rect(win.x + 20, win.y + h - 46f, 340f, 34f), $"⚡ ВЫДВИНУТЬСЯ В РЕЙД ({sectorIds[selectedSector]})"))
        {
            CloseTable();
            SceneManager.LoadScene(sectorIds[selectedSector]);
        }
        if (GUI.Button(new Rect(win.x + w - 240f, win.y + h - 46f, 220f, 34f), "ОТОЙТИ ОТ ПУЛЬТА [ESC]"))
            CloseTable();
    }
}

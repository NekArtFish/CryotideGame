using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Портативный полевой терминал «Янус-М1» на верхнем этаже (Y = +4.0): работает до и после вылазок.
/// </summary>
public class JanusFieldUnitModule : MonoBehaviour
{
    private Transform hero;
    private Transform unitTr;
    private GUIStyle cachedPromptStyle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void RegisterSceneHook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        EnsureOnBase();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => EnsureOnBase();

    public static void EnsureOnBase()
    {
        if (FindFirstObjectByType<ShelterComplexExpander>() == null) return;
        if (FindFirstObjectByType<JanusFieldUnitModule>() == null)
        {
            var host = new GameObject("JanusFieldUnit_M1_Host");
            host.AddComponent<JanusFieldUnitModule>();
        }
    }

    void Start()
    {
        var mover = FindFirstObjectByType<ShelterPlayerMover>();
        if (mover != null) hero = mover.transform;
        SpawnFieldUnit();
    }

    private void SpawnFieldUnit()
    {
        var existing = GameObject.Find("Janus_M1_FieldUnit");
        if (existing != null) { unitTr = existing.transform; return; }

        GameObject unit = GameObject.CreatePrimitive(PrimitiveType.Cube);
        unit.name = "Janus_M1_FieldUnit";
        unit.transform.SetParent(transform);
        unit.transform.position = new Vector3(3.5f, 4.45f, 1.15f);
        unit.transform.localScale = new Vector3(1.1f, 0.9f, 0.65f);
        unit.GetComponent<Renderer>().sharedMaterial = JanusVisualPolisher.CreateGlowMat(new Color(0.16f, 0.76f, 0.96f), 1.8f);
        unitTr = unit.transform;
    }

    public static void OpenFieldUnitUI()
    {
        var ui = FindFirstObjectByType<JanusTacticalUI>(FindObjectsInactive.Include);
        if (ui == null)
        {
            var go = new GameObject("JanusTacticalUI_AutoHost");
            go.transform.position = new Vector3(0.0f, -7.52f, 0.42f);
            ui = go.AddComponent<JanusTacticalUI>();
        }
        else if (!ui.gameObject.activeSelf) ui.gameObject.SetActive(true);

        ui.OpenTable(true);
    }

    void Update()
    {
        if (unitTr == null) SpawnFieldUnit();
        if (hero == null)
        {
            var mover = FindFirstObjectByType<ShelterPlayerMover>();
            if (mover != null) hero = mover.transform;
        }

        if (hero == null || unitTr == null || JanusTacticalUI.IsOpen ||
            ShelterChestStation.IsOpen || WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen) return;

        if (2.4f > Vector3.Distance(hero.position, unitTr.position) && Input.GetKeyDown(KeyCode.E))
            OpenFieldUnitUI();
    }

    void OnGUI()
    {
        if (hero == null || unitTr == null || Camera.main == null || JanusTacticalUI.IsOpen) return;
        if (ShelterChestStation.IsOpen || WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen) return;
        if (2.4f <= Vector3.Distance(hero.position, unitTr.position)) return;

        if (cachedPromptStyle == null)
        {
            cachedPromptStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            cachedPromptStyle.normal.textColor = Color.white;
        }

        Vector3 sp = Camera.main.WorldToScreenPoint(unitTr.position + Vector3.up * 1.15f);
        if (sp.z > 0f)
        {
            GUI.depth = -30;
            Rect hr = new Rect(Mathf.Clamp(sp.x - 195f, 14f, Screen.width - 404f), Screen.height - sp.y - 16f, 390f, 28f);
            GUI.color = new Color(0.10f, 0.36f, 0.56f, 0.96f); GUI.DrawTexture(hr, Texture2D.whiteTexture); GUI.color = Color.white;
            if (GUI.Button(hr, "📟 ПОЛЕВОЙ ПУЛЬТ «ЯНУС-М1» — КАРТА ВЫЛАЗОК [E / КЛИК]", cachedPromptStyle))
                OpenFieldUnitUI();
        }
    }
}

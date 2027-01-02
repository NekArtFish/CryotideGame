using UnityEngine;
using Cryotide25D.Interaction;
using Cryotide25D.UI;

public class VentBypassModule : MonoBehaviour
{
    public float maxAllowedWeight = 8.0f;

    private HeroLocomotion25D _hero;
    private Transform _ventEntry, _ventExit;
    private VentBreachController _breachEntry, _breachExit;
    private VentActionPromptUI _uiEntry, _uiExit;
    private string _toastMsg = "";
    private float _toastTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoSpawnInSectorB7()
    {
        if (Object.FindFirstObjectByType<HeroLocomotion25D>() == null) return;
        if (Object.FindFirstObjectByType<VentBypassModule>() != null) return;
        new GameObject("VentBypass_SectorB7").AddComponent<VentBypassModule>();
    }

    private void Start()
    {
        _hero = FindFirstObjectByType<HeroLocomotion25D>();
        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");
        var mat = new Material(unlit) { color = new Color(0.16f, 0.86f, 1f) };

        _ventEntry = CreateGrate("Vent_Grate_Entry", new Vector3(18.8f, 0.55f, 1.32f), mat);
        _ventExit = CreateGrate("Vent_Grate_Exit", new Vector3(25.4f, 0.55f, 1.32f), mat);

        _breachEntry = SetupBreach(_ventEntry);
        _breachExit = SetupBreach(_ventExit);
        _uiEntry = gameObject.AddComponent<VentActionPromptUI>();
        _uiExit = gameObject.AddComponent<VentActionPromptUI>();
    }

    private Transform CreateGrate(string objName, Vector3 pos, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = objName; go.transform.SetParent(transform);
        go.transform.position = pos; go.transform.localScale = new Vector3(0.95f, 0.75f, 0.25f);
        go.GetComponent<Renderer>().material = mat;
        return go.transform;
    }

    private VentBreachController SetupBreach(Transform grate)
    {
        var b = grate.gameObject.AddComponent<VentBreachController>();
        b.SetGrateCover(grate);
        b.OnOperativeComment += msg => ShowToast(msg);
        b.OnGrateOpened += () => ShowToast("Крышка вентиляции снята — проход свободен.");
        return b;
    }

    private void Update() { if (_toastTimer > 0f) _toastTimer -= Time.deltaTime; }

    private void TraverseTube(Vector3 targetPos, string successMsg)
    {
        if (DetectOperativeId() == "Boris") { ShowToast("Борис: «Не, в плечах застряну ещё на входе»."); return; }
        float curKg = ExpeditionBagData.HeroBagWeight;
        if (curKg > maxAllowedWeight + 0.05f) { ShowToast($"Перегруз ({curKg:F1} / {maxAllowedWeight:F0} кг)! Сбросьте лишнее."); return; }
        _hero.transform.position = new Vector3(targetPos.x, 0.05f, 0.85f);
        ShowToast(successMsg);
    }

    private void OnGUI()
    {
        if (_hero == null || Camera.main == null || SectorB7InteractiveZones.IsLootWindowOpen || HackingTerminal.IsHackingNow) return;
        string opId = DetectOperativeId();
        bool canFit = ExpeditionBagData.HeroBagWeight <= maxAllowedWeight + 0.05f;
        Vector3 hp = _hero.transform.position;

        if (_ventEntry != null)
        {
            _uiEntry.OperativeId = opId;
            bool near = Vector3.Distance(hp, _ventEntry.position) < 2.0f;
            _uiEntry.DrawForVent(_ventEntry.position, _breachEntry, near, canFit, () => TraverseTube(_ventExit.position, "Вы проползли по вентиляции в закрытый отсек."));
        }

        if (_ventExit != null)
        {
            _uiExit.OperativeId = opId;
            bool near = Vector3.Distance(hp, _ventExit.position) < 2.0f;
            _uiExit.DrawForVent(_ventExit.position, _breachExit, near, canFit, () => TraverseTube(_ventEntry.position, "Вы вернулись по вентиляции в главный коридор."));
        }

        if (_toastTimer > 0f)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(hp + Vector3.up * 2.15f);
            if (sp.z > 0f)
            {
                var st = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                st.normal.textColor = Color.white;
                Rect tr = new(Mathf.Clamp(sp.x - 205f, 14f, Screen.width - 424f), Screen.height - sp.y - 16f, 410f, 28f);
                GUI.color = new Color(0.06f, 0.08f, 0.11f, 0.96f); GUI.DrawTexture(tr, Texture2D.whiteTexture);
                GUI.color = Color.white; GUI.Label(tr, _toastMsg, st);
            }
        }
    }

    private string DetectOperativeId()
    {
        string n = _hero != null ? _hero.gameObject.name : "";
        return n.Contains("Kai") ? "Kai" : n.Contains("Boris") ? "Boris" : n.Contains("Elena") ? "Elena" : "Kira";
    }

    private void ShowToast(string msg) { _toastMsg = msg; _toastTimer = 2.5f; }
}

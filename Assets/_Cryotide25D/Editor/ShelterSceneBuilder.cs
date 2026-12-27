using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class ShelterSceneBuilder
{
    [MenuItem("Cryotide/1. Собрать Станции Базы (AURORA SITE 7)")]
    public static void BuildShelter()
    {
        GameObject kira = GameObject.Find("Kira_ScaleRef") ?? GameObject.Find("Kira_Scientist") ?? GameObject.Find("Kira_Shelter");
        if (kira == null)
        {
            var mover = Object.FindFirstObjectByType<ShelterPlayerMover>();
            if (mover != null) kira = mover.gameObject;
        }
        if (kira != null) kira.transform.SetParent(null);

        GameObject old = GameObject.Find("AURORA_SITE_7");
        if (old != null) Object.DestroyImmediate(old);

        foreach (var dl in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (dl.type == LightType.Directional) dl.intensity = 0.08f;

        GameObject shelter = new GameObject("AURORA_SITE_7");
        shelter.transform.position = Vector3.zero;
        shelter.AddComponent<ShelterManager>();

        Material steelMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        steelMat.color = new Color(0.11f, 0.13f, 0.16f);
        steelMat.SetFloat("_Metallic", 0.35f);
        steelMat.SetFloat("_Smoothness", 0.35f);

        Material wallMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        wallMat.color = new Color(0.06f, 0.07f, 0.09f);
        wallMat.SetFloat("_Smoothness", 0.18f);

        CreateBox(shelter.transform, "Floor_B1", new Vector3(0f, -0.25f, 0f), new Vector3(16f, 0.5f, 3.6f), steelMat);
        CreateBox(shelter.transform, "Floor_B2_Left", new Vector3(-5.55f, 2.65f, 0f), new Vector3(3.9f, 0.35f, 3.6f), steelMat);
        CreateBox(shelter.transform, "Floor_B2_Right", new Vector3(3.2f, 2.65f, 0f), new Vector3(7.6f, 0.35f, 3.6f), steelMat);

        CreateBox(shelter.transform, "Ceiling_B2", new Vector3(0f, 5.5f, 0f), new Vector3(16f, 0.5f, 3.6f), wallMat);
        CreateBox(shelter.transform, "Wall_Left", new Vector3(-7.75f, 2.6f, 0f), new Vector3(0.5f, 6.0f, 3.6f), wallMat);
        CreateBox(shelter.transform, "Wall_Right", new Vector3(7.75f, 2.6f, 0f), new Vector3(0.5f, 6.0f, 3.6f), wallMat);
        CreateBox(shelter.transform, "BackWall", new Vector3(0f, 2.6f, 1.6f), new Vector3(16f, 6.0f, 0.4f), wallMat);

        GameObject stairs = CreateBox(shelter.transform, "Stairs_B1_B2", new Vector3(-2.3f, 1.3f, 0.55f), new Vector3(0.3f, 4.3f, 1.1f), steelMat);
        stairs.transform.rotation = Quaternion.Euler(0f, 0f, -43f);

        CreateLight(shelter.transform, "Light_Reactor", new Vector3(-5.8f, 1.6f, -0.4f), new Color(0.85f, 0.48f, 0.22f), 7f);
        CreateLight(shelter.transform, "Light_Janus", new Vector3(1.6f, 4.3f, -0.3f), new Color(0.45f, 0.68f, 0.80f), 5f);
        CreateLight(shelter.transform, "Light_Airlock", new Vector3(6.2f, 1.6f, -0.4f), new Color(0.55f, 0.72f, 0.68f), 6f);

        CreateStation(shelter.transform, "Reactor_Core", PrimitiveType.Cylinder, new Vector3(-6.4f, 1.0f, 0.4f), new Vector3(1.2f, 1.0f, 1.2f),
            "РЕАКТОР ТАЛАССЫ", "[E] Стабилизировать давление (3 сек)", 3f, new Color(0.9f, 0.45f, 0.1f), "Давление Талассы стабилизировано. Температура на базе +18°C.");

        Material chestMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(0.52f, 0.36f, 0.16f) };
        GameObject chest = CreateBox(shelter.transform, "Storage_Chest", new Vector3(-4.1f, 0.45f, 0.55f), new Vector3(1.15f, 0.9f, 0.8f), chestMat);
        chest.AddComponent<ShelterChestStation>();

        CreateStation(shelter.transform, "Janus_Terminal", PrimitiveType.Cube, new Vector3(1.6f, 3.2f, 0.72f), new Vector3(1.85f, 0.75f, 0.9f),
            "ТАКТИЧЕСКИЙ СТОЛ «ЯНУС»", "[E] Открыть 3D-карту вылазок", 1f, new Color(0.2f, 0.75f, 0.9f), "Голограмма «Янус» активна.");

        CreateStation(shelter.transform, "Expedition_Airlock", PrimitiveType.Cube, new Vector3(6.9f, 1.25f, 0.2f), new Vector3(0.5f, 2.5f, 2.2f),
            "ГЕРМОШЛЮЗ ВЫЛАЗКИ", "[E] Выйти в ночной рейд (2 сек)", 2f, new Color(0.25f, 0.85f, 0.55f), "Шлюз разблокирован.");

        CreateStation(shelter.transform, "Rubble_Block_B1", PrimitiveType.Cube, new Vector3(4.5f, 3.9f, 0f), new Vector3(1.1f, 2.2f, 3.5f),
            "ЛЕДЯНОЙ ЗАВАЛ СЕКТОРА", "[E] Расчистить резаком (-30% Талассы, 4 сек)", 4f, new Color(0.45f, 0.75f, 0.9f), "Завал расчищен! Доступ к Верстаку открыт.");

        Material benchMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(0.45f, 0.28f, 0.14f) };
        GameObject bench = CreateBox(shelter.transform, "Syzygy_Workbench", new Vector3(6.0f, 3.25f, 0.5f), new Vector3(1.2f, 0.85f, 0.8f), benchMat);
        bench.AddComponent<WorkbenchCore>();
        bench.AddComponent<WorkbenchBowModule>();

        if (kira != null) { Object.DestroyImmediate(kira); kira = null; }
        kira = SpawnAnimatedKira();
        kira.SetActive(true);
        kira.transform.position = new Vector3(-4.6f, 0.0f, -0.55f);
        kira.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        if (Camera.main != null)
        {
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = new Color(0.02f, 0.025f, 0.035f);
            var rig = Camera.main.GetComponent<ShelterCameraRig>() ?? Camera.main.gameObject.AddComponent<ShelterCameraRig>();
            rig.target = kira.transform; rig.cameraDistanceZ = -20.37f; rig.baseHeightY = 2.6f;
            Camera.main.transform.position = new Vector3(0f, 2.6f, -20.37f);
            Camera.main.transform.rotation = Quaternion.identity;
        }

        EditorSceneManager.MarkSceneDirty(shelter.scene);
        EditorSceneManager.SaveScene(shelter.scene);
        Debug.Log("✅ База AURORA SITE 7 собрана и АВТОМАТИЧЕСКИ СОХРАНЕНА на диск!");
    }

    private static GameObject SpawnAnimatedKira()
    {
        GameObject root = new GameObject("Kira_ScaleRef");
        root.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
        root.AddComponent<ShelterPlayerMover>();
        var cc = root.GetComponent<CharacterController>();
        if (cc != null) { cc.height = 1.8f; cc.center = new Vector3(0f, 0.9f, 0f); cc.radius = 0.22f; }

        string[] modelGuids = AssetDatabase.FindAssets("X Bot t:Model");
        if (modelGuids.Length == 0) modelGuids = AssetDatabase.FindAssets("standing idle t:Model");
        GameObject modelPrefab = modelGuids.Length > 0 ? AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(modelGuids[0])) : null;

        if (modelPrefab != null)
        {
            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(modelPrefab);
            visual.name = "X Bot"; visual.transform.SetParent(root.transform);
            visual.transform.localPosition = Vector3.zero; visual.transform.localRotation = Quaternion.identity; visual.transform.localScale = new Vector3(1.11f, 1.11f, 1.11f);
            var anim = visual.GetComponentInChildren<Animator>();
            if (anim != null)
            {
                anim.applyRootMotion = false;
                string[] ctrlGuids = AssetDatabase.FindAssets("Kira_Animator t:AnimatorController");
                if (ctrlGuids.Length > 0) anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(AssetDatabase.GUIDToAssetPath(ctrlGuids[0]));
            }
        }
        else
        {
            GameObject fallback = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            fallback.transform.SetParent(root.transform); fallback.transform.localPosition = new Vector3(0f, 0.9f, 0f);
        }
        return root;
    }

    private static GameObject CreateBox(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b.name = name; b.transform.SetParent(parent); b.transform.localPosition = pos; b.transform.localScale = scale;
        b.GetComponent<Renderer>().sharedMaterial = mat;
        return b;
    }

    private static void CreateStation(Transform parent, string name, PrimitiveType type, Vector3 pos, Vector3 scale, string title, string hint, float dur, Color col, string msg)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name; obj.transform.SetParent(parent); obj.transform.localPosition = pos; obj.transform.localScale = scale;
        var interact = obj.AddComponent<ShelterInteractable>();
        interact.stationTitle = title; interact.actionHint = hint; interact.workDuration = dur; interact.accentColor = col; interact.resultMessage = msg;
    }

    private static void CreateLight(Transform parent, string name, Vector3 pos, Color color, float intensity)
    {
        GameObject l = new GameObject(name);
        l.transform.SetParent(parent); l.transform.localPosition = pos;
        Light light = l.AddComponent<Light>();
        light.type = LightType.Point; light.color = color; light.range = 14f; light.intensity = intensity;
        light.shadows = LightShadows.None;
    }
}

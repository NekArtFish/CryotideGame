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
            if (dl.type == LightType.Directional) dl.intensity = 0.65f;

        GameObject shelter = new GameObject("AURORA_SITE_7");
        shelter.transform.position = Vector3.zero;
        shelter.AddComponent<ShelterManager>();
        shelter.AddComponent<ShelterComplexExpander>();

        // Запекаем всю новую 5-этажную базу в Edit Mode прямо в Hierarchy
        GameObject bakedRoot = new GameObject("Aurora_Station_Baked");
        bakedRoot.transform.SetParent(shelter.transform, false);

        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material steelMat = new Material(lit) { color = new Color(0.20f, 0.25f, 0.31f) };
        steelMat.SetFloat("_Metallic", 0.68f);
        Material snowMat = new Material(lit) { color = new Color(0.76f, 0.86f, 0.94f) };

        CreateBox(bakedRoot.transform, "Glacier_Snow_Left", new Vector3(-26.5f, -0.45f, 0.5f), new Vector3(14.0f, 0.9f, 6.0f), snowMat);
        CreateBox(bakedRoot.transform, "Glacier_Snow_Right", new Vector3(24.0f, -0.45f, 0.5f), new Vector3(16.0f, 0.9f, 6.0f), snowMat);

        ShelterLeftWingCutawayBuilder.BuildLeftHalfShowcase(bakedRoot.transform, steelMat, lit);
        TwomFloorAndStairBuilder.BuildAllFloorsAndStairs(bakedRoot.transform, ShelterLeftWingCutawayBuilder.SharedMaterials);
        SectorZeroRubbleBuilder.Build(bakedRoot.transform, steelMat, lit);

        Material chestMat = new Material(lit) { color = new Color(0.52f, 0.36f, 0.16f) };
        GameObject chest = CreateBox(shelter.transform, "Storage_Chest", new Vector3(2.2f, 0.45f, 0.75f), new Vector3(1.15f, 0.9f, 0.8f), chestMat);
        chest.AddComponent<ShelterChestStation>();

        Material benchMat = new Material(lit) { color = new Color(0.45f, 0.28f, 0.14f) };
        GameObject bench = CreateBox(shelter.transform, "Syzygy_Workbench", new Vector3(-2.5f, -3.52f, 0.75f), new Vector3(1.2f, 0.85f, 0.8f), benchMat);
        bench.AddComponent<WorkbenchCore>();
        bench.AddComponent<WorkbenchBowModule>();

        if (kira != null) { Object.DestroyImmediate(kira); kira = null; }
        kira = SpawnAnimatedKira();
        kira.SetActive(true);
        kira.transform.position = new Vector3(-4.6f, 0.0f, -0.60f);
        kira.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        if (Camera.main != null)
        {
            Camera.main.clearFlags = CameraClearFlags.Skybox;
            var rig = Camera.main.GetComponent<ShelterCameraRig>() ?? Camera.main.gameObject.AddComponent<ShelterCameraRig>();
            rig.target = kira.transform; rig.cameraDistanceZ = -24.0f; rig.baseHeightY = 1.85f;
            Camera.main.transform.position = new Vector3(-2.0f, 1.85f, -24.0f);
            Camera.main.transform.rotation = Quaternion.identity;
        }

        EditorSceneManager.MarkSceneDirty(shelter.scene);
        EditorSceneManager.SaveScene(shelter.scene);
        Debug.Log("✅ Полная 5-этажная база AURORA SITE 7 запечена на сцену в Edit Mode и сохранена!");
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
}

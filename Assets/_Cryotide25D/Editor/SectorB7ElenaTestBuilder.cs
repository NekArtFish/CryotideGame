using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public class SectorB7ElenaTestBuilder
{
    [MenuItem("Cryotide/2B. Собрать Тест Вылазки с Еленой (Sector_B7_Elena)")]
    public static void BuildSectorB7WithElena() => BuildSectorB7ForHero("Elena");

    [MenuItem("Cryotide/2C. Собрать Тест Вылазки с Каем (Sector_B7_Kai)")]
    public static void BuildSectorB7WithKai() => BuildSectorB7ForHero("Kai");

    [MenuItem("Cryotide/2D. Собрать Тест Вылазки с Кирой (Sector_B7_Kira)")]
    public static void BuildSectorB7WithKira() => BuildSectorB7ForHero("Kira");

    [MenuItem("Cryotide/2E. Собрать Тест Вылазки с Борисом (Sector_B7_Boris)")]
    public static void BuildSectorB7WithBoris() => BuildSectorB7ForHero("Boris");

    private static void BuildSectorB7ForHero(string heroId)
    {
        string sceneDir = "Assets/_Cryotide25D/Scenes";
        if (!Directory.Exists(sceneDir)) Directory.CreateDirectory(sceneDir);
        string scenePath = $"{sceneDir}/Sector_B7_{heroId}.unity";

        var newScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        GameObject level = new GameObject($"SECTOR_B7_{heroId.ToUpper()}");
        level.AddComponent<SectorParanoiaAndBodies>();
        var vis = level.AddComponent<SectorB7VisualPolisher>();
        level.AddComponent<SectorB7AtmosphereRig>();
        level.AddComponent<SectorB7InteractiveZones>();

        CreateBox(level.transform, "Floor_Lower", new Vector3(10f, -0.25f, 0.25f), new Vector3(48f, 0.5f, 5.5f));
        CreateBox(level.transform, "Ceiling_Upper", new Vector3(10f, 8.2f, 0.25f), new Vector3(48f, 0.5f, 5.5f));
        CreateBox(level.transform, "Wall_Left", new Vector3(-14f, 4f, 0.25f), new Vector3(0.6f, 8.5f, 5.5f));
        CreateBox(level.transform, "Wall_Right", new Vector3(34f, 4f, 0.25f), new Vector3(0.6f, 8.5f, 5.5f));
        CreateBox(level.transform, "BackWall_Full", new Vector3(10f, 4f, 2.6f), new Vector3(48f, 8.5f, 0.5f));

        CreateBox(level.transform, "Floor_Upper_Left", new Vector3(-3.5f, 3.8f, 0.25f), new Vector3(21f, 0.45f, 5.5f));
        CreateBox(level.transform, "Floor_Upper_Right", new Vector3(22.5f, 3.8f, 0.25f), new Vector3(23f, 0.45f, 5.5f));
        GameObject stairs = CreateBox(level.transform, "Stairs_B7_Main", new Vector3(9.0f, 1.9f, 1.25f), new Vector3(0.4f, 5.4f, 1.3f));
        stairs.transform.rotation = Quaternion.Euler(0f, 0f, -45f);

        CreateBox(level.transform, "Cover_Lower_1", new Vector3(-4.5f, 0.6f, -0.75f), new Vector3(1.8f, 1.25f, 1.1f));
        CreateBox(level.transform, "Cover_Lower_2", new Vector3(3.5f, 0.6f, -0.75f), new Vector3(1.8f, 1.25f, 1.1f));
        CreateBox(level.transform, "Cover_Upper_1", new Vector3(15.5f, 4.6f, -0.75f), new Vector3(1.8f, 1.25f, 1.1f));
        CreateBox(level.transform, "Exit_Airlock_Main", new Vector3(-13.2f, 1.3f, 0.25f), new Vector3(0.6f, 2.6f, 3.0f));
        CreateBox(level.transform, "Exit_Submersible_Alt", new Vector3(33.2f, 5.3f, 0.25f), new Vector3(0.6f, 2.6f, 3.0f));

        CreateLight(level.transform, "Light_Entry_Cyan", new Vector3(-11f, 2.8f, -0.8f), new Color(0.18f, 0.78f, 1f), 10f);
        CreateLight(level.transform, "Light_Mid_Alert", new Vector3(2f, 2.8f, -0.8f), new Color(0.85f, 0.25f, 0.18f), 7.5f);
        CreateLight(level.transform, "Light_Upper_Amber", new Vector3(18f, 6.8f, -0.8f), new Color(1f, 0.62f, 0.22f), 11f);
        CreateLight(level.transform, "Light_AltExit_Green", new Vector3(31f, 6.5f, -0.8f), new Color(0.2f, 0.95f, 0.65f), 10f);

        CreateBox(level.transform, "Wall_Blind_Camera", new Vector3(-9.5f, 2.6f, 0.4f), new Vector3(0.55f, 0.35f, 0.45f)).AddComponent<WallBlindCamera>();

        GameObject tripEmitter = CreateBox(level.transform, "IR_Tripwire_Emitter", new Vector3(-3.2f, 0.35f, -0.75f), new Vector3(0.45f, 0.7f, 0.45f));
        CreateBox(level.transform, "IR_Tripwire_Receiver", new Vector3(2.3f, 0.35f, -0.75f), new Vector3(0.45f, 0.7f, 0.45f));
        tripEmitter.AddComponent<LaneLaserTripwire>().beamLength = 5.2f;

        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "Aegis_Patrol_Droid";
        enemy.transform.SetParent(level.transform);
        enemy.transform.position = new Vector3(4.5f, 0.95f, -0.75f);
        enemy.transform.localScale = new Vector3(0.6f, 0.95f, 0.6f);
        var droidAI = enemy.AddComponent<AegisPatrolEnemy>();
        droidAI.patrolMinX = 2.6f; droidAI.patrolMaxX = 7.0f;

        GameObject term = CreateBox(level.transform, "Hack_Terminal", new Vector3(-5.8f, 0.65f, 1.25f), new Vector3(0.7f, 1.3f, 0.5f));
        term.AddComponent<HackingTerminal>().linkedDroid = droidAI;

        GameObject pipeObj = CreateBox(level.transform, "Water_Pipe_SectorB7", new Vector3(4.5f, 3.45f, -0.75f), new Vector3(3.2f, 0.25f, 0.35f));
        pipeObj.AddComponent<WaterPipeHazard>().targetDroid = droidAI;

        CreateBox(level.transform, "Ceiling_Turret_Upper", new Vector3(14.0f, 7.75f, -0.75f), new Vector3(0.6f, 0.45f, 0.6f)).AddComponent<CeilingTurret>();

        GameObject enemy2 = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy2.name = "Aegis_Patrol_Droid_Upper";
        enemy2.transform.SetParent(level.transform);
        enemy2.transform.position = new Vector3(20.0f, 4.75f, -0.75f);
        enemy2.transform.localScale = new Vector3(0.6f, 0.95f, 0.6f);
        var droid2AI = enemy2.AddComponent<AegisPatrolEnemy>();
        droid2AI.patrolMinX = 16.5f; droid2AI.patrolMaxX = 24.5f;

        GameObject loot = CreateBox(level.transform, "Aegis_Supply_Crate", new Vector3(26f, 4.45f, 0.25f), new Vector3(1.1f, 0.9f, 1.1f));

        GameObject hero = SpawnExpeditionHero(level.transform, heroId);
        hero.transform.position = new Vector3(-11.5f, 0.0f, -0.75f);
        hero.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        hero.AddComponent<HeroLocomotion25D>();
        hero.AddComponent<BowAimVisualizer>();
        hero.AddComponent<SyzygyBowCombat>().enemyTarget = enemy.transform;
        hero.AddComponent<ExpeditionHeroHUD>().lootContainer = loot.transform;
        hero.AddComponent<StormAndWeightSystem>();
        hero.AddComponent<UltraCompassScanner>();

        vis.ApplyArcticAtmosphere();

        if (Camera.main != null)
        {
            foreach (var comp in Camera.main.GetComponents<MonoBehaviour>())
                if (comp != null && comp.GetType().Name.Contains("Camera")) Object.DestroyImmediate(comp);

            var camFollow = Camera.main.gameObject.AddComponent<CameraFollow25D>();
            camFollow.target = hero.transform;
            Camera.main.transform.position = new Vector3(-2.5f, 3.8f, -17.5f);
            Camera.main.transform.rotation = Quaternion.Euler(3.5f, 0f, 0f);
        }

        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(newScene, scenePath);
        Debug.Log($"<color=cyan><b>✅ Тестовый уровень вылазки для {heroId} собран: {scenePath}! Жми Play!</b></color>");
    }

    private static GameObject SpawnExpeditionHero(Transform parent, string heroId)
    {
        GameObject root = new GameObject($"{heroId}_Expedition");
        root.transform.SetParent(parent);

        var col = root.AddComponent<CapsuleCollider>();
        col.radius = 0.25f; col.height = 1.8f; col.center = new Vector3(0f, 0.9f, 0f);

        string modelPath = $"Assets/_Cryotide25D/Models/Characters/{heroId}/{heroId}_Rigged.glb";
        GameObject modelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (modelPrefab != null)
        {
            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(modelPrefab);
            visual.name = $"{heroId}_Rigged";
            visual.transform.SetParent(root.transform);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;

            foreach (var smr in visual.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                foreach (var mat in smr.sharedMaterials)
                {
                    if (mat == null) continue;
                    mat.EnableKeyword("_EMISSION");
                    mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                    mat.SetColor("_EmissionColor", Color.white * 4.5f);
                }
            }

            var anim = visual.GetComponent<Animator>();
            if (anim == null) anim = visual.AddComponent<Animator>();
            anim.applyRootMotion = false;

            string animDir = $"Assets/_Cryotide25D/Animations/{heroId}";
            if (!Directory.Exists(animDir)) Directory.CreateDirectory(animDir);
            string avatarPath = $"{animDir}/{heroId}_Avatar.asset";
            Avatar heroAvatar = AssetDatabase.LoadAssetAtPath<Avatar>(avatarPath);
            if (heroAvatar == null)
                heroAvatar = CryotideCharacterSetup.BuildStandardHumanoidAvatar(visual, avatarPath, $"{heroId}_Avatar");
            anim.avatar = heroAvatar;

            string[] ctrlGuids = AssetDatabase.FindAssets("Kira_Animator t:AnimatorController");
            if (ctrlGuids.Length == 0) ctrlGuids = AssetDatabase.FindAssets("PlayerAnimator t:AnimatorController");
            if (ctrlGuids.Length > 0)
                anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(AssetDatabase.GUIDToAssetPath(ctrlGuids[0]));
        }
        else
        {
            Debug.LogError($"[Cryotide] Не найден файл {modelPath}!");
        }

        return root;
    }

    private static GameObject CreateBox(Transform parent, string name, Vector3 pos, Vector3 scale)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b.name = name; b.transform.SetParent(parent); b.transform.localPosition = pos; b.transform.localScale = scale;
        return b;
    }

    private static void CreateLight(Transform parent, string name, Vector3 pos, Color color, float intensity)
    {
        GameObject l = new GameObject(name);
        l.transform.SetParent(parent); l.transform.localPosition = pos;
        Light light = l.AddComponent<Light>();

        light.type = LightType.Point; light.color = color; light.range = 15f; light.intensity = intensity;
        light.shadows = LightShadows.None;
    }
}
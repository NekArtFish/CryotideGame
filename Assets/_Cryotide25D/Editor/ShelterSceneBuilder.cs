using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using System.IO;

public class ShelterSceneBuilder
{
    [MenuItem("Cryotide/1. Собрать Станции Базы (AURORA SITE 7)")]
    public static void BuildShelter()
    {
        foreach (var oldMover in Object.FindObjectsByType<ShelterPlayerMover>(FindObjectsSortMode.None))
            if (oldMover != null) Object.DestroyImmediate(oldMover.gameObject);

        GameObject oldXBot = GameObject.Find("Kira_ScaleRef") ?? GameObject.Find("X Bot");
        if (oldXBot != null) Object.DestroyImmediate(oldXBot);

        GameObject old = GameObject.Find("AURORA_SITE_7");
        if (old != null) Object.DestroyImmediate(old);

        foreach (var dl in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (dl.type == LightType.Directional) dl.intensity = 0.65f;

        GameObject shelter = new GameObject("AURORA_SITE_7");
        shelter.transform.position = Vector3.zero;
        shelter.AddComponent<ShelterManager>();
        shelter.AddComponent<ShelterComplexExpander>();
        var squadCtrl = shelter.AddComponent<ShelterSquadController>();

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

        RuntimeAnimatorController shelterCtrl = BuildCivilianShelterAnimator();

        // Расставляем всю четвёрку по отсекам в строгом порядке ростера (0: Кира, 1: Кай, 2: Елена, 3: Борис)
        (string id, Vector3 pos, float yaw)[] spawns =
{
            ("Kira",  new Vector3(-4.6f, 0.22f, -0.60f),  90f),
            ("Kai",   new Vector3( 6.8f, 4.22f, -0.60f), -90f),
            ("Elena", new Vector3(-8.2f, 4.22f, -0.60f),  90f),
            ("Boris", new Vector3( 3.8f, 0.22f, -0.60f), -90f)
        };


        GameObject firstHero = null;
        for (int i = 0; i < spawns.Length; i++)
        {
            var sp = spawns[i];
            GameObject heroObj = SpawnAuthorOperative(shelter.transform, sp.id, sp.pos, sp.yaw, shelterCtrl, i == 0);
            if (i == 0) firstHero = heroObj;

            squadCtrl.members.Add(new ShelterSquadController.SquadMemberEntry
            {
                heroId = sp.id,
                root = heroObj,
                mover = heroObj.GetComponent<ShelterPlayerMover>(),
                homePos = sp.pos
            });
        }

        if (Camera.main != null && firstHero != null)
        {
            Camera.main.clearFlags = CameraClearFlags.Skybox;
            var rig = Camera.main.GetComponent<ShelterCameraRig>() ?? Camera.main.gameObject.AddComponent<ShelterCameraRig>();
            rig.target = firstHero.transform;
            rig.cameraDistanceZ = -24.0f;
            rig.baseHeightY = 1.85f;
            Camera.main.transform.position = new Vector3(-2.0f, 1.85f, -24.0f);
            Camera.main.transform.rotation = Quaternion.identity;
        }

        EditorSceneManager.MarkSceneDirty(shelter.scene);
        EditorSceneManager.SaveScene(shelter.scene);
        Debug.Log("<color=cyan><b>✅ База AURORA SITE 7 собрана! Вся четвёрка (Кира, Кай, Елена, Борис) на постах!</b></color>");
    }

    private static RuntimeAnimatorController BuildCivilianShelterAnimator()
    {
        string dir = "Assets/_Cryotide25D/Animations";
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        string ctrlPath = $"{dir}/Shelter_Civilian_Animator.controller";

        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);

        AnimationClip idleClip = FindMixamoClip("unarmed idle") ?? FindMixamoClip("idle");
        AnimationClip walkClip = FindMixamoClip("walking") ?? FindMixamoClip("standard walk") ?? FindMixamoClip("walk");


        var sm = ctrl.layers[0].stateMachine;
        var idleState = sm.AddState("Civilian_Idle");
        idleState.motion = idleClip;
        sm.defaultState = idleState;

        var walkState = sm.AddState("Civilian_Walk");
        walkState.motion = walkClip;

        var toWalk = idleState.AddTransition(walkState);
        toWalk.AddCondition(AnimatorConditionMode.Greater, 0.15f, "Speed");
        toWalk.duration = 0.18f;
        toWalk.hasExitTime = false;

        var toIdle = walkState.AddTransition(idleState);
        toIdle.AddCondition(AnimatorConditionMode.Less, 0.15f, "Speed");
        toIdle.duration = 0.18f;
        toIdle.hasExitTime = false;

        return ctrl;
    }

    private static AnimationClip FindMixamoClip(string searchKey)
    {
        string[] guids = AssetDatabase.FindAssets($"{searchKey} t:Model");
        foreach (string g in guids)
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            if (AssetImporter.GetAtPath(p) is ModelImporter importer)
            {
                bool dirty = false;
                if (importer.animationType != ModelImporterAnimationType.Human)
                {
                    importer.animationType = ModelImporterAnimationType.Human;
                    dirty = true;
                }
                var clips = importer.clipAnimations.Length > 0 ? importer.clipAnimations : importer.defaultClipAnimations;
                if (clips.Length > 0)
                {
                    clips[0].loopTime = true;
                    clips[0].lockRootHeightY = true;
                    clips[0].keepOriginalPositionY = false;
                    clips[0].heightFromFeet = true;
                    importer.clipAnimations = clips;
                    dirty = true;
                }
                if (dirty) importer.SaveAndReimport();
            }

            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(p))
            {
                if (obj is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                    return clip;
            }
        }
        return null;
    }





    private static GameObject SpawnAuthorOperative(Transform parent, string heroId, Vector3 pos, float yaw, RuntimeAnimatorController ctrl, bool isActive)
    {
        GameObject root = new GameObject($"{heroId}_Shelter");
        root.transform.SetParent(parent);
        root.transform.position = pos;
        root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        var mover = root.AddComponent<ShelterPlayerMover>();
        mover.IsControlledByPlayer = isActive;

        var cc = root.GetComponent<CharacterController>();
        if (cc != null) { cc.height = 1.8f; cc.center = new Vector3(0f, 0.9f, 0f); cc.radius = 0.22f; }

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

            if (!visual.TryGetComponent<Animator>(out var anim))
                anim = visual.AddComponent<Animator>();

            anim.applyRootMotion = false;

            string animDir = $"Assets/_Cryotide25D/Animations/{heroId}";
            if (!Directory.Exists(animDir)) Directory.CreateDirectory(animDir);
            string avatarPath = $"{animDir}/{heroId}_Avatar.asset";
            Avatar av = AssetDatabase.LoadAssetAtPath<Avatar>(avatarPath) ?? CryotideCharacterSetup.BuildStandardHumanoidAvatar(visual, avatarPath, $"{heroId}_Avatar");
            anim.avatar = av;
            anim.runtimeAnimatorController = ctrl;
        }
        return root;
    }

    private static GameObject CreateBox(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b.name = name; b.transform.SetParent(parent); b.transform.position = pos; b.transform.localScale = scale;
        b.GetComponent<Renderer>().sharedMaterial = mat;
        return b;
    }
}
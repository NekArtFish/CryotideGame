using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.IO;
using System.Collections.Generic;

public class CryotideCharacterSetup : EditorWindow
{
    [MenuItem("Cryotide/1. Оживить Елену (Неон + Avatar)")]
    public static void SetupElena() => SetupHero("Elena");

    [MenuItem("Cryotide/2. Оживить Кая (Неон + Avatar)")]
    public static void SetupKai() => SetupHero("Kai");

    [MenuItem("Cryotide/3. Оживить Киру (Неон + Avatar)")]
    public static void SetupKira() => SetupHero("Kira");

    [MenuItem("Cryotide/4. Оживить Бориса (Неон + Avatar)")]
    public static void SetupBoris() => SetupHero("Boris");

    public static void SetupHero(string heroId)
    {
        string objName = $"{heroId}_Rigged";
        GameObject hero = GameObject.Find(objName);
        if (hero == null)
        {
            Debug.LogError($"[Cryotide] Не найден объект {objName} на сцене!");
            return;
        }

        foreach (var smr in hero.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            foreach (var mat in smr.sharedMaterials)
            {
                if (mat == null) continue;
                mat.EnableKeyword("_EMISSION");
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                mat.SetColor("_EmissionColor", Color.white * 4.5f);
                EditorUtility.SetDirty(mat);
            }
        }

        Volume vol = UnityEngine.Object.FindFirstObjectByType<Volume>();
        if (vol != null && vol.profile != null && vol.profile.TryGet(out Bloom bloom))
        {
            bloom.threshold.overrideState = true;
            bloom.threshold.value = 1.0f;
            bloom.intensity.overrideState = true;
            bloom.intensity.value = 1.5f;
            EditorUtility.SetDirty(vol.profile);
        }

        string animDir = $"Assets/_Cryotide25D/Animations/{heroId}";
        if (!Directory.Exists(animDir)) Directory.CreateDirectory(animDir);

        Avatar humanAvatar = BuildStandardHumanoidAvatar(hero, $"{animDir}/{heroId}_Avatar.asset", $"{heroId}_Avatar");

        Animator anim = hero.GetComponent<Animator>();
        if (anim == null) anim = hero.AddComponent<Animator>();
        anim.avatar = humanAvatar;
        anim.applyRootMotion = false;

        string[] ctrlGuids = AssetDatabase.FindAssets("Kira_Animator t:AnimatorController");
        if (ctrlGuids.Length == 0) ctrlGuids = AssetDatabase.FindAssets("PlayerAnimator t:AnimatorController");
        if (ctrlGuids.Length > 0)
            anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(AssetDatabase.GUIDToAssetPath(ctrlGuids[0]));

        EditorUtility.SetDirty(hero);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"<color=cyan><b>[Cryotide] {heroId} готов! Humanoid Avatar валиден: {humanAvatar != null && humanAvatar.isValid}.</b></color>");
    }

    public static Avatar BuildStandardHumanoidAvatar(GameObject root, string savePath, string avatarName)
    {
        var map = new Dictionary<string, string>
        {
            {"Hips","Hips"}, {"Spine","Spine"}, {"Chest","Chest"}, {"Neck","Neck"}, {"Head","Head"},
            {"LeftShoulder","LeftShoulder"}, {"LeftUpperArm","LeftArm"}, {"LeftLowerArm","LeftForeArm"}, {"LeftHand","LeftHand"},
            {"RightShoulder","RightShoulder"}, {"RightUpperArm","RightArm"}, {"RightLowerArm","RightForeArm"}, {"RightHand","RightHand"},
            {"LeftUpperLeg","LeftUpLeg"}, {"LeftLowerLeg","LeftLeg"}, {"LeftFoot","LeftFoot"}, {"LeftToes","LeftToeBase"},
            {"RightUpperLeg","RightUpLeg"}, {"RightLowerLeg","RightLeg"}, {"RightFoot","RightFoot"}, {"RightToes","RightToeBase"}
        };

        var humanBones = new List<HumanBone>();
        foreach (var kv in map)
            humanBones.Add(new HumanBone { humanName = kv.Key, boneName = kv.Value, limit = new HumanLimit { useDefaultValues = true } });

        var skeletonBones = new List<SkeletonBone>();
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            skeletonBones.Add(new SkeletonBone { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale });

        var desc = new HumanDescription
        {
            human = humanBones.ToArray(),
            skeleton = skeletonBones.ToArray(),
            upperArmTwist = 0.5f,
            lowerArmTwist = 0.5f,
            upperLegTwist = 0.5f,
            lowerLegTwist = 0.5f,
            armStretch = 0.05f,
            legStretch = 0.05f,
            feetSpacing = 0f,
            hasTranslationDoF = false
        };

        Avatar av = AvatarBuilder.BuildHumanAvatar(root, desc);
        av.name = avatarName;
        if (File.Exists(savePath)) AssetDatabase.DeleteAsset(savePath);
        AssetDatabase.CreateAsset(av, savePath);
        return av;
    }
}

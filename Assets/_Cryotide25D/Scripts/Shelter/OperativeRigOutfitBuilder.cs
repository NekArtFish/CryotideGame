using UnityEngine;

/// <summary>
/// Процедурный 3D-экипировщик: одевает только старые бестекстурные болванки (X-Bot),
/// а для авторских 3D-героев (_Rigged с текстурами) сохраняет родную геометрию и материалы.
/// </summary>
public class OperativeRigOutfitBuilder : MonoBehaviour
{
    private Renderer visorRenderer, hoodRenderer, coatRenderer, stringRenderer;
    private Transform leftShoulder, rightShoulder, chestBone, headBone;
    private GameObject backBowRoot;
    private ParticleSystem breathSteam;
    private string lastClassId = "";
    private float coldFactor;
    private bool isBuilt;
    private bool isCustomHeroModel;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BootstrapOutfitter()
    {
        var watcher = new GameObject("OperativeOutfitter_Bootstrap");
        DontDestroyOnLoad(watcher);
        watcher.AddComponent<OutfitterSceneWatcher>();
    }

    private class OutfitterSceneWatcher : MonoBehaviour
    {
        private float scanTimer;
        void Update()
        {
            scanTimer -= Time.unscaledDeltaTime;
            if (scanTimer > 0f) return;
            scanTimer = 0.5f;

            foreach (var anim in Object.FindObjectsByType<Animator>(FindObjectsSortMode.None))
            {
                if (!anim.isHuman) continue;
                Transform root = anim.transform.parent != null && anim.transform.parent.GetComponent<CharacterController>() != null
                    ? anim.transform.parent : anim.transform;
                if (root.GetComponent<OperativeRigOutfitBuilder>() == null)
                    root.gameObject.AddComponent<OperativeRigOutfitBuilder>();
            }
        }
    }

    void Start() => BuildGearOnBones();

    void Update()
    {
        if (!isBuilt) return;
        if (!isCustomHeroModel)
        {
            var cur = CrewRosterState.Active;
            if (cur != null && cur.Id != lastClassId) { lastClassId = cur.Id; UpdateGearColors(cur); }
        }
        UpdateColdAndBowVisibility();
    }

    private bool HasAuthorModel()
    {
        if (name.Contains("_Rigged")) return true;
        foreach (var smr in GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (smr.sharedMaterial != null && smr.sharedMaterial.mainTexture != null)
                return true;
        }
        return false;
    }

    private void BuildGearOnBones()
    {
        if (isBuilt) return;
        Animator anim = GetComponentInChildren<Animator>();
        bool isHuman = anim != null && anim.isHuman;
        headBone = isHuman ? anim.GetBoneTransform(HumanBodyBones.Head) : transform;
        chestBone = isHuman ? anim.GetBoneTransform(HumanBodyBones.UpperChest) ?? anim.GetBoneTransform(HumanBodyBones.Chest) : transform;
        leftShoulder = isHuman ? anim.GetBoneTransform(HumanBodyBones.LeftUpperArm) : null;
        rightShoulder = isHuman ? anim.GetBoneTransform(HumanBodyBones.RightUpperArm) : null;
        Transform hips = isHuman ? anim.GetBoneTransform(HumanBodyBones.Hips) : transform;

        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        isCustomHeroModel = HasAuthorModel();

        if (!isCustomHeroModel)
        {
            foreach (var smr in GetComponentsInChildren<SkinnedMeshRenderer>())
                smr.material = new Material(lit) { color = new Color(0.11f, 0.13f, 0.16f) };

            hoodRenderer = AddPart(headBone, PrimitiveType.Sphere, "Tactical_Hood", new Vector3(0f, 0.10f, -0.02f), new Vector3(0.24f, 0.25f, 0.26f), lit, new Color(0.16f, 0.19f, 0.22f));
            visorRenderer = AddPart(headBone, PrimitiveType.Cube, "Tactical_HDR_Visor", new Vector3(0f, 0.085f, 0.115f), new Vector3(0.175f, 0.052f, 0.055f), lit, Color.cyan);
            AddPart(chestBone, PrimitiveType.Cube, "Chest_ArmorPlate", new Vector3(0f, 0.06f, 0.055f), new Vector3(0.35f, 0.25f, 0.23f), lit, new Color(0.08f, 0.10f, 0.13f));
            coatRenderer = AddPart(hips, PrimitiveType.Cylinder, "Tactical_CoatSkirt", new Vector3(0f, -0.14f, -0.01f), new Vector3(0.37f, 0.22f, 0.27f), lit, new Color(0.15f, 0.18f, 0.21f));
            AddPart(hips, PrimitiveType.Cube, "Utility_Belt", new Vector3(0f, 0.02f, 0f), new Vector3(0.36f, 0.07f, 0.26f), lit, new Color(0.06f, 0.07f, 0.09f));

            BuildBackBowAndBreath(chestBone, headBone, lit);
            ApplyDefaultOrClassGlow();
        }
        else
        {
            BuildBreathOnly(headBone, lit);
        }

        isBuilt = true;
    }

    private void BuildBreathOnly(Transform head, Shader lit)
    {
        if (head == null) return;
        GameObject steamGo = new GameObject("Breath_FrostSteam");
        steamGo.transform.SetParent(head, false);
        steamGo.transform.localPosition = new Vector3(0f, 0.02f, 0.13f);
        breathSteam = steamGo.AddComponent<ParticleSystem>();
        var main = breathSteam.main;
        main.startLifetime = 1.1f; main.startSpeed = 0.28f; main.startSize = 0.06f;
        main.startColor = new Color(0.85f, 0.93f, 1f, 0.24f); main.simulationSpace = ParticleSystemSimulationSpace.World;
        var em = breathSteam.emission; em.rateOverTime = 0f;
        var rend = steamGo.GetComponent<ParticleSystemRenderer>();
        rend.material = new Material(Shader.Find("Particles/Standard Unlit") ?? lit) { color = new Color(0.85f, 0.93f, 1f, 0.25f) };
    }

    private void ApplyDefaultOrClassGlow()
    {
        if (CrewRosterState.Active != null) { UpdateGearColors(CrewRosterState.Active); return; }
        if (visorRenderer != null) visorRenderer.material = JanusVisualPolisher.CreateGlowMat(new Color(0.12f, 0.92f, 1f), 2.4f);
        if (stringRenderer != null) stringRenderer.material = JanusVisualPolisher.CreateGlowMat(new Color(0.15f, 0.9f, 1f), 2.0f);
    }

    private void BuildBackBowAndBreath(Transform chest, Transform head, Shader lit)
    {
        backBowRoot = new GameObject("Back_ThalassaBow");
        backBowRoot.transform.SetParent(chest, false);
        backBowRoot.transform.localPosition = new Vector3(-0.04f, 0.05f, -0.14f);
        backBowRoot.transform.localRotation = Quaternion.Euler(0f, 0f, 34f);

        AddPart(backBowRoot.transform, PrimitiveType.Cube, "Bow_Riser", Vector3.zero, new Vector3(0.035f, 0.34f, 0.045f), lit, new Color(0.07f, 0.08f, 0.10f));
        var upper = AddPart(backBowRoot.transform, PrimitiveType.Cube, "Bow_UpperLimb", new Vector3(0f, 0.28f, 0.05f), new Vector3(0.025f, 0.28f, 0.02f), lit, new Color(0.12f, 0.14f, 0.17f));
        upper.transform.localRotation = Quaternion.Euler(-24f, 0f, 0f);
        var lower = AddPart(backBowRoot.transform, PrimitiveType.Cube, "Bow_LowerLimb", new Vector3(0f, -0.28f, 0.05f), new Vector3(0.025f, 0.28f, 0.02f), lit, new Color(0.12f, 0.14f, 0.17f));
        lower.transform.localRotation = Quaternion.Euler(24f, 0f, 0f);
        stringRenderer = AddPart(backBowRoot.transform, PrimitiveType.Cube, "Bow_ThalassaString", new Vector3(0f, 0f, 0.10f), new Vector3(0.008f, 0.78f, 0.008f), lit, Color.cyan);

        BuildBreathOnly(head, lit);
    }

    private void UpdateColdAndBowVisibility()
    {
        bool hasActiveHandBow = GetComponentInChildren<SyzygyBowCombat>() != null;
        if (backBowRoot != null) backBowRoot.SetActive(!hasActiveHandBow);

        bool isFreezing = hasActiveHandBow || transform.position.y > 6.5f;
        coldFactor = Mathf.MoveTowards(coldFactor, isFreezing ? 1f : 0f, Time.deltaTime * 1.5f);
        if (breathSteam != null) { var em = breathSteam.emission; em.rateOverTime = coldFactor > 0.3f ? 3.5f : 0f; }
    }

    void LateUpdate()
    {
        if (coldFactor <= 0.05f || leftShoulder == null || rightShoulder == null) return;
        float shiver = Mathf.Sin(Time.time * 28f) * 1.6f * coldFactor;
        leftShoulder.localRotation *= Quaternion.Euler(14f * coldFactor, 12f * coldFactor, shiver);
        rightShoulder.localRotation *= Quaternion.Euler(14f * coldFactor, -12f * coldFactor, -shiver);
        if (chestBone != null) chestBone.localRotation *= Quaternion.Euler(8f * coldFactor, 0f, 0f);
    }

    private void UpdateGearColors(IOperativeClassModule op)
    {
        Color coatTint = Color.Lerp(op.SuitTint, new Color(0.14f, 0.17f, 0.20f), 0.55f);
        if (hoodRenderer != null) hoodRenderer.material.color = coatTint * 1.1f;
        if (coatRenderer != null) coatRenderer.material.color = coatTint;
        Color glow = op.Id == "eng_kai" ? new Color(1f, 0.52f, 0.06f) : op.Id == "med_elena" ? new Color(0.15f, 0.95f, 0.72f)
            : op.Id == "car_boris" ? new Color(0.25f, 0.75f, 1f) : new Color(0.12f, 0.92f, 1f);
        if (visorRenderer != null) visorRenderer.material = JanusVisualPolisher.CreateGlowMat(glow, 2.4f);
        if (stringRenderer != null) stringRenderer.material = JanusVisualPolisher.CreateGlowMat(new Color(0.15f, 0.9f, 1f), 2.0f);
    }

    private Renderer AddPart(Transform p, PrimitiveType t, string n, Vector3 pos, Vector3 scl, Shader sh, Color c)
    {
        var go = GameObject.CreatePrimitive(t); go.name = n; Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(p, false); go.transform.localPosition = pos; go.transform.localScale = scl;
        var r = go.GetComponent<Renderer>(); r.material = new Material(sh) { color = c }; return r;
    }
}

using UnityEngine;

/// <summary>
/// Процедурный 3D-экипировщик персонажа: надевает капюшон, нагрудную разгрузку и светящийся HDR-визор класса.
/// </summary>
public class OperativeRigOutfitBuilder : MonoBehaviour
{
    private Renderer visorRenderer;
    private Renderer hoodRenderer;
    private string lastClassId = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AttachToActiveHero()
    {
        var shelterHero = Object.FindFirstObjectByType<ShelterPlayerMover>();
        if (shelterHero != null && shelterHero.GetComponent<OperativeRigOutfitBuilder>() == null)
            shelterHero.gameObject.AddComponent<OperativeRigOutfitBuilder>();

        var raidHero = Object.FindFirstObjectByType<HeroLocomotion25D>();
        if (raidHero != null && raidHero.GetComponent<OperativeRigOutfitBuilder>() == null)
            raidHero.gameObject.AddComponent<OperativeRigOutfitBuilder>();
    }

    void Start() => BuildGearOnBones();

    void Update()
    {
        var cur = CrewRosterState.Active;
        if (cur != null && cur.Id != lastClassId)
        {
            lastClassId = cur.Id;
            UpdateGearColors(cur);
        }
    }

    private void BuildGearOnBones()
    {
        Animator anim = GetComponentInChildren<Animator>();
        Transform headBone = anim != null && anim.isHuman ? anim.GetBoneTransform(HumanBodyBones.Head) : null;
        Transform chestBone = anim != null && anim.isHuman ? anim.GetBoneTransform(HumanBodyBones.Chest) : null;

        if (headBone == null) headBone = transform;
        if (chestBone == null) chestBone = transform;

        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

        // 1. Тактический капюшон / шлем поверх головы
        GameObject hood = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hood.name = "Tactical_Hood";
        Destroy(hood.GetComponent<Collider>());
        hood.transform.SetParent(headBone, false);
        hood.transform.localPosition = headBone == transform ? new Vector3(0f, 1.66f, -0.02f) : new Vector3(0f, 0.11f, -0.02f);
        hood.transform.localScale = new Vector3(0.24f, 0.25f, 0.26f);
        hoodRenderer = hood.GetComponent<Renderer>();
        hoodRenderer.material = new Material(lit);

        // 2. Светящийся тактический HDR-визор на уровне глаз
        GameObject visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visor.name = "Tactical_HDR_Visor";
        Destroy(visor.GetComponent<Collider>());
        visor.transform.SetParent(headBone, false);
        visor.transform.localPosition = headBone == transform ? new Vector3(0f, 1.65f, 0.11f) : new Vector3(0f, 0.09f, 0.11f);
        visor.transform.localScale = new Vector3(0.17f, 0.055f, 0.06f);
        visorRenderer = visor.GetComponent<Renderer>();

        // 3. Нагрудный модуль экзо-разгрузки
        GameObject rig = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rig.name = "Chest_ExoRig";
        Destroy(rig.GetComponent<Collider>());
        rig.transform.SetParent(chestBone, false);
        rig.transform.localPosition = chestBone == transform ? new Vector3(0f, 1.25f, 0.04f) : new Vector3(0f, 0.08f, 0.05f);
        rig.transform.localScale = new Vector3(0.34f, 0.24f, 0.24f);
        rig.GetComponent<Renderer>().material = new Material(lit) { color = new Color(0.08f, 0.10f, 0.13f) };

        if (CrewRosterState.Active != null) UpdateGearColors(CrewRosterState.Active);
    }

    private void UpdateGearColors(IOperativeClassModule op)
    {
        if (hoodRenderer != null) hoodRenderer.material.color = op.SuitTint * 1.15f;
        if (visorRenderer != null)
        {
            Color glow = op.Id == "eng_kai" ? new Color(1f, 0.52f, 0.06f)
                : (op.Id == "med_elena" ? new Color(0.15f, 0.95f, 0.72f)
                : (op.Id == "car_boris" ? new Color(0.25f, 0.75f, 1f) : new Color(0.12f, 0.92f, 1f)));
            visorRenderer.material = JanusVisualPolisher.CreateGlowMat(glow, 2.4f);
        }
    }
}

using UnityEngine;

/// <summary>
/// Модуль 1: Контроллер 2.5D-движения героя (WASD + управление одной мышкой Point & Click, нагрузка веса и лестницы).
/// </summary>
public class HeroLocomotion25D : MonoBehaviour
{
    public bool IsCrouching { get; private set; }
    public bool IsHiddenInShadow { get; private set; }
    public bool IsOnUpperFloor => transform.position.y > 2.2f;

    public float runSpeed = 2.65f;
    public float crouchSpeed = 1.65f;
    public float modelYawOffset = 0f;
    public float frontLaneZ = -0.75f;
    public float backLaneZ = 1.25f;

    public float standJumpForce = 8.4f;
    public float crouchLungeSpeed = 6.2f;
    public float gravity = 20f;

    private Animator anim;
    private Transform visualModel;
    private CapsuleCollider bodyCollider;
    private HeroSprintAndNoiseModule sprintModule;
    private PointAndClickNavigator mouseNav;
    private bool isOnBackLane, isJumping, landInCrouch;
    private float verticalVelocity, lungeVelocityX, rollTimer, ledgeHangTimer, hackJumpCooldown, fallPeakY;
    private Vector3 ledgeTargetPos;

    void Awake()
    {
        sprintModule = GetComponent<HeroSprintAndNoiseModule>() ?? gameObject.AddComponent<HeroSprintAndNoiseModule>();
        mouseNav = GetComponent<PointAndClickNavigator>() ?? gameObject.AddComponent<PointAndClickNavigator>();
    }

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        if (anim != null) { anim.applyRootMotion = false; visualModel = anim.transform; }
        bodyCollider = GetComponent<CapsuleCollider>() ?? gameObject.AddComponent<CapsuleCollider>();
        bodyCollider.radius = 0.25f;
        fallPeakY = transform.position.y;
        SetCrouch(false);
        if (FindFirstObjectByType<Cryotide25D.UI.VisorLineOfSightOverlay>() == null) gameObject.AddComponent<Cryotide25D.UI.VisorLineOfSightOverlay>();
    }

    void Update()
    {
        if (HackingTerminal.IsHackingNow || SectorB7InteractiveZones.IsLootWindowOpen || StormAndWeightSystem.IsInventoryOpen || TwoPanelLootOverlay.IsOpen)
        { hackJumpCooldown = 0.25f; UpdateAnimator(0f); return; }
        if (hackJumpCooldown > 0f) hackJumpCooldown -= Time.unscaledDeltaTime;

        if (ledgeHangTimer > 0f)
        {
            ledgeHangTimer -= Time.unscaledDeltaTime;
            transform.position = Vector3.Lerp(transform.position, ledgeTargetPos, Time.unscaledDeltaTime * 14f);
            fallPeakY = transform.position.y;
            return;
        }
        Vector3 pos = transform.position;
        float prevZ = pos.z;

        if (!isJumping && rollTimer <= 0f && Input.GetKeyDown(KeyCode.C) && (!IsCrouching || !HeroPhysicsProbes25D.IsBlockedAt(transform, pos, false)))
            SetCrouch(!IsCrouching);

        float inputZ = Input.GetAxisRaw("Vertical");
        float inputX = Input.GetAxisRaw("Horizontal");
        bool mouseSprint = false;

        bool manualInput = Mathf.Abs(inputX) > 0.05f || Mathf.Abs(inputZ) > 0.05f || Input.GetKeyDown(KeyCode.Escape);
        if (manualInput && mouseNav != null && mouseNav.HasMoveTarget)
            mouseNav.CancelNavigation();

        if (!manualInput && mouseNav != null && mouseNav.HasMoveTarget)
        {
            Vector3 tgt = mouseNav.MoveTarget;
            bool needUpper = tgt.y > 2.2f;
            bool onUpper = pos.y > 2.2f;
            float dx = tgt.x - pos.x;

            if (needUpper != onUpper)
            {
                float stairEntryX = onUpper ? 11.5f : 6.5f;
                if (Mathf.Abs(pos.x - stairEntryX) > 0.75f && ((onUpper && pos.x > 11.5f) || (!onUpper && 6.5f > pos.x)))
                    dx = stairEntryX - pos.x;
                inputZ = 1f;
            }
            else inputZ = mouseNav.WantBackLaneCrouch ? 1f : -1f;

            if (Mathf.Abs(dx) > 0.28f)
            {
                inputX = Mathf.Sign(dx);
                mouseSprint = mouseNav.WantSprint;
            }
            else
            {
                if (mouseNav.WantBackLaneCrouch && !IsCrouching) SetCrouch(true);
                mouseNav.CancelNavigation();
            }
        }

        if (inputZ > 0.2f) isOnBackLane = true;
        else if (-0.2f > inputZ) isOnBackLane = false;

        float nextZ = Mathf.MoveTowards(pos.z, isOnBackLane ? backLaneZ : frontLaneZ, 7.5f * Time.deltaTime);
        bool isMovingZ = Mathf.Abs(nextZ - prevZ) > 0.001f;

        float faceDir = Mathf.Abs(inputX) > 0.05f ? Mathf.Sign(inputX) : (transform.forward.x >= 0f ? 1f : -1f);
        if (Mathf.Abs(inputX) > 0.05f && rollTimer <= 0f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, (inputX > 0f ? 90f : -90f) + modelYawOffset, 0f), Time.deltaTime * 20f);
        else if (isMovingZ && rollTimer <= 0f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, ((nextZ - prevZ) > 0f ? 0f : 180f) + modelYawOffset, 0f), Time.deltaTime * 16f);

        float curWeight = StormAndWeightSystem.Instance != null ? StormAndWeightSystem.Instance.CurrentWeight : 0f;
        float weightMult = Mathf.Lerp(1.0f, 0.45f, Mathf.Clamp01(curWeight / 25f));
        bool wantSprint = !IsCrouching && (mouseSprint || Input.GetKey(KeyCode.LeftShift));
        float sprintMult = wantSprint ? 1.85f : 1.0f;

        float speed = SectorParanoiaAndBodies.IsDraggingBody
            ? runSpeed * (IsCrouching ? 0.55f : 0.85f) * weightMult
            : (IsCrouching ? crouchSpeed : runSpeed * sprintMult) * weightMult;

        if (rollTimer > 0f)
        {
            rollTimer -= Time.deltaTime;
            float rollX = pos.x + lungeVelocityX * weightMult * Time.deltaTime;
            pos = HeroPhysicsProbes25D.ResolvePlanarMove(transform, pos, new Vector3(rollX, pos.y, nextZ), true);
            if (rollTimer <= 0f) lungeVelocityX = 0f;
        }
        else
        {
            float nextX = pos.x + inputX * speed * Time.deltaTime;
            float stepGroundY = HeroPhysicsProbes25D.DetectGroundY(transform, new Vector3(nextX, pos.y + 0.5f, nextZ));
            float checkY = (!isJumping && stepGroundY > pos.y && 0.65f >= stepGroundY - pos.y) ? stepGroundY : pos.y;
            pos = HeroPhysicsProbes25D.ResolvePlanarMove(transform, pos, new Vector3(nextX, checkY, nextZ), IsCrouching);
        }
        IsHiddenInShadow = (isOnBackLane && 0.12f > Mathf.Abs(pos.z - backLaneZ) && IsCrouching);

        if (!isJumping && rollTimer <= 0f && 0f >= hackJumpCooldown && !SectorParanoiaAndBodies.IsDraggingBody && Input.GetKeyDown(KeyCode.Space))
        {
            if (IsCrouching) { rollTimer = 0.28f; lungeVelocityX = faceDir * crouchLungeSpeed; }
            else { isJumping = true; landInCrouch = false; verticalVelocity = standJumpForce; lungeVelocityX = 0f; fallPeakY = pos.y; }
        }
        if (isJumping && Input.GetKeyDown(KeyCode.C)) landInCrouch = true;

        float groundY = HeroPhysicsProbes25D.DetectGroundY(transform, pos);
        if (isJumping || pos.y > groundY + 0.35f)
        {
            if (!isJumping) { isJumping = true; fallPeakY = pos.y; }
            if (pos.y > fallPeakY) fallPeakY = pos.y;
            verticalVelocity -= gravity * Time.deltaTime; pos.y += verticalVelocity * Time.deltaTime;

            if (verticalVelocity > -2.5f && HeroPhysicsProbes25D.TryDetectLedge(transform, pos, faceDir, IsCrouching, out Vector3 climbTarget))
            { isJumping = false; verticalVelocity = 0f; lungeVelocityX = 0f; SetCrouch(landInCrouch || HeroPhysicsProbes25D.IsBlockedAt(transform, climbTarget, false)); ledgeHangTimer = 0.24f; ledgeTargetPos = climbTarget; return; }

            if (verticalVelocity > 0f && HeroPhysicsProbes25D.HasCeilingAbove(transform, pos, IsCrouching)) verticalVelocity = -1f;
            groundY = HeroPhysicsProbes25D.DetectGroundY(transform, pos);
            if (groundY >= pos.y && 0f >= verticalVelocity)
            {
                float fallHeight = fallPeakY - groundY;
                if (fallHeight > 3.2f) AegisHealthAndAlertHUD.ApplyDamage(Mathf.Round((fallHeight - 2.6f) * 22f));
                pos.y = groundY; verticalVelocity = 0f; lungeVelocityX = 0f; isJumping = false; fallPeakY = groundY;
                SetCrouch(landInCrouch || HeroPhysicsProbes25D.IsBlockedAt(transform, pos, false));
            }
        }
        else { pos.y = Mathf.MoveTowards(pos.y, groundY, 25f * Time.deltaTime); fallPeakY = pos.y; }

        transform.position = pos;
        float planarMove = Mathf.Max(Mathf.Abs(inputX), isMovingZ ? 0.65f : 0f);
        UpdateAnimator(planarMove * sprintMult * weightMult);
    }

    private void SetCrouch(bool crouch)
    {
        IsCrouching = crouch;
        if (bodyCollider != null) { bodyCollider.height = crouch ? 0.95f : 1.8f; bodyCollider.center = new Vector3(0f, crouch ? 0.475f : 0.9f, 0f); }
        if (visualModel != null) { visualModel.localScale = crouch ? new Vector3(1.05f, 0.62f, 1.05f) : Vector3.one; visualModel.localRotation = crouch ? Quaternion.Euler(16f, 0f, 0f) : Quaternion.identity; }
        if (anim != null && anim.runtimeAnimatorController != null)
            foreach (var p in anim.parameters) if (p.type == AnimatorControllerParameterType.Bool && p.name.ToLower().Contains("crouch")) anim.SetBool(p.name, crouch);
    }

    private void UpdateAnimator(float moveFactor)
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;
        float speedVal = (moveFactor > 0.05f && !isJumping) ? (IsCrouching ? crouchSpeed : runSpeed * moveFactor) : 0f;
        foreach (var p in anim.parameters)
        {
            if (p.type == AnimatorControllerParameterType.Float) anim.SetFloat(p.name, speedVal);
            else if (p.type == AnimatorControllerParameterType.Bool && !p.name.ToLower().Contains("crouch")) anim.SetBool(p.name, speedVal > 0.1f);
        }
    }
}

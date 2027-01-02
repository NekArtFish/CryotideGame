using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ShelterPlayerMover : MonoBehaviour
{
    public float walkSpeed = 1.95f;
    public float jumpForce = 7.6f;
    public float gravity = 18f;
    public bool IsControlledByPlayer = true;

    private CharacterController controller;
    private Animator anim;
    private Transform visualModel;
    private PointAndClickNavigator mouseNav;
    private LineRenderer holoPathLine;
    private float verticalVel, blockedMsgTimer;
    private string blockedReason = "";
    private bool isCrouching, hitPropOnFinalLeg;
    private GUIStyle cachedBlockedStyle;

    private bool hasAutonomousTarget;
    private Vector3 autonomousTarget;

    private readonly List<Vector3> currentWaypoints = new List<Vector3>();
    private readonly List<Vector3> visualTrailPts = new List<Vector3>();
    private Vector3 lastTargetPos = new Vector3(float.NaN, float.NaN, float.NaN);

    void Start()
    {
        controller = GetComponent<CharacterController>();
        controller.stepOffset = 0.25f;
        controller.slopeLimit = 68f;
        anim = GetComponentInChildren<Animator>();
        mouseNav = GetComponent<PointAndClickNavigator>() ?? gameObject.AddComponent<PointAndClickNavigator>();
        if (anim != null) { anim.applyRootMotion = false; visualModel = anim.transform; }

        holoPathLine = gameObject.AddComponent<LineRenderer>();
        holoPathLine.startWidth = 0.08f; holoPathLine.endWidth = 0.08f;
        holoPathLine.sharedMaterial = JanusVisualPolisher.CreateGlowMat(new Color(0.15f, 0.92f, 1f), 2.2f);
        holoPathLine.positionCount = 0;

        JanusFieldUnitModule.EnsureOnBase();

        foreach (var other in FindObjectsByType<ShelterPlayerMover>(FindObjectsSortMode.None))
        {
            if (other != null && other != this && other.TryGetComponent<CharacterController>(out var otherCc))
                Physics.IgnoreCollision(controller, otherCc, true);
        }
    }

    public void SetAutonomousTarget(Vector3 pos)
    {
        autonomousTarget = pos;
        hasAutonomousTarget = true;
    }

    private float SnapFloorY(float y) => Mathf.Round(y / 4.0f) * 4.0f;

    void Update()
    {
        if (blockedMsgTimer > 0f) blockedMsgTimer -= Time.deltaTime;

        if (!IsControlledByPlayer)
        {
            if (holoPathLine != null) holoPathLine.positionCount = 0;
            if (mouseNav != null && mouseNav.HasMoveTarget) mouseNav.CancelNavigation();

            float autoH = 0f;
            if (hasAutonomousTarget)
            {
                float dx = autonomousTarget.x - transform.position.x;
                if (Mathf.Abs(dx) > 0.25f) autoH = Mathf.Sign(dx) * 0.55f;
                else hasAutonomousTarget = false;
            }

            Vector3 autoMove = new Vector3(autoH, 0f, 0f);
            if (autoMove.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(autoMove), Time.deltaTime * 8f);

            if (controller.isGrounded && 0f > verticalVel) verticalVel = -2f;
            verticalVel -= gravity * Time.deltaTime;
            controller.Move(new Vector3(autoMove.x * walkSpeed, verticalVel, 0f) * Time.deltaTime);
            SetAnimSpeed(Mathf.Abs(autoMove.x) * walkSpeed);
            return;
        }
        if (ShelterInteractable.IsReadingArchive || ShelterChestStation.IsOpen ||
            WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen || DevCheatOverlay.IsOpen ||
            SectorZeroBreachModule.IsMenuOpen || BlueprintGridAndSolarisModule.GridOpen ||
            BlueprintGridAndSolarisModule.SolarisOpen || FrostpunkReconModule.ReconWindowOpen ||
            JanusTacticalUI.IsOpen) { SetAnimSpeed(0f); return; }

        if (Input.GetKeyDown(KeyCode.C)) ToggleCrouch(!isCrouching);

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        float speedMult = isCrouching ? 0.55f : (Input.GetKey(KeyCode.LeftShift) ? 1.65f : 1f);

        bool manualInput = Mathf.Abs(h) > 0.05f || Mathf.Abs(v) > 0.05f ||
                           Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space);

        if (manualInput && mouseNav != null && mouseNav.HasMoveTarget)
        {
            mouseNav.CancelNavigation();
            currentWaypoints.Clear();
            lastTargetPos = new Vector3(float.NaN, float.NaN, float.NaN);
            holoPathLine.positionCount = 0;
        }

        if (!manualInput && mouseNav != null && mouseNav.HasMoveTarget)
        {
            Vector3 tgt = mouseNav.MoveTarget;
            float curFloorY = SnapFloorY(transform.position.y);
            float tgtFloorY = SnapFloorY(tgt.y);
            if (!ShelterComplexExpander.SectorZeroOpened && -2.0f > tgtFloorY)
            {
                mouseNav.CancelNavigation();
                currentWaypoints.Clear();
                holoPathLine.positionCount = 0;
                blockedReason = "🔒 ВХОД В БУНКЕР ЗАПЕЧАТАН (ВСКРОЙТЕ «SECTOR ZERO» У ПЕЧКИ СЛЕВА)";
                blockedMsgTimer = 2.6f; SetAnimSpeed(0f); return;
            }

            if (Vector3.Distance(tgt, lastTargetPos) > 0.1f || currentWaypoints.Count == 0)
            {
                lastTargetPos = tgt;
                BuildMultiFloorWaypoints(curFloorY, tgtFloorY, tgt, currentWaypoints);
                if (currentWaypoints.Count > 1) currentWaypoints.RemoveAt(0);
            }

            visualTrailPts.Clear();
            visualTrailPts.Add(transform.position + Vector3.up * 0.15f);
            visualTrailPts.AddRange(currentWaypoints);
            DrawHoloTrail(visualTrailPts);

            if (currentWaypoints.Count > 0)
            {
                Vector3 wp = currentWaypoints[0];
                float dx = wp.x - transform.position.x;
                float dy = (wp.y - 0.15f) - transform.position.y;
                float dz = wp.z - transform.position.z;

                bool isRampLeg = Mathf.Abs(dy) > 0.5f;
                bool isSteppingOntoStairZ = !isRampLeg && Mathf.Abs(dx) < 0.35f && Mathf.Abs(dz) > 0.25f && wp.z > 0.5f;

                if (isRampLeg || isSteppingOntoStairZ)
                {
                    float stepSpeed = walkSpeed * 1.4f;
                    Vector3 targetPos = new Vector3(wp.x, isRampLeg ? (wp.y - 0.15f) : transform.position.y, wp.z);
                    Vector3 next = Vector3.MoveTowards(transform.position, targetPos, stepSpeed * Time.deltaTime);

                    controller.enabled = false;
                    transform.position = next;
                    controller.enabled = true;

                    Vector3 lookDir = new Vector3(wp.x - transform.position.x, 0f, wp.z - transform.position.z);
                    if (lookDir.sqrMagnitude > 0.001f)
                        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 15f);

                    SetAnimSpeed(stepSpeed);

                    float flatDist = Vector2.Distance(new Vector2(transform.position.x, transform.position.z), new Vector2(wp.x, wp.z));
                    if (flatDist < 0.15f && (!isRampLeg || Mathf.Abs(transform.position.y - (wp.y - 0.15f)) < 0.22f))
                        currentWaypoints.RemoveAt(0);
                    return;
                }

                float flatDistToWp = Vector2.Distance(new Vector2(transform.position.x, transform.position.z), new Vector2(wp.x, wp.z));
                bool isFinalSegment = currentWaypoints.Count == 1;

                if (flatDistToWp > 0.22f)
                {
                    h = Mathf.Clamp(dx * 3.5f, -1f, 1f);
                    v = Mathf.Clamp(dz * 4.0f, -1f, 1f);
                    if (!isCrouching) speedMult = mouseNav.WantSprint ? 1.65f : 1.0f;
                }
                else
                {
                    currentWaypoints.RemoveAt(0);
                }

                if (isFinalSegment && flatDistToWp < 1.15f && hitPropOnFinalLeg)
                    currentWaypoints.Clear();
            }

            if (currentWaypoints.Count == 0)
            {
                Transform autoObj = mouseNav.AutoInteractTarget;
                mouseNav.CancelNavigation();
                holoPathLine.positionCount = 0;
                lastTargetPos = new Vector3(float.NaN, float.NaN, float.NaN);
                if (autoObj != null)
                {
                    if (autoObj.GetComponent<ShelterChestStation>() != null) ShelterChestStation.OpenChest();
                    else if (autoObj.TryGetComponent<JanusTacticalUI>(out var janus)) janus.OpenTable(false);
                    else if (autoObj.GetComponentInParent<JanusFieldUnitModule>() != null) JanusFieldUnitModule.OpenFieldUnitUI();
                }
            }
        }
        else
        {
            currentWaypoints.Clear();
            lastTargetPos = new Vector3(float.NaN, float.NaN, float.NaN);
            holoPathLine.positionCount = 0;
        }
        Vector3 move = new Vector3(h, 0f, v * 0.85f);
        if (move.sqrMagnitude > 1f) move.Normalize();
        if (move.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(new Vector3(move.x, 0f, move.z)), Time.deltaTime * 12f);

        if (controller.isGrounded) { if (0f > verticalVel) verticalVel = -2f; if (!isCrouching && Input.GetKeyDown(KeyCode.Space)) verticalVel = jumpForce; }
        verticalVel -= gravity * Time.deltaTime;

        hitPropOnFinalLeg = false;
        controller.Move(new Vector3(move.x * walkSpeed * speedMult, verticalVel, move.z * walkSpeed * speedMult) * Time.deltaTime);

        Vector3 clamped = transform.position;
        clamped.x = Mathf.Clamp(clamped.x, clamped.y > -2.0f ? -15.3f : -18.8f, 15.3f);
        clamped.z = Mathf.Clamp(clamped.z, -0.95f, 1.05f);
        transform.position = clamped;
        SetAnimSpeed(new Vector2(move.x, move.z).magnitude * walkSpeed * speedMult);
    }

    private void BuildMultiFloorWaypoints(float curY, float tgtY, Vector3 finalTgt, List<Vector3> pts)
    {
        pts.Clear();
        pts.Add(transform.position + Vector3.up * 0.15f);
        float simY = curY, simX = transform.position.x;

        while (!Mathf.Approximately(simY, tgtY))
        {
            float nextY = tgtY > simY ? simY + 4.0f : simY - 4.0f;
            ShelterComplexExpander.GetShortestStairEndpoints(simY, nextY, simX, finalTgt.x, out float inX, out float outX);

            pts.Add(new Vector3(inX, simY + 0.15f, -0.60f));
            pts.Add(new Vector3(inX, simY + 0.15f, 0.98f));
            pts.Add(new Vector3(outX, nextY + 0.15f, 0.98f));
            pts.Add(new Vector3(outX, nextY + 0.15f, -0.60f));

            simY = nextY; simX = outX;
        }
        pts.Add(new Vector3(finalTgt.x, tgtY + 0.15f, Mathf.Clamp(finalTgt.z, -0.85f, 0.95f)));
    }

    private void DrawHoloTrail(List<Vector3> pts)
    {
        holoPathLine.positionCount = pts.Count;
        for (int i = 0; pts.Count > i; i++) holoPathLine.SetPosition(i, pts[i]);
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.GetComponent<ShelterPlayerMover>() != null) return;
        string colName = hit.collider.name;
        if (!colName.StartsWith("PhysicalStairRamp") && !colName.Contains("Floor") && !colName.Contains("Wall"))
            hitPropOnFinalLeg = true;
    }

    void OnGUI()
    {
        if (!IsControlledByPlayer || 0f >= blockedMsgTimer || Camera.main == null) return;
        if (cachedBlockedStyle == null)
        {
            cachedBlockedStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            cachedBlockedStyle.normal.textColor = new Color(1f, 0.78f, 0.25f);
        }
        Vector3 sp = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2.15f);
        if (0f >= sp.z) return;
        Rect r = new Rect(Mathf.Clamp(sp.x - 230f, 14f, Screen.width - 474f), Screen.height - sp.y - 16f, 460f, 28f);
        GUI.color = new Color(0.06f, 0.08f, 0.11f, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
        GUI.Label(r, blockedReason, cachedBlockedStyle);
    }

    private void ToggleCrouch(bool crouch) { isCrouching = crouch; controller.height = crouch ? 0.95f : 1.8f; controller.center = new Vector3(0f, crouch ? 0.475f : 0.9f, 0f); if (visualModel != null) visualModel.localScale = crouch ? new Vector3(1.05f, 0.62f, 1.05f) : Vector3.one; }
    private void SetAnimSpeed(float speed) { if (anim == null || anim.runtimeAnimatorController == null) return; foreach (var p in anim.parameters) { if (p.type == AnimatorControllerParameterType.Float) anim.SetFloat(p.name, speed); else if (p.type == AnimatorControllerParameterType.Bool) anim.SetBool(p.name, speed > 0.1f); } }
}

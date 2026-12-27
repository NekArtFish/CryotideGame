using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Навигатор и контроллер 2.5D-базы: строгие 2 линии глубины, физические трапы и голографический след маршрута.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class ShelterPlayerMover : MonoBehaviour
{
    public float walkSpeed = 5.4f;
    public float jumpForce = 7.6f;
    public float gravity = 18f;

    private CharacterController controller;
    private Animator anim;
    private Transform visualModel;
    private PointAndClickNavigator mouseNav;
    private LineRenderer holoPathLine;
    private float verticalVel, blockedMsgTimer;
    private string blockedReason = "";
    private bool isCrouching, onStairRamp;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        controller.stepOffset = 0.85f;
        controller.slopeLimit = 68f;
        anim = GetComponentInChildren<Animator>();
        mouseNav = GetComponent<PointAndClickNavigator>() ?? gameObject.AddComponent<PointAndClickNavigator>();
        if (anim != null) { anim.applyRootMotion = false; visualModel = anim.transform; }

        holoPathLine = gameObject.AddComponent<LineRenderer>();
        holoPathLine.startWidth = 0.08f; holoPathLine.endWidth = 0.08f;
        holoPathLine.material = JanusVisualPolisher.CreateGlowMat(new Color(0.15f, 0.92f, 1f), 2.2f);
        holoPathLine.positionCount = 0;
    }

    private float SnapFloorY(float y) => Mathf.Round(y / 4.0f) * 4.0f;

    void Update()
    {
        if (blockedMsgTimer > 0f) blockedMsgTimer -= Time.deltaTime;
        if (ShelterInteractable.IsReadingArchive || ShelterChestStation.IsOpen ||
            WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen || DevCheatOverlay.IsOpen ||
            SectorZeroBreachModule.IsMenuOpen || BlueprintGridAndSolarisModule.GridOpen ||
            BlueprintGridAndSolarisModule.SolarisOpen || FrostpunkReconModule.ReconWindowOpen) { SetAnimSpeed(0f); return; }

        if (Input.GetKeyDown(KeyCode.C)) ToggleCrouch(!isCrouching);

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        float speedMult = isCrouching ? 0.55f : 1f;

        if (0.05f > Mathf.Abs(h) && 0.05f > Mathf.Abs(v) && mouseNav != null && mouseNav.HasMoveTarget)
        {
            Vector3 tgt = mouseNav.MoveTarget;
            float curFloorY = SnapFloorY(transform.position.y);
            float tgtFloorY = SnapFloorY(tgt.y);

            if (!ShelterComplexExpander.SectorZeroOpened && -2.0f > tgtFloorY)
            {
                mouseNav.CancelNavigation(); holoPathLine.positionCount = 0;
                blockedReason = "🔒 ВХОД В БУНКЕР ЗАПЕЧАТАН (ВСКРОЙТЕ «SECTOR ZERO» У ПЕЧКИ СЛЕВА)";
                blockedMsgTimer = 2.6f; SetAnimSpeed(0f); return;
            }

            List<Vector3> pts = BuildMultiFloorWaypoints(curFloorY, tgtFloorY, tgt);
            DrawHoloTrail(pts);

            Vector3 wp = pts.Count > 1 ? pts[1] : tgt;
            float dx = wp.x - transform.position.x, dz = wp.z - transform.position.z;
            bool isRampLeg = pts.Count > 2 && Mathf.Abs(wp.y - transform.position.y) > 0.4f;

            if (isRampLeg)
            {
                // Плавный подъём/спуск по физическому трапу лестницы
                Vector3 next = Vector3.MoveTowards(transform.position, new Vector3(wp.x, wp.y + 0.04f, 0.98f), walkSpeed * 1.15f * Time.deltaTime);
                controller.enabled = false; transform.position = next; controller.enabled = true;
                Vector3 dir = new Vector3(wp.x - transform.position.x, 0f, 0f);
                if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(dir);
                SetAnimSpeed(walkSpeed);
                return;
            }
            if (Mathf.Abs(dx) > 0.22f || Mathf.Abs(dz) > 0.22f)
            {
                h = Mathf.Clamp(dx * 3.5f, -1f, 1f);
                v = Mathf.Clamp(dz * 4.0f, -1f, 1f);
                if (!isCrouching) speedMult = mouseNav.WantSprint ? 1.45f : 1.0f;
            }
            else
            {
                Transform autoObj = mouseNav.AutoInteractTarget;
                mouseNav.CancelNavigation(); holoPathLine.positionCount = 0;
                if (autoObj != null)
                {
                    if (autoObj.GetComponent<ShelterChestStation>() != null) ShelterChestStation.OpenChest();
                    else if (autoObj.TryGetComponent<JanusTacticalUI>(out var janus)) janus.OpenTable();
                }
            }
        }
        else
        {
            holoPathLine.positionCount = 0;
            // При ручной ходьбе A/D: если не зажата W (заход на заднюю линию лестницы) — держимся на передней линии Z = -0.45 мимо ступеней!
            if (Mathf.Abs(h) > 0.05f && 0.1f > v && !onStairRamp)
                v = Mathf.Clamp((-0.45f - transform.position.z) * 3.5f, -1f, 1f);
        }

        Vector3 move = new Vector3(h, 0f, v * 0.85f);
        if (move.sqrMagnitude > 1f) move.Normalize();
        if (move.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(new Vector3(move.x, 0f, move.z)), Time.deltaTime * 12f);

        if (controller.isGrounded) { if (0f > verticalVel) verticalVel = -2f; if (!isCrouching && Input.GetKeyDown(KeyCode.Space)) verticalVel = jumpForce; }
        verticalVel -= gravity * Time.deltaTime;
        controller.Move(new Vector3(move.x * walkSpeed * speedMult, verticalVel, move.z * walkSpeed * speedMult) * Time.deltaTime);

        Vector3 clamped = transform.position;
        clamped.x = Mathf.Clamp(clamped.x, clamped.y > -2.0f ? -15.3f : -18.8f, 15.3f);
        clamped.z = Mathf.Clamp(clamped.z, -0.95f, 1.05f);
        transform.position = clamped;
        SetAnimSpeed(new Vector2(move.x, move.z).magnitude * walkSpeed * speedMult);
    }

    private List<Vector3> BuildMultiFloorWaypoints(float curY, float tgtY, Vector3 finalTgt)
    {
        var pts = new List<Vector3> { transform.position + Vector3.up * 0.15f };
        float simY = curY, simX = transform.position.x;

        while (!Mathf.Approximately(simY, tgtY))
        {
            float nextY = tgtY > simY ? simY + 4.0f : simY - 4.0f;
            ShelterComplexExpander.GetShortestStairEndpoints(simY, nextY, simX, finalTgt.x, out float inX, out float outX);

            // 1. Идём по передней свободной линии Z = -0.45 строго до X входа на лестницу (никогда не зацепим лестницу под углом!)
            pts.Add(new Vector3(inX, simY + 0.15f, -0.45f));
            // 2. Переходим на заднюю линию лестницы Z = +0.98
            pts.Add(new Vector3(inX, simY + 0.15f, 0.98f));
            // 3. Поднимаемся/спускаемся по наклонному трапу
            pts.Add(new Vector3(outX, nextY + 0.15f, 0.98f));
            // 4. Выходим обратно на переднюю свободную линию Z = -0.45
            pts.Add(new Vector3(outX, nextY + 0.15f, -0.45f));

            simY = nextY; simX = outX;
        }
        pts.Add(new Vector3(finalTgt.x, tgtY + 0.15f, Mathf.Clamp(finalTgt.z, -0.75f, 0.45f)));
        return pts;
    }

    private void DrawHoloTrail(List<Vector3> pts)
    {
        holoPathLine.positionCount = pts.Count;
        for (int i = 0; pts.Count > i; i++) holoPathLine.SetPosition(i, pts[i]);
    }

    void OnControllerColliderHit(ControllerColliderHit hit) => onStairRamp = hit.collider.name.StartsWith("PhysicalStairRamp");

    void OnGUI()
    {
        if (0f >= blockedMsgTimer || Camera.main == null) return;
        Vector3 sp = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2.15f);
        if (0f >= sp.z) return;
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = new Color(1f, 0.78f, 0.25f);
        Rect r = new Rect(Mathf.Clamp(sp.x - 230f, 14f, Screen.width - 474f), Screen.height - sp.y - 16f, 460f, 28f);
        GUI.color = new Color(0.06f, 0.08f, 0.11f, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
        GUI.Label(r, blockedReason, st);
    }

    private void ToggleCrouch(bool crouch) { isCrouching = crouch; controller.height = crouch ? 0.95f : 1.8f; controller.center = new Vector3(0f, crouch ? 0.475f : 0.9f, 0f); if (visualModel != null) visualModel.localScale = crouch ? new Vector3(1.05f, 0.62f, 1.05f) : Vector3.one; }
    private void SetAnimSpeed(float speed) { if (anim == null || anim.runtimeAnimatorController == null) return; foreach (var p in anim.parameters) { if (p.type == AnimatorControllerParameterType.Float) anim.SetFloat(p.name, speed); else if (p.type == AnimatorControllerParameterType.Bool) anim.SetBool(p.name, speed > 0.1f); } }
}

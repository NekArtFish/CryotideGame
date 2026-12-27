using UnityEngine;

/// <summary>
/// Контроллер Киры на базе AURORA SITE 7: точный выход с лестницы на 2-й этаж без срыва вниз и Point & Click.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class ShelterPlayerMover : MonoBehaviour
{
    public float walkSpeed = 3.6f;
    public float jumpForce = 7.4f;
    public float gravity = 18f;

    private CharacterController controller;
    private Animator anim;
    private Transform visualModel;
    private PointAndClickNavigator mouseNav;
    private float verticalVel, blockedMsgTimer;
    private bool isCrouching;
    private int stairPhase;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        controller.stepOffset = 0.75f;
        controller.slopeLimit = 60f;
        anim = GetComponentInChildren<Animator>();
        mouseNav = GetComponent<PointAndClickNavigator>() ?? gameObject.AddComponent<PointAndClickNavigator>();
        if (anim != null) { anim.applyRootMotion = false; visualModel = anim.transform; }

        var leftFloor = GameObject.Find("Floor_B2_Left");
        if (leftFloor != null && leftFloor.transform.localScale.x > 3.2f)
        {
            leftFloor.transform.position += Vector3.left * 0.45f;
            leftFloor.transform.localScale -= new Vector3(0.9f, 0f, 0f);
        }
    }

    void Update()
    {
        if (blockedMsgTimer > 0f) blockedMsgTimer -= Time.deltaTime;
        if (ShelterInteractable.IsReadingArchive || ShelterChestStation.IsOpen ||
            WorkbenchBowModule.IsOpen || PolarTraderStation.IsOpen) { SetAnimSpeed(0f); return; }

        if (Input.GetKeyDown(KeyCode.C)) ToggleCrouch(!isCrouching);

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        float speedMult = isCrouching ? 0.55f : 1f;

        if (0.05f > Mathf.Abs(h) && 0.05f > Mathf.Abs(v) && mouseNav != null && mouseNav.HasMoveTarget)
        {
            Vector3 tgt = mouseNav.MoveTarget;
            bool targetUpper = tgt.y > 1.8f;
            bool currentlyUpper = transform.position.y > 1.8f;

            if (!ExpeditionBagData.UpperBridgeBuilt && targetUpper && -1.6f > tgt.x && !(currentlyUpper && -1.6f > transform.position.x))
            {
                mouseNav.CancelNavigation(); stairPhase = 0; blockedMsgTimer = 2.0f; SetAnimSpeed(0f); return;
            }

            float goalX = tgt.x, goalZ = tgt.z;
            if (stairPhase == 0 && targetUpper != currentlyUpper)
                stairPhase = (!currentlyUpper && transform.position.x > -4.6f) ? 1 : 2;

            if (stairPhase == 1)
            {
                if (transform.position.z > -0.45f && transform.position.x > -4.6f) { goalX = transform.position.x; goalZ = -0.80f; }
                else { goalX = -4.95f; goalZ = -0.80f; }
                if (0.35f > Mathf.Abs(transform.position.x - (-4.95f)) && 0.35f > Mathf.Abs(transform.position.z - (-0.80f)))
                    stairPhase = 2;
            }
            else if (stairPhase == 2)
            {
                float entryX = targetUpper ? -4.95f : 0.35f;
                goalX = entryX; goalZ = 0.55f;
                if (0.35f > Mathf.Abs(transform.position.x - entryX) && 0.35f > Mathf.Abs(transform.position.z - 0.55f))
                    stairPhase = 3;
            }
            else if (stairPhase == 3)
            {
                float exitX = targetUpper ? 0.35f : -4.95f;
                goalX = exitX; goalZ = 0.55f;
                // При подъёме на 2-й этаж переносим на настил перекрытия, как только достигли верхней площадки (y > 2.55)
                if (targetUpper && transform.position.y > 2.55f && transform.position.x > -0.35f)
                {
                    controller.enabled = false;
                    transform.position = new Vector3(0.45f, 3.15f, 0.55f);
                    controller.enabled = true;
                    stairPhase = 0;
                }
                else if (!targetUpper && 0.35f > Mathf.Abs(transform.position.x - exitX) && 1.8f >= transform.position.y)
                    stairPhase = 0;
            }
            else if (!currentlyUpper && transform.position.z > -0.45f &&
                     ((transform.position.x < -3.8f && tgt.x > -3.8f) || (transform.position.x > -3.8f && tgt.x < -3.8f)))
            {
                goalX = transform.position.x;
                goalZ = -0.80f;
            }

            float dx = goalX - transform.position.x, dz = goalZ - transform.position.z;
            if (Mathf.Abs(dx) > 0.20f || Mathf.Abs(dz) > 0.25f)
            {
                h = Mathf.Clamp(dx * 3f, -1f, 1f);
                v = Mathf.Clamp(dz * 3f, -1f, 1f);
                if (!isCrouching) speedMult = mouseNav.WantSprint ? 1.45f : 1.0f;
            }
            else
            {
                Transform autoObj = mouseNav.AutoInteractTarget;
                mouseNav.CancelNavigation(); stairPhase = 0;
                if (autoObj != null)
                {
                    if (autoObj.GetComponent<ShelterChestStation>() != null) ShelterChestStation.OpenChest();
                    else if (autoObj.TryGetComponent<JanusTacticalUI>(out var janus)) janus.OpenTable();
                }
            }
        }
        else stairPhase = 0;

        Vector3 move = new Vector3(h, 0f, v * 0.65f);
        if (move.sqrMagnitude > 1f) move.Normalize();

        if (move.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(new Vector3(move.x, 0f, move.z)), Time.deltaTime * 12f);

        if (controller.isGrounded)
        {
            if (0f > verticalVel) verticalVel = -2f;
            if (!isCrouching && Input.GetKeyDown(KeyCode.Space)) verticalVel = jumpForce;
        }
        verticalVel -= gravity * Time.deltaTime;

        controller.Move(new Vector3(move.x * walkSpeed * speedMult, verticalVel, move.z * walkSpeed * speedMult) * Time.deltaTime);

        Vector3 clamped = transform.position;
        clamped.x = Mathf.Clamp(clamped.x, -7.1f, 7.1f);
        clamped.z = Mathf.Clamp(clamped.z, -1.15f, 1.15f);
        transform.position = clamped;

        SetAnimSpeed(new Vector2(move.x, move.z).magnitude * walkSpeed * speedMult);
    }

    void OnGUI()
    {
        if (0f >= blockedMsgTimer || Camera.main == null) return;
        Vector3 sp = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2.15f);
        if (0f >= sp.z) return;
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = new Color(1f, 0.78f, 0.25f);
        Rect r = new Rect(Mathf.Clamp(sp.x - 165f, 14f, Screen.width - 344f), Screen.height - sp.y - 16f, 330f, 28f);
        GUI.color = new Color(0.06f, 0.08f, 0.11f, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
        GUI.Label(r, "⚠️ ТУДА НЕТ ПРОХОДА (НУЖЕН МОСТИК)", st);
    }

    private void ToggleCrouch(bool crouch)
    {
        isCrouching = crouch;
        controller.height = crouch ? 0.95f : 1.8f;
        controller.center = new Vector3(0f, crouch ? 0.475f : 0.9f, 0f);
        if (visualModel != null)
        {
            visualModel.localScale = crouch ? new Vector3(1.05f, 0.62f, 1.05f) : Vector3.one;
            visualModel.localRotation = crouch ? Quaternion.Euler(16f, 0f, 0f) : Quaternion.identity;
        }
    }

    private void SetAnimSpeed(float speed)
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;
        foreach (var p in anim.parameters)
        {
            if (p.type == AnimatorControllerParameterType.Float) anim.SetFloat(p.name, speed);
            else if (p.type == AnimatorControllerParameterType.Bool) anim.SetBool(p.name, speed > 0.1f);
        }
    }
}

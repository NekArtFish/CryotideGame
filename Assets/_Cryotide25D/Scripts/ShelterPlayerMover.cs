using UnityEngine;

/// <summary>
/// Контроллер перемещения Киры на базе AURORA SITE 7: поддержка WASD и управления одной мышкой (Point & Click).
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class ShelterPlayerMover : MonoBehaviour
{
    public float walkSpeed = 3.6f;
    public float gravity = 18f;

    private CharacterController controller;
    private Animator anim;
    private PointAndClickNavigator mouseNav;
    private float verticalVel;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponentInChildren<Animator>();
        mouseNav = GetComponent<PointAndClickNavigator>() ?? gameObject.AddComponent<PointAndClickNavigator>();
        if (anim != null) anim.applyRootMotion = false;
    }

    void Update()
    {
        if (ShelterInteractable.IsReadingArchive || ShelterChestStation.IsOpen) { SetAnimSpeed(0f); return; }

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        float speedMult = 1f;

        if (Mathf.Abs(h) < 0.05f && Mathf.Abs(v) < 0.05f && mouseNav != null && mouseNav.HasMoveTarget)
        {
            Vector3 tgt = mouseNav.MoveTarget;
            bool needUpper = tgt.y > 1.8f;
            bool onUpper = transform.position.y > 1.8f;
            float dx = tgt.x - transform.position.x;

            // Если цель на другом этаже, сначала направляем Киру к лестнице (X = -2.3)
            if (needUpper != onUpper && Mathf.Abs(transform.position.x - (-2.3f)) > 0.65f)
            {
                dx = -2.3f - transform.position.x;
                v = 0.6f;
            }
            else v = needUpper ? 0.6f : -0.4f;

            if (Mathf.Abs(dx) > 0.22f)
            {
                h = Mathf.Sign(dx);
                speedMult = mouseNav.WantSprint ? 1.45f : 1.0f;
            }
            else
            {
                Transform autoObj = mouseNav.AutoInteractTarget;
                mouseNav.CancelNavigation();
                if (autoObj != null)
                {
                    if (autoObj.GetComponent<ShelterChestStation>() != null) ShelterChestStation.OpenChest();
                    else if (autoObj.TryGetComponent<JanusTacticalUI>(out var janus)) janus.OpenTable();
                }
            }
        }

        Vector3 move = new Vector3(h, 0f, v * 0.5f);
        if (move.sqrMagnitude > 1f) move.Normalize();

        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(new Vector3(move.x, 0f, move.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 12f);
        }

        if (controller.isGrounded && verticalVel < 0f) verticalVel = -2f;
        verticalVel -= gravity * Time.deltaTime;

        Vector3 finalVel = new Vector3(move.x * walkSpeed * speedMult, verticalVel, move.z * walkSpeed * speedMult);
        controller.Move(finalVel * Time.deltaTime);

        Vector3 clamped = transform.position;
        clamped.x = Mathf.Clamp(clamped.x, -7.1f, 7.1f);
        clamped.z = Mathf.Clamp(clamped.z, -1.15f, 1.15f);
        transform.position = clamped;

        SetAnimSpeed(new Vector2(move.x, move.z).magnitude * walkSpeed * speedMult);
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


using UnityEngine;

/// <summary>
/// Свободное 2.5D-передвижение на базе AURORA SITE 7: ходьба во все 4 стороны [W/A/S/D] без жёстких рельсов и прыжок [Пробел].
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class ShelterPlayerMover : MonoBehaviour
{
    [Header("Физика и скорость")]
    public float moveSpeed = 4.6f;
    public float jumpForce = 7.2f;
    public float gravity = 20f;
    public float modelYawOffset = 0f;

    [Header("Границы глубины коридора (Z)")]
    public float minZ = -1.25f;
    public float maxZ = 1.15f;

    private CharacterController controller;
    private Animator anim;
    private float verticalVelocity;

    void Start()
    {
        var oldCap = GetComponent<CapsuleCollider>();
        if (oldCap != null) Destroy(oldCap);

        controller = GetComponent<CharacterController>();
        controller.slopeLimit = 60f;
        controller.stepOffset = 0.65f;
        controller.radius = 0.22f;
        controller.height = 1.8f;
        controller.center = new Vector3(0f, 0.9f, 0f);

        anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.applyRootMotion = false;
    }

    void Update()
    {
        if (ShelterInteractable.IsReadingArchive || HackingTerminal.IsHackingNow)
        {
            SetAnimSpeed(0f);
            return;
        }

        float inputX = Input.GetAxisRaw("Horizontal");
        float inputZ = Input.GetAxisRaw("Vertical");

        Vector3 moveDir = new Vector3(inputX, 0f, inputZ);
        if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();

        if (moveDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir) * Quaternion.Euler(0f, modelYawOffset, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 18f);
        }

        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f) verticalVelocity = -2f;
            if (Input.GetKeyDown(KeyCode.Space))
                verticalVelocity = jumpForce;
        }

        verticalVelocity -= gravity * Time.deltaTime;

        Vector3 step = new Vector3(moveDir.x * moveSpeed, verticalVelocity, moveDir.z * moveSpeed) * Time.deltaTime;
        float nextZ = transform.position.z + step.z;
        if (minZ > nextZ || nextZ > maxZ) step.z = 0f;

        controller.Move(step);

        float horizSpeed = new Vector2(moveDir.x, moveDir.z).magnitude;
        SetAnimSpeed(horizSpeed > 0.05f ? 1f : 0f);
    }

    private void SetAnimSpeed(float factor)
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;
        foreach (var p in anim.parameters)
        {
            if (p.type == AnimatorControllerParameterType.Float) anim.SetFloat(p.name, factor * moveSpeed);
            else if (p.type == AnimatorControllerParameterType.Bool) anim.SetBool(p.name, factor > 0.05f);
        }
    }
}

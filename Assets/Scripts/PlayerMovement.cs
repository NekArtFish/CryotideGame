using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float arenaLimit = 23f;
    private Animator anim;
    private Camera mainCam;
    private Vector3 camOffset;

    void Start()
    {
        anim = (Animator)GetComponentInChildren(typeof(Animator));
        mainCam = Camera.main;
        if (mainCam != null)
        {
            camOffset = mainCam.transform.position - transform.position;
        }
    }

    void Update()
    {
        if (PlayerHealth.Instance != null && PlayerHealth.Instance.isDead) return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        float currentSpeed = PlayerStats.Instance != null ? PlayerStats.Instance.moveSpeed : moveSpeed;

        Vector3 moveDir = new Vector3(h, 0f, v).normalized;
        Vector3 nextPos = transform.position + moveDir * currentSpeed * Time.deltaTime;

        nextPos.x = Mathf.Clamp(nextPos.x, -arenaLimit, arenaLimit);
        nextPos.z = Mathf.Clamp(nextPos.z, -arenaLimit, arenaLimit);
        transform.position = nextPos;

        if (anim != null)
        {
            anim.SetFloat("Speed", moveDir.magnitude);
            if (moveDir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDir);
                anim.transform.rotation = Quaternion.Slerp(anim.transform.rotation, targetRot, 15f * Time.deltaTime);
            }
        }

        if (mainCam != null)
        {
            mainCam.transform.position = Vector3.Lerp(mainCam.transform.position, transform.position + camOffset, 10f * Time.deltaTime);
        }
    }
}

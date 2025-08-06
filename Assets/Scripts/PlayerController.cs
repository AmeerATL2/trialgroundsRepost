using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 2f;
    public float runSpeed = 5f;
    public Transform cameraTransform;
    public float rotationSpeed = 100f;

    private CharacterController controller;
    private Animator animator;

    private Vector3 moveDirection;
    private float currentSpeed;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        if (cameraTransform == null)
        {
            Debug.LogWarning("Assign the CameraFollow transform in the Inspector.");
        }
    }

    void Update()
    {
        HandleMovement();
        HandleCameraRotation();
        HandlePunching();
        UpdateAnimator();
    }

    void HandleMovement()
    {
        float moveX = 0f;
        float moveZ = 0f;

        if (Input.GetKey(KeyCode.W)) moveZ += 1f;
        if (Input.GetKey(KeyCode.S)) moveZ -= 1f;
        if (Input.GetKey(KeyCode.A)) moveX -= 1f;
        if (Input.GetKey(KeyCode.D)) moveX += 1f;

        Vector3 moveInput = new Vector3(moveX, 0f, moveZ).normalized;

        if (moveInput.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(moveInput.x, moveInput.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
            Quaternion rotation = Quaternion.Euler(0f, targetAngle, 0f);
            transform.rotation = rotation;

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

            currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
            controller.Move(moveDir.normalized * currentSpeed * Time.deltaTime);
        }
        else
        {
            currentSpeed = 0f;
        }
    }

    void HandleCameraRotation()
    {
        if (cameraTransform == null) return;

        float rotateInput = 0f;
        if (Input.GetKey(KeyCode.LeftArrow)) rotateInput = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) rotateInput = 1f;

        cameraTransform.RotateAround(transform.position, Vector3.up, rotateInput * rotationSpeed * Time.deltaTime);
    }

    void HandlePunching()
    {
        if (animator == null) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            animator.SetTrigger("LeftPunch");
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            animator.SetTrigger("RightPunch");
        }
    }

    void UpdateAnimator()
    {
        if (animator == null) return;

        animator.SetFloat("Speed", currentSpeed);
        animator.SetBool("IsRunning", currentSpeed > walkSpeed + 0.1f);
        animator.SetBool("IsWalking", currentSpeed > 0.1f && currentSpeed <= walkSpeed + 0.1f);
    }
}

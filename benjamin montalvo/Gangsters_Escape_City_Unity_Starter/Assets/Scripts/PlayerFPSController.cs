using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerFPSController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 9f;
    public float jumpHeight = 1.5f;
    public float gravity = -22f;
    public float mouseSensitivity = 2f;
    public Transform playerCamera;

    CharacterController controller;
    float verticalVelocity;
    float cameraPitch;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (!playerCamera && Camera.main) playerCamera = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Look();
        Move();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool unlock = Cursor.lockState == CursorLockMode.Locked;
            Cursor.lockState = unlock ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = unlock;
        }
    }

    void Look()
    {
        if (Cursor.lockState != CursorLockMode.Locked || !playerCamera) return;
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);
        cameraPitch = Mathf.Clamp(cameraPitch - mouseY, -85f, 85f);
        playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 move = (transform.right * x + transform.forward * z).normalized;
        bool sprinting = Input.GetKey(KeyCode.LeftShift) && z > 0.1f;
        float speed = sprinting ? sprintSpeed : walkSpeed;

        if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
        if (controller.isGrounded && Input.GetButtonDown("Jump"))
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = move * speed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        PlayerVitals vitals = GetComponent<PlayerVitals>();
        if (vitals) vitals.SetSprinting(sprinting && move.sqrMagnitude > 0.05f);
    }
}

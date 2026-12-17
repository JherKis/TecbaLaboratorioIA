

using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5f;
    public float height = 2f;
    public float sensitivity = 3f;

    private float mouseX;
    private float mouseY;

    void LateUpdate()
    {
        if (target == null) return;

        mouseX += Input.GetAxis("Mouse X") * sensitivity;
        mouseY -= Input.GetAxis("Mouse Y") * sensitivity;

        mouseY = Mathf.Clamp(mouseY, -25f, 60f);


        Quaternion rotation = Quaternion.Euler(mouseY, mouseX, 0);

        Vector3 position = target.position +
            rotation * new Vector3(0, height, -distance);

        transform.position = position;
        transform.LookAt(target.position + Vector3.up * height);
    }
}


using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5f;
    public float height = 2f;
    public float sensitivity = 3f;

    private float mouseX;
    private float mouseY;

    void LateUpdate()
    {
        if (target == null) return;

        mouseX += Input.GetAxis("Mouse X") * sensitivity;
        mouseY -= Input.GetAxis("Mouse Y") * sensitivity;

        mouseY = Mathf.Clamp(mouseY, -25f, 60f);

        Quaternion rotation = Quaternion.Euler(mouseY, mouseX, 0);

        Vector3 position = target.position +
            rotation * new Vector3(0, height, -distance);

        transform.position = position;
        transform.LookAt(target.position + Vector3.up * height);
    }
}

using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float crouchSpeed = 2f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    [Header("Resistencia")]
    public float maxStamina = 100f;
    public float stamina = 100f;
    public float staminaDrain = 20f;
    public float staminaRecovery = 15f;

    [Header("Vida")]
    public float maxHealth = 100f;
    public float health = 100f;

    [Header("Referencias")]
    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 velocity;
    private bool crouching;
    private bool dead;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        health = maxHealth;
        stamina = maxStamina;
    }

    void Update()
    {
        if (dead) return;

        MovePlayer();
        JumpPlayer();
        CrouchPlayer();
        UpdateStamina();
    }

    void MovePlayer()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        Vector3 direction =
            (forward.normalized * z + right.normalized * x).normalized;

        bool running = Input.GetKey(KeyCode.LeftShift)
                       && stamina > 0 && !crouching;

        float speed = crouching ? crouchSpeed :
                      running ? runSpeed : walkSpeed;

        controller.Move(direction * speed * Time.deltaTime);

        if (direction.magnitude > 0.1f)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, rotation,
                10f * Time.deltaTime);
        }

        if (running && direction.magnitude > 0.1f)
            stamina -= staminaDrain * Time.deltaTime;
    }

    void JumpPlayer()
    {
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        if (Input.GetKeyDown(KeyCode.Space) &&
            controller.isGrounded && !crouching)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void CrouchPlayer()
    {
        crouching = Input.GetKey(KeyCode.C);

        float targetHeight = crouching ? 1f : 2f;

        controller.height = Mathf.Lerp(
            controller.height,
            targetHeight,
            10f * Time.deltaTime);
    }

    void UpdateStamina()
    {
        stamina = Mathf.Clamp(
            stamina + staminaRecovery * Time.deltaTime,
            0, maxStamina);
    }

    public void TakeDamage(float damage)
    {
        if (dead) return;

        health -= damage;
        health = Mathf.Clamp(health, 0, maxHealth);

        if (health <= 0)
            Die();
    }

    void Die()
    {
        dead = true;
        Debug.Log("EL JUGADOR HA MUERTO");
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 200, 25),
            "VIDA: " + Mathf.CeilToInt(health));

        GUI.Box(new Rect(20, 45, 200, 15),
            health + "/" + maxHealth);

        GUI.Label(new Rect(20, 70, 200, 25),
            "RESISTENCIA: " + Mathf.CeilToInt(stamina));

        GUI.Box(new Rect(20, 95, 200, 15),
            stamina + "/" + maxStamina);
    }

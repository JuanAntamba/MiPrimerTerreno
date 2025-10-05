using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 5f;
    public float sprintMultiplier = 1.8f;
    public float crouchSpeed = 2f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    [Header("Stamina")]
    public float maxStamina = 5f;       // Segundos que puede correr
    public float staminaRegenRate = 1f; // Regeneración por segundo
    float stamina;

    [Header("Mouse Look")]
    public float mouseSensitivity = 100f;
    public Transform playerCamera;
    float xRotation = 0f;

    [Header("Agacharse")]
    public float crouchHeight = 1f;
    private float originalHeight;
    private bool isCrouching = false;

    [Header("Linterna")]
    public Light flashlight;

    CharacterController controller;
    Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        originalHeight = controller.height;
        stamina = maxStamina;
        Cursor.lockState = CursorLockMode.Locked; // Oculta y bloquea el cursor
    }

    void Update()
    {
        // --- Movimiento base ---
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;

        float currentSpeed = speed;

        // --- Sprint ---
        if (Input.GetKey(KeyCode.LeftShift) && controller.isGrounded && stamina > 0)
        {
            currentSpeed *= sprintMultiplier;
            stamina -= Time.deltaTime;
            if (stamina < 0) stamina = 0;
        }
        else
        {
            // Regenerar stamina
            if (stamina < maxStamina)
                stamina += staminaRegenRate * Time.deltaTime;
        }

        // --- Agacharse ---
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            controller.height = crouchHeight;
            currentSpeed = crouchSpeed;
            isCrouching = true;
        }
        if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            controller.height = originalHeight;
            isCrouching = false;
        }

        controller.Move(move * currentSpeed * Time.deltaTime);

        // --- Gravedad y salto ---
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        if (Input.GetButtonDown("Jump") && controller.isGrounded && !isCrouching)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // --- Movimiento de cámara ---
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        // --- Linterna ---
        if (Input.GetKeyDown(KeyCode.F) && flashlight != null)
            flashlight.enabled = !flashlight.enabled;
    }

    // Para mostrar la stamina en el Inspector
    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 200, 20), "Stamina: " + Mathf.Round(stamina));
    }
}

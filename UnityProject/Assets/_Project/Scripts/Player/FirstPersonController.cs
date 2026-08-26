using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Move")]
    public float walkSpeed = 3.5f;
    public float sprintSpeed = 5.5f;
    public float gravity = -9.81f;
    public float jumpHeight = 1f;
    public CharacterController controller;
    public Transform cameraTransform;
    public float mouseSensitivity = 2f;
    public float verticalLookLimit = 85f;

    private float verticalRotation = 0f;
    private Vector3 velocity;
    private bool isGrounded;

    void Awake()
    {
        if (controller == null) controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Mouse look - legacy Input
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -verticalLookLimit, verticalLookLimit);
        if (cameraTransform != null) cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0, 0);

        // Movement - WASD
        Vector2 input = Vector2.zero;
        if (Input.GetKey(KeyCode.W)) input.y += 1;
        if (Input.GetKey(KeyCode.S)) input.y -= 1;
        if (Input.GetKey(KeyCode.A)) input.x -= 1;
        if (Input.GetKey(KeyCode.D)) input.x += 1;
        bool sprint = Input.GetKey(KeyCode.LeftShift);
        float speed = sprint ? sprintSpeed : walkSpeed;

        // Flood slow
        if (WeatherManager.Instance != null && (WeatherManager.Instance.isFloodLevel1 || WeatherManager.Instance.isFloodLevel2))
        {
            if (InventoryManager.Instance != null && !InventoryManager.Instance.HasRaincoat())
                speed *= 0.6f;
        }

        Vector3 move = transform.right * input.x + transform.forward * input.y;
        // Normalize diagonal
        if (move.magnitude > 1) move.Normalize();
        controller.Move(move * speed * Time.deltaTime);

        // Gravity
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0) velocity.y = -2f;
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Interact
        if (Input.GetKeyDown(KeyCode.E))
            TryInteract();

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            // Watch toggle handled in WatchUI
            var watch = FindObjectOfType<WatchUI>();
            if (watch != null && watch.enlargePanel != null)
                watch.enlargePanel.SetActive(!watch.enlargePanel.activeSelf);
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = Cursor.lockState == CursorLockMode.Locked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = !Cursor.visible;
        }
        // Lab keys 1-3 for Performance Task
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Alpha3))
        {
            // Handled in PerformanceTaskManager Update polling too
        }
    }

    void TryInteract()
    {
        RaycastHit hit;
        Transform cam = cameraTransform != null ? cameraTransform : Camera.main != null ? Camera.main.transform : transform;
        if (Physics.Raycast(cam.position, cam.forward, out hit, 3f))
        {
            var bus = hit.collider.GetComponent<BusStopInteract>();
            if (bus != null) { bus.Interact(this); return; }
            var desk = hit.collider.GetComponent<PCInteract>();
            if (desk != null) { desk.Interact(); return; }
            var customer = hit.collider.GetComponent<CustomerInteract>();
            if (customer != null) { customer.Interact(); return; }
            var school = hit.collider.GetComponent<SchoolDoorInteract>();
            if (school != null) { /* handled via trigger */ AcademicManager.Instance?.TryAttendClass(); return; }
        }
        // Also try distance check for bus stop (trigger)
        Collider[] nearby = Physics.OverlapSphere(transform.position, 2.5f);
        foreach (var c in nearby)
        {
            var bus = c.GetComponent<BusStopInteract>();
            if (bus != null) { bus.Interact(this); return; }
        }
    }
}

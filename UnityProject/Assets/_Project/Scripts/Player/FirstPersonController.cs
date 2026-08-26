using UnityEngine;
using UnityEngine.InputSystem;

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
        // Mouse look
        float mouseX = 0, mouseY = 0;
        if (Mouse.current != null)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            mouseX = delta.x * mouseSensitivity * 0.1f;
            mouseY = delta.y * mouseSensitivity * 0.1f;
        }
        transform.Rotate(Vector3.up * mouseX);
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -verticalLookLimit, verticalLookLimit);
        if (cameraTransform != null) cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0, 0);

        // Movement
        Vector2 input = Vector2.zero;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) input.y += 1;
            if (Keyboard.current.sKey.isPressed) input.y -= 1;
            if (Keyboard.current.aKey.isPressed) input.x -= 1;
            if (Keyboard.current.dKey.isPressed) input.x += 1;
        }
        bool sprint = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
        float speed = sprint ? sprintSpeed : walkSpeed;

        // Flood slow
        if (WeatherManager.Instance != null && (WeatherManager.Instance.isFloodLevel1 || WeatherManager.Instance.isFloodLevel2))
        {
            if (!InventoryManager.Instance.HasRaincoat())
                speed *= 0.6f;
        }

        Vector3 move = transform.right * input.x + transform.forward * input.y;
        controller.Move(move * speed * Time.deltaTime);

        // Gravity
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0) velocity.y = -2f;
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Interact
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            TryInteract();

        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            // Toggle watch/phone UI handled in WatchUI
        }
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = Cursor.lockState == CursorLockMode.Locked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = !Cursor.visible;
        }
    }

    void TryInteract()
    {
        RaycastHit hit;
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, 3f))
        {
            var bus = hit.collider.GetComponent<BusStopInteract>();
            if (bus != null) bus.Interact(this);

            var desk = hit.collider.GetComponent<PCInteract>();
            if (desk != null) desk.Interact();

            var customer = hit.collider.GetComponent<CustomerInteract>();
            if (customer != null) customer.Interact();
        }
    }
}

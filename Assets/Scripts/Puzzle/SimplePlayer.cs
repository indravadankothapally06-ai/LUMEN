
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(CharacterController))]
public class SimplePlayer : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float runSpeed = 8f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    [Header("Camera")]
    public float mouseSensitivity = 0.12f;
    public float lookLimit = 80f;

    private CharacterController cc;
    private Transform cam;
    private float pitch;
    private float verticalVelocity;

    private void Start()
    {
        cc = GetComponent<CharacterController>();

        Camera playerCamera = GetComponentInChildren<Camera>();

        if (playerCamera == null)
        {
            Debug.LogError("SimplePlayer: No child Camera found!");
            enabled = false;
            return;
        }

        cam = playerCamera.transform;

        pitch = cam.localEulerAngles.x;
        if (pitch > 180f) pitch -= 360f;

        LockCursor();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            UnlockCursor();
            return;
        }

        LockCursor();

        Vector2 moveInput = Vector2.zero;
        Vector2 lookInput = Vector2.zero;
        bool jumpPressed = false;
        bool sprinting = false;

#if ENABLE_INPUT_SYSTEM
        Keyboard k = Keyboard.current;
        Mouse m = Mouse.current;

        if (k != null)
        {
            moveInput.x =
                (k.dKey.isPressed ? 1f : 0f) -
                (k.aKey.isPressed ? 1f : 0f);

            moveInput.y =
                (k.wKey.isPressed ? 1f : 0f) -
                (k.sKey.isPressed ? 1f : 0f);

            jumpPressed = k.spaceKey.wasPressedThisFrame;
            sprinting = k.leftShiftKey.isPressed;
        }

        if (m != null)
            lookInput = m.delta.ReadValue() * mouseSensitivity;

#else
        moveInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        lookInput = new Vector2(
            Input.GetAxis("Mouse X"),
            Input.GetAxis("Mouse Y")
        ) * 2f;

        jumpPressed = Input.GetButtonDown("Jump");
        sprinting = Input.GetKey(KeyCode.LeftShift);
#endif

        Look(lookInput);
        Move(moveInput, jumpPressed, sprinting);
    }

    private void Look(Vector2 lookInput)
    {
        transform.Rotate(Vector3.up * lookInput.x);

        pitch -= lookInput.y;
        pitch = Mathf.Clamp(pitch, -lookLimit, lookLimit);

        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void Move(Vector2 input, bool jumpPressed, bool sprinting)
    {
        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 direction =
            transform.right * input.x +
            transform.forward * input.y;

        float currentSpeed = sprinting ? runSpeed : speed;

        if (cc.isGrounded)
        {
            if (verticalVelocity < 0f)
                verticalVelocity = -2f;

            if (jumpPressed)
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity =
            direction * currentSpeed +
            Vector3.up * verticalVelocity;

        cc.Move(velocity * Time.deltaTime);
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}

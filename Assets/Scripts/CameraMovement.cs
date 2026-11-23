using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
public enum MouseLookButton
    {
        None,
        LeftButton,
        RightButton,
        MiddleButton
    }

    [Header("Movement Keybindings")]
    [SerializeField] private Key moveForwardKey = Key.W;
    [SerializeField] private Key moveBackwardKey = Key.S;
    [SerializeField] private Key moveRightKey = Key.D;
    [SerializeField] private Key moveLeftKey = Key.A;
    [SerializeField] private Key moveUpKey = Key.E;
    [SerializeField] private Key moveDownKey = Key.Q;
    [SerializeField] private Key sprintKey = Key.LeftShift;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private float sprintMultiplier = 2.5f;
    [SerializeField] private float verticalSpeed = 10f;

    [Header("Look Settings")]
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private bool requireMouseButtonToLook = true;
    [SerializeField] private MouseLookButton lookMouseButton = MouseLookButton.RightButton;

    private float yaw;
    private float pitch;

    private void Awake()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
        if (pitch > 180f) pitch -= 360f;
    }

    private void OnDisable()
    {
        SetCursorLock(false);
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (kb == null || mouse == null) return;

        HandleLook(mouse);
        HandleMovement(kb);
    }

    private void HandleLook(Mouse mouse)
    {
        bool canLook = !requireMouseButtonToLook || IsLookButtonPressed(mouse);
        SetCursorLock(canLook);

        if (!canLook) return;

        Vector2 delta = mouse.delta.ReadValue();
        yaw += delta.x * mouseSensitivity;
        pitch -= delta.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -89f, 89f);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    private bool IsLookButtonPressed(Mouse mouse)
    {
        return lookMouseButton switch
        {
            MouseLookButton.LeftButton => mouse.leftButton.isPressed,
            MouseLookButton.RightButton => mouse.rightButton.isPressed,
            MouseLookButton.MiddleButton => mouse.middleButton.isPressed,
            MouseLookButton.None => true,
            _ => false
        };
    }

    private void HandleMovement(Keyboard kb)
    {
        Vector3 moveInput = Vector3.zero;

        if (IsKeyPressed(kb, moveForwardKey)) moveInput.z += 1f;
        if (IsKeyPressed(kb, moveBackwardKey)) moveInput.z -= 1f;
        if (IsKeyPressed(kb, moveRightKey)) moveInput.x += 1f;
        if (IsKeyPressed(kb, moveLeftKey)) moveInput.x -= 1f;

        if (IsKeyPressed(kb, moveUpKey)) moveInput.y += 1f;
        if (IsKeyPressed(kb, moveDownKey)) moveInput.y -= 1f;

        if (moveInput.sqrMagnitude > 1f)
            moveInput.Normalize();

        float speed = moveSpeed;
        if (IsKeyPressed(kb, sprintKey))
            speed *= sprintMultiplier;

        Vector3 horizontalMove = (transform.right * moveInput.x + transform.forward * moveInput.z) * (speed * Time.deltaTime);
        Vector3 verticalMove = Vector3.up * (moveInput.y * verticalSpeed * Time.deltaTime);

        transform.position += horizontalMove + verticalMove;
    }

    private static bool IsKeyPressed(Keyboard kb, Key key)
    {
        if (key == Key.None) return false;
        return kb[key].isPressed;
    }

    private void SetCursorLock(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}

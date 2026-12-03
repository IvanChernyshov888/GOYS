using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(
    typeof(PlayerInput),
    typeof(CharacterController))]
public class PlayerViewController : MonoBehaviour
{
    [SerializeField] Transform cameraPivot;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float sensitivity = 0.12f;
    [SerializeField] float minPitch = -75f;
    [SerializeField] float gravity = -18f;

    CharacterController controller;
    InputAction look;
    Vector2 move;
    float pitch;
    float verticalSpeed;

    bool isSprint;
    [SerializeField] float sprintSpped = 10f;

    [SerializeField] float jumpHeight = 1.3f;
    bool jumpRequested;

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
            jumpRequested = true;
    }
    void Start()
    {
        controller = GetComponent<CharacterController>();
        look = GetComponent<PlayerInput>().actions
            .FindAction("Player/Look", true);
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        move = ctx.canceled
            ? Vector2.zero : ctx.ReadValue<Vector2>();
    }

    void LookAround()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        Vector2 delta = look.ReadValue<Vector2>() * sensitivity;
        transform.Rotate(Vector3.up, delta.x, Space.World);
        pitch = Mathf.Clamp(pitch - delta.y, minPitch, 75f);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void Update()
    {
        LookAround();
        MovePlayer();
    }

    void MovePlayer()
    {
        bool grounded = controller.isGrounded;

        if (grounded && verticalSpeed < 0f)
            verticalSpeed = -2f;

        if (jumpRequested && grounded)
            verticalSpeed = Mathf.Sqrt(-2f * gravity * jumpHeight);

        jumpRequested = false;
        verticalSpeed += gravity * Time.deltaTime;

        Vector3 velocity = isSprint ? (transform.right * move.x + transform.forward * move.y) * sprintSpped : (transform.right * move.x + transform.forward * move.y) * moveSpeed;
        velocity.y = verticalSpeed;

        CollisionFlags hits = controller.Move(velocity * Time.deltaTime);
        if ((hits & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
            verticalSpeed = 0f;
    }

    public void OnSprint(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
            isSprint = true;
        if (ctx.canceled)
            isSprint = false;
    }
}

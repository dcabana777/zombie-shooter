using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Animator animator;

    [Header("Grounding")]
    [SerializeField] private float gravity = -30f;
    [SerializeField] private float groundedVelocity = -2f;
    [SerializeField] private float terminalVelocity = -50f;

    private CharacterController controller;
    private FirstPersonController firstPersonController;
    private float verticalVelocity;

    public float MoveSpeed => moveSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        firstPersonController = GetComponent<FirstPersonController>();
    }

    private void Update()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) input.y += 1;
            if (Keyboard.current.sKey.isPressed) input.y -= 1;
            if (Keyboard.current.dKey.isPressed) input.x += 1;
            if (Keyboard.current.aKey.isPressed) input.x -= 1;
        }

        input = Vector2.ClampMagnitude(input, 1f);
        bool isMoving = input.sqrMagnitude > 0.01f;

        Vector3 horizontalMovement;
        if (firstPersonController != null && firstPersonController.IsFirstPerson)
            horizontalMovement = transform.forward * input.y + transform.right * input.x;
        else
            horizontalMovement = new Vector3(input.x, 0f, input.y);

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = groundedVelocity;
        else
            verticalVelocity = Mathf.Max(terminalVelocity, verticalVelocity + gravity * Time.deltaTime);

        Vector3 velocity = horizontalMovement * moveSpeed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        if (animator != null)
            animator.SetBool("IsMoving", isMoving);
    }

    public void IncreaseMoveSpeed(float fraction)
    {
        if (fraction > 0f)
            moveSpeed *= 1f + fraction;
    }

    public void CaptureRunState(RunManager.PlayerMovementState state)
    {
        if (state != null)
            state.moveSpeed = moveSpeed;
    }

    public void ApplyRunState(RunManager.PlayerMovementState state)
    {
        if (state == null)
            return;

        moveSpeed = Mathf.Max(0.1f, state.moveSpeed);
        verticalVelocity = 0f;
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private CharacterController controller;

    private FirstPersonController firstPersonController;

    public float MoveSpeed => moveSpeed;

    [SerializeField] private Animator animator;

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

        Vector3 movement;

        if (firstPersonController != null && firstPersonController.IsFirstPerson)
        {
            // first person movement
            movement = transform.forward * input.y + transform.right * input.x;
        }
        else
        {
            // top down movement
            movement = new Vector3(input.x, 0f, input.y);
        }

        controller.Move(movement * moveSpeed * Time.deltaTime);

        if (animator != null)
        {
            animator.SetBool("IsMoving", isMoving);
        }
    }

    public void IncreaseMovementSpeed(float fraction)
    {
        if (fraction > 0f)
            moveSpeed *= 1f + fraction;
    }
}

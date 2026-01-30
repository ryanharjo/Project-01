using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private float playerSpeed = 5.0f;
    private float jumpHeight = 1.5f;
    private float gravityValue = -20f;

    private float vertical;
    private float horizontal;
    private float rotationSpeed = 100f;

    private float jumpTime = 1.0f;
    private float jumpTimer;
    private bool hasJumped = false;
    private bool canJump = true;

    private CharacterController controller;
    private Vector3 playerVelocity;
    private bool groundedPlayer;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        jumpTimer = 0.0f;
    }

    
    public void Move(InputAction.CallbackContext context)
    {
        horizontal = context.ReadValue<Vector2>().x;
        vertical = context.ReadValue<Vector2>().y;
    }

    
    public void Jump(InputAction.CallbackContext context)
    {
        hasJumped = context.ReadValueAsButton();
    }

    void Update()
    {
        Vector3 move = transform.forward * vertical;

        if (groundedPlayer && playerVelocity.y < 0f)
            playerVelocity.y = -2f;

        if (groundedPlayer && hasJumped && canJump)
        {
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravityValue);
            jumpTimer = jumpTime;
            canJump = false;
            groundedPlayer = false;
        }

        if (!canJump)
        {
            jumpTimer -= Time.deltaTime;
        }

        if (jumpTimer <= 0f)
        {
            jumpTimer = 0f;
            canJump = true;
        }
        else
        {
            canJump = false;
        }

        playerVelocity.y += gravityValue * Time.deltaTime;

        Vector3 finalMove = move * playerSpeed + Vector3.up * playerVelocity.y;
        controller.Move(finalMove * Time.deltaTime);

        transform.Rotate(Vector3.up * horizontal * rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Ground"))
            groundedPlayer = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ground"))
            groundedPlayer = false;
    }
}

using UnityEngine;

namespace TwentyFifthHour
{
    // Attach to: the Player object (the object that has a CharacterController).
    // Inspector: assign Camera Transform (or leave empty; the script uses Camera.main).
    // Input: legacy Input Manager (Horizontal, Vertical, Jump axes/buttons).
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 4f;
        [SerializeField] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float turnSmoothTime = 0.1f;

        [Header("References")]
        [SerializeField] private Transform cameraTransform;

        private CharacterController characterController;
        private float verticalSpeed;
        private float turnSmoothVelocity;

        // Other scripts can turn movement off (for example during a cutscene).
        public bool MovementEnabled { get; set; } = true;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();

            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
        }

        private void Update()
        {
            if (!MovementEnabled)
            {
                return;
            }

            Vector3 moveDirection = CalculateMoveDirection();
            ApplyGravityAndJump();

            Vector3 motion = moveDirection * walkSpeed;
            motion.y = verticalSpeed;
            characterController.Move(motion * Time.deltaTime);
        }

        // Movement is relative to the camera, flattened onto the ground plane.
        private Vector3 CalculateMoveDirection()
        {
            float horizontalInput = Input.GetAxisRaw("Horizontal");
            float verticalInput = Input.GetAxisRaw("Vertical");

            if (cameraTransform == null || (Mathf.Abs(horizontalInput) < 0.01f && Mathf.Abs(verticalInput) < 0.01f))
            {
                return Vector3.zero;
            }

            Vector3 cameraForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            Vector3 cameraRight = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
            Vector3 moveDirection = (cameraRight * horizontalInput + cameraForward * verticalInput).normalized;

            // Turn the player to face the direction of movement.
            float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
            float smoothedAngle = Mathf.SmoothDampAngle(
                transform.eulerAngles.y,
                targetAngle,
                ref turnSmoothVelocity,
                turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, smoothedAngle, 0f);

            return moveDirection;
        }

        private void ApplyGravityAndJump()
        {
            if (characterController.isGrounded)
            {
                // Small downward push keeps the controller stuck to slopes and steps.
                if (verticalSpeed < 0f)
                {
                    verticalSpeed = -2f;
                }

                if (Input.GetButtonDown("Jump"))
                {
                    verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
                }
            }

            verticalSpeed += gravity * Time.deltaTime;
        }
    }
}

using UnityEngine;

namespace TwentyFifthHour
{
    // Attach to: Main Camera.
    // Inspector: Target = the Player object. Other values can stay at their defaults.
    // Input: mouse movement ("Mouse X" / "Mouse Y"). Click to lock the cursor, Escape to unlock it.
    public class MouseLook : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float distance = 4f;
        [SerializeField] private float focusHeight = 1.6f;
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private float minPitch = -30f;
        [SerializeField] private float maxPitch = 60f;

        [Tooltip("Layers the camera must not pass through. Leave as Everything for the prototype.")]
        [SerializeField] private LayerMask collisionMask = ~0;

        private float yaw;

        // Starting angle. Negative values look up, so the clock tower sits in the upper part of the first view.
        [SerializeField] private float startPitch = -12f;

        private float pitch;

        private void Awake()
        {
            pitch = startPitch;
        }

        // The cursor is NOT locked at startup. Browsers (WebGL) only allow locking after a click,
        // so the first click on the game locks it instead.
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                UnlockCursor();
            }

            if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
            {
                LockCursor();
            }
        }

        // LateUpdate runs after the player has moved, so the camera never lags behind.
        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
                pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }

            Vector3 focusPoint = target.position + Vector3.up * focusHeight;
            Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desiredPosition = focusPoint - orbitRotation * Vector3.forward * distance;

            // If a wall sits between the player and the camera, move the camera in front of the wall.
            if (Physics.Linecast(focusPoint, desiredPosition, out RaycastHit hit, collisionMask, QueryTriggerInteraction.Ignore))
            {
                if (!hit.transform.IsChildOf(target))
                {
                    desiredPosition = hit.point + hit.normal * 0.1f;
                }
            }

            transform.position = desiredPosition;
            transform.LookAt(focusPoint);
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
}

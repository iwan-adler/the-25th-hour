using UnityEngine;

namespace TwentyFifthHour
{
    // Attach to: the Player object.
    // Inspector: assign Player Camera (Main Camera). Leave Freezable Layers as Everything for the prototype.
    // Input: F key by default (change freezeKey in the Inspector).
    public class FreezeAbility : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private float freezeDistance = 8f;
        [SerializeField] private KeyCode freezeKey = KeyCode.F;
        [SerializeField] private LayerMask freezableLayers = ~0;

        private void Awake()
        {
            if (playerCamera == null && Camera.main != null)
            {
                playerCamera = Camera.main;
            }
        }

        private void Update()
        {
            if (!Input.GetKeyDown(freezeKey) || playerCamera == null)
            {
                return;
            }

            Ray centreRay = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

            if (Physics.Raycast(centreRay, out RaycastHit hit, freezeDistance, freezableLayers, QueryTriggerInteraction.Ignore))
            {
                Freezable freezable = hit.collider.GetComponentInParent<Freezable>();
                if (freezable != null)
                {
                    freezable.ToggleFreeze();
                }
            }
        }
    }
}

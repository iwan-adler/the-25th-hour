using UnityEngine;

namespace TwentyFifthHour
{
    // Attach to: the Player object.
    // Inspector: assign Player Camera (Main Camera). Leave Freezable Layers as Everything for the prototype.
    // Input: F key by default (change freezeKey in the Inspector).
    //
    // How it chooses a target: it looks at every Freezable within Freeze Distance of the player and freezes
    // the one closest to the centre of the view. A plain centre-screen ray misses low objects on the ground
    // when the camera looks down at the player, so this matches how PlayerInteraction works.
    public class FreezeAbility : MonoBehaviour
    {
        // How closely a target must line up with the view centre (1 = dead centre, 0 = 90 degrees away).
        private const float MinimumAlignment = 0.5f;

        [SerializeField] private Camera playerCamera;
        [SerializeField] private float freezeDistance = 8f;
        [SerializeField] private KeyCode freezeKey = KeyCode.F;
        [SerializeField] private LayerMask freezableLayers = ~0;

        private readonly Collider[] nearbyColliders = new Collider[32];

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

            Freezable target = FindFreezableInView();
            if (target != null)
            {
                target.ToggleFreeze();
            }
        }

        private Freezable FindFreezableInView()
        {
            Vector3 searchCentre = transform.position + Vector3.up;
            int count = Physics.OverlapSphereNonAlloc(searchCentre, freezeDistance, nearbyColliders,
                freezableLayers, QueryTriggerInteraction.Ignore);

            Vector3 cameraPosition = playerCamera.transform.position;
            Vector3 cameraForward = playerCamera.transform.forward;

            Freezable bestTarget = null;
            float bestAlignment = MinimumAlignment;

            for (int i = 0; i < count; i++)
            {
                Collider candidate = nearbyColliders[i];

                // Ignore the player's own body.
                if (candidate.transform.IsChildOf(transform))
                {
                    continue;
                }

                Freezable freezable = candidate.GetComponentInParent<Freezable>();
                if (freezable == null)
                {
                    continue;
                }

                Vector3 directionToObject = (candidate.bounds.center - cameraPosition).normalized;
                float alignment = Vector3.Dot(cameraForward, directionToObject);

                if (alignment > bestAlignment)
                {
                    bestAlignment = alignment;
                    bestTarget = freezable;
                }
            }

            return bestTarget;
        }
    }
}

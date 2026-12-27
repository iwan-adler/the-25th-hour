using UnityEngine;

namespace TwentyFifthHour
{
    // Attach to: the Player object.
    // Inspector:
    //   Player Camera     = Main Camera (left empty, the script uses Camera.main).
    //   Hud               = the GameHUD (on the GameManager object).
    //   Interact Distance = how close the PLAYER must be to an object.
    // Input: E key (change Interact Key in the Inspector).
    //
    // How it chooses an object: it looks at everything within Interact Distance of the player,
    // and picks the Interactable that is closest to the centre of the screen.
    // A plain centre-screen ray misses objects on the ground when the camera looks down at the player,
    // so this approach works better in third person.
    public class PlayerInteraction : MonoBehaviour
    {
        // How closely an object must line up with the view centre (1 = dead centre, 0 = 90 degrees away).
        private const float MinimumAlignment = 0.6f;

        [SerializeField] private Camera playerCamera;
        [SerializeField] private GameHUD hud;
        [SerializeField] private float interactDistance = 3f;
        [SerializeField] private KeyCode interactKey = KeyCode.E;

        private readonly Collider[] nearbyColliders = new Collider[32];

        private void Awake()
        {
            if (playerCamera == null)
            {
                playerCamera = Camera.main;
            }
        }

        private void Update()
        {
            Interactable target = FindInteractableInView();

            if (hud != null)
            {
                hud.SetPrompt(target != null ? target.InteractionPrompt : "");
            }

            if (target != null && Input.GetKeyDown(interactKey))
            {
                target.Interact();
            }
        }

        private Interactable FindInteractableInView()
        {
            if (playerCamera == null)
            {
                return null;
            }

            // Look for colliders in a sphere around the player's chest.
            Vector3 searchCentre = transform.position + Vector3.up;
            int count = Physics.OverlapSphereNonAlloc(searchCentre, interactDistance, nearbyColliders,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

            Vector3 cameraPosition = playerCamera.transform.position;
            Vector3 cameraForward = playerCamera.transform.forward;

            Interactable bestTarget = null;
            float bestAlignment = MinimumAlignment;

            for (int i = 0; i < count; i++)
            {
                Collider candidate = nearbyColliders[i];

                // Ignore the player's own body.
                if (candidate.transform.IsChildOf(transform))
                {
                    continue;
                }

                Interactable interactable = candidate.GetComponentInParent<Interactable>();
                if (interactable == null)
                {
                    continue;
                }

                // How well the object lines up with the centre of the screen.
                Vector3 directionToObject = (candidate.bounds.center - cameraPosition).normalized;
                float alignment = Vector3.Dot(cameraForward, directionToObject);

                if (alignment > bestAlignment)
                {
                    bestAlignment = alignment;
                    bestTarget = interactable;
                }
            }

            return bestTarget;
        }
    }
}

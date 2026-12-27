using UnityEngine;

namespace TwentyFifthHour
{
    // Attach to: Main Camera (the same camera as OrbitCamera).
    // Inspector: assign Player Camera (the same camera, can be left empty to use this object's Camera)
    //            and Hud (the HUDController in the Canvas).
    // Input: E key by default (change interactKey in the Inspector).
    public class Interactor : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private HUDController hud;
        [SerializeField] private float interactDistance = 3f;
        [SerializeField] private KeyCode interactKey = KeyCode.E;

        private void Awake()
        {
            if (playerCamera == null)
            {
                playerCamera = GetComponent<Camera>();
            }
        }

        private void Update()
        {
            IInteractable target = FindInteractableInView();

            if (hud != null)
            {
                hud.SetPrompt(target != null ? target.InteractionPrompt : "");
            }

            if (target != null && Input.GetKeyDown(interactKey))
            {
                target.Interact();
            }
        }

        // Casts a ray from the centre of the screen. Returns the first IInteractable it hits, or null.
        private IInteractable FindInteractableInView()
        {
            if (playerCamera == null)
            {
                return null;
            }

            Ray centreRay = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

            if (Physics.Raycast(centreRay, out RaycastHit hit, interactDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                return hit.collider.GetComponentInParent<IInteractable>();
            }

            return null;
        }
    }
}

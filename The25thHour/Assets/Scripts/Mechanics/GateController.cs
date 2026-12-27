using UnityEngine;

namespace TwentyFifthHour
{
    // Attach to: the Gate object (a block that stands across the path).
    // Inspector:
    //   Required Freeze = the Freezable (the crate) that must be frozen to open the gate.
    //   Hud             = the GameHUD (on the GameManager object).
    //   Open Depth      = how far the gate sinks into the ground when it opens.
    // When the required object is frozen, the gate sinks and stops blocking the path.
    public class GateController : MonoBehaviour
    {
        [SerializeField] private Freezable requiredFreeze;
        [SerializeField] private GameHUD hud;
        [SerializeField] private float openDepth = 4f;
        [SerializeField] private float openSpeed = 1.5f;

        private Vector3 closedPosition;
        private Collider blocker;
        private bool opening;

        private void Awake()
        {
            closedPosition = transform.position;
            blocker = GetComponent<Collider>();
        }

        private void Start()
        {
            if (hud != null)
            {
                hud.ShowMessage("Freeze the crate with F to lower the gate.", 6f);
            }
        }

        private void Update()
        {
            if (!opening && requiredFreeze != null && requiredFreeze.IsFrozen)
            {
                opening = true;

                if (blocker != null)
                {
                    blocker.enabled = false;
                }

                if (hud != null)
                {
                    hud.ShowMessage("The gate lowers.", 3f);
                }
            }

            if (opening)
            {
                Vector3 target = closedPosition + Vector3.down * openDepth;
                transform.position = Vector3.MoveTowards(transform.position, target, openSpeed * Time.deltaTime);
            }
        }
    }
}

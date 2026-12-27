using UnityEngine;

namespace TwentyFifthHour
{
    // Attach to: any object that has a Rigidbody (for example a cube or a crate).
    // Inspector: assign Frozen Indicator (a child object, e.g. a translucent blue shell or glow).
    //            If it is empty, the object still freezes but gives no visual feedback.
    [RequireComponent(typeof(Rigidbody))]
    public class Freezable : MonoBehaviour
    {
        [Tooltip("A child object that is shown while the object is frozen (for example a translucent ice shell).")]
        [SerializeField] private GameObject frozenIndicator;

        private Rigidbody body;

        public bool IsFrozen { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            SetFrozenVisual(false);
        }

        public void Freeze()
        {
            if (IsFrozen)
            {
                return;
            }

            IsFrozen = true;
            // A kinematic Rigidbody ignores gravity and collisions, so the object stays in place.
            body.isKinematic = true;
            SetFrozenVisual(true);
        }

        public void Unfreeze()
        {
            if (!IsFrozen)
            {
                return;
            }

            IsFrozen = false;
            body.isKinematic = false;
            SetFrozenVisual(false);
        }

        public void ToggleFreeze()
        {
            if (IsFrozen)
            {
                Unfreeze();
            }
            else
            {
                Freeze();
            }
        }

        private void SetFrozenVisual(bool visible)
        {
            if (frozenIndicator != null)
            {
                frozenIndicator.SetActive(visible);
            }
        }
    }
}

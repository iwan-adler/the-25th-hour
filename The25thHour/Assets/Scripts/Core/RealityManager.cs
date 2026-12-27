using System;
using UnityEngine;

namespace TwentyFifthHour
{
    public enum RealityState
    {
        PresentWorld,
        RememberedWorld
    }

    // Attach to: the same "GameManager" object as TimeDebtManager.
    // Inspector: assign Present World Root and Remembered World Root (two parent objects that hold
    //            the geometry for each version of the area), and Time Debt (the TimeDebtManager).
    // Input: Q key by default (change shiftKey in the Inspector).
    public class RealityManager : MonoBehaviour
    {
        [SerializeField] private GameObject presentWorldRoot;
        [SerializeField] private GameObject rememberedWorldRoot;
        [SerializeField] private TimeDebtManager timeDebt;
        [SerializeField] private RealityState startingState = RealityState.PresentWorld;

        [Tooltip("How much Time Debt each shift adds.")]
        [SerializeField] private int shiftDebtCost = 5;

        [SerializeField] private KeyCode shiftKey = KeyCode.Q;

        public RealityState CurrentState { get; private set; }

        // Fired after the active world changes.
        public event Action<RealityState> StateChanged;

        private void Start()
        {
            CurrentState = startingState;
            ApplyActiveRoots();
            StateChanged?.Invoke(CurrentState);
        }

        private void Update()
        {
            if (Input.GetKeyDown(shiftKey))
            {
                ShiftReality();
            }
        }

        public void ShiftReality()
        {
            RealityState nextState = CurrentState == RealityState.PresentWorld
                ? RealityState.RememberedWorld
                : RealityState.PresentWorld;

            SetState(nextState);

            if (timeDebt != null)
            {
                timeDebt.AddDebt(shiftDebtCost);
            }
        }

        public void SetState(RealityState newState)
        {
            if (newState == CurrentState)
            {
                return;
            }

            CurrentState = newState;
            ApplyActiveRoots();
            StateChanged?.Invoke(CurrentState);
        }

        // Switches which world root is active. Only one root is active at a time.
        private void ApplyActiveRoots()
        {
            if (presentWorldRoot != null)
            {
                presentWorldRoot.SetActive(CurrentState == RealityState.PresentWorld);
            }

            if (rememberedWorldRoot != null)
            {
                rememberedWorldRoot.SetActive(CurrentState == RealityState.RememberedWorld);
            }
        }
    }
}

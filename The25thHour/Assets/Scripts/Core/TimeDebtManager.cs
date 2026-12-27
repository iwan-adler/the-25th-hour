using System;
using UnityEngine;

namespace TwentyFifthHour
{
    public enum TimeDebtStage
    {
        Stable,     // 0–30
        Fractured,  // 31–65
        Unstable    // 66–100
    }

    // Attach to: an empty GameObject called "GameManager".
    // Inspector: set Starting Debt (0 for the prototype).
    // Other scripts call AddDebt(); the HUD and Hush systems listen to DebtChanged.
    public class TimeDebtManager : MonoBehaviour
    {
        public const int MinimumDebt = 0;
        public const int MaximumDebt = 100;

        [SerializeField, Range(MinimumDebt, MaximumDebt)] private int startingDebt = 0;

        private int currentDebt;

        // Fired when the debt value changes. Passes the new value and the new stage.
        public event Action<int, TimeDebtStage> DebtChanged;

        public int CurrentDebt => currentDebt;

        public TimeDebtStage CurrentStage => GetStageFor(currentDebt);

        private void Awake()
        {
            currentDebt = Mathf.Clamp(startingDebt, MinimumDebt, MaximumDebt);
        }

        public void AddDebt(int amount)
        {
            SetDebt(currentDebt + amount);
        }

        public void ReduceDebt(int amount)
        {
            SetDebt(currentDebt - amount);
        }

        public static TimeDebtStage GetStageFor(int debt)
        {
            if (debt <= 30)
            {
                return TimeDebtStage.Stable;
            }

            if (debt <= 65)
            {
                return TimeDebtStage.Fractured;
            }

            return TimeDebtStage.Unstable;
        }

        private void SetDebt(int newValue)
        {
            int clampedValue = Mathf.Clamp(newValue, MinimumDebt, MaximumDebt);

            if (clampedValue == currentDebt)
            {
                return;
            }

            currentDebt = clampedValue;
            DebtChanged?.Invoke(currentDebt, CurrentStage);
        }
    }
}

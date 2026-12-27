using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace TwentyFifthHour
{
    // Attach to: a Canvas (Screen Space - Overlay) with three Text objects as children.
    // Inspector: assign Prompt Text, Subtitle Text, Status Text (debt and reality),
    //            Time Debt (TimeDebtManager) and Reality (RealityManager).
    // UI uses the legacy Text component (UnityEngine.UI.Text). It is included in Unity's built-in UI package.
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private Text promptText;
        [SerializeField] private Text subtitleText;
        [SerializeField] private Text statusText;

        [SerializeField] private TimeDebtManager timeDebt;
        [SerializeField] private RealityManager reality;

        private Coroutine subtitleRoutine;
        private int lastDebt;
        private RealityState lastReality;

        private void OnEnable()
        {
            if (timeDebt != null)
            {
                timeDebt.DebtChanged += HandleDebtChanged;
            }

            if (reality != null)
            {
                reality.StateChanged += HandleRealityChanged;
            }
        }

        private void OnDisable()
        {
            if (timeDebt != null)
            {
                timeDebt.DebtChanged -= HandleDebtChanged;
            }

            if (reality != null)
            {
                reality.StateChanged -= HandleRealityChanged;
            }
        }

        private void Start()
        {
            if (timeDebt != null)
            {
                lastDebt = timeDebt.CurrentDebt;
            }

            if (reality != null)
            {
                lastReality = reality.CurrentState;
            }

            RefreshStatus();
            SetPrompt("");
        }

        public void SetPrompt(string text)
        {
            if (promptText != null)
            {
                promptText.text = text;
            }
        }

        // Shows a line of text at the bottom of the screen for a few seconds.
        public void ShowMessage(string message, float duration = 4f)
        {
            if (subtitleText == null)
            {
                return;
            }

            if (subtitleRoutine != null)
            {
                StopCoroutine(subtitleRoutine);
            }

            subtitleRoutine = StartCoroutine(ShowMessageRoutine(message, duration));
        }

        private IEnumerator ShowMessageRoutine(string message, float duration)
        {
            subtitleText.text = message;
            yield return new WaitForSeconds(duration);
            subtitleText.text = "";
            subtitleRoutine = null;
        }

        private void HandleDebtChanged(int newDebt, TimeDebtStage stage)
        {
            lastDebt = newDebt;
            RefreshStatus();
        }

        private void HandleRealityChanged(RealityState newState)
        {
            lastReality = newState;
            RefreshStatus();
        }

        private void RefreshStatus()
        {
            if (statusText == null)
            {
                return;
            }

            string stageLabel = TimeDebtManager.GetStageFor(lastDebt).ToString().ToUpper();
            string worldLabel = lastReality == RealityState.PresentWorld ? "PRESENT" : "REMEMBERED";
            statusText.text = "TIME DEBT " + lastDebt + " (" + stageLabel + ")\nWORLD: " + worldLabel;
        }
    }
}

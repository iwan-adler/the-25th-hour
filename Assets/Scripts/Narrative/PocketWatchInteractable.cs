using UnityEngine;

namespace TwentyFifthHour
{
    // Attach to: the pocket watch object. It needs a Collider (non-trigger) so the Interactor can hit it.
    // Inspector: assign Hud (the HUDController). Edit Messages to change the lines the watch says.
    public class PocketWatchInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private HUDController hud;

        [SerializeField] private string promptWhileMessagesRemain = "Press E to examine the pocket watch";

        [SerializeField] private string[] messages =
        {
            "The watch is still ticking. It should not be.",
            "11:59. Then 25:00. The hands never reached midnight.",
            "Someone wound this for a Christmas that was never meant to end."
        };

        private int nextMessageIndex;

        public string InteractionPrompt
        {
            get
            {
                return nextMessageIndex < messages.Length ? promptWhileMessagesRemain : "The watch is silent.";
            }
        }

        public void Interact()
        {
            if (nextMessageIndex >= messages.Length)
            {
                return;
            }

            if (hud != null)
            {
                hud.ShowMessage(messages[nextMessageIndex], 4f);
            }
            else
            {
                Debug.LogWarning("PocketWatchInteractable: Hud is not assigned in the Inspector.");
            }

            nextMessageIndex++;
        }
    }
}

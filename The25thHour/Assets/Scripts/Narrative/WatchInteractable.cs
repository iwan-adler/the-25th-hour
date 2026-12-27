using UnityEngine;

namespace TwentyFifthHour
{
    // Attach to: the pocket watch object (it needs a Collider).
    // Inspector:
    //   Prompt     = "Press E to look at the pocket watch" (or any text you like).
    //   Hud        = the GameHUD (on the GameManager object).
    //   Watch Text = the line shown when the watch is examined.
    public class WatchInteractable : Interactable
    {
        [SerializeField] private string watchText = "25:00. An hour that should not exist.";

        public override void Interact()
        {
            if (hud != null)
            {
                hud.ShowMessage(watchText, 5f);
            }
            else
            {
                Debug.LogWarning("WatchInteractable: Hud is not assigned on " + name + ".");
            }
        }
    }
}

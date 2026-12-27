using UnityEngine;

namespace TwentyFifthHour
{
    // Attach to: any object the player can examine. The object needs a Collider so the raycast can hit it.
    // Inspector:
    //   Prompt  = text shown at the bottom of the screen when the player looks at it, e.g. "Press E to look".
    //   Message = line shown on screen after E is pressed. Leave empty for no message.
    //   Hud     = the GameHUD (put it on the GameManager object).
    // Subclasses (such as WatchInteractable) can override Interact() to do something different.
    public class Interactable : MonoBehaviour
    {
        [SerializeField] private string prompt = "Press E to examine";
        [SerializeField] private string message = "";
        [SerializeField] protected GameHUD hud;

        public virtual string InteractionPrompt => prompt;

        // Called once when the player presses E while looking at this object.
        public virtual void Interact()
        {
            if (hud != null && !string.IsNullOrEmpty(message))
            {
                hud.ShowMessage(message);
            }
        }
    }
}

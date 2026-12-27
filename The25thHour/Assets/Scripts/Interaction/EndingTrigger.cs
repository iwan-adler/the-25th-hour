using UnityEngine;

namespace TwentyFifthHour
{
    // Attach to: an empty object with a Box Collider set to Is Trigger, placed at the foot of the clock tower.
    // Inspector:
    //   Hud          = the GameHUD (on the GameManager object).
    //   Player       = the Player's PlayerController.
    //   Ending Title / Ending Text = what the ending screen shows.
    // The ending plays once, when the Player (tagged "Player") walks into the trigger.
    public class EndingTrigger : MonoBehaviour
    {
        [SerializeField] private GameHUD hud;
        [SerializeField] private PlayerController player;
        [SerializeField] private string endingTitle = "THE MORNING";

        [SerializeField, TextArea(3, 6)]
        private string endingText = "The clock moved. The snow fell at last.\nSomeone on the hill laughed. Someone put the kettle on.\nThe town woke up with one hour less than it expected, and it was enough.";

        private bool hasPlayed;

        private void OnTriggerEnter(Collider other)
        {
            if (hasPlayed || !other.CompareTag("Player"))
            {
                return;
            }

            hasPlayed = true;

            if (player != null)
            {
                player.MovementEnabled = false;
            }

            if (hud != null)
            {
                hud.ShowEnding(endingTitle, endingText);
            }
        }
    }
}

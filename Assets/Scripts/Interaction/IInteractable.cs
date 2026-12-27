namespace TwentyFifthHour
{
    // Any object the player can interact with implements this interface.
    // Not attached to GameObjects directly. Implemented by scripts such as PocketWatchInteractable.
    public interface IInteractable
    {
        // Text shown on screen when the player looks at this object. Return "" to hide the prompt.
        string InteractionPrompt { get; }

        // Called once when the player presses the interact key while looking at this object.
        void Interact();
    }
}

# THE 25TH HOUR — Narrative Script (draft 1)

Written text for the pocket watch, the environment clues, the Hush, the clockmaker's revelation, and the three endings.
Tone: quiet, specific, slightly wrong. Say less than you think. Let objects carry the story.

Rules for writing:
- Short lines. One idea per line.
- Never explain the mechanic in the text. Show it.
- Christmas details (wrapping paper, a cooling cup of cocoa, a half-tied ribbon) should make the time-stop feel personal.

## 1. Opening (first 60 seconds)

Narration is optional; the game can show this as subtitles over a slow camera move.

> It is 11:59 on Christmas Eve in Chronovale.
> The snow is falling. It has been falling for a while.
> Something is about to happen at midnight. Something good, you think.

Then the clock tower shows **25:00**. The snow stops in mid-air.

## 2. Pocket watch messages

The `messages` array in `PocketWatchInteractable.cs` should hold these lines, in order. Each press of E shows the next one.

1. The watch is still ticking. It should not be.
2. 11:59. Then 25:00. The hands never reached midnight.
3. Someone wound this for a Christmas that was never meant to end.
4. The engraving on the back: "For the one who waits by the window. Stay until it's perfect."
5. A second, smaller hand has been added. It moves backwards.
6. The watch is warm. Like it was in someone's coat pocket a minute ago.

After line 6, the prompt changes to "The watch is silent." (already in the script).

## 3. Environmental clues (no dialogue box, just objects)

| Object | Where | What it shows |
|---|---|---|
| Half-wrapped gift on a bench | Town square | The wrapping stopped mid-fold. The tape is still sticky. |
| Two cups of cocoa, one full, one spilled | Café window | Someone was interrupted. The spilled one has frozen. |
| A child's drawing of the clock tower with a second clock | Shop window | The child knew before anyone else. |
| A calendar stuck on 24 December | Post office | Every other date has been torn off. |
| A chair pulled to the window | Clock tower stairs | A person waited there every night. |

## 4. Hush messages (Time Debt Fractured and Unstable)

These appear as subtitles, in lowercase, with no speaker name.

- *fractured:* "...ticking. no. the other way."
- *fractured:* "something was here. it still is, a little."
- *unstable:* "stay. just a little longer. it's perfect."
- *unstable:* "you're not supposed to be able to leave."
- *unstable:* "the morning doesn't want you."

## 5. Clockmaker revelation (clock tower top floor)

A letter, written by hand, found on the desk beside a music box that plays the same bar over and over:

> I built the extra hour for one reason.
> My daughter was happy tonight for the first time in years. Snow on the window, the lights on, her hand in mine.
> I could not bear to let it end.
> So I stopped the clock, and I kept her in it.
> But an hour that never ends is not a gift. It is a room with no door.
> If you are reading this, you have found the watch.
> You can open the door, or you can keep the room. I am sorry that the choice is yours.
> — E.

Note for the team: the letter is the only place the "daughter" is mentioned. Keep it that way. The player should be able to finish the game without reading it.

## 6. Final choice

The player meets the Hush at the clock face. The choice is shown as three objects on a table: the watch (Morning), the music box (Eternal Night), and the chalk (The Unwritten).

## 7. Ending cards (short, 2–3 lines each, shown over a fade)

**THE MORNING**
> The clock moved. The snow fell at last.
> Someone on the hill laughed. Someone put the kettle on.
> The town woke up with one hour less than it expected, and it was enough.

**ETERNAL NIGHT**
> The clock never moved again.
> Christmas is still going on in Chronovale. It always will.
> The lights are warm. The snow is still in the air. No one is cold, and no one is leaving.

**THE UNWRITTEN**
> You picked up the chalk and drew a new hour on the clock face.
> The town did not remember what it had lost.
> You did, and that is the only thing you will ever be allowed to keep.

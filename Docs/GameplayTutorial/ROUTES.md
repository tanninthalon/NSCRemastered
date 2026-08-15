# Organ And Laboratory Routes

## Organ Route

- Enter body inspection from the autopsy room.
- Click an organ body hitbox.
- The organ is marked inspected and immediately hidden on the body.
- The organ-specific foreground content opens over the shared organ-investigation background.
- Leave the organ-specific room.
- If it was opened from the body, arrive at the organ hub.
- The newly inspected organ and all previously inspected organs are visible in the hub when mapped.
- Click an organ in the hub to reopen its organ-specific room.
- Leave a hub-opened organ room to return to the hub.
- Exit the hub through the normal main-room navigation flow.

## Laboratory Route

- Collect a specimen into inventory with the required interaction.
- Navigate to the corresponding laboratory instrument room or instrument subroom.
- Equip the specimen item.
- Click the matching `ToolInteractable` entry on the instrument.
- Consume the specimen only when the authored behavior requests it.
- Collect the result `ClueData`.
- Allow `ReportManager` auto-fill and quest clue requirements to react to the result.
- Avoid hardcoding a result directly into UI text; result state must be a clue ID.

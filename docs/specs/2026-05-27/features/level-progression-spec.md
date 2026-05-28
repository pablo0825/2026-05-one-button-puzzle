# Level Progression Spec

## Planned Feature

When the player clears a level, the game shows `Level Clear`, waits about 3 seconds, then automatically loads the next level scene.

This feature uses existing level clear detection and does not change goal collision rules.

## User Story

As a player, when the ball reaches the goal, I want the game to show `Level Clear` for about 3 seconds and then automatically enter the next level, so I can continue playing levels without manual scene switching.

## Input/Output

- Input: `LevelController.ClearLevel()` is called after the ball enters the goal trigger.
- Input: current scene index from Unity Build Settings.
- Output: `Level Clear` text becomes visible.
- Output: after about 3 seconds, the next scene loads if one exists.
- Output: if no next scene exists, the game stays on the clear state.

## Do

- Show `Level Clear` when the level is cleared.
- Stop ball control after clear.
- Stop moving hazards after clear.
- Wait about 3 seconds before loading the next level.
- Load the next scene based on Unity Build Settings scene order.
- Keep the current clear state if the current scene is the final scene.
- Keep failure reset behavior unchanged.

## Do Not

- Do not add a level select menu.
- Do not add score, stars, rewards, or progress save data.
- Do not add retry or next-level buttons in the first version.
- Do not add fade animation in the first version.
- Do not add a game-complete screen in the first version.
- Do not change `GoalTrigger` collision rules.
- Do not change ball launch force, aim arrow behavior, hazard rules, or boundary rules.

## Rules

- Auto progression starts only after a valid level clear.
- Auto progression must not start after failure or out-of-bounds reset.
- Player aiming should not be possible after the level is cleared.
- Clear text remains visible during the wait.
- Only one scene load coroutine should run per clear event.
- Scene order is controlled by `File > Build Settings > Scenes In Build`.
- If the next scene index is outside the Build Settings scene list, do not load a scene.

## Test Case

- Ball touches the goal in a scene that has a next scene in Build Settings.
  - Expected: `Level Clear` appears, gameplay stops, and the next scene loads after about 3 seconds.
- Ball touches the goal in the final scene.
  - Expected: `Level Clear` appears and the game stays on the current scene.
- Ball hits a hazard.
  - Expected: level resets after the existing failure delay and does not load the next scene.
- Ball leaves the boundary.
  - Expected: level resets after the existing failure delay and does not load the next scene.
- Ball touches the goal more than once during clear state.
  - Expected: only one level progression wait starts.
- Build Settings does not include the next level scene.
  - Expected: no scene load occurs.

## Notes

- The first implementation can live inside `LevelController` because it already owns clear state, clear text, ball stopping, and moving hazard stopping.
- If level flow grows later, extract scene loading into a separate `LevelProgressionController`.
- Each prototype level scene must be added to Build Settings in the intended order for auto progression to work.

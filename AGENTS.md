# Repository Guidelines

## Project Structure & Module Organization

This is a Unity project using Unity `2022.3.30f1`. Keep game content under `Assets/`. Current prototype scenes live under `Assets/Scenes/`:

- `Assets/Scenes/PrototypeLevel_01.unity`
- `Assets/Scenes/PrototypeLevel_02.unity`
- `Assets/Scenes/PrototypeLevel_03.unity`

Package dependencies are managed through `Packages/manifest.json` and locked in `Packages/packages-lock.json`. Project-wide Unity settings are in `ProjectSettings/`. Use `docs/` for design notes, specs, plans, bug records, and contributor documentation, such as `docs/one-button-puzzle-game-design.md`, `docs/specs/`, `docs/plans/`, and `docs/bugs/`.

Do not edit generated Unity folders by hand: `Library/`, `Temp/`, `Logs/`, and `UserSettings/` are local/editor output and should not be treated as source.

## Build, Test, and Development Commands

Open the project with Unity Hub or the Unity Editor version listed in `ProjectSettings/ProjectVersion.txt`.

Useful command-line examples:

```powershell
Unity.exe -projectPath . -runTests -testPlatform EditMode
Unity.exe -projectPath . -runTests -testPlatform PlayMode
Unity.exe -batchmode -quit -projectPath . -buildTarget StandaloneWindows64
```

Run these from the repository root. Adjust the `Unity.exe` path if Unity is not on `PATH`.

If Unity is installed through Unity Hub on this machine, the known editor path is:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\2022.3.30f1\Editor\Unity.exe' -projectPath . -runTests -testPlatform EditMode -batchmode -quit
```

Only run command-line Unity when the project is not already open in another Unity Editor instance. Unity will refuse to open the same project twice, which can make batch commands exit without running tests or scene setup.

## Coding Style & Naming Conventions

Use standard Unity C# style: four-space indentation, `PascalCase` for classes, methods, properties, and public fields, and `camelCase` for private fields and local variables. Prefer `[SerializeField] private` fields over public fields for inspector wiring. Name MonoBehaviour scripts after the class they contain, for example `PlayerController.cs`.

Keep scene, prefab, and asset names descriptive and stable because Unity references them through `.meta` files. Commit `.meta` files with their assets.

Runtime scripts are organized by responsibility:

- `Assets/Scripts/Player/`: ball launch, aim arrow, and ball visual feedback.
- `Assets/Scripts/Hazards/`: fixed/moving hazard behavior and rotating obstacle visuals.
- `Assets/Scripts/Level/`: level state, reset flow, out-of-bounds detection, and failure wipe transition.
- `Assets/Scripts/Goals/`: goal trigger behavior.

Use `[SerializeField] private` for inspector wiring. Prefer adding small focused MonoBehaviours over expanding unrelated scripts.

## Testing Guidelines

The project includes `com.unity.test-framework`. Place Edit Mode tests under `Assets/Tests/EditMode/` and Play Mode tests under `Assets/Tests/PlayMode/`. Name test files after the behavior under test, such as `PuzzleInputTests.cs`, and keep tests deterministic.

Run Edit Mode tests before logic changes and Play Mode tests before scene, input, physics, or gameplay changes.

If command-line Unity cannot run because the project is open, use MSBuild as a compile-only fallback:

```powershell
& 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe' 'My project (2).sln' /t:Build /p:Configuration=Debug /p:Platform='Any CPU'
```

MSBuild confirms C# compilation only. It does not replace Unity Edit Mode, Play Mode, or visual verification.

## Gameplay Systems

The prototype is a portrait `9:16` one-button puzzle game. Preserve the fast retry rhythm and avoid changes that make normal failure recovery feel slow.

### Ball And Failure Flow

The ball uses `BallLauncher`, `BallVisualFeedback`, and `AimArrow`. Hazard and out-of-bounds failures should route through `LevelController.FailAttempt()`.

Failure behavior:

- Enter `Failed`.
- Stop the ball and moving hazards immediately.
- Play the black failure wipe.
- Reset the ball and moving hazards while the screen is covered.
- Reveal the reset view and return to `Ready`.

The failure wipe is implemented in `Assets/Scripts/Level/FailureWipeTransition.cs`. It creates a screen-space overlay at runtime when `LevelController` has no assigned transition. Current default timing is:

- Cover: `0.4` seconds
- Reveal: `0.25` seconds

Do not reload the whole scene for normal retry. Do not change launch force, drag rules, collision rules, or goal clear behavior when working on failure presentation unless a spec explicitly asks for it.

### Hazards

`Hazard` reports ball collision to `LevelController.FailAttempt()`. Fixed obstacle visuals may be painted on Tilemaps, but collision should be separate `FixedWall_*` GameObjects with collider + `Hazard`, following `docs/specs/2026-05-27/levels/level-authoring-guidelines.md`.

Moving hazards use `MovingHazard` for path movement and should remain separate GameObjects. Moving spike wheels use a rotating visual child with `RotatingObstacleVisual`; keep movement on the parent and visual rotation on the child.

### Visual Feedback

The ball trail is managed by `BallVisualFeedback` and a `TrailRenderer`. Keep trail, charge scale, shake, and pulse visual-only; they must not affect Rigidbody2D velocity, launch direction, hazards, goal logic, or collision behavior.

For `TrailRenderer`, ensure it has a visible material and a sorting order that keeps it readable above the floor and below or near the ball visual.

## Commit & Pull Request Guidelines

No git history is available in this checkout, so use clear, imperative commit messages such as `Add puzzle input controller` or `Update sample scene lighting`. Keep commits focused and avoid mixing generated Unity cache changes with source edits.

Pull requests should include a short summary, testing performed, affected scenes/assets, and screenshots or screen recordings for visible gameplay or UI changes. Link related issues or docs when applicable.

## Interaction Rules

- Do not fabricate information. Data, findings, and citations must come from the provided article, URL, repository files, or explicitly available sources. If uncertain, say "I don't know" or ask for clarification.
- Use a one-question-at-a-time discussion style when multiple issues need decisions. Confirm the user's answer before moving to the next topic.
- Explain reasoning clearly before acting by giving a concise rationale, assumptions, and next steps. Do not invent unsupported details.
- Ask clarifying questions when the prompt is ambiguous, underspecified, or has multiple reasonable interpretations.
- Support Unity beginners with step-by-step guidance. Assume the user may not know where Unity menus, assets, scenes, prefabs, scripts, or Play Mode controls are located.

## Agent-Specific Instructions

Before editing, inspect existing Unity assets and preserve unrelated user changes. Avoid modifying generated folders. Prefer small, reviewable changes and document gameplay assumptions in `docs/`.

For feature, behavior-change, planning, implementation, verification, acceptance, and bug-fix workflows, use the project skill `.codex/skills/unity-feature-workflow/SKILL.md`. That skill owns the user-story, spec, plan, implementation, verification, user-acceptance, and bug-record process. Keep `AGENTS.md` focused on project-specific constraints and facts.

When editing scenes or prefabs, prefer Unity Editor operations. If using scripts or YAML changes, verify the result in Unity afterward and preserve `.meta` files. Do not leave temporary Editor scripts or generated setup helpers in `Assets/Editor/` unless they are intended project tooling.

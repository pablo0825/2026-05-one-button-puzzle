---
name: unity-feature-workflow
description: Use when adding, changing, planning, specifying, implementing, verifying, or documenting Unity project features or bug fixes. Guides the agent through user-story clarification, English specs, implementation plans, implementation, verification, user acceptance, and bug records while following project-local AGENTS.md rules.
---

# Unity Feature Workflow

Use this skill for Unity feature work, behavior changes, gameplay changes, and bug fixes that need a clear spec/plan/implementation/verification flow.

This is a workflow skill. It does not replace project instructions. Always read and follow local project guidance first.

## First Steps

1. Read `AGENTS.md` if present.
2. Inspect relevant existing files before proposing changes.
3. Check for existing related docs under:
   - `docs/specs/`
   - `docs/plans/`
   - `docs/bugs/`
4. Create missing docs directories as needed:
   - `docs/specs/YYYY-MM-DD/`
   - `docs/plans/YYYY-MM-DD/`
   - `docs/bugs/YYYY-MM-DD/`

Persistent docs are written in English. When asking the user to review a spec or plan, summarize or translate the important content in Chinese in chat. Do not write the Chinese translation into the markdown files unless the user explicitly asks.

## Modes

Choose one mode based on the request:

- Feature Mode: a new feature or system.
- Change Mode: a change to existing behavior.
- Bug Mode: a bug, regression, unexpected behavior, or broken implementation.

For ambiguous requests, ask one concise question before choosing the mode.

## Phase 1: Clarify Initial Intent

Do not implement yet.

Discuss with the user in Chinese. Ask one question at a time when clarification is needed. Produce an initial English draft in chat with:

```markdown
## User Story

As a ...
I want ...
So that ...

## What This Does

- ...

## What This Does Not Do

- ...

## Open Questions

- ...
```

Also provide a Chinese explanation in chat so the user can review. Wait for user approval before writing the full spec.

## Phase 2: Write Full Spec

After user approval, write the full spec in English.

Path:

```text
docs/specs/YYYY-MM-DD/<feature-name>-spec.md
```

Use this structure unless the project already has a stronger convention:

```markdown
# Feature Name Spec

## Status

## Purpose

## User Story

## Input/Output

## Rules

## Non-Goals

## Acceptance Criteria

## Notes
```

Keep the spec focused on what the feature should do and how the user will judge whether it is correct. `Acceptance Criteria` may describe manual user verification when automated Unity or MCP verification is not planned.

Do not include `Implementation Notes` or `Test Cases` in the default spec. Put implementation details, test planning, and manual Unity verification steps in the implementation plan instead. Add those spec sections only when the user explicitly wants them or when the project has an existing convention that requires them.

For draft or unfinished features, optional spec sections may be added when useful:

```markdown
## Pending Decisions

## Implementation Status
```

Design with single responsibility in mind:

- Keep input, state, visuals, physics, persistence, and UI transitions in separate focused units when possible.
- Do not put full game flow control into collision, rendering, or animation-only scripts.
- Prefer existing project patterns over new abstractions.
- Add abstractions only when they reduce real complexity or match local style.

Before finalizing the spec, search related existing specs. If the new spec supersedes an older behavior, add a short note to the old spec instead of deleting it:

```markdown
Note: This behavior is superseded by `docs/specs/YYYY-MM-DD/new-spec.md`. The original behavior is preserved here for historical context.
```

Show the user the spec path and a Chinese review summary. Wait for approval before writing the implementation plan.

## Phase 3: Write Implementation Plan

After spec approval, write the implementation plan in English.

Path:

```text
docs/plans/YYYY-MM-DD/<feature-name>-implementation-plan.md
```

Use this structure unless the project already has a stronger convention:

```markdown
# Feature Name Implementation Plan

## Status

## Goal

## Scope

## Files

## Implementation Steps

## Manual Verification

## Documentation Updates

## Risks / Open Issues
```

For code-heavy or higher-risk features, add optional sections only when useful:

```markdown
## Architecture

## Automatic Verification

## Tests
```

The plan must include:

- Exact files to create or modify.
- Implementation steps.
- Manual Unity verification checks for visual, scene, input, physics, or gameplay behavior.
- Automatic verification commands when relevant, such as C# compile checks, Unity Edit Mode tests, or Unity Play Mode tests.
- Tests to add or update when code behavior is high-risk or practical to test automatically.
- Documentation updates.
- Risks, open issues, or pending decisions.

Show the user a Chinese summary of the plan and ask for approval before implementation.

## Phase 4: Implement

Only implement after plan approval.

Rules:

- Preserve unrelated user changes.
- Avoid generated folders such as `Library/`, `Temp/`, `Logs/`, and `UserSettings/` unless local project instructions say otherwise.
- Prefer small, reviewable edits.
- Use tests first when practical for code behavior.
- For scene or prefab work, prefer Unity Editor operations. If editing serialized YAML or using setup scripts, verify in Unity afterward.
- Do not leave temporary Editor scripts, setup helpers, or throwaway assets unless they are intended project tooling.
- Keep `.meta` files with created or modified Unity assets.

If the implementation requires changing behavior beyond the approved spec, stop and discuss the spec update first.

## Phase 5: Verify

Use verification appropriate to the project. For Unity projects, distinguish these levels:

1. C# compile check.
2. Unity Edit Mode tests.
3. Unity Play Mode tests.
4. Manual Play Mode acceptance checks.

MSBuild or IDE compilation only proves C# compilation. It does not replace Unity test runs or visual Play Mode verification.

If command-line Unity cannot run because the project is already open in another Editor instance, say so explicitly and list the pending Unity checks. Do not claim Unity tests passed unless they actually ran.

## Phase 6: User Acceptance

After implementation and available verification, present:

- Changed files.
- Verification performed.
- Verification not performed and why.
- A user acceptance checklist in Chinese.

Example:

```markdown
## User Acceptance Checklist

- [ ] ...
- [ ] ...
- [ ] ...
```

If the user says the result is wrong or incomplete, return to the relevant phase. Small tuning can update the current spec/plan. Larger behavior changes should go back to Phase 1 or Phase 2.

## Bug Mode

Use Bug Mode for broken or unexpected behavior.

Before fixing:

1. Reproduce or gather evidence.
2. Identify the root cause.
3. Check whether the fix changes any existing spec.

After fixing, write an English bug record:

```text
docs/bugs/YYYY-MM-DD/<bug-name>.md
```

Use this structure:

```markdown
# Bug Title

## Symptom

## Root Cause

## Fix

## Verification

## Notes
```

If the bug fix changes intended behavior, update the relevant spec or add a superseded note to the old spec.

## Language Rule

- Chat with the user in Chinese when reviewing intent, specs, plans, and acceptance.
- Write persistent project docs in English by default.
- Provide Chinese review summaries in chat, not inside the docs, unless explicitly requested.

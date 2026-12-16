# Keep CLAUDE.md Up to Date

This rule always applies. At the end of **every** task that changes files in the project, before you write your final summary, you must:

1. Review all the changes made in the task against the list below.
2. If any change is important, update [CLAUDE.md](../../CLAUDE.md) in the same task, so it stays accurate. Don't wait for the user to ask.
3. In your final summary, always state the result: either what you changed in CLAUDE.md, or "CLAUDE.md: no update needed" with a short reason.

Never skip this check, even when the task is large, has many steps, or was mainly about something else (e.g. writing tests).

## What counts as an important change

- Any change or addition that affects the project's architecture or structure (how the layers, projects or folders are organized, or how they depend on and talk to each other).
- New or removed projects, layers, or folders (e.g. a new test project).
- New architectural patterns or conventions (e.g. a new base class, middleware, error-handling approach).
- Changes to how the app is built, run, configured or deployed (commands, launch profiles, ports, config sections, connection strings).
- New or removed dependencies that affect how the code is written (NuGet packages, tools, MCP servers).
- Changes to the database (new tables/entities, re-scaffolding, adding migrations).
- Changes to DI registration, lifetimes, logging, authentication or authorization.
- New rules, skills or MCP configuration under `.claude/`.

## What does not belong in CLAUDE.md

- Routine changes: a single new endpoint, DTO, or bug fix that follows existing patterns.
- Small test changes: new or changed test methods or test classes, new test cases, or fixes to existing tests. Update the Tests section only for a fundamental change, such as a new test project, a new kind of test (e.g. end-to-end), a new mocking or test-database approach, or a change to how tests are run.
- Details that are obvious from reading the code.
- Change history or dates (git already records that).
- Secrets, passwords or connection-string values.

## How to update

- Write in summary form: one or two short lines per change, stating only the essential fact (what exists, where, and how to use it).
- No long explanations, examples, code blocks or step-by-step instructions; link to the relevant file instead.
- Edit the relevant existing section instead of appending a new one; add a section only when nothing fits. A new project or layer (e.g. a test project) gets its own short section.
- Include facts someone needs to use the change on another machine (hard-coded server names, required local services, setup steps).
- Remove or correct anything the change made outdated, so the file stays short.

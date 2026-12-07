# Keep CLAUDE.md Up to Date

After you make an important change to the project, update [CLAUDE.md](../../CLAUDE.md) in the same task so it stays accurate.

## What counts as an important change

- New or removed projects, layers, or folders (e.g. a new test project).
- New architectural patterns or conventions (e.g. a new base class, middleware, error-handling approach).
- Changes to how the app is built, run, configured or deployed (commands, launch profiles, ports, config sections, connection strings).
- New or removed dependencies that affect how the code is written (NuGet packages, tools, MCP servers).
- Changes to the database (new tables/entities, re-scaffolding, adding migrations).
- Changes to DI registration, lifetimes, logging, authentication or authorization.
- New rules, skills or MCP configuration under `.claude/`.

## What does not belong in CLAUDE.md

- Routine changes: a single new endpoint, DTO, or bug fix that follows existing patterns.
- Details that are obvious from reading the code.
- Change history or dates (git already records that).
- Secrets, passwords or connection-string values.

## How to update

- Write in summary form: one or two short lines per change, stating only the essential fact (what exists, where, and how to use it).
- No long explanations, examples, code blocks or step-by-step instructions; link to the relevant file instead.
- Edit the relevant existing section instead of appending a new one; add a section only when nothing fits.
- Remove or correct anything the change made outdated, so the file stays short.
- Mention the CLAUDE.md update in your summary to the user.

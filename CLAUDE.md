# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

Solution file is `WebApi.slnx` (new XML solution format; targets .NET 10).

```bash
dotnet build WebApi.slnx
dotnet run --project WebApi                      # http://localhost:5222 (profile "http")
dotnet run --project WebApi --launch-profile https   # https://localhost:7144
```

In Development, Swagger UI is at `/swagger` (backed by `/openapi/v1.json`). Static front-end pages are served from `WebApi/wwwroot` (`Home.html`, `login.html`); styles are in `wwwroot/css/` (shared `site.css` plus one file per page, no inline `<style>`). `WebApi/WebApi.http` holds sample requests.

```bash
dotnet test WebApi.slnx                                 # all tests
dotnet test WebApi.slnx --filter Category=Unit          # unit only (no DB needed)
dotnet test WebApi.slnx --filter Category=Integration   # needs local SQL Server
dotnet test WebApi.slnx --filter "FullyQualifiedName~UsersControllerUnitTests"   # one class (or a full method name)
```

## Tests

- `Tests/` is one xUnit project (xunit, Moq, Moq.EntityFrameworkCore) referencing Repositories, Services and WebApi. Test classes are in a folder per layer (`Repositories/` is split into `Unit/` and `Integration/`), with a matching namespace; shared helpers are at its root. Follow the [xunit skill](.claude/skills/xuit/SKILL.md) when writing tests.
- **Unit tests:** every repository, service, controller and middleware has a `<Name>UnitTests` class marked `[Trait("Category", "Unit")]`. Repositories mock `StoreDBContext` with Moq.EntityFrameworkCore, services mock their repository, controllers mock their service and use the real `AutoMapping` profile (`TestData.CreateMapper()`). Exception: repositories that use raw ADO.NET instead of the context have integration tests only.
- **Integration tests:** only repositories have `<Name>IntegrationTests`, marked `[Trait("Category", "Integration")]`. Each test class gets a fresh [DatabaseFixture](Tests/DatabaseFixture.cs) in its constructor and disposes it in `Dispose()`.
- `DatabaseFixture` creates a throwaway `StoreDB_Test_<guid>` database with `EnsureCreated()` (schema comes from the EF model, not the real DB) and drops it afterwards. The server name is hard-coded there (`DESKTOP-JC2M436`, Windows auth), not read from `appsettings.json`; change it to run on another machine. An aborted run can leave a test database behind.
- Shared entity builders and helpers (`CreatePasswordResult`, `CreateMapper`) are in [Tests/TestData.cs](Tests/TestData.cs); reuse them rather than building entities inline.

## Architecture

Layered ASP.NET Core Web API for a simple store (users, products, categories, orders), split into separate projects with a one-way dependency chain:

```
WebApi (controllers, AutoMapper profile, DI wiring)
  -> Services (business logic; namespace `Services`, project folder `Service/`)
    -> Repositories (EF Core data access + StoreDBContext)
      -> Entities (EF entity classes)
DTOs (records) is referenced only by WebApi
```

- **Controllers never see the DB context.** Each feature has an `IXRepository`/`XRepository` and `IXService`/`XService` pair; services are mostly thin pass-throughs to repositories. Every new pair must be registered in [WebApi/Program.cs](WebApi/Program.cs) (all registrations, including `StoreDBContext`, use `Transient` lifetime).
- **DTO mapping happens only in controllers**, via AutoMapper. All maps live in [WebApi/AutoMapping.cs](WebApi/AutoMapping.cs). DTOs are positional `record`s, so computed members  are mapped with `ForCtorParam`, which requires the related navigation property to be loaded (`Include`) in the repository query.
- Request/response DTOs are split where they differ.
- **Database:** SQL Server, database-first. `StoreDBContext` and entities were scaffolded with EF Core Power Tools; there are no migrations. The only connection string is `ConnectionStrings:Home` in `appsettings.json` . Column names are snake-ish (`Category_Name`, `User_Id`, table `ProductsDB`) and mapped in `OnModelCreating`.
- **Async/await:** every database call is async through all layers, using EF Core's async methods.
  - Repositories and services return `Task<T>`, or a plain `Task` when there's nothing to return. Services `await` the repository call rather than returning its `Task` directly.
  - Controllers return `Task<ActionResult<DTO>>`. Exceptions: `UsersController.Get(int)` returns `Task<UserDTOResponse>` (no `ActionResult`), and `StrongPasswordController` is synchronous, because the zxcvbn check uses no database.
  - "Not found" comes back as a `Task` whose result is `null`, even where the return type isn't marked nullable (only `OrderService.AddOrder` returns `Task<Order?>`). Controllers check for `null` and return the right status.
- **Password strength** uses `zxcvbn-core` via `StrongPasswordService`. 
- **Logging:** NLog (`builder.Host.UseNLog()`), configured in [WebApi/nlog.config](WebApi/nlog.config). Info+ goes to daily files under `Logging/`, Error+ is emailed via MailKit. Controllers log through injected `ILogger<T>`.

## Data API builder (MCP)

`.claude/mcps/dab/dab-config.json` configures Microsoft Data API builder (local dotnet tool, pinned in `dotnet-tools.json`; run `dotnet tool restore` once). `.mcp.json` registers it as the `store-db` MCP server in stdio mode (`dotnet dab start --mcp-stdio`). The connection string is not in the config: it reads `@env('STORE_DB_CONNECTION_STRING')`, which DAB loads from `.claude/mcps/.env` (git-ignored). DAB only reads a `.env` from its working directory, so `.mcp.json` starts it from `.claude/mcps`, and `dab` commands must be run from there too (`--config dab/dab-config.json`). Entities `Category`, `Product`, `Order`, `OrderItem` and `User` are read-only for `anonymous`, and `User.Password` is excluded. The `store-db` MCP is read-only: write tools are disabled and blocked in [.claude/settings.json](.claude/settings.json). From `.claude/mcps`, change permissions with `dotnet dab update <Entity> --permissions "anonymous:*" --config dab/dab-config.json`, and run `dotnet dab validate --config dab/dab-config.json` after editing.

## Claude rules, skills and MCPs

- **Rules** (`.claude/rules/`): [clean-code.md](.claude/rules/clean-code.md) (coding standards), [update-claude-md.md](.claude/rules/update-claude-md.md) (mandatory check at the end of every task that changes files: record important changes here, briefly, and report the result).
- **Skills** (`.claude/skills/`): [add-endpoint](.claude/skills/add-endpoint/SKILL.md) adds or changes an endpoint through all layers (Controller -> Service -> Repository), REST-style with AutoMapper; [xunit](.claude/skills/xuit/SKILL.md) gives xUnit best practices (`[Fact]`/`[Theory]`, separate `[ProjectName].Tests` project, `dotnet test`).
- **Hooks** (`.claude/hooks/`, registered in [.claude/settings.json](.claude/settings.json)): any change to the tests requires the user's approval. Hooks are Bash scripts that need Git Bash and `jq` (`winget install jqlang.jq`).
- **MCPs** ([.mcp.json](.mcp.json)): `store-db`, read-only DB access via Data API builder (see section above).

## Repo notes

- `Web-API-first-project/` is a separate, older nested git repo (earlier version of this solution) and is not part of `WebApi.slnx`; don't edit it when changing the app.
- Files under `Logging/` are runtime output that is committed; avoid including incidental log changes in commits.

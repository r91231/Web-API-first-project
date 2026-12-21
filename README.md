# Online Store Web API

A REST Web API for a online store (users, products, categories, orders), written in ASP.NET Core on **.NET 10**.

## Tech stack

- **ASP.NET Core (.NET 10)**: Web API controllers and static client files
- **Entity Framework Core + SQL Server**: the ORM for database access (database-first)
- **AutoMapper**: maps entities to DTOs
- **NLog**: infrastructure logging
- **OpenAPI / Swagger UI**: lists and tests the endpoints
- **zxcvbn-core**: checks password strength
- **xUnit + Moq**: unit and integration tests

## Architecture

The solution is split into layers, each in its own project. Each layer depends only on the layer below it:

```
WebApi (application)   controllers, static files (wwwroot), DI wiring, AutoMapper profile
  -> Services          business logic
    -> Repositories    database access with Entity Framework Core
      -> Entities      EF entity classes
DTOs                   records sent to and from the client (used by WebApi)
```

The layers talk to each other through interfaces (`IXService`, `IXRepository`) that are registered with **Dependency Injection** in [WebApi/Program.cs](WebApi/Program.cs).This keeps them loosely coupled and easy to test.


## Design principles

- **REST**: resources under `/api`, standard HTTP methods (GET, POST, PUT, DELETE) and the right status codes.
- **async/await**: every database call is asynchronous through all the layers, so the server can handle more requests at once (scalability).
- **DTOs**: written as `record`s. They prevent circular references when objects are serialized, and they hide properties the client doesn't need or shouldn't see (such as passwords). Mapping between entities and DTOs is done with AutoMapper, in [WebApi/AutoMapping.cs](WebApi/AutoMapping.cs).
- **Configuration**: all settings are in `appsettings.json`, with overrides per environment (for example `appsettings.Development.json`). 
- **Logging**: NLog, configured in [WebApi/nlog.config](WebApi/nlog.config). All unhandled errors are caught by an error-handling middleware ([ErrorHandlingMiddleware](WebApi/Middlewares/ErrorHandlingMiddleware.cs)) and written to the log.
- **Rating**: every request to the API is saved in the `Rating` table (host, method, path, referer, user agent and date) by [RatingMiddleware](WebApi/Middlewares/RatingMiddleware.cs).
- **HTTPS**: the app encourages HTTPS by redirecting HTTP requests with `app.UseHttpsRedirection()`.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server with the store database

### Setup

1. Set the `ConnectionStrings:Home` connection string in `WebApi/appsettings.json`.
2. Build and run:

```bash
dotnet build WebApi.slnx
dotnet run --project WebApi                          # http://localhost:5222
dotnet run --project WebApi --launch-profile https   # https://localhost:7144
```

### Using the API

- **Swagger UI** (Development only): `/swagger`, backed by the OpenAPI document at `/openapi/v1.json`.
- **Client pages**: `/Home.html` and `/login.html`.


## Tests

```bash
dotnet test WebApi.slnx                                 # all tests
dotnet test WebApi.slnx --filter Category=Unit          # unit tests, no database needed
dotnet test WebApi.slnx --filter Category=Integration   # needs a local SQL Server
```

Integration tests create a temporary database and drop it when they finish. The SQL Server name is set in [Tests/DatabaseFixture.cs](Tests/DatabaseFixture.cs); change it to run on another machine.

## Project structure

```
WebApi/          application layer: controllers, middlewares, wwwroot, Program.cs
Service/         service layer (business logic)
Repositories/    repository layer and StoreDBContext
Entities/        EF entity classes
DTOs/            DTO records
Tests/           xUnit unit and integration tests
```

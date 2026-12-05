---
name: add-endpoint
description: Add or change an API endpoint in this WebApi store project, following REST principles (resource routes, the right HTTP method, the right status code), passing the call through every layer (Controller -> Service -> Repository -> StoreDBContext), returning Task<ActionResult<DTO>> mapped with AutoMapper, and turning what the service returns (null, empty list, false) into the right HTTP status. Use this whenever the user asks to add, create, write or change an endpoint, action, route, controller, GET/POST/PUT/DELETE, CRUD, or "an API for X" in this repo, even if they mention only the controller.
---

# Add an endpoint

An endpoint in this repo is never "just a controller method". Each one goes through every layer, so the controller never touches the database and the database never touches DTOs:

```
Controller (DTO <-> Entity via AutoMapper, HTTP status)
  -> IXService / XService        (business logic; Services project, folder Service/)
    -> IXRepository / XRepository (EF Core queries; Repositories project)
      -> StoreDBContext / Entities
```

Follow the steps in order, from the bottom layer up, so every layer compiles against the one below it.

## REST principles (required)

Every endpoint must follow REST principles. Decide the route, method and status codes with these rules before writing any code:

- **Resources, not actions.** The URL names a resource with a plural noun: `api/[controller]` on a plural controller (`ProductsController` -> `/api/Products`). Never put a verb in the route (`/api/Products/GetAll`, `/api/Orders/Create`, `/api/Users/Delete/5` are wrong).
- **The HTTP method is the action:**

| Method | Route | Meaning |
|---|---|---|
| `GET` | `/api/Products` | list (filters in the query string) |
| `GET` | `/api/Products/{id}` | one resource |
| `POST` | `/api/Products` | create a new resource |
| `PUT` | `/api/Products/{id}` | update the existing resource |
| `DELETE` | `/api/Products/{id}` | delete the resource |

- **One resource is identified by its id in the path**, with a type constraint: `[HttpGet("{id:int}")]`. In `PUT`, the id comes from the route, not from the body.
- **Related resources are nested:** a user's orders are `GET /api/Users/{userId}/Orders`, not `GET /api/Orders/ByUser?userId=...`.
- **Filtering, sorting and paging go in the query string:** `GET /api/Products?categoryId=3&minPrice=10&page=2`, read with `[FromQuery]`. Don't add a separate route for each filter.
- **Safe and idempotent methods:** `GET` never changes data. `GET`, `PUT` and `DELETE` give the same result when repeated; only `POST` creates something new each time.
- **Stateless:** each request carries everything it needs (ids, body). Don't keep per-client state on the server between requests.
- **The status code tells the result** (see the table in step 5): `201 Created` with a `Location` header (`CreatedAtAction`) for a new resource, `404` for a missing one, `400` for invalid input, `204` for a successful delete. Never return `200 OK` with an error message in the body.
- **JSON representations through DTOs:** the request and response bodies are DTOs, and the same resource has the same response shape in every action.

## 1. Read before writing

Open the existing files for the feature (`Repositories/IXRepository.cs`, `Repositories/XRepository.cs`, `Service/IXService.cs`, `Service/XService.cs`, `WebApi/Controllers/XController.cs`, the DTO in `DTOs/`, and `WebApi/AutoMapping.cs`). Reuse a method that already exists instead of adding a duplicate. Check the `DbSet` name in `Repositories/StoreDBContext.cs` (for example, products are `ProductsDbs` of entity `ProductsDb`).

## 2. Repository

Add the method to `IXRepository` and implement it in `XRepository`.

- Use `async` with EF Core async calls (`ToListAsync`, `FirstOrDefaultAsync`, `SaveChangesAsync`).
- `Include` every navigation property that the DTO mapping reads (for example `CategoryName` needs `.Include(p => p.Category)`). Without it, the mapped value is null.
- A lookup that can find nothing returns `Task<X?>`, so the null is visible to the layers above.
- Update/delete: return the updated entity, or `null`/`false` when the row doesn't exist, so the controller can answer 404.

## 3. Service

Add the same method to `IXService` and `XService`. It calls the repository and holds any business rule (validation, calculations, checks across entities). If there is no rule, it simply passes the call through. It works with entities only, never DTOs, and keeps the nullable return type.

## 4. DTOs and AutoMapper

- DTOs are positional `record`s in the `DTOs` project. Use a request DTO for input and a response DTO for output when they differ (`XDTORequest` / `XDTOResponse`). Don't expose entities or passwords.
- Add every needed map to `WebApi/AutoMapping.cs`. A DTO field that comes from a related entity is mapped with `ForCtorParam`:

```csharp
CreateMap<ProductsDb, ProductDTO>()
    .ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName));
```

## 5. Controller

Rules for every action:

- **Signature:** `public async Task<ActionResult<XDTO>> ...` (or `Task<ActionResult<IEnumerable<XDTO>>>` for lists). No entity, `IEnumerable<string>`, or plain `Task<XDTO>` return types.
- **Input:** a body is always a DTO (`[FromBody] XDTORequest`). Route and query values (`id`, filters) may be simple types.
- **Mapping:** DTO -> entity before calling the service, entity -> DTO after, both with the injected `IMapper`. No manual copying of fields.
- **Only the service:** the controller injects `IXService`, `IMapper` and `ILogger<XController>`, never a repository or `StoreDBContext`.
- **Check what the service returned before mapping it**, and return the matching status:

| Action | Service returned | Return |
|---|---|---|
| GET by id | `null` | `NotFound()` |
| GET by id | entity | `Ok(dto)` |
| GET list | `null` | `NotFound()` |
| GET list | list (even empty) | `Ok(dtos)` |
| POST | `null` (not created) | `BadRequest()` |
| POST | created entity | `CreatedAtAction(nameof(Get), new { id = entity.Id }, dto)` |
| PUT | `null` / `false` (no such row) | `NotFound()` |
| PUT | updated entity | `Ok(dto)` |
| DELETE | `false` | `NotFound()` |
| DELETE | `true` | `NoContent()` |
| Invalid input (rule broken) | – | `BadRequest()` before calling the service |

`ActionResult<XDTO>` accepts `NoContent()`, `NotFound()` and `BadRequest()`, so the signature stays the same for all of them.

- Log meaningful events (created, updated, deleted) with `_logger.LogInformation`. Never log passwords.

Example:

```csharp
[HttpGet("{id}")]
public async Task<ActionResult<ProductDTO>> Get(int id)
{
    ProductsDb? product = await _productService.GetProduct(id);
    if (product == null)
        return NotFound();

    ProductDTO productDTO = _mapper.Map<ProductDTO>(product);
    return Ok(productDTO);
}

[HttpPost]
public async Task<ActionResult<OrderDTOResponse>> Post([FromBody] OrderDTORequest orderDTORequest)
{
    Order order = _mapper.Map<Order>(orderDTORequest);
    Order? createdOrder = await _orderService.AddOrder(order);
    if (createdOrder == null)
        return BadRequest();

    _logger.LogInformation("Added order {OrderId} for user {UserId}", createdOrder.Id, createdOrder.UserId);
    OrderDTOResponse orderDTO = _mapper.Map<OrderDTOResponse>(createdOrder);
    return CreatedAtAction(nameof(Get), new { id = createdOrder.Id }, orderDTO);
}
```

## 6. Register new classes

A new repository or service pair must be registered in `WebApi/Program.cs`, next to the others, with `Transient` lifetime:

```csharp
builder.Services.AddTransient<IXRepository, XRepository>();
builder.Services.AddTransient<IXService, XService>();
```

## 7. Verify

1. Check the new endpoint against the REST principles above: noun route, correct method, id in the path, filters in the query string, correct status codes.
2. `dotnet build WebApi.slnx` — 0 errors and no new warnings in the files you touched.
2. Start the API and call the new endpoint (the `run-webapi` skill: `KEEP_RUNNING=1 bash .claude/skills/run-webapi/smoke.sh`, then `curl`). Check both the success case and the "not found"/invalid case return the status from the table.
3. The database is the real `StoreDB`. Before calling a POST/PUT/DELETE, ask the user, and tell them which rows it will change.
4. Stop the API (`taskkill //IM WebApi.exe //F`) and don't commit the changed files under `Logging/`.

Finish by listing every file you changed, layer by layer, so the user can see the call goes through all of them.

## Existing code

Some current endpoints break these rules (`GET /api/Orders` returns `IEnumerable<string>`, `GET /api/Orders/{id}` and `GET /api/Users/{id}` return the DTO without checking for null). Fix them only when the user asks, or when you are changing that endpoint anyway; mention them otherwise.

# FadiPhor.Result

`Result<T>` is an abstract record with exactly two sealed subtypes:

- `Success<T>` — holds a non-null value of type `T`.
- `Failure<T>` — holds an `Error`.

All types are records (immutable). `T` is constrained to `notnull`.

**Base Type**: All `Result<T>` types inherit from a non-generic abstract `Result` base that exposes `IsSuccess` and `IsFailure` properties. This enables middleware and infrastructure code to operate on results without knowing their generic payload type.

---

## Error Model

Derive local errors from `Error(code, message)` and API errors from `HttpError(code, httpStatusCode, message)`. Use a fixed machine-readable code and a display-safe message. Register custom HTTP types by code with the JSON package.

```csharp
public sealed record DeviceStorageError()
    : Error("client.storage_failed", "Unable to save on this device.");

public sealed record PlanInUseError()
    : HttpError("plans.in_use", 409, "Unassign the plan before deleting it.");
```

### Built-in errors

| Type | Code | HTTP | Default message |
|---|---|---|---|
| `BadRequestError` | `bad_request` | 400 | The request is malformed. |
| `UnauthenticatedError` | `unauthenticated` | 401 | Authentication is required. |
| `ForbiddenError` | `forbidden` | 403 | You do not have permission to perform this action. |
| `NotFoundError` | `not_found` | 404 | The requested resource was not found. |
| `ConflictError` | `conflict` | 409 | The request conflicts with the current state of the resource. |
| `PayloadTooLargeError` | `payload_too_large` | 413 | The request body is too large. |
| `UnsupportedMediaTypeError` | `unsupported_media_type` | 415 | The request content type or encoding is unsupported. |
| `ValidationError` | `validation.failed` | 422 | Validation failed. |
| `RateLimitedError` | `rate_limited` | 429 | Too many requests. Please try again later. |
| `InternalServerError` | `internal_server` | 500 | The server could not complete the request. |
| `ServiceUnavailableError` | `service_unavailable` | 503 | The service is temporarily unavailable. Please try again later. |

All built-in codes are available on `FadiPhorErrorCodes`. Use `RateLimitedError(retryAfterSeconds: 30)` when the retry interval is known. The default interval is null. Keep internal diagnostics in server logs.

### Validation

Supply one or more issues. Each issue records the field path (empty for the whole object), message, severity and rule code. Severity defaults to `Error`, with `Warning` and `Info` also available. The default code is `invalid`.

```csharp
return new ValidationError([
    new ValidationIssue("Email", "Enter an email address.", Code: "required"),
    new ValidationIssue("Name", "Use up to 64 characters.", Code: "too_long")
]);
```

Use a conflict for a valid operation prevented by current resource state, such as deleting an assigned plan.

### Unit

Use `Result<Unit>` for operations that succeed or fail without producing a value:

```csharp
public Result<Unit> DeleteUser(int id)
{
    if (!repository.Exists(id))
        return new NotFoundError($"user/{id} was not found");

    repository.Delete(id);
    return Unit.Value; // implicit conversion to Success<Unit>
}
```

---

## Creating Results

### Implicit Conversions

`Result<T>` defines implicit operators from `T` → `Success<T>` and `Error` → `Failure<T>`. This means you can return values or errors directly when the return type is `Result<T>`:

```csharp
public Result<User> GetUser(int id)
{
    var user = repository.Find(id);
    if (user is null)
        return new NotFoundError($"user/{id} was not found"); // implicit → Failure<User>

    return user; // implicit → Success<User>
}
```

Both conversions throw `ArgumentNullException` if given `null`.

### Factory Methods

When implicit conversion is not applicable (e.g. in generic contexts), use the `ResultFactory` class:

```csharp
var success = ResultFactory.Success(42);
var failure = ResultFactory.Failure<int>(new NotFoundError("item/7 was not found"));
```

---

## Composition

### Bind

Chains operations that return `Result<T>`. On failure, the chain short-circuits and propagates the error:

```csharp
var result = GetOrder(orderId)
    .Bind(order => ValidateOrder(order))
    .Bind(order => ChargePayment(order))
    .Bind(order => CreateShipment(order));
```

Async variant — operates on `Task<Result<T>>`:

```csharp
var result = await GetOrderAsync(orderId)
    .Bind(order => ValidateOrderAsync(order))
    .Bind(order => ChargePaymentAsync(order));
```

### Ensure

Validates a success value against a predicate. Returns the original result if the predicate passes, or converts it to a failure:

```csharp
var result = GetUser(id)
    .Ensure(
        user => user.IsActive,
        () => new ForbiddenError("This account is inactive."));
```

If the result is already a failure, `Ensure` passes it through unchanged.

### MapError

Transforms the error in a failure without affecting successes:

```csharp
var result = GetUser(id)
    .MapError(error => new WrappedError(error.Code));
```

### Tap

Executes a side effect on a success value without changing the result. Failures pass through unchanged:

```csharp
var result = GetUser(id)
    .Tap(user => logger.LogInformation("Found user {Id}", user.Id))
    .Bind(user => MapToDto(user));
```

### TryGetValue

Extracts the success value using a try-pattern:

```csharp
if (result.TryGetValue(out var user))
{
    // use user
}
```

### TryGetError

Extracts the error from a failure using a try-pattern. Useful for early-return orchestration:

```csharp
var result = await ValidateAsync(request);

if (result.TryGetError(out var error))
    return error; // implicit Error → Result<T>
```

### GetValueOrThrow

Extracts the success value after failure has been handled. Throws `InvalidOperationException` if called on a failure:

```csharp
if (result.TryGetError(out var error))
    return error;

var value = result.GetValueOrThrow();
```

### Match

Exhaustively handles both cases and produces a value:

```csharp
return result.Match(
    onSuccess: user => Ok(user),
    onFailure: error => error switch
    {
        NotFoundError => NotFound(),
        ValidationError vf => UnprocessableEntity(new { vf.Issues }),
        _ => Problem(detail: error.Code)
    }
);
```

---

## Realistic Chain Example

```csharp
public async Task<Result<OrderConfirmation>> PlaceOrder(PlaceOrderRequest request)
{
    return await ValidateRequest(request)
        .Bind(req => GetCustomerAsync(req.CustomerId))
        .Bind(customer => CreateOrderAsync(customer, request.Items))
        .Bind(order => ChargePaymentAsync(order))
        .Bind(order => Task.FromResult(
            ResultFactory.Success(new OrderConfirmation(order.Id, order.Total))));
}
```

If `ValidateRequest` returns a `ValidationError`, none of the subsequent steps execute. If `ChargePaymentAsync` fails, the error propagates and `OrderConfirmation` is never created.

---

## Infrastructure Usage

The non-generic `Result` base type allows middleware, pipeline behaviors, and cross-cutting concerns to inspect and transform results without knowing the generic payload type.

### Check status

```csharp
if (response is Result result && result.IsFailure)
{
    _logger.LogWarning("Operation failed");
}
```

### TryGetError (non-generic)

Extracts the error from any `Result` without knowing its generic type. Returns `false` and assigns `null` for successes:

```csharp
if (response is Result result &&
    result.TryGetError(out var error))
{
    logger.LogWarning("Failure: {Code}", error.Code);
}
```

### MapError (non-generic)

Transforms the error of any `Result` without knowing its generic type. Successes pass through unchanged. The concrete `Result<T>` type is preserved at runtime:

```csharp
if (response is Result result)
{
    response = result.MapError(error =>
        new WrappedError($"service.{error.Code}"));
}
```

### GetHttpStatusCode

Returns the HTTP status code for any `Result`. For successes, returns the provided `successStatusCode` (defaults to `200`). For failures, returns the HTTP error's `HttpStatusCode`. Passing a local failure throws `InvalidOperationException`.

```csharp
if (response is Result result)
{
    var statusCode = result.GetHttpStatusCode();            // 200 on success, error code on failure
    var statusCode = result.GetHttpStatusCode(201);         // 201 on success (e.g. for created)
}
```

These extensions operate on the base `Result` type and are intended strictly for failure-side infrastructure. They do not expose the success value.

---

## Union Structure

`Result<T>` is a binary union. `Success<T>` and `Failure<T>` are both sealed. The `IsSuccess` and `IsFailure` properties are available but `Match` / `Bind` are the primary consumption patterns.

Introducing additional union states (e.g. `PartialSuccess<T>`) would require:

- A new sealed subtype of `Result<T>`.
- Updating every `switch` expression over `Result<T>` (the `_ => throw` arm in `Match`, `Bind`, `Ensure`, `MapError`, `Tap`).
- Updating the JSON converter if serialization is used.

This is by design — the sealed structure makes the union exhaustive and any extension is a deliberate, auditable change.

# FadiPhor.Result.Serialization.Json

`System.Text.Json` serialization for `Result<T>` with polymorphic `Error` support, plus a JSON envelope transport layer for request/response protocols.

---

## Project Structure

```
FadiPhor.Result.Serialization.Json
├── Converters/          Result<T> JSON converters
├── Errors/              Polymorphic Error resolution
├── Configuration/       JsonSerializerOptions setup, FadiPhorJsonOptions, DI extensions
└── Transport/           JsonEnvelope, IJsonEnvelopeSerializer, request type registry
```

| Namespace | Purpose |
|---|---|
| `FadiPhor.Result.Serialization.Json` | DI entry points (`AddResultSerialization`, `AddFadiPhorResultProtocol`) |
| `FadiPhor.Result.Serialization.Json.Configuration` | `AddResultSerialization`, `FadiPhorJsonOptions` |
| `FadiPhor.Result.Serialization.Json.Errors` | `IErrorPolymorphicResolver` |
| `FadiPhor.Result.Serialization.Json.Transport` | `JsonEnvelope`, `IJsonEnvelopeSerializer` |

---

## Registration

### Standalone (no DI)

```csharp
using FadiPhor.Result.Serialization.Json.Configuration;

var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
};

// No custom errors — core types (ValidationError) are registered automatically.
options.AddResultSerialization();

// With custom error types:
options.AddResultSerialization(new MyErrorResolver());

// Multiple resolvers:
options.AddResultSerialization(new DomainErrorResolver(), new AuthErrorResolver());
```

If a `TypeInfoResolver` is already set on the options, `AddResultSerialization` preserves it and combines both.

### DI registration (serialization only)

For applications using DI that need `Result<T>` serialization **without** the full transport protocol (no envelope, no request registry). Ideal for Minimal APIs, Blazor, MAUI, or any app that serializes `Result<T>` over HTTP, SignalR, or other transports directly:

```csharp
using FadiPhor.Result.Serialization.Json;

// Built-in error types only (ValidationError, NotFoundError, etc.)
services.AddResultSerialization();

// With custom error resolver auto-discovery from assemblies:
services.AddResultSerialization(
    assemblies: [typeof(MyErrorResolver).Assembly]);
```

This registers:

- **`FadiPhorJsonOptions`** — protocol-owned `JsonSerializerOptions` with Result converters and error polymorphism (does not collide with the consumer's own `JsonSerializerOptions`).
- **Error polymorphic resolvers** — auto-discovers `IErrorPolymorphicResolver` implementations from the scanned assemblies (if provided).

Resolve `FadiPhorJsonOptions` from DI whenever you need to serialize or deserialize `Result<T>`:

```csharp
var options = provider.GetRequiredService<FadiPhorJsonOptions>().SerializerOptions;
var json = JsonSerializer.Serialize(result, options);
```

### DI-based protocol registration

For applications using the full transport protocol (envelope serialization, request type scanning, and polymorphic error resolution):

```csharp
using FadiPhor.Result.Serialization.Json;

services.AddFadiPhorResultProtocol(
    assemblies: modules.SelectMany(m => m.ContractAssemblies),
    requestMarkerType: typeof(IRequest<>));
```

This single call registers:

- **`FadiPhorJsonOptions`** — protocol-owned `JsonSerializerOptions` with Result converters and error polymorphism (does not collide with the consumer's own `JsonSerializerOptions`).
- **`IJsonEnvelopeSerializer`** — symmetric `Serialize` / `Deserialize` for `JsonEnvelope` payloads.
- **Request type registry** — scans assemblies for types implementing the consumer-provided marker interface.
- **Error polymorphic resolvers** — auto-discovers `IErrorPolymorphicResolver` implementations from the scanned assemblies.

The `requestMarkerType` can be any interface — generic (e.g. `typeof(IRequest<>)`) or non-generic (e.g. `typeof(IRequest)`). The library does not depend on MediatR or any specific framework.

---

## JSON Contract

### Success

```json
{
  "kind": "Success",
  "value": { "id": 1, "name": "Alice" }
}
```

Property order is fixed: `kind` first, then `value`.

### Failure (plain error)

```json
{
  "kind": "Failure",
  "error": {
    "code": "not_found",
    "message": "User 42 was not found.",
    "httpStatusCode": 404
  }
}
```

Property order: `kind` first, then `error`. The stable `code` identifies the concrete HTTP error.

### Failure (ValidationError)

```json
{
  "kind": "Failure",
  "error": {
    "code": "validation.failed",
    "message": "Validation failed.",
    "httpStatusCode": 422,
    "issues": [
      {
        "identifier": "Email",
        "message": "Email is required",
        "code": "required",
        "severity": 0
      },
      {
        "identifier": "Age",
        "message": "Must be 18 or older",
        "code": "minimum_age",
        "severity": 0
      }
    ]
  }
}
```

`ValidationError` is registered automatically. No resolver needed.

### Success with Unit

```json
{
  "kind": "Success",
  "value": {}
}
```

---

## Polymorphic Error Resolution

The `code` property selects a registered `HttpError` subtype. Renaming a CLR type preserves the wire contract when its code is unchanged. Register each type and code exactly once. Unknown codes, local errors and contradictory HTTP statuses fail serialization or deserialization with `JsonException`. Duplicate registrations fail at configuration time.

The JSON package automatically registers every built-in HTTP error. For application errors, use a shared constant for both the constructor and resolver.

```csharp
using FadiPhor.Result;
using FadiPhor.Result.Serialization.Json.Errors;
using System.Text.Json.Serialization.Metadata;

public sealed record PlanInUseError()
    : HttpError(PlanInUseError.ErrorCode, 409, "Unassign the plan before deleting it.")
{
    public const string ErrorCode = "plans.in_use";
}

public sealed class MyErrorResolver : IErrorPolymorphicResolver
{
    public IEnumerable<JsonDerivedType> GetDerivedTypes()
    {
        yield return new(typeof(PlanInUseError), PlanInUseError.ErrorCode);
    }
}
```

## Round-Trip Example

```csharp
var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
}.AddResultSerialization(new MyErrorResolver());

// Serialize
Result<int> result = ResultFactory.Success(42);
var json = JsonSerializer.Serialize(result, options);
// {"kind":"Success","value":42}

// Deserialize
var deserialized = JsonSerializer.Deserialize<Result<int>>(json, options);
// deserialized is Success<int> { Value = 42 }

// Failure round-trip
Result<int> failure = new NotFoundError("item/7 was not found");
var failureJson = JsonSerializer.Serialize(failure, options);
// {"kind":"Failure","error":{"code":"not_found","message":"item/7 was not found","httpStatusCode":404}}

var restored = JsonSerializer.Deserialize<Result<int>>(failureJson, options);
// restored is Failure<int> { Error = NotFoundError { Message = "item/7 was not found" } }
```

---

## Envelope Transport

The transport layer provides symmetric serialization of request objects into `JsonEnvelope` payloads for JSON RPC-style protocols.

### JsonEnvelope

```json
{
  "type": "MyApp.Contracts.CreateUserRequest",
  "body": { "name": "Alice" }
}
```

The `type` property uses the full CLR type name (`Type.FullName`) to ensure uniqueness across namespaces.

### IJsonEnvelopeSerializer

Resolve from DI after calling `AddFadiPhorResultProtocol`:

```csharp
using FadiPhor.Result.Serialization.Json.Transport;

// Client — wrap a request into an envelope
JsonEnvelope envelope = serializer.Serialize(new CreateUserRequest("Alice"));

// Server — unwrap an envelope into the concrete request type
object request = serializer.Deserialize(envelope);
```

### FadiPhorJsonOptions

Access the protocol-owned `JsonSerializerOptions` for manual JSON handling:

```csharp
using FadiPhor.Result.Serialization.Json.Configuration;

var options = provider.GetRequiredService<FadiPhorJsonOptions>().SerializerOptions;
var json = JsonSerializer.Serialize(myObject, options);
```

The library registers its own `JsonSerializerOptions` instance wrapped in `FadiPhorJsonOptions`, so it never collides with options the consumer may register independently.

---

## Structural Notes

- The JSON shape reflects the current binary union (`Success` / `Failure`). If new union states are added to the core, the converter must be updated to handle them.
- Changes to property names (`kind`, `value`, `error`, `code`, `httpStatusCode`) or structure are contract-breaking.
- Deserialization is strict: missing `kind`, unknown `kind` values, or missing `value`/`error` properties throw `JsonException`.

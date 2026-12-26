# FadiPhor.Result
[![Build](https://github.com/fadiksho/FadiPhor.Result/actions/workflows/ci.yml/badge.svg)](https://github.com/fadiksho/FadiPhor.Result/actions/workflows/ci.yml)
[![Publish](https://github.com/fadiksho/FadiPhor.Result/actions/workflows/publish.yml/badge.svg)](https://github.com/fadiksho/FadiPhor.Result/actions/workflows/publish.yml)
[![NuGet](https://img.shields.io/nuget/v/FadiPhor.Result.svg)](https://www.nuget.org/packages/FadiPhor.Result)

This repository contains two packages:

| Package | Purpose |
|---|---|
| [`FadiPhor.Result`](src/FadiPhor.Result/README.md) | Core `Result<T>` type — union of `Success<T>` and `Failure<T>`, composition operators, validation types. No infrastructure dependencies. |
| [`FadiPhor.Result.Serialization.Json`](src/FadiPhor.Result.Serialization.Json/README.md) | `System.Text.Json` converters for `Result<T>` with polymorphic `Error` serialization, plus JSON envelope transport protocol with DI registration. Depends on the core package. |

Both packages share the same semantic version, driven by Git tags.

---

## Error contracts in 0.1.0-preview

Use `Error` for local failures and `HttpError` for failures returned by HTTP endpoints.
Give each type a fixed code and a display-safe message. Register custom HTTP errors with the JSON package using that code.

```csharp
public sealed record AccountDisabledError()
    : HttpError("accounts.disabled", 403, "Sign-in is disabled for this account.");

public Result<User> GetUser(int id)
{
    var user = repository.Find(id);
    if (user is null) return new NotFoundError("User not found.");
    if (!user.IsActive) return new AccountDisabledError();
    return user;
}
```

At the HTTP boundary, serialize the typed result using the configured JSON options and set the response status from `result.GetHttpStatusCode()`.

### Upgrading from 0.0.x

- Use `ForbiddenError` for permission denial and `UnauthenticatedError` for missing authentication.
- Replace `ValidationFailure` with `ValidationError`. Issues now have a machine-readable rule code.
- Replace public `UnexpectedError` responses with `InternalServerError()`. Log the exception privately.
- Update both ends of the protocol together. The discriminator is now `error.code` and every serialized error requires a matching `httpStatusCode`. Local failures stay in process.

## Dependency Direction

```
FadiPhor.Result                       (core — no serialization dependency)
    ▲
    │
FadiPhor.Result.Serialization.Json    (infrastructure adapter)
```

The core package is transport-agnostic. Serialization depends on core, never the reverse.

---

## Union Structure

`Result<T>` is currently a binary union: `Success<T>` or `Failure<T>`. Both are sealed.

The design allows introducing additional union states (e.g. `PartialSuccess<T>`) if needed. Adding a new state requires changes to:

- The core model and all `switch` expressions over `Result<T>`.
- Any infrastructure that depends on the union shape, including the JSON converter.

---

## License

MIT

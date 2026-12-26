namespace FadiPhor.Result;

/// <summary>HTTP 409. The request conflicts with the current state of the resource.</summary>
public sealed record ConflictError : HttpError
{
  /// <summary>Creates a 409 response with an optional display message.</summary>
  public ConflictError(string? message = null)
    : base(FadiPhorErrorCodes.Conflict, 409, message ?? "The request conflicts with the current state of the resource.")
  { }
}

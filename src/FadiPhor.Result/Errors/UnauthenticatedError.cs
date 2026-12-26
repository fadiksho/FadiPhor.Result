namespace FadiPhor.Result;

/// <summary>HTTP 401. Authentication is required.</summary>
public sealed record UnauthenticatedError : HttpError
{
  /// <summary>Creates a 401 response with an optional display message.</summary>
  public UnauthenticatedError(string? message = null)
    : base(FadiPhorErrorCodes.Unauthenticated, 401, message ?? "Authentication is required.")
  { }
}

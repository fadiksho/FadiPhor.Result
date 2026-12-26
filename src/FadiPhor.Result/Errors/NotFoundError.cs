namespace FadiPhor.Result;

/// <summary>HTTP 404. The requested resource was not found.</summary>
public sealed record NotFoundError : HttpError
{
  /// <summary>Creates a 404 response with an optional display message.</summary>
  public NotFoundError(string? message = null)
    : base(FadiPhorErrorCodes.NotFound, 404, message ?? "The requested resource was not found.")
  { }
}

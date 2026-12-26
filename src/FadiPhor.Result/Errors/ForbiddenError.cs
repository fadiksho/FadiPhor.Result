namespace FadiPhor.Result;

/// <summary>HTTP 403. You do not have permission to perform this action.</summary>
public sealed record ForbiddenError : HttpError
{
  /// <summary>Creates a 403 response with an optional display message.</summary>
  public ForbiddenError(string? message = null)
    : base(FadiPhorErrorCodes.Forbidden, 403, message ?? "You do not have permission to perform this action.")
  { }
}

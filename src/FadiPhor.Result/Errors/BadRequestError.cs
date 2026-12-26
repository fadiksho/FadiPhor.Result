namespace FadiPhor.Result;

/// <summary>HTTP 400. The request is malformed.</summary>
public sealed record BadRequestError : HttpError
{
  /// <summary>Creates a 400 response with an optional display message.</summary>
  public BadRequestError(string? message = null)
    : base(FadiPhorErrorCodes.BadRequest, 400, message ?? "The request is malformed.")
  { }
}

namespace FadiPhor.Result;

/// <summary>HTTP 500. The server could not complete the request.</summary>
public sealed record InternalServerError : HttpError
{
  /// <summary>Creates a 500 response without exposing server diagnostics.</summary>
  public InternalServerError()
    : base(FadiPhorErrorCodes.InternalServer, 500, "The server could not complete the request.")
  { }
}

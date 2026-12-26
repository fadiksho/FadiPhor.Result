namespace FadiPhor.Result;

/// <summary>HTTP 413. The request body is too large.</summary>
public sealed record PayloadTooLargeError : HttpError
{
  /// <summary>Creates a 413 response with an optional display message.</summary>
  public PayloadTooLargeError(string? message = null)
    : base(FadiPhorErrorCodes.PayloadTooLarge, 413, message ?? "The request body is too large.")
  { }
}

namespace FadiPhor.Result;

/// <summary>HTTP 503. The service is temporarily unavailable. Please try again later.</summary>
public sealed record ServiceUnavailableError : HttpError
{
  /// <summary>Creates a 503 response with an optional display message.</summary>
  public ServiceUnavailableError(string? message = null)
    : base(FadiPhorErrorCodes.ServiceUnavailable, 503, message ?? "The service is temporarily unavailable. Please try again later.")
  { }
}

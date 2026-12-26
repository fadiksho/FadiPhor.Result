namespace FadiPhor.Result;

/// <summary>HTTP 415. The request content type or encoding is unsupported.</summary>
public sealed record UnsupportedMediaTypeError : HttpError
{
  /// <summary>Creates a 415 response with an optional display message.</summary>
  public UnsupportedMediaTypeError(string? message = null)
    : base(FadiPhorErrorCodes.UnsupportedMediaType, 415, message ?? "The request content type or encoding is unsupported.")
  { }
}

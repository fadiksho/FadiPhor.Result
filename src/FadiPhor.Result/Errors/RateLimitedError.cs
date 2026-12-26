namespace FadiPhor.Result;

/// <summary>HTTP 429. Too many requests. Please try again later.</summary>
public sealed record RateLimitedError : HttpError
{
  /// <summary>Creates a 429 response with an optional display message.</summary>
  public RateLimitedError(int? retryAfterSeconds = null, string? message = null)
    : base(FadiPhorErrorCodes.RateLimited, 429, message ?? "Too many requests. Please try again later.")
  {
    if (retryAfterSeconds < 0)
      throw new ArgumentOutOfRangeException(nameof(retryAfterSeconds));
    RetryAfterSeconds = retryAfterSeconds;
  }

  /// <summary>Seconds to wait, when the limiter provides a retry interval.</summary>
  public int? RetryAfterSeconds { get; }
}

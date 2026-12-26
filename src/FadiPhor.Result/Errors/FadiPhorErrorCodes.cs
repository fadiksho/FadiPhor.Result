namespace FadiPhor.Result;

/// <summary>Stable identifiers for built-in HTTP errors.</summary>
public static class FadiPhorErrorCodes
{
  /// <summary>Code for <see cref="BadRequestError"/>.</summary>
  public const string BadRequest = "bad_request";

  /// <summary>Code for <see cref="UnauthenticatedError"/>.</summary>
  public const string Unauthenticated = "unauthenticated";

  /// <summary>Code for <see cref="ForbiddenError"/>.</summary>
  public const string Forbidden = "forbidden";

  /// <summary>Code for <see cref="NotFoundError"/>.</summary>
  public const string NotFound = "not_found";

  /// <summary>Code for <see cref="ConflictError"/>.</summary>
  public const string Conflict = "conflict";

  /// <summary>Code for <see cref="PayloadTooLargeError"/>.</summary>
  public const string PayloadTooLarge = "payload_too_large";

  /// <summary>Code for <see cref="UnsupportedMediaTypeError"/>.</summary>
  public const string UnsupportedMediaType = "unsupported_media_type";

  /// <summary>Code for <see cref="ValidationError"/>.</summary>
  public const string ValidationFailed = "validation.failed";

  /// <summary>Code for <see cref="RateLimitedError"/>.</summary>
  public const string RateLimited = "rate_limited";

  /// <summary>Code for <see cref="InternalServerError"/>.</summary>
  public const string InternalServer = "internal_server";

  /// <summary>Code for <see cref="ServiceUnavailableError"/>.</summary>
  public const string ServiceUnavailable = "service_unavailable";
}

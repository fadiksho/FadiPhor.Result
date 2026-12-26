namespace FadiPhor.Result;

/// <summary>A failure with a stable machine-readable code and a display-safe message.</summary>
public abstract record Error
{
  /// <summary>Initializes an error. Keep diagnostic details in logs.</summary>
  protected Error(string code, string message)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(code);
    ArgumentException.ThrowIfNullOrWhiteSpace(message);
    Code = code;
    Message = message;
  }

  /// <summary>Stable identity used for programmatic handling and JSON dispatch.</summary>
  public string Code { get; }

  /// <summary>Human-readable explanation suitable for the caller.</summary>
  public string Message { get; }
}

/// <summary>An error that can be returned by an HTTP endpoint.</summary>
public abstract record HttpError : Error
{
  /// <summary>Initializes an HTTP failure with a status between 400 and 599.</summary>
  protected HttpError(string code, int httpStatusCode, string message) : base(code, message)
  {
    ArgumentOutOfRangeException.ThrowIfLessThan(httpStatusCode, 400);
    ArgumentOutOfRangeException.ThrowIfGreaterThan(httpStatusCode, 599);
    HttpStatusCode = httpStatusCode;
  }

  /// <summary>HTTP response status for this error.</summary>
  public int HttpStatusCode { get; }
}

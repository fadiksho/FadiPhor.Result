namespace FadiPhor.Result;

/// <summary>HTTP 422. One or more validation issues in a well-formed request.</summary>
public sealed record ValidationError : HttpError
{
  /// <summary>Captures a snapshot of the validation issues.</summary>
  public ValidationError(IReadOnlyCollection<ValidationIssue> issues)
    : base(FadiPhorErrorCodes.ValidationFailed, 422, "Validation failed.")
  {
    ArgumentNullException.ThrowIfNull(issues);
    if (issues.Count == 0 || issues.Any(issue => issue is null))
      throw new ArgumentException("Supply at least one issue and no null entries.", nameof(issues));
    Issues = Array.AsReadOnly(issues.ToArray());
  }

  /// <summary>The issues that prevented the operation.</summary>
  public IReadOnlyCollection<ValidationIssue> Issues { get; }
}

/// <summary>A field or object validation issue.</summary>
/// <param name="Identifier">Field path, or an empty string for an object-level issue.</param>
/// <param name="Message">Display-safe explanation of the issue.</param>
/// <param name="Severity">Importance of the issue.</param>
/// <param name="Code">Stable rule identifier for clients.</param>
public sealed record ValidationIssue(
  string Identifier,
  string Message,
  ValidationSeverity Severity = ValidationSeverity.Error,
  string Code = "invalid")
{
  /// <summary>The field path or an empty string for an object-level issue.</summary>
  public string Identifier { get; } = Identifier ?? throw new ArgumentNullException(nameof(Identifier));

  /// <summary>Display-safe validation message.</summary>
  public string Message { get; } = !string.IsNullOrWhiteSpace(Message) ? Message
    : throw new ArgumentException("A validation message is required.", nameof(Message));

  /// <summary>Stable identifier for the failed rule.</summary>
  public string Code { get; } = !string.IsNullOrWhiteSpace(Code) ? Code
    : throw new ArgumentException("A validation code is required.", nameof(Code));
}

/// <summary>
/// Defines the severity level of a validation issue.
/// </summary>
/// <remarks>
/// <para>Validation severity indicates the impact level of a validation issue:</para>
/// <list type="bullet">
/// <item><see cref="Error"/> - Critical validation failure that prevents operation completion</item>
/// <item><see cref="Warning"/> - Non-critical issue that should be reviewed but doesn't block execution</item>
/// <item><see cref="Info"/> - Informational message for guidance or suggestions</item>
/// </list>
/// </remarks>
public enum ValidationSeverity
{
  /// <summary>
  /// Critical validation error that prevents operation completion.
  /// </summary>
  Error = 0,

  /// <summary>
  /// Warning that should be reviewed but doesn't block execution.
  /// </summary>
  Warning = 1,

  /// <summary>
  /// Informational message for guidance or suggestions.
  /// </summary>
  Info = 2
}

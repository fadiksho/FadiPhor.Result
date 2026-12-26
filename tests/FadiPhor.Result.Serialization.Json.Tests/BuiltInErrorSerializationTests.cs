using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using FadiPhor.Result.Serialization.Json.Configuration;
using FadiPhor.Result.Serialization.Json.Errors;

namespace FadiPhor.Result.Serialization.Json.Tests;

public class BuiltInErrorSerializationTests
{
  public static TheoryData<HttpError, string, int> Cases => new()
  {
    { new BadRequestError(), "bad_request", 400 },
    { new UnauthenticatedError(), "unauthenticated", 401 },
    { new ForbiddenError(), "forbidden", 403 },
    { new NotFoundError(), "not_found", 404 },
    { new ConflictError(), "conflict", 409 },
    { new PayloadTooLargeError(), "payload_too_large", 413 },
    { new UnsupportedMediaTypeError(), "unsupported_media_type", 415 },
    { new ValidationError([new ValidationIssue("Name", "Required", Code: "required")]), "validation.failed", 422 },
    { new RateLimitedError(15), "rate_limited", 429 },
    { new InternalServerError(), "internal_server", 500 },
    { new ServiceUnavailableError(), "service_unavailable", 503 },
  };

  [Theory]
  [MemberData(nameof(Cases))]
  public void HttpErrorsRoundTripWithOneStableDiscriminator(HttpError error, string code, int status)
  {
    foreach (var options in new[] { new JsonSerializerOptions(), new JsonSerializerOptions(JsonSerializerDefaults.Web) })
    {
      options.TypeInfoResolver = new DefaultJsonTypeInfoResolver();
      options.AddResultSerialization();
      Result<int> original = error;
      var json = JsonSerializer.Serialize(original, options);
      using var document = JsonDocument.Parse(json);
      var body = document.RootElement.GetProperty("error");
      Assert.False(body.TryGetProperty("$type", out _));
      Assert.Single(body.EnumerateObject(), p => p.NameEquals("code"));
      Assert.Equal(code, body.GetProperty("code").GetString());
      Assert.Equal(status, body.GetProperty("httpStatusCode").GetInt32());
      var result = JsonSerializer.Deserialize<Result<int>>(json, options);
      var restored = Assert.IsType<Failure<int>>(result).Error;
      Assert.Equal(error.GetType(), restored.GetType());
      Assert.Equal(code, restored.Code);
      Assert.Equal(error.Message, restored.Message);
      Assert.Equal(status, result!.GetHttpStatusCode());
      if (restored is RateLimitedError limited) Assert.Equal(15, limited.RetryAfterSeconds);
      if (restored is ValidationError invalid) Assert.Equal("required", Assert.Single(invalid.Issues).Code);
    }
  }

  [Fact]
  public void HttpErrorBaseUsesTheSameContract()
  {
    var options = new JsonSerializerOptions().AddResultSerialization();
    HttpError error = new ForbiddenError();
    var json = JsonSerializer.Serialize(error, options);
    Assert.Equal(error, JsonSerializer.Deserialize<HttpError>(json, options));
  }

  [Fact]
  public void CustomMessageSurvivesRoundTrip()
  {
    var options = new JsonSerializerOptions().AddResultSerialization();
    Result<int> original = new NotFoundError("Role not found.");
    var json = JsonSerializer.Serialize(original, options);
    var result = JsonSerializer.Deserialize<Result<int>>(json, options);
    Assert.Equal("Role not found.", Assert.IsType<Failure<int>>(result).Error.Message);
  }

  [Theory]
  [InlineData("""{"code":"unknown","httpStatusCode":500}""")]
  [InlineData("""{"code":"forbidden","httpStatusCode":401}""")]
  [InlineData("""{"code":"not_found","code":"forbidden","httpStatusCode":403}""")]
  [InlineData("""{"code":"validation.failed","httpStatusCode":422,"issues":[]}""")]
  [InlineData("""{"code":"rate_limited","httpStatusCode":429,"retryAfterSeconds":-1}""")]
  public void RejectsUnknownOrInconsistentErrors(string payload)
  {
    var options = new JsonSerializerOptions(JsonSerializerDefaults.Web).AddResultSerialization();
    Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Error>(payload, options));
  }

  private sealed record LocalError() : Error("local.error", "Local failure.");
  private sealed class DuplicateResolver : IErrorPolymorphicResolver
  {
    public IEnumerable<JsonDerivedType> GetDerivedTypes() => [new(typeof(ForbiddenError), "forbidden")];
  }

  [Fact]
  public void RejectsLocalErrorsAndDuplicateRegistration()
  {
    Result<int> local = new LocalError();
    var options = new JsonSerializerOptions().AddResultSerialization();
    Assert.Throws<JsonException>(() => JsonSerializer.Serialize(local, options));
    Assert.Throws<InvalidOperationException>(() => new JsonSerializerOptions().AddResultSerialization(new DuplicateResolver()));
  }
}

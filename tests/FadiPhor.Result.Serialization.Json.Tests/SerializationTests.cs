using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using FadiPhor.Result.Serialization.Json.Configuration;
using FadiPhor.Result.Serialization.Json.Errors;

namespace FadiPhor.Result.Serialization.Json.Tests;

public class SerializationTests
{
  private record TestError() : HttpError("test.failed", 500, "Validation failed");
  private record FieldError(string[] Fields) : HttpError("test.fields", 422, "Validation failed");

  // Test data class for complex object serialization
  private record User(int Id, string Name);

  // Test resolver for polymorphic error serialization
  private class TestErrorResolver : IErrorPolymorphicResolver
  {
    public IEnumerable<JsonDerivedType> GetDerivedTypes()
    {
      yield return new JsonDerivedType(typeof(TestError), "test.failed");
      yield return new JsonDerivedType(typeof(FieldError), "test.fields");
    }
  }

  private static JsonSerializerOptions CreateOptions()
  {
    var options = new JsonSerializerOptions
    {
      PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
      WriteIndented = false
    };

    return options.AddResultSerialization(new TestErrorResolver());
  }

  [Fact]
  public void RoundTrip_Success_ShouldPreserveValue()
  {
    // Arrange
    var original = ResultFactory.Success("Hello, World!");
    var options = CreateOptions();

    // Act
    var json = JsonSerializer.Serialize(original, options);
    var deserialized = JsonSerializer.Deserialize<Result<string>>(json, options);

    // Assert - verify JSON structure
    Assert.Contains("\"kind\":\"Success\"", json);
    Assert.Contains("\"value\":\"Hello, World!\"", json);

    // Assert - verify deserialization
    Assert.NotNull(deserialized);
    Assert.IsType<Success<string>>(deserialized);
    Assert.Equal("Hello, World!", ((Success<string>)deserialized).Value);
  }

  [Fact]
  public void RoundTrip_Failure_ShouldPreserveError()
  {
    // Arrange
    var error = new TestError();
    var original = ResultFactory.Failure<string>(error);
    var options = CreateOptions();

    // Act
    var json = JsonSerializer.Serialize(original, options);
    var deserialized = JsonSerializer.Deserialize<Result<string>>(json, options);

    // Assert - verify JSON structure
    Assert.Contains("\"kind\":\"Failure\"", json);
    Assert.Contains("\"error\":", json);
    Assert.Contains("\"code\":\"test.failed\"", json);

    // Assert - verify deserialization
    Assert.NotNull(deserialized);
    Assert.IsType<Failure<string>>(deserialized);
    var failure = (Failure<string>)deserialized;
    Assert.Equal("test.failed", failure.Error.Code);
    Assert.Equal("Validation failed", failure.Error.Message);
  }

  [Fact]
  public void Serialize_PolymorphicError_ShouldIncludeTypeDiscriminator()
  {
    // Arrange
    var error = new FieldError(["email", "password"]);
    var result = ResultFactory.Failure<int>(error);
    var options = CreateOptions();

    // Act
    var json = JsonSerializer.Serialize(result, options);

    // Assert
    Assert.Contains("\"code\":\"test.fields\"", json);
    Assert.Contains("\"fields\":[\"email\",\"password\"]", json);
  }

  [Fact]
  public void Deserialize_PolymorphicError_ShouldRestoreCorrectType()
  {
    // Arrange
    var json = "{\"kind\":\"Failure\",\"error\":{\"code\":\"test.fields\",\"httpStatusCode\":422,\"message\":\"Validation failed\",\"fields\":[\"email\",\"password\"]}}";
    var options = CreateOptions();

    // Act
    var result = JsonSerializer.Deserialize<Result<int>>(json, options);

    // Assert
    Assert.NotNull(result);
    Assert.IsType<Failure<int>>(result);
    var failure = (Failure<int>)result;
    Assert.IsType<FieldError>(failure.Error);
    var validationError = (FieldError)failure.Error;
    Assert.Equal(["email", "password"], validationError.Fields);
  }

  [Fact]
  public void Deserialize_MissingKind_ShouldThrow()
  {
    // Arrange
    var json = "{\"value\":42}";
    var options = CreateOptions();

    // Act & Assert
    Assert.Throws<JsonException>(() =>
      JsonSerializer.Deserialize<Result<int>>(json, options));
  }

  [Fact]
  public void Deserialize_UnknownKind_ShouldThrow()
  {
    // Arrange
    var json = "{\"kind\":\"Unknown\",\"value\":42}";
    var options = CreateOptions();

    // Act & Assert
    Assert.Throws<JsonException>(() =>
      JsonSerializer.Deserialize<Result<int>>(json, options));
  }

  [Fact]
  public void Deserialize_SuccessWithoutValue_ShouldThrow()
  {
    // Arrange
    var json = "{\"kind\":\"Success\"}";
    var options = CreateOptions();

    // Act & Assert
    Assert.Throws<JsonException>(() =>
      JsonSerializer.Deserialize<Result<int>>(json, options));
  }

  [Fact]
  public void Deserialize_FailureWithoutError_ShouldThrow()
  {
    // Arrange
    var json = "{\"kind\":\"Failure\"}";
    var options = CreateOptions();

    // Act & Assert
    Assert.Throws<JsonException>(() =>
      JsonSerializer.Deserialize<Result<int>>(json, options));
  }

  [Fact]
  public void Serialize_ComplexObject_Success()
  {
    // Arrange
    var user = new User(123, "John Doe");
    var result = ResultFactory.Success(user);
    var options = CreateOptions();

    // Act
    var json = JsonSerializer.Serialize(result, options);
    var deserialized = JsonSerializer.Deserialize<Result<User>>(json, options);

    // Assert
    Assert.Contains("\"kind\":\"Success\"", json);
    Assert.Contains("\"id\":123", json);
    Assert.Contains("\"name\":\"John Doe\"", json);

    Assert.NotNull(deserialized);
    Assert.IsType<Success<User>>(deserialized);
    var success = (Success<User>)deserialized;
    Assert.Equal(123, success.Value.Id);
    Assert.Equal("John Doe", success.Value.Name);
  }

  [Fact]
  public void RoundTrip_ResultWithUnit_ShouldPreserve()
  {
    // Arrange
    var original = ResultFactory.Success(Unit.Value);
    var options = CreateOptions();

    // Act
    var json = JsonSerializer.Serialize(original, options);
    var deserialized = JsonSerializer.Deserialize<Result<Unit>>(json, options);

    // Assert - verify JSON structure
    Assert.Contains("\"kind\":\"Success\"", json);
    Assert.Contains("\"value\":{}", json);

    // Assert - verify deserialization
    Assert.NotNull(deserialized);
    Assert.IsType<Success<Unit>>(deserialized);
  }

  [Fact]
  public void AddResultSerialization_PreservesExistingTypeInfoResolver()
  {
    // Arrange
    var options = new JsonSerializerOptions
    {
      PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
      TypeInfoResolver = new DefaultJsonTypeInfoResolver() // Pre-existing resolver
    };
    var existingResolver = options.TypeInfoResolver;

    // Act
    options.AddResultSerialization(new TestErrorResolver());

    // Assert
    Assert.NotNull(options.TypeInfoResolver);
    Assert.NotSame(existingResolver, options.TypeInfoResolver); // Should be combined, not replaced

    // Verify serialization still works
    var result = ResultFactory.Success(42);
    var json = JsonSerializer.Serialize(result, options);
    Assert.Contains("\"kind\":\"Success\"", json);
    Assert.Contains("\"value\":42", json);

    var deserialized = JsonSerializer.Deserialize<Result<int>>(json, options);
    Assert.NotNull(deserialized);
    Assert.IsType<Success<int>>(deserialized);
    Assert.Equal(42, ((Success<int>)deserialized).Value);
  }

  [Fact]
  public void Serialize_RuntimeType_ShouldUseResultConverter()
  {
    // Arrange
    var result = ResultFactory.Success(42);
    var options = CreateOptions();

    object runtime = result;

    // Act
    var json = JsonSerializer.Serialize(runtime, runtime.GetType(), options);

    // Assert
    Assert.Contains("\"kind\":\"Success\"", json);
  }

  [Fact]
  public void AddResultSerialization_WorksWithNullTypeInfoResolver()
  {
    // Arrange
    var options = new JsonSerializerOptions
    {
      PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
      TypeInfoResolver = null // No pre-existing resolver
    };

    // Act
    options.AddResultSerialization(new TestErrorResolver());

    // Assert
    Assert.NotNull(options.TypeInfoResolver);

    // Verify serialization works
    var result = ResultFactory.Success(42);
    var json = JsonSerializer.Serialize(result, options);
    Assert.Contains("\"kind\":\"Success\"", json);
    Assert.Contains("\"value\":42", json);

    var deserialized = JsonSerializer.Deserialize<Result<int>>(json, options);
    Assert.NotNull(deserialized);
    Assert.IsType<Success<int>>(deserialized);
    Assert.Equal(42, ((Success<int>)deserialized).Value);
  }
}

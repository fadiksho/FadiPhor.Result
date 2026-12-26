namespace FadiPhor.Result.Tests;

public class ForbiddenErrorTests
{
  [Fact]
  public void ForbiddenError_ShouldInheritFromError()
  {
    // Act
    var error = new ForbiddenError();

    // Assert
    Assert.IsAssignableFrom<Error>(error);
  }

  [Fact]
  public void ForbiddenError_ShouldHaveFixedCode()
  {
    // Act
    var error = new ForbiddenError();

    // Assert
    Assert.Equal("forbidden", error.Code);
  }

  [Fact]
  public void ForbiddenError_ShouldHaveDefaultMessage()
  {
    // Act
    var error = new ForbiddenError();

    // Assert
    Assert.Equal("You do not have permission to perform this action.", error.Message);
  }

  [Fact]
  public void ForbiddenError_WithCustomMessage_ShouldOverrideDefault()
  {
    // Act
    var error = new ForbiddenError("Admin role required.");

    // Assert
    Assert.Equal("forbidden", error.Code);
    Assert.Equal("Admin role required.", error.Message);
  }

  [Fact]
  public void ForbiddenError_ShouldConvertImplicitlyToResult()
  {
    // Arrange
    var error = new ForbiddenError();

    // Act
    Result<int> result = error;

    // Assert
    Assert.IsType<Failure<int>>(result);
    var failure = (Failure<int>)result;
    Assert.IsType<ForbiddenError>(failure.Error);
  }

  [Fact]
  public void ForbiddenError_ShouldHaveHttpStatusCode403()
  {
    // Act
    var error = new ForbiddenError();

    // Assert
    Assert.Equal(403, error.HttpStatusCode);
  }

  [Fact]
  public void ForbiddenError_InResultMatch_ShouldWork()
  {
    // Arrange
    var error = new ForbiddenError();
    Result<int> result = error;

    // Act
    var output = result.Match(
      onSuccess: value => "Success",
      onFailure: e => $"Error: {e.Code}");

    // Assert
    Assert.Equal("Error: forbidden", output);
  }
}

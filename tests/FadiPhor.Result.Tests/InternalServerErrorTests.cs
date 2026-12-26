namespace FadiPhor.Result.Tests;

public class InternalServerErrorTests
{
  [Fact]
  public void InternalServerError_ShouldInheritFromError()
  {
    // Act
    var error = new InternalServerError();

    // Assert
    Assert.IsAssignableFrom<Error>(error);
  }

  [Fact]
  public void InternalServerError_ShouldHaveFixedCode()
  {
    // Act
    var error = new InternalServerError();

    // Assert
    Assert.Equal("internal_server", error.Code);
  }

  [Fact]
  public void InternalServerError_ShouldHaveDefaultMessage()
  {
    // Act
    var error = new InternalServerError();

    // Assert
    Assert.Equal("The server could not complete the request.", error.Message);
  }

  [Fact]
  public void InternalServerError_ShouldConvertImplicitlyToResult()
  {
    // Arrange
    var error = new InternalServerError();

    // Act
    Result<int> result = error;

    // Assert
    Assert.IsType<Failure<int>>(result);
    var failure = (Failure<int>)result;
    Assert.IsType<InternalServerError>(failure.Error);
  }

  [Fact]
  public void InternalServerError_ShouldHaveHttpStatusCode500()
  {
    // Act
    var error = new InternalServerError();

    // Assert
    Assert.Equal(500, error.HttpStatusCode);
  }

  [Fact]
  public void InternalServerError_InResultMatch_ShouldWork()
  {
    // Arrange
    var error = new InternalServerError();
    Result<int> result = error;

    // Act
    var output = result.Match(
      onSuccess: value => "Success",
      onFailure: e => $"Error: {e.Code}");

    // Assert
    Assert.Equal("Error: internal_server", output);
  }
}

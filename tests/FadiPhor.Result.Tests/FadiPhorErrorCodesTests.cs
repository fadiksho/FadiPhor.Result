namespace FadiPhor.Result.Tests;

public class FadiPhorErrorCodesTests
{
  [Fact]
  public void ValidationFailed_ShouldHaveExpectedValue()
  {
    Assert.Equal("validation.failed", FadiPhorErrorCodes.ValidationFailed);
  }

  [Fact]
  public void NotFound_ShouldHaveExpectedValue()
  {
    Assert.Equal("not_found", FadiPhorErrorCodes.NotFound);
  }

  [Fact]
  public void Unauthenticated_ShouldHaveExpectedValue()
  {
    Assert.Equal("unauthenticated", FadiPhorErrorCodes.Unauthenticated);
  }

  [Fact]
  public void Forbidden_ShouldHaveExpectedValue()
  {
    Assert.Equal("forbidden", FadiPhorErrorCodes.Forbidden);
  }

  [Fact]
  public void Conflict_ShouldHaveExpectedValue()
  {
    Assert.Equal("conflict", FadiPhorErrorCodes.Conflict);
  }

  [Fact]
  public void InternalServer_ShouldHaveExpectedValue()
  {
    Assert.Equal("internal_server", FadiPhorErrorCodes.InternalServer);
  }

  [Fact]
  public void ValidationError_Code_ShouldMatchConstant()
  {
    var error = new ValidationError(new[] { new ValidationIssue("X", "msg") });
    Assert.Equal(FadiPhorErrorCodes.ValidationFailed, error.Code);
  }

  [Fact]
  public void NotFoundError_Code_ShouldMatchConstant()
  {
    Assert.Equal(FadiPhorErrorCodes.NotFound, new NotFoundError().Code);
  }

  [Fact]
  public void UnauthenticatedError_Code_ShouldMatchConstant()
  {
    Assert.Equal(FadiPhorErrorCodes.Unauthenticated, new UnauthenticatedError().Code);
  }

  [Fact]
  public void ForbiddenError_Code_ShouldMatchConstant()
  {
    Assert.Equal(FadiPhorErrorCodes.Forbidden, new ForbiddenError().Code);
  }

  [Fact]
  public void ConflictError_Code_ShouldMatchConstant()
  {
    Assert.Equal(FadiPhorErrorCodes.Conflict, new ConflictError().Code);
  }

  [Fact]
  public void InternalServerError_Code_ShouldMatchConstant()
  {
    Assert.Equal(FadiPhorErrorCodes.InternalServer, new InternalServerError().Code);
  }
}

using System.Text.Json.Serialization.Metadata;

namespace FadiPhor.Result.Serialization.Json.Errors;

internal sealed class DefaultErrorPolymorphicResolver : IErrorPolymorphicResolver
{
  public IEnumerable<JsonDerivedType> GetDerivedTypes()
  {
    yield return new(typeof(BadRequestError), FadiPhorErrorCodes.BadRequest);
    yield return new(typeof(UnauthenticatedError), FadiPhorErrorCodes.Unauthenticated);
    yield return new(typeof(ForbiddenError), FadiPhorErrorCodes.Forbidden);
    yield return new(typeof(NotFoundError), FadiPhorErrorCodes.NotFound);
    yield return new(typeof(ConflictError), FadiPhorErrorCodes.Conflict);
    yield return new(typeof(PayloadTooLargeError), FadiPhorErrorCodes.PayloadTooLarge);
    yield return new(typeof(UnsupportedMediaTypeError), FadiPhorErrorCodes.UnsupportedMediaType);
    yield return new(typeof(ValidationError), FadiPhorErrorCodes.ValidationFailed);
    yield return new(typeof(RateLimitedError), FadiPhorErrorCodes.RateLimited);
    yield return new(typeof(InternalServerError), FadiPhorErrorCodes.InternalServer);
    yield return new(typeof(ServiceUnavailableError), FadiPhorErrorCodes.ServiceUnavailable);
  }
}

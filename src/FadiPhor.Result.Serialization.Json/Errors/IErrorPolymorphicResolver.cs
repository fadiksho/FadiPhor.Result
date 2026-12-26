using System.Text.Json.Serialization.Metadata;

namespace FadiPhor.Result.Serialization.Json.Errors;

/// <summary>
/// Defines a contract for resolving polymorphic derived types of <see cref="Error"/> 
/// during JSON serialization and deserialization.
/// </summary>
/// <remarks>
/// Implement this interface to register custom error types for polymorphic serialization.
/// Core library error types (e.g., ValidationError) are automatically registered.
/// </remarks>
public interface IErrorPolymorphicResolver
{
  /// <summary>
  /// Returns concrete HttpError types paired with their unique Error.Code string discriminators.
  /// </summary>
  /// <returns>A collection of <see cref="JsonDerivedType"/> instances representing derived error types.</returns>
  IEnumerable<JsonDerivedType> GetDerivedTypes();
}

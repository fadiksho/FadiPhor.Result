using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using FadiPhor.Result.Serialization.Json.Converters;
using FadiPhor.Result.Serialization.Json.Errors;

namespace FadiPhor.Result.Serialization.Json.Configuration;

/// <summary>
/// Provides extension methods for configuring System.Text.Json to serialize <see cref="Result{T}"/> types.
/// </summary>
public static class JsonSerializerOptionsExtensions
{
  /// <summary>
  /// Configures the JSON serializer options to support <see cref="Result{T}"/> serialization 
  /// with polymorphic error support.
  /// </summary>
  /// <param name="options">The serializer options to configure.</param>
  /// <param name="resolvers">A collection of custom error type resolvers for polymorphic Error serialization.</param>
  /// <returns>The configured <see cref="JsonSerializerOptions"/> instance for fluent chaining.</returns>
  /// <remarks>
  /// Core library error types (e.g., ValidationError) are automatically registered.
  /// Custom error types require a resolver implementing <see cref="IErrorPolymorphicResolver"/>.
  /// </remarks>
  public static JsonSerializerOptions AddResultSerialization(
    this JsonSerializerOptions options,
    IEnumerable<IErrorPolymorphicResolver> resolvers)
  {
    var types = resolvers.Append(new DefaultErrorPolymorphicResolver())
      .SelectMany(resolver => resolver.GetDerivedTypes());
    options.Converters.Add(new ErrorJsonConverter(types));
    options.Converters.Add(new ResultJsonConverterFactory());

    // Keep the wire identity and status independent of the caller's property naming policy.
    var resolver = options.TypeInfoResolver ?? new DefaultJsonTypeInfoResolver();
    options.TypeInfoResolver = resolver.WithAddedModifier(info =>
    {
      if (!typeof(HttpError).IsAssignableFrom(info.Type))
        return;

      foreach (var property in info.Properties)
      {
        if (property.AttributeProvider is not System.Reflection.PropertyInfo member)
          continue;
        if (member.DeclaringType == typeof(Error) || member.DeclaringType == typeof(HttpError))
          property.Name = JsonNamingPolicy.CamelCase.ConvertName(member.Name);
      }
    });
    return options;
  }

  /// <summary>
  /// Configures the JSON serializer options to support <see cref="Result{T}"/> serialization 
  /// with polymorphic error support.
  /// </summary>
  /// <param name="options">The serializer options to configure.</param>
  /// <param name="resolvers">Custom error type resolvers for polymorphic Error serialization.</param>
  /// <returns>The configured <see cref="JsonSerializerOptions"/> instance for fluent chaining.</returns>
  public static JsonSerializerOptions AddResultSerialization(
    this JsonSerializerOptions options,
    params IErrorPolymorphicResolver[] resolvers)
  {
    return AddResultSerialization(options, (IEnumerable<IErrorPolymorphicResolver>)resolvers);
  }
}

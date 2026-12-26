using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace FadiPhor.Result.Serialization.Json.Converters;

// The public code doubles as the discriminator. Only explicitly registered HTTP types cross the wire.
internal sealed class ErrorJsonConverter : JsonConverter<Error>
{
  private readonly Dictionary<string, Type> _types = new(StringComparer.Ordinal);

  public ErrorJsonConverter(IEnumerable<JsonDerivedType> registrations)
  {
    var seen = new HashSet<Type>();
    foreach (var registration in registrations)
    {
      var type = registration.DerivedType;
      if (type.IsAbstract || !typeof(HttpError).IsAssignableFrom(type) ||
          registration.TypeDiscriminator is not string code || string.IsNullOrWhiteSpace(code))
        throw new InvalidOperationException($"Register a concrete HTTP error with a stable code for {type}.");

      if (!seen.Add(type) || !_types.TryAdd(code, type))
        throw new InvalidOperationException($"Duplicate HTTP error type or code: {type} ({code}).");
    }
  }

  public override bool CanConvert(Type typeToConvert) =>
    typeToConvert == typeof(Error) || typeToConvert == typeof(HttpError);

  public override void Write(Utf8JsonWriter writer, Error value, JsonSerializerOptions options)
  {
    if (!_types.TryGetValue(value.Code, out var type) || value.GetType() != type)
      throw new JsonException($"Unregistered HTTP error or mismatched code: {value.Code}.");

    JsonSerializer.Serialize(writer, value, type, options);
  }

  public override Error Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
  {
    using var document = JsonDocument.ParseValue(ref reader);
    var root = document.RootElement;
    if (root.ValueKind != JsonValueKind.Object ||
        !root.TryGetProperty("code", out var code) || code.ValueKind != JsonValueKind.String ||
        !_types.TryGetValue(code.GetString()!, out var type) ||
        !root.TryGetProperty("httpStatusCode", out var status) || status.ValueKind != JsonValueKind.Number ||
        !status.TryGetInt32(out var statusCode))
      throw new JsonException("Unknown HTTP error code or missing status.");

    if (root.EnumerateObject().Count(p => p.NameEquals("code") || p.NameEquals("httpStatusCode")) != 2)
      throw new JsonException("Duplicate error code or status.");

    try
    {
      if (root.Deserialize(type, options) is not HttpError error ||
          error.Code != code.GetString() || error.HttpStatusCode != statusCode)
        throw new JsonException("Error code or status does not match the registered error.");
      return error;
    }
    catch (ArgumentException ex)
    {
      throw new JsonException("Invalid error payload.", ex);
    }
  }
}

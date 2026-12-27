using System.Text.Json;
using System.Text.Json.Serialization;

namespace AlgebrakitSDK.Serialization;

/// <summary>
/// Reads and writes an enum as a string. A value that isn't in the enum is read as <c>UNKNOWN</c>, so that a value
/// added to the API later doesn't make the whole response unreadable.
/// </summary>
/// <typeparam name="TEnum">An enum with a member named <c>UNKNOWN</c>.</typeparam>
internal sealed class LenientEnumConverter<TEnum> : JsonConverter<TEnum> where TEnum : struct, Enum
{
    private static readonly TEnum Unknown = (TEnum)Enum.Parse(typeof(TEnum), "UNKNOWN");

    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException($"Expected a string for {typeof(TEnum).Name}.");
        }
        return Enum.TryParse<TEnum>(reader.GetString(), ignoreCase: true, out var value) && Enum.IsDefined(typeof(TEnum), value)
            ? value
            : Unknown;
    }

    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString());
}

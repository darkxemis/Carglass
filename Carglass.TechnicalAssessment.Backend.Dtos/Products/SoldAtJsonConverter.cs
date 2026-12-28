using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Carglass.TechnicalAssessment.Backend.Dtos;

/// <summary>
/// Acepta y devuelve SoldAt con el formato del enunciado (yyyy-MM-dd HH:mm:ss).
/// En la entrada también admite ISO 8601 (con "T").
/// </summary>
public sealed class SoldAtJsonConverter : JsonConverter<DateTime>
{
    private const string Format = "yyyy-MM-dd HH:mm:ss";

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String
            && (DateTime.TryParseExact(reader.GetString(), Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                || reader.TryGetDateTime(out date)))
        {
            return date;
        }

        throw new JsonException();
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(Format, CultureInfo.InvariantCulture));
    }
}

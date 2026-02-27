using System.Text.Json;
using System.Text.Json.Serialization;

namespace Egauge.Net.Datapush.Models;


public class EgaugeDataPushModel
{
    [JsonPropertyName("registers")]
    public required List<EgaugeDataRegister> Registers { get; set; }

    [JsonPropertyName("ranges")]
    public required List<EgaugeDataRange> Ranges { get; set; }
}

public class EgaugeDataRange
{
    [JsonPropertyName("ts")]
    [JsonConverter(typeof(FlexibleDoubleJsonConverter))]
    public required double Ts { get; set; }

    [JsonIgnore]
    public DateTimeOffset Timestamp => DateTimeOffset.FromUnixTimeSeconds((long)Ts);

    [JsonPropertyName("delta")]
    public required double Delta { get; set; }

    [JsonPropertyName("rows")]
    [JsonConverter(typeof(FlexibleDouble2DListJsonConverter))]
    public required List<List<double>> Rows { get; set; }
}

public class FlexibleDouble2DListJsonConverter : JsonConverter<List<List<double>>>
{
    public override List<List<double>> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException("Expected StartArray token");

        var result = new List<List<double>>();

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndArray)
                break;

            if (reader.TokenType != JsonTokenType.StartArray)
                throw new JsonException("Expected StartArray token for inner list");

            var innerList = new List<double>();
            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndArray)
                    break;

                if (reader.TokenType == JsonTokenType.String)
                {
                    var str = reader.GetString();
                    if (double.TryParse(str, out var d))
                        innerList.Add(d);
                    else
                        throw new JsonException($"Unable to parse \"{str}\" as double.");
                }
                else if (reader.TokenType == JsonTokenType.Number)
                {
                    innerList.Add(reader.GetDouble());
                }
                else
                {
                    throw new JsonException($"Unexpected token {reader.TokenType} in inner list.");
                }
            }
            result.Add(innerList);
        }
        return result;
    }

    public override void Write(Utf8JsonWriter writer, List<List<double>> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var innerList in value)
        {
            writer.WriteStartArray();
            foreach (var d in innerList)
            {
                writer.WriteNumberValue(d);
            }
            writer.WriteEndArray();
        }
        writer.WriteEndArray();
    }
}

public class EgaugeDataRegister
{
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("type")]
    public required string Type { get; set; }

    [JsonPropertyName("did")]
    public required int Did { get; set; }
}
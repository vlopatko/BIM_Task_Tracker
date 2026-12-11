using System.Text.Json;
using System.Text.Json.Serialization;
using Tracker.Domain;

namespace Tracker.Api;

internal sealed class WorkStatusJsonConverter : JsonConverter<WorkStatus>
{
    private static readonly Dictionary<string, WorkStatus> Statuses =
        Enum.GetValues<WorkStatus>().ToDictionary(status => status.ToString(), StringComparer.OrdinalIgnoreCase);

    public override WorkStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String &&
            Statuses.TryGetValue(reader.GetString()!.Trim(), out var status))
        {
            return status;
        }

        throw new JsonException($"Expected one status: {string.Join(", ", Statuses.Keys)}.");
    }

    public override void Write(Utf8JsonWriter writer, WorkStatus value, JsonSerializerOptions options) =>
        writer.WriteStringValue(Enum.GetName(value) ?? throw new JsonException("Unknown task status."));
}

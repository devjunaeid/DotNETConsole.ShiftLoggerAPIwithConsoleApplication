using System.Text.Json.Serialization;

namespace ShiftLoggerUI.DTO;

public record ShiftMinimalRecord(
    [property: JsonPropertyName("Id")] Guid Id,
    [property: JsonPropertyName("Description")]
    string Description,
    [property: JsonPropertyName("LogDate")]
    DateTime LogDate
)
{
}
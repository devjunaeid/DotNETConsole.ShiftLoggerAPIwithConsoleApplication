using System.Text.Json.Serialization;

namespace ShiftLoggerUI.DTO;

public record ShiftCreateRecord(
    [property: JsonPropertyName("description")]
    string description,
    [property: JsonPropertyName("logDate")]
    DateTime LogDate,
    [property: JsonPropertyName("shiftStart")]
    TimeOnly Start,
    [property: JsonPropertyName("shiftEnd")]
    TimeOnly End,
    [property: JsonPropertyName("workerId")]
    Guid WorkerId,
    [property: JsonPropertyName("id")] Guid Id = default
)
{
}
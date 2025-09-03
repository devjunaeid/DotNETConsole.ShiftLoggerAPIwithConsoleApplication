using System.Text.Json.Serialization;

namespace ShiftLoggerUI.DTO;

public record ShiftRecord(
    [property: JsonPropertyName("description")]
    string Description,
    [property: JsonPropertyName("logDate")]
    DateTime LogDate,
    [property: JsonPropertyName("shiftStart")]
    TimeOnly Start,
    [property: JsonPropertyName("shiftEnd")]
    TimeOnly End,
    [property: JsonPropertyName("workerId")]
    Guid WorkerId,
    [property: JsonPropertyName("workerName")]
    string WorkerName,
    [property: JsonPropertyName("id")] Guid Id = default
)
{
    public override string ToString()
    {
        return $"{LogDate.ToString("dd/MM/yyyy")} - {Description} - {WorkerName}";
    }
}
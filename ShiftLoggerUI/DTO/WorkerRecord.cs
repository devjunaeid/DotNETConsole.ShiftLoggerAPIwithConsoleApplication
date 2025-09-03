using System.Text.Json.Serialization;
using Spectre.Console.Rendering;

namespace ShiftLoggerUI.DTO;

public record WorkerRecord(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("id")] Guid Id = default
)
{
    public override string ToString() => this.Name;
}
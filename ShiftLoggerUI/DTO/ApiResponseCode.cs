using System.Text.Json.Serialization;

namespace ShiftLoggerUI.DTO;

public record ApiResponseCode(
    [property: JsonPropertyName("statusCode")] int Status,
    [property: JsonPropertyName("reasonPhrase")]
    string Reason
)
{
}
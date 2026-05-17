using System.Text.Json.Serialization;

namespace pcr_agent_backend.DTOs;

// Questo file leggerà l'array JSON delle variabili di Simone

public class VariabileSyncDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("deviceType")]
    public string DeviceType { get; set; } = string.Empty;

    [JsonPropertyName("kName")]
    public string KName { get; set; } = string.Empty;

    [JsonPropertyName("kDescription")]
    public string KDescription { get; set; } = string.Empty;

    [JsonPropertyName("level")]
    public string Level { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
}
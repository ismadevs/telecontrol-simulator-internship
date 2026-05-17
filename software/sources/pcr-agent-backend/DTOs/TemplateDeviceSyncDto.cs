using System.Text.Json.Serialization;

namespace pcr_agent_backend.DTOs;

// Questo file leggerà l'array JSON dei template di Simone
public class TemplateDeviceSyncDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
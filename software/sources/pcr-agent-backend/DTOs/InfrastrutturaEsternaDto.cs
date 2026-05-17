using System.Text.Json.Serialization;
using pcr_agent_backend.Models;

namespace pcr_agent_backend.DTOs;

public class InfrastrutturaEsternaDto
{
    // C# cercherà la proprietà "infrastructureOut" e metterà i dati dentro questa lista
    [JsonPropertyName("infrastructureOut")]
    public List<Infrastruttura> InfrastructureOut { get; set; } = new();
}
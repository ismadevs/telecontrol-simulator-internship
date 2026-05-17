using System.Text.Json.Serialization;

namespace pcr_agent_backend.DTOs;

public class LoginResponseDto
{
    // Usiamo JsonPropertyName per dire a C# di cercare esattamente "access_token" nel JSON
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; } = string.Empty;
}